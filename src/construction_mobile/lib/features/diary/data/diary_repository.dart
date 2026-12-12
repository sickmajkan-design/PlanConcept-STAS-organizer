import 'dart:typed_data';

import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/network/api_exception.dart';
import '../../../core/network/api_repository.dart';
import '../../../core/network/network_providers.dart';
import '../../../core/network/offline_cache_interceptor.dart';
import 'diary_models.dart';

class DiaryRepository extends ApiRepository {
  const DiaryRepository(super.dio);

  static String _day(String projectId, String date) => '/api/v1/projects/$projectId/diary/$date';

  Future<List<DiaryMonthDay>> month(String projectId, int year, int month) {
    return guard(() async {
      final response = await dio.get<List<dynamic>>(
        '/api/v1/projects/$projectId/diary',
        queryParameters: {'year': year, 'month': month},
      );

      return [for (final d in response.data!) DiaryMonthDay.fromJson(d as Map<String, dynamic>)];
    });
  }

  /// [live] refuses a copy from the offline cache: the sync takes the version from this answer, and a version
  /// saved yesterday would look like somebody else's change today.
  Future<DiaryDay> day(String projectId, String date, {bool live = false}) {
    return guard(() async {
      final response = await dio.get<Map<String, dynamic>>(_day(projectId, date));

      if (live && response.extra.containsKey(fromCacheExtra)) {
        throw ApiException('No connection to the server.', kind: ApiFailureKind.offline);
      }

      return DiaryDay.fromJson(response.data!);
    });
  }

  Future<void> save(String projectId, String date, DiaryFields fields, {int? version, required String key}) {
    return putVoid(
      _day(projectId, date),
      data: {...fields.toJson(), 'version': version},
      idempotencyKey: key,
    );
  }

  /// A repeated [clientId] adds nothing, so a lost reply is safe to send again.
  Future<void> addPhoto(
    String projectId,
    String date, {
    required String clientId,
    required String filePath,
    required DateTime takenAt,
    double? latitude,
    double? longitude,
  }) {
    return guard(() async {
      final form = FormData.fromMap(<String, dynamic>{
        'clientId': clientId,
        'takenAt': takenAt.toUtc().toIso8601String(),
        'latitude': ?latitude,
        'longitude': ?longitude,
        'file': await MultipartFile.fromFile(filePath, filename: '$clientId.jpg'),
      });

      await dio.post<dynamic>('${_day(projectId, date)}/photos', data: form);
    });
  }

  Future<void> deletePhoto(String projectId, String date, String photoId) =>
      deleteVoid('${_day(projectId, date)}/photos/$photoId');

  Future<Uint8List> photo(String projectId, String date, String photoId) {
    return guard(() async {
      final response = await dio.get<List<int>>(
        '${_day(projectId, date)}/photos/$photoId/content',
        options: Options(responseType: ResponseType.bytes),
      );

      return Uint8List.fromList(response.data ?? const []);
    });
  }

  Future<void> lock(String projectId, String date) => postVoid('${_day(projectId, date)}/lock');

  Future<void> unlock(String projectId, String date, {String? reason}) =>
      postVoid('${_day(projectId, date)}/unlock', data: {'reason': reason});
}

final diaryRepositoryProvider = Provider<DiaryRepository>((ref) {
  return DiaryRepository(ref.watch(apiClientProvider));
});

typedef DiaryMonthKey = ({String projectId, int year, int month});

final diaryMonthProvider = FutureProvider.autoDispose.family<List<DiaryMonthDay>, DiaryMonthKey>(
  (ref, key) => ref.watch(diaryRepositoryProvider).month(key.projectId, key.year, key.month),
  retry: (_, _) => null,
);

typedef DiaryDayKey = ({String projectId, String date});

final diaryDayProvider = FutureProvider.autoDispose.family<DiaryDay, DiaryDayKey>(
  (ref, key) => ref.watch(diaryRepositoryProvider).day(key.projectId, key.date),
  retry: (_, _) => null,
);

final diaryPhotoProvider = FutureProvider.autoDispose.family<Uint8List, ({String projectId, String date, String id})>(
  (ref, key) => ref.watch(diaryRepositoryProvider).photo(key.projectId, key.date, key.id),
  retry: (_, _) => null,
);
