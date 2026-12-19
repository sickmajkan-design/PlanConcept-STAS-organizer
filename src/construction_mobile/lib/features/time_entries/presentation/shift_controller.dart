import 'dart:async';

import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:geolocator/geolocator.dart';

import '../../../core/network/api_exception.dart';
import '../../auth/presentation/auth_controller.dart';
import '../../../core/network/idempotency.dart';
import '../data/clock_queue.dart';
import '../data/models/time_entry.dart';
import '../data/time_entry_repository.dart';

/// What the shift card shows.
///
/// A record rather than leaning on `AsyncValue` for the failure case: a
/// refused clock-out has to leave the running shift on screen so the worker
/// can try again, and an `AsyncError` would blank it. The error rides
/// alongside the shift instead of replacing it.
class ShiftState {
  const ShiftState({
    this.shift,
    this.queued,
    this.failure,
    this.isBusy = false,
    this.isUnknown = false,
  });

  /// No answer from the server and nothing remembered: the worker may or may not be on shift, and the screen must
  /// not claim either.
  final bool isUnknown;

  final TimeEntry? shift;

  /// What this handset recorded but has not managed to send.
  ///
  /// Present only when the phone had no signal at the moment the button was
  /// pressed. Everything on the screen follows it rather than the server's
  /// answer while it is here, because it is the newer truth — the worker did
  /// clock in, the office simply does not know yet.
  final PendingClockAction? queued;

  /// Why a clock-in or clock-out was refused.
  ///
  /// The failure rather than its text: this controller has no locale, and a
  /// worker who is out of signal should be told that in their own language
  /// rather than in whichever one the network layer writes its defaults in.
  final ApiException? failure;

  /// A clock action is in flight, so the button is disabled — otherwise a
  /// double tap opens two shifts.
  final bool isBusy;

  /// Whether the worker is on shift, as far as this handset knows.
  bool get isRunning => switch (queued?.action) {
        ClockAction.clockIn => true,
        ClockAction.clockOut => false,
        null => shift != null && shift!.isRunning,
      };

  /// Something is recorded here and not yet on the server.
  bool get isWaitingToSend => queued != null;

  /// When the running shift began, whichever side of the network knows.
  DateTime? get startedAt => queued?.action == ClockAction.clockIn
      ? queued!.occurredAt
      : shift?.startedAt;

  ShiftState copyWith({
    TimeEntry? shift,
    PendingClockAction? queued,
    ApiException? failure,
    bool? isBusy,
    bool clearShift = false,
    bool clearQueued = false,
    bool clearError = false,
  }) {
    return ShiftState(
      shift: clearShift ? null : (shift ?? this.shift),
      queued: clearQueued ? null : (queued ?? this.queued),
      failure: clearError ? null : (failure ?? this.failure),
      isBusy: isBusy ?? this.isBusy,
      isUnknown: isUnknown,
    );
  }
}

/// The signed-in employee's running shift.
///
/// Only the running shift lives here. Past entries are a separate paged
/// provider: this one is read on every build to decide which button to show,
/// and it must not drag a page of history along with it.
class ShiftController extends AsyncNotifier<ShiftState> {
  /// How long to wait for a position before acting without one.
  ///
  /// A worker in a basement or a lift shaft must not be unable to start work
  /// because the GPS is thinking about it. The stamp is evidence when it is
  /// there, never a precondition.
  static const positionTimeout = Duration(seconds: 8);

  /// How often a waiting clock action is tried again while the app stays open.
  ///
  /// Coming back to the app already re-sends it, but a phone left on the
  /// shift screen through a coverage hole would otherwise show "waiting to
  /// send" long after the signal returned.
  static const retryInterval = Duration(minutes: 1);

  Timer? _retryTimer;

  /// Whose shift [state] last described, so one person's is never kept for the next.
  String? _knownFor;

  void _retryLater() {
    _retryTimer?.cancel();
    _retryTimer = Timer(retryInterval, () {
      // Rebuilding runs the flush again, and schedules the next try only if
      // something is still stuck.
      ref.invalidateSelf();
    });
  }

  @override
  Future<ShiftState> build() async {
    final user = ref.watch(currentUserProvider);

    // Admin accounts are not linked to an employee; the API answers 403.
    if (user == null || !user.isEmployee) {
      return const ShiftState();
    }

    final queue = ref.read(clockQueueProvider);

    ref.onDispose(() => _retryTimer?.cancel());

    await queue.restore();
    await queue.bindTo(user.id);

    // Anything the last run recorded and could not send goes first, so the
    // screen is built from an up-to-date server rather than showing a shift
    // as unsent that has in fact just been accepted.
    final flushed = await queue.exclusive(() => _flush(queue));

    // What the queue gave up on while it was being read or filled is told once, in the place a refusal is shown.
    final rejected = flushed ??
        (queue.takeDropped() > 0
            ? ApiException('A queued clock action was given up on.', kind: ApiFailureKind.clockDropped)
            : null);

    if (queue.last != null) {
      // Still stuck. Show what this handset knows and say it is unsent.
      _retryLater();
      return ShiftState(queued: queue.last, failure: rejected);
    }

    try {
      final shift = await ref.read(timeEntryRepositoryProvider).fetchCurrent();
      _knownFor = user.id;

      return ShiftState(shift: shift, failure: rejected);
    } on ApiException catch (exception) {
      if (!exception.isRetryable) rethrow;

      _retryLater();

      // What was last heard stands; with nothing heard, say that it is not known rather than "not on shift".
      final known = _knownFor == user.id ? state.value : null;

      if (known != null && !known.isUnknown && !known.isWaitingToSend) {
        return ShiftState(shift: known.shift, failure: rejected);
      }

      return ShiftState(isUnknown: true, failure: rejected ?? exception);
    }
  }

  /// Sends what is queued, oldest first, and stops at the first thing that
  /// cannot go.
  ///
  /// Two kinds of failure, treated differently on purpose. No decision from
  /// the server ([ApiException.isRetryable]) means keep it and try later. A refusal — the shift is too old now, it
  /// overlaps one already recorded, there is already a shift open — will be a
  /// refusal every time it is retried, so the action is dropped and the
  /// failure surfaced. Retrying it forever would be an app that quietly never
  /// records anything again.
  ///
  /// Returns the refusal, if there was one, rather than setting it: this runs
  /// inside `build`, and anything written to `state` there is replaced by what
  /// `build` goes on to return. The refusal has to travel back out to be shown.
  Future<ApiException?> _flush(ClockQueue queue) async {
    final repository = ref.read(timeEntryRepositoryProvider);

    ApiException? rejected;

    while (true) {
      final action = queue.first;

      if (action == null) {
        return rejected;
      }

      try {
        switch (action.action) {
          case ClockAction.clockIn:
            await repository.clockIn(
              projectId: action.projectId,
              workType: action.workType,
              latitude: action.latitude,
              longitude: action.longitude,
              occurredAt: action.occurredAt,
              idempotencyKey: action.idempotencyKey,
            );
          case ClockAction.clockOut:
            await repository.clockOut(
              breakMinutes: action.breakMinutes,
              latitude: action.latitude,
              longitude: action.longitude,
              occurredAt: action.occurredAt,
              idempotencyKey: action.idempotencyKey,
            );
        }

        await queue.acknowledgeFirst();
      } on ApiException catch (exception) {
        // shortcut: an action the server fails on every time holds the rest back until it ages out of the queue;
        // add an attempt limit with a visible warning if that is ever seen.
        if (exception.isRetryable) {
          return rejected;
        }

        await queue.acknowledgeFirst();

        // The first, online attempt got through and only its reply was lost.
        if (!exception.isKeyAlreadyUsed) rejected = exception;
      }
    }
  }

  Future<void> clockIn({String? projectId, String workType = 'Regular'}) {
    return _run(
      ClockAction.clockIn,
      (repository, position, key) => repository.clockIn(
        projectId: projectId,
        workType: workType,
        latitude: position?.latitude,
        longitude: position?.longitude,
        idempotencyKey: key,
      ),
      projectId: projectId,
      workType: workType,
    );
  }

  Future<void> clockOut({int breakMinutes = 0}) {
    return _run(
      ClockAction.clockOut,
      (repository, position, key) => repository.clockOut(
        breakMinutes: breakMinutes,
        latitude: position?.latitude,
        longitude: position?.longitude,
        idempotencyKey: key,
      ),
      breakMinutes: breakMinutes,
    );
  }

  Future<void> _run(
    ClockAction kind,
    Future<TimeEntry> Function(TimeEntryRepository, Position?, String) attempt, {
    int breakMinutes = 0,
    String? projectId,
    String workType = 'Regular',
  }) async {
    var current = state.value ?? const ShiftState();

    // Read before anything can wait. What goes in the queue has to be the
    // moment the worker pressed the button, not the moment fifteen seconds
    // later when a connection attempt finally gave up.
    final pressedAt = DateTime.now().toUtc();

    state = AsyncData(current.copyWith(isBusy: true, clearError: true));

    final position = await _currentPosition();
    final queue = ref.read(clockQueueProvider);
    final repository = ref.read(timeEntryRepositoryProvider);

    // Minted before the first send, so a reply lost on the way back cannot record the action twice.
    final key = newIdempotencyKey();

    await queue.exclusive(() async {
      ApiException? earlier;

      Future<void> keep() async {
        final queued = PendingClockAction(
          action: kind,
          occurredAt: pressedAt,
          idempotencyKey: key,
          breakMinutes: breakMinutes,
          latitude: position?.latitude,
          longitude: position?.longitude,
          projectId: projectId,
          workType: workType,
        );

        await queue.add(queued);

        state = AsyncData(
          current.copyWith(isBusy: false, queued: queued, failure: earlier),
        );
        _retryLater();
      }

      // Anything still waiting goes first, or an end could reach the server before its start.
      if (!queue.isEmpty) {
        earlier = await _flush(queue);

        if (!queue.isEmpty) return keep();

        TimeEntry? shift = current.shift;

        try {
          shift = await repository.fetchCurrent();
        } on ApiException {
          // Unchanged; the next build asks again.
        }

        current = ShiftState(shift: shift);
      }

      try {
        final entry = await attempt(repository, position, key);

        // Clocking out returns the finished shift; there is no running one left.
        state = AsyncData(
          ShiftState(shift: entry.isRunning ? entry : null, failure: earlier),
        );

        // Refreshes the copy kept for reading offline, which a POST does not touch.
        repository.fetchCurrent().ignore();
      } on ApiException catch (exception) {
        // Nothing is wrong with what the worker did — the phone is in a
        // basement or the server is not answering — so it is recorded here,
        // with the moment it happened, and sent later.
        if (exception.isRetryable) return keep();

        // Everything else is the server saying no — already clocked in, break
        // longer than the shift, no employee record. Queueing those would only
        // move the same refusal to later.
        state = AsyncData(current.copyWith(isBusy: false, failure: exception));
      }
    });
  }

  /// A position for the stamp, or null if one cannot be had quickly.
  Future<Position?> _currentPosition() async {
    try {
      final permission = await Geolocator.checkPermission();

      if (permission == LocationPermission.denied ||
          permission == LocationPermission.deniedForever) {
        return null;
      }

      return await Geolocator.getCurrentPosition(
        locationSettings: const LocationSettings(
          accuracy: LocationAccuracy.high,
          timeLimit: positionTimeout,
        ),
      );
    } catch (_) {
      // No fix, no permission, no hardware — none of which is a reason to
      // stop someone recording that they are at work.
      return null;
    }
  }
}

final shiftControllerProvider =
    AsyncNotifierProvider<ShiftController, ShiftState>(ShiftController.new);
