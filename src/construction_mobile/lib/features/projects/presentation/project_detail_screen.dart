import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';
import 'package:url_launcher/url_launcher.dart';

import '../../../core/l10n/api_failure_text.dart';
import '../../../core/l10n/app_locales.dart';
import '../../../core/network/api_exception.dart';
import '../../../core/router/app_routes.dart';
import '../../../core/utils/formatting.dart';
import '../../../core/widgets/confirm_dialog.dart';
import '../../../core/widgets/failure_view.dart';
import '../../../core/widgets/info_tile.dart';
import '../../attachments/presentation/add_site_photo.dart';
import '../../attachments/presentation/attachment_section.dart';
import '../../auth/presentation/auth_controller.dart';
import '../../notifications/presentation/notify_employee_sheet.dart';
import '../../work_items/presentation/report_defect.dart';
import '../../../core/l10n/enum_labels.dart';
import '../../../core/widgets/status_chip.dart';
import '../data/models/project.dart';
import '../data/project_repository.dart';
import 'project_form_sheet.dart';
import 'projects_controller.dart';

class ProjectDetailScreen extends ConsumerWidget {
  const ProjectDetailScreen({super.key, required this.projectId});

  final String projectId;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final detail = ref.watch(projectDetailProvider(projectId));
    final user = ref.watch(currentUserProvider);
    final canEdit = user?.isProjectManagerAndAbove ?? false;
    final canDelete = user?.isAdminAndAbove ?? false;
    final loadedProject = detail.value;

    return Scaffold(
      appBar: AppBar(
        title: Text(loadedProject?.name ?? context.l10n.commonProject),
        actions: [
          if (loadedProject != null) ...[
            if (canEdit)
              IconButton(
                icon: const Icon(Icons.edit_outlined),
                tooltip: context.l10n.commonEdit,
                onPressed: () => showProjectFormSheet(
                  context,
                  ref,
                  existing: loadedProject,
                ),
              ),
            if (canDelete)
              PopupMenuButton<void>(
                itemBuilder: (context) => [
                  PopupMenuItem(
                    onTap: () => Future.microtask(() {
                      if (!context.mounted) return;
                      _deleteProject(context, ref, loadedProject);
                    }),
                    child: Text(
                      context.l10n.commonDelete,
                      style:
                          TextStyle(color: Theme.of(context).colorScheme.error),
                    ),
                  ),
                ],
              ),
          ],
        ],
      ),
      body: SafeArea(
        child: detail.when(
          loading: () => const Center(child: CircularProgressIndicator()),
          error: (error, _) => FailureView(
            error: error,
            onRetry: () => ref.invalidate(projectDetailProvider(projectId)),
          ),
          data: (project) => RefreshIndicator(
            onRefresh: () async =>
                ref.invalidate(projectDetailProvider(projectId)),
            child: ListView(
              padding: const EdgeInsets.all(16),
              children: [
                _Header(project: project),
                if (user?.canViewDirectory ?? false) ...[
                  const SizedBox(height: 12),
                  OutlinedButton.icon(
                    onPressed: () => context.push('${AppRoutes.diary}?project=${project.id}'),
                    icon: const Icon(Icons.menu_book_outlined),
                    label: Text(context.l10n.diaryTitle),
                  ),
                ],
                if ((project.description ?? '').isNotEmpty) ...[
                  const SizedBox(height: 20),
                  Card(
                    child: Padding(
                      padding: const EdgeInsets.all(16),
                      child: Text(project.description!),
                    ),
                  ),
                ],
                ..._detailsSection(context, project),
                const SizedBox(height: 20),
                _Section(
                  title: attachmentsTitleWithCount(context, ref, ownerType: 'Project', ownerId: project.id),
                  children: [
                    AttachmentSection(
                      ownerType: 'Project',
                      ownerId: project.id,
                    ),
                    Padding(
                      padding: const EdgeInsets.fromLTRB(8, 0, 8, 8),
                      child: Wrap(
                        spacing: 8,
                        children: [
                          AddSitePhotoButton(projectId: project.id),
                          ReportDefectButton(projectId: project.id),
                        ],
                      ),
                    ),
                  ],
                ),
                const SizedBox(height: 20),
                _CrewSection(employees: project.employees),
              ],
            ),
          ),
        ),
      ),
    );
  }
}

/// The details that have a value. A field nobody filled in is not worth a row saying so, and
/// a project with none of them has no section at all.
List<Widget> _detailsSection(BuildContext context, ProjectDetail project) {
  final l10n = context.l10n;
  final tiles = <Widget>[
    if ((project.customerName ?? '').trim().isNotEmpty)
      InfoTile(icon: Icons.business_outlined, label: l10n.projectClient, value: project.customerName),
    if ((project.branchName ?? '').trim().isNotEmpty)
      InfoTile(icon: Icons.account_tree_outlined, label: l10n.businessUnit, value: project.branchName),
    if ((project.address ?? '').trim().isNotEmpty)
      InfoTile(icon: Icons.place_outlined, label: l10n.employeeAddress, value: project.address),
    if (project.startDate != null)
      InfoTile(
        icon: Icons.play_circle_outline,
        label: l10n.projectStartDate,
        value: formatDate(project.startDate),
      ),
    if (project.endDate != null)
      InfoTile(
        icon: Icons.flag_outlined,
        label: l10n.projectEndDate,
        value: formatDate(project.endDate),
      ),
    // The coordinates are only useful as a way to get there.
    if (project.hasCoordinates)
      ListTile(
        dense: true,
        leading: const Icon(Icons.map_outlined),
        title: Text(l10n.projectOpenInMaps),
        subtitle: Text(
          '${project.latitude!.toStringAsFixed(5)}, ${project.longitude!.toStringAsFixed(5)}',
        ),
        trailing: const Icon(Icons.open_in_new),
        onTap: () => _openInMaps(context, project),
      ),
  ];

  if (tiles.isEmpty) {
    return const <Widget>[];
  }

  return [
    const SizedBox(height: 20),
    _Section(title: l10n.commonDetails, children: tiles),
  ];
}

/// Hands the site to whatever maps application the phone has; a browser page when it has none.
Future<void> _openInMaps(BuildContext context, ProjectDetail project) async {
  final messenger = ScaffoldMessenger.of(context);
  final message = context.l10n.projectOpenInMapsFailed;
  final point = '${project.latitude},${project.longitude}';
  final label = Uri.encodeComponent(project.name);

  final candidates = <Uri>[
    Uri.parse('geo:$point?q=$point($label)'),
    Uri.parse('https://www.google.com/maps/search/?api=1&query=$point'),
  ];

  for (final uri in candidates) {
    try {
      if (await launchUrl(uri, mode: LaunchMode.externalApplication)) {
        return;
      }
    } catch (_) {
      // Try the next way.
    }
  }

  messenger.showSnackBar(SnackBar(content: Text(message)));
}

Future<void> _deleteProject(
  BuildContext context,
  WidgetRef ref,
  ProjectDetail project,
) async {
  final l10n = context.l10n;

  final confirmed = await showConfirmDialog(
    context,
    title: l10n.projectDeleteTitle,
    body: l10n.projectDeleteBody(project.name),
    destructive: true,
  );

  if (!confirmed || !context.mounted) return;

  final messenger = ScaffoldMessenger.of(context);
  final router = GoRouter.of(context);

  try {
    await ref.read(projectRepositoryProvider).remove(project.id);
    await ref.read(projectsControllerProvider.notifier).refresh();

    if (router.canPop()) {
      router.pop();
    }
  } on ApiException catch (exception) {
    messenger.showSnackBar(SnackBar(content: Text(exception.describe(l10n))));
  }
}

class _Header extends StatelessWidget {
  const _Header({required this.project});

  final ProjectDetail project;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              project.name,
              style: theme.textTheme.titleLarge?.copyWith(
                fontWeight: FontWeight.w700,
              ),
            ),
            if (project.isSubProject && project.parentProjectName != null) ...[
              const SizedBox(height: 2),
              Text(
                '↳ ${context.l10n.projectSubOf(project.parentProjectName!)}',
                style: theme.textTheme.bodyMedium?.copyWith(
                  color: theme.colorScheme.onSurfaceVariant,
                ),
              ),
            ],
            const SizedBox(height: 12),
            Row(
              children: [
                StatusChip(status: project.status, kind: EnumKind.projectStatus),
                const SizedBox(width: 12),
                Icon(
                  Icons.people_outline,
                  size: 18,
                  color: theme.colorScheme.onSurfaceVariant,
                ),
                const SizedBox(width: 4),
                Text(
                  context.l10n.projectAssignedCount(project.employeeCount),
                  style: theme.textTheme.bodyMedium?.copyWith(
                    color: theme.colorScheme.onSurfaceVariant,
                  ),
                ),
              ],
            ),
          ],
        ),
      ),
    );
  }
}

class _CrewSection extends ConsumerWidget {
  const _CrewSection({required this.employees});

  final List<ProjectEmployee> employees;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    if (employees.isEmpty) {
      return _Section(
        title: context.l10n.projectCrewTitle,
        children: [
          ListTile(
            leading: Icon(Icons.person_off_outlined),
            title: Text(context.l10n.projectCrewEmpty),
          ),
        ],
      );
    }

    // Same role tier the backend's ForemanAndAbove route policy checks —
    // a Foreman sees this on their own site's crew, and the send command
    // independently re-validates the site relationship regardless.
    final canNotify = ref.watch(currentUserProvider)?.canViewDirectory ?? false;

    return _Section(
      title: context.l10n.projectCrewCount(employees.length),
      children: [
        for (final member in employees)
          ListTile(
            leading: CircleAvatar(
              backgroundColor:
                  Theme.of(context).colorScheme.surfaceContainerHighest,
              child: Text(
                initialsOf(member.fullName.split(' ').firstOrNull,
                    member.fullName.split(' ').lastOrNull),
                style: Theme.of(context).textTheme.labelLarge,
              ),
            ),
            title: Text(member.fullName),
            subtitle: Text('${member.position} · ${member.employeeNumber}'),
            trailing: Row(
              mainAxisSize: MainAxisSize.min,
              children: [
                if (canNotify)
                  IconButton(
                    icon: const Icon(Icons.notifications_outlined),
                    tooltip: context.l10n.notifyEmployeeAction,
                    onPressed: () => showNotifyEmployeeSheet(
                      context,
                      ref,
                      employeeId: member.employeeId,
                      employeeName: member.fullName,
                    ),
                  ),
                StatusChip(status: member.status, kind: EnumKind.employeeStatus, dense: true),
              ],
            ),
            onTap: () =>
                context.push(AppRoutes.employeeDetail(member.employeeId)),
          ),
      ],
    );
  }
}

class _Section extends StatelessWidget {
  const _Section({required this.title, required this.children});

  final String title;
  final List<Widget> children;

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Padding(
          padding: const EdgeInsets.only(left: 4, bottom: 8),
          child: Text(
            title,
            style: Theme.of(context).textTheme.titleSmall?.copyWith(
                  color: Theme.of(context).colorScheme.onSurfaceVariant,
                ),
          ),
        ),
        Card(child: Column(children: children)),
      ],
    );
  }
}
