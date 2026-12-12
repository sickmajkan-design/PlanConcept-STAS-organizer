import 'dart:io';

import 'package:construction_mobile/core/network/api_exception.dart';
import 'package:construction_mobile/features/auth/data/models/user.dart';
import 'package:construction_mobile/features/auth/presentation/auth_controller.dart';
import 'package:construction_mobile/features/diary/data/diary_draft_store.dart';
import 'package:construction_mobile/features/diary/data/diary_models.dart';
import 'package:construction_mobile/features/diary/data/diary_repository.dart';
import 'package:construction_mobile/features/diary/presentation/diary_sync.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';

class _MemoryStore implements DiaryDraftStore {
  String? value;

  @override
  Future<String?> read() async => value;

  @override
  Future<void> write(String written) async => value = written;
}

/// The server's one day, with the same rules the real one has for versions and repeated pictures.
class _Server implements DiaryRepository {
  bool online = true;
  bool locked = false;
  bool exists = false;
  int version = 0;
  DiaryFields fields = const DiaryFields();
  final photos = <String>[];
  final calls = <String>[];
  String? refuse;

  /// Lets this many pictures through and then loses the signal.
  int? photosBeforeSignalDrops;

  void _reach() {
    if (!online) throw ApiException('offline', kind: ApiFailureKind.offline);
    if (refuse != null) throw ApiException(refuse!, statusCode: 403, kind: ApiFailureKind.forbidden);
  }

  @override
  Future<DiaryDay> day(String projectId, String date, {bool live = false}) async {
    if (!online) throw ApiException('offline', kind: ApiFailureKind.offline);

    return DiaryDay(date: date, exists: exists, locked: locked, fields: fields, version: exists ? version : null);
  }

  @override
  Future<void> save(String projectId, String date, DiaryFields sent, {int? version, required String key}) async {
    _reach();
    if (version != (exists ? this.version : null)) {
      throw ApiException('changed', statusCode: 409, kind: ApiFailureKind.conflict);
    }
    calls.add('save');
    exists = true;
    fields = sent;
    this.version++;
  }

  @override
  Future<void> addPhoto(String projectId, String date,
      {required String clientId,
      required String filePath,
      required DateTime takenAt,
      double? latitude,
      double? longitude}) async {
    _reach();
    if (photosBeforeSignalDrops == 0) throw ApiException('offline', kind: ApiFailureKind.offline);
    if (photosBeforeSignalDrops != null) photosBeforeSignalDrops = photosBeforeSignalDrops! - 1;
    calls.add('photo $clientId');
    if (!photos.contains(clientId)) photos.add(clientId);
  }

  @override
  Future<void> lock(String projectId, String date) async {
    _reach();
    calls.add('lock');
    locked = true;
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

const _ana = User(id: 'ana', email: 'ana@x', role: 'Foreman', employeeId: 'e');
const _date = '2030-01-10';
const _empty = DiaryDay(date: _date);
const _work = DiaryFields(workText: 'Ploča', workTypes: ['Concrete']);

void main() {
  late _Server server;
  late _MemoryStore store;
  late ProviderContainer container;
  late Directory folder;

  ProviderContainer open() => ProviderContainer(overrides: [
        currentUserProvider.overrideWithValue(_ana),
        diaryRepositoryProvider.overrideWithValue(server),
        diaryDraftStoreProvider.overrideWithValue(store),
      ]);

  setUp(() {
    server = _Server();
    store = _MemoryStore();
    folder = Directory.systemTemp.createTempSync('diary');
    container = open();
  });

  tearDown(() {
    container.dispose();
    folder.deleteSync(recursive: true);
  });

  DiarySync sync() => container.read(diarySyncProvider.notifier);
  List<DiaryDraft> drafts() => container.read(diarySyncProvider);

  DraftPhoto photo(String id) {
    final file = File('${folder.path}/$id.jpg')..writeAsStringSync('x');

    return DraftPhoto(clientId: id, path: file.path, takenAt: DateTime.utc(2030, 1, 10, 9));
  }

  test('without a signal everything stays on the phone and goes later, in order', () async {
    server.online = false;

    await sync().edit('p', _empty, _work);
    await sync().addPhoto('p', _empty, photo('a'));
    await sync().addPhoto('p', _empty, photo('b'));
    await sync().requestLock('p', _empty);

    expect(drafts().single.photos, hasLength(2));
    expect(server.calls, isEmpty);

    // The app was closed and opened again.
    container.dispose();
    container = open();
    server.online = true;
    await sync().ready();
    await sync().flush();

    expect(server.calls, ['save', 'photo a', 'photo b', 'lock']);
    expect(drafts(), isEmpty);
    expect(File('${folder.path}/a.jpg').existsSync(), isFalse);
  });

  test('a signal lost between pictures sends only the rest', () async {
    server.photosBeforeSignalDrops = 1;

    await sync().addPhoto('p', _empty, photo('a'));
    await sync().addPhoto('p', _empty, photo('b'));
    await sync().flush();

    expect(drafts().single.photos.map((p) => p.clientId), ['b']);

    server.photosBeforeSignalDrops = null;
    await sync().flush();

    expect(server.photos, ['a', 'b']);
    expect(drafts(), isEmpty);
  });

  test('a refusal keeps the text and the pictures, with the reason', () async {
    server.refuse = 'Too old.';

    await sync().edit('p', _empty, _work);
    await sync().addPhoto('p', _empty, photo('a'));
    await sync().flush();

    final kept = drafts().single;
    expect(kept.problem, 'Too old.');
    expect(kept.fields.workText, 'Ploča');
    expect(kept.photos, hasLength(1));
    expect(File(kept.photos.single.path).existsSync(), isTrue);
  });

  test('a day somebody else changed is not overwritten until the person says so', () async {
    server
      ..exists = true
      ..version = 5
      ..fields = const DiaryFields(workText: 'Iskop');

    // The screen was opened on version 3.
    await sync().edit('p', const DiaryDay(date: _date, exists: true, version: 3), _work);
    await sync().flush();

    expect(drafts().single.conflict, isTrue);
    expect(server.fields.workText, 'Iskop');

    await sync().keepMine('p', _date);

    expect(server.fields.workText, 'Ploča');
    expect(drafts(), isEmpty);
  });

  test('our own earlier attempt that did arrive is not a conflict', () async {
    server
      ..exists = true
      ..version = 1
      ..fields = _work;

    await sync().edit('p', _empty, _work);
    await sync().flush();

    expect(drafts(), isEmpty);
  });

  test('a second change right after a save builds on it', () async {
    await sync().edit('p', _empty, _work);
    await sync().flush();

    // The screen still holds the day as it opened it.
    await sync().edit('p', _empty, _work.copyWith(workText: 'Ploča 2'));
    await sync().flush();

    expect(server.fields.workText, 'Ploča 2');
    expect(drafts(), isEmpty);
  });

  test('a lock is kept until it has gone', () async {
    await sync().edit('p', _empty, _work);
    await sync().flush();
    server.online = false;

    await sync().requestLock('p', DiaryDay(date: _date, exists: true, version: server.version, fields: _work));

    expect(drafts().single.lockRequested, isTrue);

    server.online = true;
    await sync().flush();

    expect(server.locked, isTrue);
    expect(drafts(), isEmpty);
  });
}
