import 'dart:convert';

import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';

import '../../../core/network/network_providers.dart';
import 'diary_models.dart';

/// A picture taken for the diary that the server does not have yet.
class DraftPhoto {
  const DraftPhoto({required this.clientId, required this.path, required this.takenAt, this.latitude, this.longitude});

  factory DraftPhoto.fromJson(Map<String, dynamic> json) => DraftPhoto(
        clientId: json['clientId'] as String,
        path: json['path'] as String,
        takenAt: DateTime.parse(json['takenAt'] as String),
        latitude: (json['latitude'] as num?)?.toDouble(),
        longitude: (json['longitude'] as num?)?.toDouble(),
      );

  final String clientId;
  final String path;
  final DateTime takenAt;
  final double? latitude;
  final double? longitude;

  Map<String, dynamic> toJson() => {
        'clientId': clientId,
        'path': path,
        'takenAt': takenAt.toUtc().toIso8601String(),
        'latitude': latitude,
        'longitude': longitude,
      };
}

/// What this phone still has to tell the server about one day of one site.
class DiaryDraft {
  const DiaryDraft({
    required this.ownerId,
    required this.projectId,
    required this.date,
    required this.fields,
    required this.saveKey,
    this.version,
    this.dirty = false,
    this.photos = const [],
    this.lockRequested = false,
    this.conflict = false,
    this.problem,
  });

  factory DiaryDraft.fromJson(Map<String, dynamic> json) => DiaryDraft(
        ownerId: json['ownerId'] as String,
        projectId: json['projectId'] as String,
        date: json['date'] as String,
        fields: DiaryFields.fromJson(json['fields'] as Map<String, dynamic>),
        saveKey: json['saveKey'] as String,
        version: json['version'] as int?,
        dirty: json['dirty'] as bool? ?? false,
        photos: [for (final p in json['photos'] as List<dynamic>) DraftPhoto.fromJson(p as Map<String, dynamic>)],
        lockRequested: json['lockRequested'] as bool? ?? false,
        conflict: json['conflict'] as bool? ?? false,
        problem: json['problem'] as String?,
      );

  final String ownerId;
  final String projectId;

  /// `yyyy-MM-dd` on the organisation's calendar.
  final String date;
  final DiaryFields fields;

  /// The server's version the typed text was based on; null for a day that did not exist.
  final int? version;

  /// Names one version of the text, so that sending it twice writes it once.
  final String saveKey;

  /// The text has not reached the server.
  final bool dirty;
  final List<DraftPhoto> photos;
  final bool lockRequested;

  /// Somebody else changed the day; the person has to say which text stays.
  final bool conflict;

  /// What the server answered when it refused.
  final String? problem;

  bool get isDone => !dirty && photos.isEmpty && !lockRequested && !conflict && problem == null;

  DiaryDraft copyWith({
    DiaryFields? fields,
    String? saveKey,
    int? version,
    bool? dirty,
    List<DraftPhoto>? photos,
    bool? lockRequested,
    bool? conflict,
    String? problem,
    bool clearProblem = false,
  }) =>
      DiaryDraft(
        ownerId: ownerId,
        projectId: projectId,
        date: date,
        fields: fields ?? this.fields,
        saveKey: saveKey ?? this.saveKey,
        version: version ?? this.version,
        dirty: dirty ?? this.dirty,
        photos: photos ?? this.photos,
        lockRequested: lockRequested ?? this.lockRequested,
        conflict: conflict ?? this.conflict,
        problem: clearProblem ? null : problem ?? this.problem,
      );

  Map<String, dynamic> toJson() => {
        'ownerId': ownerId,
        'projectId': projectId,
        'date': date,
        'fields': fields.toJson(),
        'saveKey': saveKey,
        'version': version,
        'dirty': dirty,
        'photos': [for (final p in photos) p.toJson()],
        'lockRequested': lockRequested,
        'conflict': conflict,
        'problem': problem,
      };
}

abstract interface class DiaryDraftStore {
  Future<String?> read();

  Future<void> write(String value);
}

/// In the encrypted store: the incident note can say something about a person's health.
///
/// Unlike the outbox, nothing here is ever dropped for being old or for having been refused.
class SecureDiaryDraftStore implements DiaryDraftStore {
  const SecureDiaryDraftStore(this._storage);

  static const _key = 'diary.drafts';

  final FlutterSecureStorage _storage;

  @override
  Future<String?> read() => _storage.read(key: _key);

  @override
  Future<void> write(String value) => _storage.write(key: _key, value: value);
}

/// An unreadable entry is left out rather than taking the readable ones with it.
List<DiaryDraft> decodeDrafts(String? raw) {
  if (raw == null || raw.isEmpty) return [];

  final drafts = <DiaryDraft>[];

  try {
    for (final entry in jsonDecode(raw) as List<dynamic>) {
      try {
        drafts.add(DiaryDraft.fromJson(entry as Map<String, dynamic>));
      } on TypeError {
        // One damaged day.
      } on FormatException {
        // One damaged day.
      }
    }
  } on FormatException {
    return [];
  }

  return drafts;
}

final diaryDraftStoreProvider = Provider<DiaryDraftStore>((ref) {
  return SecureDiaryDraftStore(ref.watch(secureStorageProvider));
});
