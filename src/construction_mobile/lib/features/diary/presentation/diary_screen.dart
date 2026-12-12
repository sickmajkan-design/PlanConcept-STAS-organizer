import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../core/l10n/app_locales.dart';
import '../../../core/router/app_routes.dart';
import '../../../core/time/company_time.dart';
import '../../../core/utils/formatting.dart';
import '../../../core/widgets/failure_view.dart';
import '../../projects/data/models/project.dart';
import '../../projects/data/project_repository.dart';
import '../data/diary_draft_store.dart';
import '../data/diary_models.dart';
import '../data/diary_repository.dart';
import 'diary_sync.dart';

/// The sites the caller may write for. The server narrows the list to their own.
final diarySitesProvider = FutureProvider.autoDispose<List<Project>>((ref) async {
  final page = await ref
      .watch(projectRepositoryProvider)
      .fetchProjects(pageSize: 100, status: 'Active', sortBy: 'name');

  return page.items;
}, retry: (_, _) => null);

enum DiaryDayKind { locked, draft, missing, free }

DiaryDayKind diaryKindOf(DiaryMonthDay? day, DiaryDraft? draft) {
  if ((day?.locked ?? false) || (draft?.lockRequested ?? false)) return DiaryDayKind.locked;
  if ((day?.exists ?? false) || draft != null) return DiaryDayKind.draft;

  return (day?.workers ?? 0) > 0 ? DiaryDayKind.missing : DiaryDayKind.free;
}

/// The last week of one site's diary: what is written, what is missing, and today's entry one tap away.
class DiaryScreen extends ConsumerStatefulWidget {
  const DiaryScreen({super.key, this.projectId});

  final String? projectId;

  @override
  ConsumerState<DiaryScreen> createState() => _DiaryScreenState();
}

class _DiaryScreenState extends ConsumerState<DiaryScreen> {
  late String? _projectId = widget.projectId;

  @override
  Widget build(BuildContext context) {
    final l10n = context.l10n;
    final sites = ref.watch(diarySitesProvider);
    final drafts = ref.watch(diarySyncProvider);

    return Scaffold(
      appBar: AppBar(title: Text(l10n.diaryTitle)),
      body: SafeArea(
        child: sites.when(
          loading: () => const Center(child: CircularProgressIndicator()),
          error: (error, _) => FailureView(error: error, onRetry: () => ref.invalidate(diarySitesProvider)),
          data: (projects) {
            if (projects.isEmpty) {
              return Center(
                child: Padding(padding: const EdgeInsets.all(24), child: Text(l10n.diaryNoSites, textAlign: TextAlign.center)),
              );
            }

            final project = projects.firstWhere((p) => p.id == _projectId, orElse: () => projects.first);

            return _Week(
              projects: projects,
              project: project,
              drafts: [for (final d in drafts) if (d.projectId == project.id) d],
              waiting: drafts.length,
              onSite: (id) => setState(() => _projectId = id),
            );
          },
        ),
      ),
    );
  }
}

class _Week extends ConsumerWidget {
  const _Week({
    required this.projects,
    required this.project,
    required this.drafts,
    required this.waiting,
    required this.onSite,
  });

  final List<Project> projects;
  final Project project;
  final List<DiaryDraft> drafts;
  final int waiting;
  final ValueChanged<String> onSite;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final l10n = context.l10n;
    final theme = Theme.of(context);
    final today = CompanyTime.today();
    // Calendar arithmetic, so that a clock change cannot repeat or skip a day.
    final week = [for (var back = 6; back >= 0; back--) DateTime(today.year, today.month, today.day - back)];
    final keys = {for (final d in week) (projectId: project.id, year: d.year, month: d.month)};

    final written = <String, DiaryMonthDay>{};

    for (final key in keys) {
      for (final day in ref.watch(diaryMonthProvider(key)).value ?? const <DiaryMonthDay>[]) {
        written[day.date] = day;
      }
    }

    DiaryDraft? draftOf(String date) => drafts.where((d) => d.date == date).firstOrNull;

    void open(String date, {bool camera = false}) =>
        context.push('${AppRoutes.diaryDay(project.id, date)}${camera ? '?camera=1' : ''}');

    final todayKey = apiDate(today);
    final todayDay = written[todayKey];
    final todayDraft = draftOf(todayKey);
    final todayKind = diaryKindOf(todayDay, todayDraft);
    final todayPhotos = (todayDay?.photos ?? 0) + (todayDraft?.photos.length ?? 0);

    return RefreshIndicator(
      onRefresh: () async {
        ref.invalidate(diaryMonthProvider);
        await ref.read(diarySyncProvider.notifier).flush();
      },
      child: ListView(
        padding: const EdgeInsets.all(16),
        children: [
          DropdownButtonFormField<String>(
            key: ValueKey(project.id),
            initialValue: project.id,
            isExpanded: true,
            decoration: InputDecoration(labelText: l10n.diarySite),
            items: [
              for (final p in projects)
                DropdownMenuItem(value: p.id, child: Text(p.name, overflow: TextOverflow.ellipsis)),
            ],
            onChanged: (id) {
              if (id != null) onSite(id);
            },
          ),
          const SizedBox(height: 16),
          Row(
            children: [
              for (final day in week)
                Expanded(
                  child: _DayBox(
                    day: day,
                    today: day == today,
                    kind: diaryKindOf(written[apiDate(day)], draftOf(apiDate(day))),
                    onTap: () => open(apiDate(day)),
                  ),
                ),
            ],
          ),
          const SizedBox(height: 16),
          Card(
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  Row(
                    children: [
                      Expanded(child: Text('${l10n.diaryToday}, ${formatDate(today)}', style: theme.textTheme.titleMedium)),
                      Text(diaryKindLabel(context, todayKind, todayDay != null || todayDraft != null)),
                    ],
                  ),
                  const SizedBox(height: 4),
                  Text(
                    [
                      l10n.diarySummary(todayDay?.workers ?? 0, diaryHours(todayDay?.minutes ?? 0)),
                      if (todayPhotos > 0) l10n.diaryPhotoCount(todayPhotos),
                      if (!(todayDay?.exists ?? false) && todayDraft == null) l10n.diaryNeedsText,
                    ].join(' · '),
                    style: theme.textTheme.bodySmall,
                  ),
                  const SizedBox(height: 12),
                  if (todayKind != DiaryDayKind.locked)
                    FilledButton.icon(
                      onPressed: () => open(todayKey, camera: true),
                      icon: const Icon(Icons.photo_camera_outlined),
                      label: Text(l10n.diaryTakePhoto),
                      style: FilledButton.styleFrom(minimumSize: const Size.fromHeight(56)),
                    ),
                  const SizedBox(height: 8),
                  OutlinedButton(
                    onPressed: () => open(todayKey),
                    child: Text(todayKind == DiaryDayKind.locked ? l10n.commonDetails : l10n.diaryFinish),
                  ),
                ],
              ),
            ),
          ),
          for (final day in week.reversed.skip(1))
            if (diaryKindOf(written[apiDate(day)], draftOf(apiDate(day))) case final kind
                when kind != DiaryDayKind.free)
              Card(
                child: ListTile(
                  title: Text(formatDate(day)),
                  subtitle: Text(l10n.diarySummary(
                    written[apiDate(day)]?.workers ?? 0,
                    diaryHours(written[apiDate(day)]?.minutes ?? 0),
                  )),
                  trailing: kind == DiaryDayKind.missing
                      ? FilledButton.tonal(
                          // The theme's buttons are full width, which a list row has no room for.
                          style: FilledButton.styleFrom(minimumSize: const Size(0, 40)),
                          onPressed: () => open(apiDate(day)),
                          child: Text(l10n.diaryFill),
                        )
                      : Text(diaryKindLabel(context, kind, true)),
                  onTap: () => open(apiDate(day)),
                ),
              ),
          if (waiting > 0) ...[
            const SizedBox(height: 8),
            Text(l10n.diaryWaiting(waiting), textAlign: TextAlign.center, style: theme.textTheme.bodySmall),
          ],
        ],
      ),
    );
  }
}

String diaryKindLabel(BuildContext context, DiaryDayKind kind, bool started) {
  final l10n = context.l10n;

  return switch (kind) {
    DiaryDayKind.locked => l10n.diaryLocked,
    DiaryDayKind.draft => l10n.diaryDraft,
    DiaryDayKind.missing => l10n.diaryMissing,
    DiaryDayKind.free => started ? l10n.diaryDraft : l10n.diaryNotStarted,
  };
}

class _DayBox extends StatelessWidget {
  const _DayBox({required this.day, required this.today, required this.kind, required this.onTap});

  final DateTime day;
  final bool today;
  final DiaryDayKind kind;
  final VoidCallback onTap;

  @override
  Widget build(BuildContext context) {
    final scheme = Theme.of(context).colorScheme;

    // A mark as well as a colour, so the state does not depend on telling colours apart.
    final (mark, colour) = switch (kind) {
      DiaryDayKind.locked => ('✓', Colors.green),
      DiaryDayKind.draft => ('•', Colors.orange),
      DiaryDayKind.missing => ('!', scheme.error),
      DiaryDayKind.free => ('–', scheme.outline),
    };

    return Semantics(
      button: true,
      label: '${formatDate(day)}, ${diaryKindLabel(context, kind, false)}',
      excludeSemantics: true,
      child: InkWell(
        onTap: onTap,
        borderRadius: BorderRadius.circular(12),
        child: Container(
          margin: const EdgeInsets.symmetric(horizontal: 2),
          padding: const EdgeInsets.symmetric(vertical: 8),
          decoration: BoxDecoration(
            color: colour.withValues(alpha: 0.14),
            borderRadius: BorderRadius.circular(12),
            border: Border.all(color: today ? scheme.primary : Colors.transparent, width: 2),
          ),
          child: Column(
            children: [
              Text('${day.day}.', style: Theme.of(context).textTheme.titleMedium),
              Text(mark, style: TextStyle(color: colour, fontWeight: FontWeight.w700)),
            ],
          ),
        ),
      ),
    );
  }
}
