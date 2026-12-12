import 'dart:async';
import 'dart:convert';
import 'dart:io';

import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/network/api_exception.dart';
import '../../../core/network/idempotency.dart';
import '../../../core/time/company_time.dart';
import '../../../core/utils/formatting.dart';
import '../../auth/presentation/auth_controller.dart';
import '../../reminders/presentation/shift_reminder_controller.dart';
import '../data/diary_draft_store.dart';
import '../data/diary_models.dart';
import '../data/diary_repository.dart';

/// Keeps what was typed and photographed on the phone until the server has it, and sends it in order:
/// the text, then the pictures one at a time, then the lock.
///
/// Nothing is thrown away without the person saying so. A refusal is kept with its reason next to the text; a
/// day somebody else changed waits for a choice between the two.
class DiarySync extends Notifier<List<DiaryDraft>> {
  static const retryInterval = Duration(minutes: 1);
  static const typingPause = Duration(seconds: 2);

  List<DiaryDraft> _all = [];
  Timer? _timer;
  Future<void> _turn = Future<void>.value();
  Future<void> _writes = Future<void>.value();
  Future<void>? _ready;
  String? _owner;

  /// The version after this phone's last successful save, which the text on screen is now based on.
  final Map<String, int?> _saved = {};

  /// A screen has just shown the day afresh from the server, so its own version is the one to build on.
  void opened(String projectId, String date) => _saved.remove('$projectId/$date');

  @override
  List<DiaryDraft> build() {
    _owner = ref.watch(currentUserProvider)?.id;
    ref.onDispose(() => _timer?.cancel());

    if (_owner != null) {
      _ready = _load();
    }

    return const [];
  }

  Future<void> _load() async {
    final stored = decodeDrafts(await ref.read(diaryDraftStoreProvider).read());

    // Read once; after that memory is ahead of disk.
    if (_all.isEmpty) _all = stored;

    _publish();

    if (state.isNotEmpty) unawaited(flush());
  }

  Future<void> ready() => _ready ?? Future<void>.value();

  void _publish() => state = List.unmodifiable(_all.where((d) => d.ownerId == _owner));

  DiaryDraft? _find(String projectId, String date) {
    for (final d in _all) {
      if (d.ownerId == _owner && d.projectId == projectId && d.date == date) return d;
    }

    return null;
  }

  Future<void> _put(DiaryDraft draft) {
    final index =
        _all.indexWhere((d) => d.ownerId == draft.ownerId && d.projectId == draft.projectId && d.date == draft.date);

    if (draft.isDone) {
      if (index >= 0) _all.removeAt(index);
    } else if (index >= 0) {
      _all[index] = draft;
    } else {
      _all.add(draft);
    }

    _publish();

    final written = jsonEncode([for (final d in _all) d.toJson()]);

    return _writes = _writes.then((_) => ref.read(diaryDraftStoreProvider).write(written)).catchError((_) {});
  }

  DiaryDraft _draftOf(String projectId, DiaryDay day) =>
      _find(projectId, day.date) ??
      DiaryDraft(
        ownerId: _owner!,
        projectId: projectId,
        date: day.date,
        fields: day.fields,
        version: _saved['$projectId/${day.date}'] ?? day.version,
        saveKey: newIdempotencyKey(),
      );

  /// The text as it now stands. [day] is what the screen was opened with.
  Future<void> edit(String projectId, DiaryDay day, DiaryFields fields) async {
    await ready();
    if (_owner == null) return;

    await _put(_draftOf(projectId, day)
        .copyWith(fields: fields, dirty: true, saveKey: newIdempotencyKey(), clearProblem: true));
    _later(typingPause);
  }

  Future<void> addPhoto(String projectId, DiaryDay day, DraftPhoto photo) async {
    await ready();
    if (_owner == null) return;

    final draft = _draftOf(projectId, day);

    await _put(draft.copyWith(
      photos: [...draft.photos, photo],
      // A day has to exist on the server before a picture can be put on it.
      dirty: draft.dirty || !day.exists,
      clearProblem: true,
    ));
    _later(Duration.zero);
  }

  Future<void> removePhoto(String projectId, String date, String clientId) async {
    final draft = _find(projectId, date);
    if (draft == null) return;

    for (final p in draft.photos.where((p) => p.clientId == clientId)) {
      _forget(p.path);
    }

    await _put(draft.copyWith(
      photos: [for (final p in draft.photos) if (p.clientId != clientId) p],
      clearProblem: true,
    ));
  }

  /// Recorded on the phone at once; sent after everything else the day is waiting for.
  Future<void> requestLock(String projectId, DiaryDay day) async {
    await ready();
    if (_owner == null) return;

    final draft = _draftOf(projectId, day);

    await _put(draft.copyWith(lockRequested: true, dirty: draft.dirty || !day.exists, clearProblem: true));
    await _quietToday(day.date);
    await flush();
  }

  /// Takes back a lock that has not left the phone yet.
  Future<void> cancelLock(String projectId, String date) async {
    final draft = _find(projectId, date);
    if (draft != null) await _put(draft.copyWith(lockRequested: false));
  }

  /// Today's diary is closed, so today's reminder to write it is not wanted.
  Future<void> _quietToday(String date) async {
    if (date != apiDate(CompanyTime.today())) return;

    final settings = await ref.read(shiftReminderSettingsProvider.future);
    await ref.read(shiftReminderSettingsProvider.notifier).save(settings.copyWith(diaryDoneDay: date));
  }

  /// The other person changed the day, and this phone's text is to replace theirs.
  Future<void> keepMine(String projectId, String date) async {
    final draft = _find(projectId, date);
    if (draft == null) return;

    final server = await ref.read(diaryRepositoryProvider).day(projectId, date, live: true);

    await _put(draft.copyWith(
      version: server.version,
      dirty: true,
      conflict: false,
      saveKey: newIdempotencyKey(),
      clearProblem: true,
    ));
    await flush();
  }

  /// This phone's text is given up; its pictures still go.
  Future<void> keepTheirs(String projectId, String date) async {
    final draft = _find(projectId, date);
    if (draft == null) return;

    opened(projectId, date);
    await _put(draft.copyWith(dirty: false, conflict: false, clearProblem: true));
    ref.invalidate(diaryDayProvider((projectId: projectId, date: date)));
    await flush();
  }

  /// The person has read the refusal and gives up what was refused.
  Future<void> discard(String projectId, String date) async {
    final draft = _find(projectId, date);
    if (draft == null) return;

    for (final p in draft.photos) {
      _forget(p.path);
    }

    await _put(draft.copyWith(dirty: false, photos: const [], lockRequested: false, conflict: false, clearProblem: true));
    ref.invalidate(diaryDayProvider((projectId: projectId, date: date)));
  }

  Future<void> flush() {
    final next = _turn.then((_) => _flushAll());
    _turn = next.catchError((_) {});

    return next;
  }

  Future<void> _flushAll() async {
    await ready();

    for (final waiting in [..._all]) {
      // Signed out meanwhile: what is left goes when this person is back.
      if (ref.read(currentUserProvider)?.id != _owner) return;
      if (waiting.ownerId != _owner || waiting.conflict || waiting.problem != null) continue;

      try {
        await _send(waiting.projectId, waiting.date);
      } on ApiException catch (exception) {
        if (exception.isRetryable) {
          _later(retryInterval);
          return;
        }

        final draft = _find(waiting.projectId, waiting.date);
        if (draft != null) {
          await _put(draft.copyWith(problem: exception.message, lockRequested: false));
        }
      }
    }
  }

  Future<void> _send(String projectId, String date) async {
    final api = ref.read(diaryRepositoryProvider);
    var sent = false;
    var draft = _find(projectId, date);

    if (draft == null) return;

    if (draft.dirty) {
      final saving = draft;

      try {
        await api.save(projectId, date, saving.fields, version: saving.version, key: saving.saveKey);
      } on ApiException catch (exception) {
        if (exception.isRetryable || exception.kind != ApiFailureKind.conflict) rethrow;

        final server = await api.day(projectId, date, live: true);

        // The same text already there is our own earlier attempt, not somebody else's change.
        if (!server.fields.sameAs(saving.fields)) {
          if (server.locked) rethrow;

          final current = _find(projectId, date);
          if (current != null) await _put(current.copyWith(conflict: true));
          // So that the text shown as theirs is the one that is there now.
          ref.invalidate(diaryDayProvider((projectId: projectId, date: date)));

          return;
        }
      }

      final version = (await api.day(projectId, date, live: true)).version;

      // Typed more while this was on its way: that is still to be sent, on top of what just went.
      draft = _find(projectId, date);
      if (draft == null) return;

      _saved['$projectId/$date'] = version;
      await _put(draft.copyWith(version: version, dirty: draft.saveKey != saving.saveKey));
      sent = true;
    }

    while ((draft = _find(projectId, date)) != null && draft!.photos.isNotEmpty) {
      final photo = draft.photos.first;

      // A picture the phone no longer has cannot be sent by waiting.
      if (File(photo.path).existsSync()) {
        await api.addPhoto(
          projectId,
          date,
          clientId: photo.clientId,
          filePath: photo.path,
          takenAt: photo.takenAt,
          latitude: photo.latitude,
          longitude: photo.longitude,
        );
        _forget(photo.path);
        sent = true;
      }

      final current = _find(projectId, date);
      if (current != null) {
        await _put(current.copyWith(photos: [for (final p in current.photos) if (p.clientId != photo.clientId) p]));
      }
    }

    draft = _find(projectId, date);

    if (draft != null && draft.lockRequested && !draft.dirty) {
      await api.lock(projectId, date);

      final current = _find(projectId, date);
      if (current != null) await _put(current.copyWith(lockRequested: false));
      sent = true;
    }

    if (sent) {
      ref.invalidate(diaryDayProvider((projectId: projectId, date: date)));
      ref.invalidate(diaryMonthProvider);
    }
  }

  /// Removes the copy this app made of a picture.
  void _forget(String path) {
    try {
      File(path).deleteSync();
    } catch (_) {
      // A leftover file is not worth failing over.
    }
  }

  void _later(Duration delay) {
    _timer?.cancel();
    _timer = Timer(delay, () => unawaited(flush()));
  }
}

final diarySyncProvider = NotifierProvider<DiarySync, List<DiaryDraft>>(DiarySync.new);
