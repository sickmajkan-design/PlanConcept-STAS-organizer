import 'dart:async';

import 'package:construction_mobile/core/network/api_exception.dart';
import 'package:construction_mobile/features/auth/data/models/user.dart';
import 'package:construction_mobile/features/auth/presentation/auth_controller.dart';
import 'package:construction_mobile/features/time_entries/data/clock_queue.dart';
import 'package:construction_mobile/features/time_entries/data/models/time_entry.dart';
import 'package:construction_mobile/features/time_entries/data/time_entry_repository.dart';
import 'package:construction_mobile/features/time_entries/presentation/shift_controller.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';
import 'package:geolocator/geolocator.dart';

/// What happens to a clock-in or clock-out when the answer is not a plain yes or no. Each of these used to lose
/// somebody's hours or claim something the phone did not know.
class _NoPosition extends GeolocatorPlatform {
  @override
  Future<LocationPermission> checkPermission() async => LocationPermission.denied;
}

class _MemoryStore implements ClockQueueStore {
  String? value;

  @override
  Future<String?> read() async => value;

  @override
  Future<void> write(String written) async => value = written;

  @override
  Future<void> clear() async => value = null;
}

TimeEntry _running() => TimeEntry(
      id: 'entry',
      employeeId: 'e',
      employeeName: 'Ana',
      startedAt: DateTime.now().toUtc(),
      breakMinutes: 0,
      workType: 'Regular',
      status: 'Pending',
      createdAt: DateTime.now().toUtc(),
    );

class _FakeEntries implements TimeEntryRepository {
  ApiException? failWith;
  ApiException? fetchFailsWith;
  TimeEntry? current;

  /// Held open to keep one send in flight while something else arrives.
  Completer<void>? gate;

  /// Every send in order: `in` or `out`, with its key and moment.
  final List<({String what, String? key, DateTime? at})> sent = [];

  @override
  Future<TimeEntry?> fetchCurrent() async {
    if (fetchFailsWith != null) throw fetchFailsWith!;

    return current;
  }

  @override
  Future<TimeEntry> clockIn({
    String? projectId,
    String workType = 'Regular',
    String? note,
    double? latitude,
    double? longitude,
    DateTime? occurredAt,
    String? idempotencyKey,
  }) async {
    sent.add((what: 'in', key: idempotencyKey, at: occurredAt));
    await gate?.future;

    if (failWith != null) throw failWith!;

    return current = _running();
  }

  @override
  Future<TimeEntry> clockOut({
    int breakMinutes = 0,
    String? note,
    double? latitude,
    double? longitude,
    DateTime? occurredAt,
    String? idempotencyKey,
  }) async {
    sent.add((what: 'out', key: idempotencyKey, at: occurredAt));

    if (failWith != null) throw failWith!;

    current = null;

    return _running().copyWith(endedAt: DateTime.now().toUtc());
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

const _worker = User(id: 'ana', email: 'ana@x', role: 'Worker', employeeId: 'e');

ApiException _status(int code, [String message = 'no']) => ApiException(
      message,
      statusCode: code,
      kind: code >= 500
          ? ApiFailureKind.server
          : code == 401
              ? ApiFailureKind.unauthorized
              : code == 409
                  ? ApiFailureKind.conflict
                  : ApiFailureKind.unknown,
    );

void main() {
  late _FakeEntries entries;
  late ClockQueue queue;
  late ProviderContainer container;

  setUp(() {
    GeolocatorPlatform.instance = _NoPosition();
    entries = _FakeEntries();
    queue = ClockQueue(_MemoryStore());
    container = ProviderContainer(
      overrides: [
        currentUserProvider.overrideWithValue(_worker),
        timeEntryRepositoryProvider.overrideWithValue(entries),
        clockQueueProvider.overrideWithValue(queue),
      ],
    );
    container.listen(shiftControllerProvider, (_, _) {});
  });

  tearDown(() => container.dispose());

  Future<ShiftState> open() => container.read(shiftControllerProvider.future);

  ShiftController controller() => container.read(shiftControllerProvider.notifier);

  ShiftState state() => container.read(shiftControllerProvider).requireValue;

  for (final failure in [
    _status(500),
    _status(503),
    _status(401),
    _status(408),
    _status(429),
    _status(409, 'A request with this idempotency key is still being processed. Retry shortly.'),
  ]) {
    test('${failure.statusCode} keeps the clock-in and sends it later under the same key', () async {
      await open();
      entries.failWith = failure;

      await controller().clockIn();

      expect(queue.pending, hasLength(1));
      expect(state().isRunning, isTrue);

      // Still the same answer when the app is opened again: it stays.
      container.invalidate(shiftControllerProvider);
      await open();
      expect(queue.pending, hasLength(1));

      entries.failWith = null;
      container.invalidate(shiftControllerProvider);
      await open();

      expect(queue.isEmpty, isTrue);
      expect(entries.sent.map((s) => s.key).toSet(), hasLength(1));
      expect(entries.sent.first.key, isNotNull);
    });
  }

  test('a reply lost on an online clock-in is not reported as a failure', () async {
    await open();
    entries.failWith = ApiException('slow', kind: ApiFailureKind.timeout);
    await controller().clockIn();

    // It had arrived: the replay carries the moment, so the server sees the key used for a different body.
    entries
      ..current = _running()
      ..failWith = _status(422, 'This idempotency key has already been used for a different request.');
    container.invalidate(shiftControllerProvider);
    final after = await open();

    expect(queue.isEmpty, isTrue);
    expect(after.failure, isNull);
    expect(after.isRunning, isTrue);
  });

  test('a night shift recorded with no signal goes first, to the second, before the next press', () async {
    final start = DateTime.now().toUtc().subtract(const Duration(hours: 9, seconds: 17));
    await queue.restore();
    await queue.bindTo(_worker.id);
    await queue.add(PendingClockAction(action: ClockAction.clockIn, occurredAt: start, idempotencyKey: 'night-in'));
    entries.failWith = ApiException('offline', kind: ApiFailureKind.offline);
    container.invalidate(shiftControllerProvider);
    await open();

    // Signal returns just as the worker ends the shift.
    entries.failWith = null;
    await controller().clockOut(breakMinutes: 30);

    expect(entries.sent.map((s) => s.what).toList(), ['in', 'in', 'out']);
    expect(entries.sent[1].at, start);
    expect(queue.isEmpty, isTrue);
    expect(state().isRunning, isFalse);
  });

  test('two sends at once do not take off an action that never went', () async {
    await queue.restore();
    await queue.bindTo(_worker.id);
    final now = DateTime.now().toUtc();
    await queue.add(PendingClockAction(action: ClockAction.clockIn, occurredAt: now, idempotencyKey: 'a'));
    await queue.add(PendingClockAction(action: ClockAction.clockOut, occurredAt: now, idempotencyKey: 'b'));
    entries.gate = Completer<void>();

    final first = open();
    await pumpEventQueue();
    container.invalidate(shiftControllerProvider);
    await pumpEventQueue();
    entries.gate!.complete();
    await first;
    await open();
    await pumpEventQueue();

    expect(entries.sent.map((s) => s.key).toList(), ['a', 'b']);
    expect(queue.isEmpty, isTrue);
  });

  test('no signal and nothing heard yet is "not known", not "not on shift"', () async {
    entries.fetchFailsWith = ApiException('offline', kind: ApiFailureKind.offline);

    final first = await open();

    expect(first.isUnknown, isTrue);

    // Ending the shift is still possible, and is kept.
    entries.failWith = ApiException('offline', kind: ApiFailureKind.offline);
    await controller().clockOut();
    expect(queue.last!.action, ClockAction.clockOut);
  });

  test('losing the signal does not forget a running shift', () async {
    entries.current = _running();
    expect((await open()).isRunning, isTrue);

    entries.fetchFailsWith = ApiException('offline', kind: ApiFailureKind.offline);
    container.invalidate(shiftControllerProvider);
    final after = await open();

    expect(after.isRunning, isTrue);
    expect(after.isUnknown, isFalse);
  });
}
