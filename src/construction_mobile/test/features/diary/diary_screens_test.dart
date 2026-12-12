import 'package:construction_mobile/core/network/api_exception.dart';
import 'package:construction_mobile/core/theme/app_theme.dart';
import 'package:construction_mobile/core/time/company_time.dart';
import 'package:construction_mobile/core/utils/formatting.dart';
import 'package:construction_mobile/features/auth/data/models/user.dart';
import 'package:construction_mobile/features/auth/presentation/auth_controller.dart';
import 'package:construction_mobile/features/diary/data/diary_draft_store.dart';
import 'package:construction_mobile/features/diary/data/diary_models.dart';
import 'package:construction_mobile/features/diary/data/diary_repository.dart';
import 'package:construction_mobile/features/diary/presentation/diary_day_screen.dart';
import 'package:construction_mobile/features/diary/presentation/diary_screen.dart';
import 'package:construction_mobile/features/projects/data/models/project.dart';
import 'package:construction_mobile/l10n/app_localizations.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_test/flutter_test.dart';

class _MemoryStore implements DiaryDraftStore {
  String? value;

  @override
  Future<String?> read() async => value;

  @override
  Future<void> write(String written) async => value = written;
}

class _Api implements DiaryRepository {
  _Api({this.online = true});

  final bool online;
  DiaryFields? saved;

  /// Every day of the month before today had work and no entry: the fullest the list gets.
  @override
  Future<List<DiaryMonthDay>> month(String projectId, int year, int month) async {
    final today = CompanyTime.today();

    return [
      for (var back = 1; back <= 6; back++)
        DiaryMonthDay(date: apiDate(DateTime(today.year, today.month, today.day - back)), workers: 5, minutes: 2400),
    ];
  }

  @override
  Future<DiaryDay> day(String projectId, String date, {bool live = false}) async {
    if (!online) throw ApiException('offline', kind: ApiFailureKind.offline);

    return DiaryDay(
      date: date,
      numbers: const DiaryNumbers(workers: 6, minutes: 2400, positions: ['Zidar 3']),
      noShift: const ['Radnik Sedmi s veoma dugim prezimenom'],
    );
  }

  @override
  Future<void> save(String projectId, String date, DiaryFields fields, {int? version, required String key}) async {
    if (!online) throw ApiException('offline', kind: ApiFailureKind.offline);
    saved = fields;
  }

  @override
  dynamic noSuchMethod(Invocation invocation) => super.noSuchMethod(invocation);
}

const _ana = User(id: 'ana', email: 'ana@x', role: 'Foreman', employeeId: 'e');

void main() {
  Future<void> show(WidgetTester tester, Widget screen, _Api api) async {
    tester.view.physicalSize = const Size(360, 780);
    tester.view.devicePixelRatio = 1;
    addTearDown(tester.view.reset);

    await tester.pumpWidget(ProviderScope(
      overrides: [
        currentUserProvider.overrideWithValue(_ana),
        diaryRepositoryProvider.overrideWithValue(api),
        diaryDraftStoreProvider.overrideWithValue(_MemoryStore()),
        diarySitesProvider.overrideWith((ref) async => [Project(id: 'p', name: 'Objekat A', status: 'Active', createdAt: DateTime(2030))]),
      ],
      child: MaterialApp(
        theme: AppTheme.light(),
        locale: const Locale('sr'),
        localizationsDelegates: AppLocalizations.localizationsDelegates,
        supportedLocales: AppLocalizations.supportedLocales,
        home: screen,
      ),
    ));
    await tester.pumpAndSettle();
  }

  testWidgets('the week lays out on a small phone and offers to fill a missing day', (tester) async {
    await show(tester, const DiaryScreen(), _Api());

    expect(tester.takeException(), isNull);
    expect(find.text('Slikaj'), findsOneWidget);
    expect(find.text('Popuni'), findsWidgets);
  });

  testWidgets('a day cannot be locked until it says what was done, and typing is sent', (tester) async {
    final api = _Api();
    await show(tester, DiaryDayScreen(projectId: 'p', date: apiDate(CompanyTime.today())), api);

    FilledButton lock() => tester.widget(find.widgetWithText(FilledButton, 'Zaključaj dan'));

    expect(tester.takeException(), isNull);
    expect(lock().onPressed, isNull);

    await tester.tap(find.text('Armatura'));
    await tester.pumpAndSettle();
    await tester.pump(const Duration(seconds: 3));

    expect(lock().onPressed, isNotNull);
    expect(api.saved?.workTypes, ['Rebar']);
  });

  testWidgets('with no signal the day is written anyway', (tester) async {
    await show(tester, DiaryDayScreen(projectId: 'p', date: apiDate(CompanyTime.today())), _Api(online: false));

    await tester.tap(find.text('Zidanje'));
    await tester.pumpAndSettle();
    await tester.pump(const Duration(seconds: 3));

    expect(tester.takeException(), isNull);
    expect(find.text('Sačuvano na telefonu, čeka slanje'), findsOneWidget);

    // Lets the retry timer be cancelled with the tree.
    await tester.pumpWidget(const SizedBox());
  });
}
