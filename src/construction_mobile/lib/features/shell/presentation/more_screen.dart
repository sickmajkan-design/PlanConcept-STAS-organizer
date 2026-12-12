import '../../../core/widgets/word_safe_text.dart';
import '../../../core/theme/sheet_motion.dart';
import '../../../core/l10n/enum_labels.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../core/l10n/api_failure_text.dart';
import '../../../core/l10n/app_locales.dart';
import '../../../core/l10n/locale_controller.dart';
import '../../../core/network/api_exception.dart';
import '../../../core/router/app_routes.dart';
import '../../../core/utils/formatting.dart';
import '../../auth/data/models/user.dart';
import '../../auth/presentation/auth_controller.dart';
import '../../notifications/presentation/push_controller.dart';

/// Everything that is not "today": the links the home screen used to list, the
/// account, and the notices meant for administrators. Opened from the avatar.
class MoreScreen extends ConsumerWidget {
  const MoreScreen({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final user = ref.watch(currentUserProvider);

    if (user == null) {
      // The router redirects to sign-in; this only shows for the one frame
      // between signing out and the redirect taking effect.
      return const Scaffold(body: Center(child: CircularProgressIndicator()));
    }

    return Scaffold(
      appBar: AppBar(
        title: Text(context.l10n.moreTitle),
      ),
      body: RefreshIndicator(
        onRefresh: () => _refreshProfile(context, ref),
        child: ListView(
          padding: const EdgeInsets.all(16),
          children: [
            _ProfileCard(user: user),
            const SizedBox(height: 16),
            // The push notice is for whoever configures the server; a worker
            // cannot act on it.
            if (user.isAdminAndAbove) const _PushStatusNotice(),
            const SizedBox(height: 16),
            Card(
              child: ListTile(
                leading: const Icon(Icons.campaign_outlined),
                title: Text(context.l10n.navBulletin),
                trailing: const Icon(Icons.chevron_right),
                onTap: () => context.push(AppRoutes.bulletin),
              ),
            ),
            // Time Entries itself now lives in the bottom bar — see AppShell
            // — since it is the one screen almost everyone opens twice a
            // day and a bottom tab is one fewer step than a card here.
            if (user.isEmployee) ...[
              const SizedBox(height: 16),
              Card(
                child: Column(
                  children: [
                    ListTile(
                      leading: const Icon(Icons.checklist_outlined),
                      title: Text(context.l10n.navWorkItems),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.workItems),
                    ),
                    const Divider(height: 1, indent: 20, endIndent: 20),
                    ListTile(
                      leading: const Icon(Icons.calendar_month_outlined),
                      title: Text(context.l10n.navSchedule),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.schedule),
                    ),
                    const Divider(height: 1, indent: 20, endIndent: 20),
                    ListTile(
                      leading: const Icon(Icons.event_busy_outlined),
                      title: Text(context.l10n.navAbsences),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.absences),
                    ),
                    const Divider(height: 1, indent: 20, endIndent: 20),
                    ListTile(
                      leading: const Icon(Icons.alarm_outlined),
                      title: Text(context.l10n.shiftReminderTitle),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.shiftReminders),
                    ),
                    const Divider(height: 1, indent: 20, endIndent: 20),
                    ListTile(
                      leading: const Icon(Icons.shopping_bag_outlined),
                      title: Text(context.l10n.navArticleOrders),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.articleOrders),
                    ),
                    const Divider(height: 1, indent: 20, endIndent: 20),
                    ListTile(
                      leading: const Icon(Icons.request_quote_outlined),
                      title: Text(context.l10n.navRefunds),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.refunds),
                    ),
                    // Every weekly-report endpoint is foreman-and-above on the server, so a
                    // worker who opened this got "you may not do this" on the screen and on
                    // submitting.
                    if (user.canViewDirectory) ...[
                      const Divider(height: 1, indent: 20, endIndent: 20),
                      ListTile(
                        leading: const Icon(Icons.menu_book_outlined),
                        title: Text(context.l10n.diaryTitle),
                        trailing: const Icon(Icons.chevron_right),
                        onTap: () => context.push(AppRoutes.diary),
                      ),
                      const Divider(height: 1, indent: 20, endIndent: 20),
                      ListTile(
                        leading: const Icon(Icons.assignment_turned_in_outlined),
                        title: Text(context.l10n.navWeeklyReports),
                        trailing: const Icon(Icons.chevron_right),
                        onTap: () => context.push(AppRoutes.weeklyReports),
                      ),
                    ],
                    const Divider(height: 1, indent: 20, endIndent: 20),
                    ListTile(
                      leading: const Icon(Icons.folder_shared_outlined),
                      title: Text(context.l10n.navMyDocuments),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.myDocuments),
                    ),
                    const Divider(height: 1, indent: 20, endIndent: 20),
                    ListTile(
                      leading: const Icon(Icons.home_outlined),
                      title: Text(context.l10n.navMyHousing),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.myHousing),
                    ),
                  ],
                ),
              ),
            ],
            if (user.canViewDirectory) ...[
              const SizedBox(height: 16),
              Card(
                child: ListTile(
                  leading: const Icon(Icons.groups_outlined),
                  title: Text(context.l10n.teamTodayAction),
                  trailing: const Icon(Icons.chevron_right),
                  onTap: () => context.push(AppRoutes.teamToday),
                ),
              ),
            ],
            const SizedBox(height: 24),
            _ResourcesSection(canViewDirectory: user.canViewDirectory),
            if (user.isSuperAdmin) ...[
              const SizedBox(height: 24),
              Padding(
                padding: const EdgeInsets.only(left: 4, bottom: 8),
                child: Text(
                  context.l10n.commonCompany,
                  style: Theme.of(context).textTheme.titleSmall?.copyWith(
                        color: Theme.of(context).colorScheme.onSurfaceVariant,
                      ),
                ),
              ),
              Card(
                child: Column(
                  children: [
                    ListTile(
                      leading: const Icon(Icons.business_outlined),
                      title: Text(context.l10n.companySettingsTitle),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.companySettings),
                    ),
                    const Divider(height: 1, indent: 20, endIndent: 20),
                    ListTile(
                      leading: const Icon(Icons.table_chart_outlined),
                      title: Text(context.l10n.ledgersTitle),
                      trailing: const Icon(Icons.chevron_right),
                      onTap: () => context.push(AppRoutes.ledgers),
                    ),
                  ],
                ),
              ),
            ],
            const SizedBox(height: 24),
            Padding(
              padding: const EdgeInsets.only(left: 4, bottom: 8),
              child: Text(
                context.l10n.commonAccount,
                style: Theme.of(context).textTheme.titleSmall?.copyWith(
                      color: Theme.of(context).colorScheme.onSurfaceVariant,
                    ),
              ),
            ),
            Card(
              child: Column(
                children: [
                  ListTile(
                    leading: const Icon(Icons.language),
                    title: Text(context.l10n.settingsLanguage),
                    trailing: Text(
                      localeName(Localizations.localeOf(context)),
                      style: Theme.of(context).textTheme.bodyMedium?.copyWith(
                            color: Theme.of(context).colorScheme.onSurfaceVariant,
                          ),
                    ),
                    onTap: () => _pickLanguage(context, ref),
                  ),
                  const Divider(height: 1, indent: 20, endIndent: 20),
                  ListTile(
                    leading: const Icon(Icons.password),
                    title: Text(context.l10n.authChangePassword),
                    trailing: const Icon(Icons.chevron_right),
                    onTap: () => context.push(AppRoutes.changePassword),
                  ),
                  const Divider(height: 1, indent: 20, endIndent: 20),
                  ListTile(
                    leading: const Icon(Icons.person_remove_outlined),
                    title: Text(context.l10n.accountDeleteTitle),
                    onTap: () => _requestDeletion(context, ref),
                  ),
                  const Divider(height: 1, indent: 20, endIndent: 20),
                  ListTile(
                    leading: const Icon(Icons.logout),
                    title: Text(context.l10n.commonSignOut),
                    onTap: () => _confirmSignOut(context, ref),
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Future<void> _refreshProfile(BuildContext context, WidgetRef ref) async {
    final messenger = ScaffoldMessenger.of(context);
    // Read before the await, with the messenger and for the same reason: the
    // context may be gone by the time the request fails.
    final l10n = context.l10n;

    try {
      await ref.read(authControllerProvider.notifier).refreshProfile();
    } on ApiException catch (exception) {
      messenger.showSnackBar(SnackBar(content: Text(exception.describe(l10n))));
    }
  }

  /// Lets the user override the device language. On a shared site phone the
  /// device is often set to whatever the last person left it on, so following
  /// it blindly is not enough.
  Future<void> _pickLanguage(BuildContext context, WidgetRef ref) async {
    final current = Localizations.localeOf(context);

    final chosen = await showAppSheet<Locale>(
      context: context,
      builder: (sheetContext) => SafeArea(
        child: Column(
          mainAxisSize: MainAxisSize.min,
          children: [
            for (final locale in supportedLocales)
              ListTile(
                title: Text(localeName(locale)),
                trailing: locale.languageCode == current.languageCode
                    ? const Icon(Icons.check)
                    : null,
                onTap: () => Navigator.of(sheetContext).pop(locale),
              ),
          ],
        ),
      ),
    );

    if (chosen != null) {
      await ref.read(localeControllerProvider.notifier).select(chosen);
    }
  }

  Future<void> _requestDeletion(BuildContext context, WidgetRef ref) async {
    final messenger = ScaffoldMessenger.of(context);
    final l10n = context.l10n;

    final confirmed = await showDialog<bool>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: Text(l10n.accountDeleteQuestion),
        content: Text(l10n.accountDeleteBody),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(dialogContext).pop(false),
            child: Text(l10n.commonCancel),
          ),
          FilledButton(
            onPressed: () => Navigator.of(dialogContext).pop(true),
            child: Text(l10n.accountDeleteSend),
          ),
        ],
      ),
    );

    if (!(confirmed ?? false)) return;

    try {
      await ref.read(authControllerProvider.notifier).requestAccountDeletion();
      messenger.showSnackBar(SnackBar(content: Text(l10n.accountDeleteSent)));
    } on ApiException catch (exception) {
      messenger.showSnackBar(SnackBar(content: Text(exception.describe(l10n))));
    }
  }

  Future<void> _confirmSignOut(BuildContext context, WidgetRef ref) async {
    final shouldSignOut = await showDialog<bool>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: Text(context.l10n.commonSignOutQuestion),
        content: Text(context.l10n.commonSignOutBody),
        actions: [
          TextButton(
            onPressed: () => Navigator.of(dialogContext).pop(false),
            child: Text(context.l10n.commonCancel),
          ),
          FilledButton(
            onPressed: () => Navigator.of(dialogContext).pop(true),
            child: Text(context.l10n.commonSignOut),
          ),
        ],
      ),
    );

    if (shouldSignOut ?? false) {
      await ref.read(authControllerProvider.notifier).signOut();
    }
  }
}

/// Site resources: vehicles, tools and materials. The directory-gated ones
/// mirror the API's `ForemanAndAbove` policy; tool lookup mirrors the API's
/// `AllEmployees` policy on `by-qr`, so it stays visible for a Worker too.
class _ResourcesSection extends StatelessWidget {
  const _ResourcesSection({required this.canViewDirectory});

  final bool canViewDirectory;

  @override
  Widget build(BuildContext context) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Padding(
          padding: const EdgeInsets.only(left: 4, bottom: 8),
          child: Text(
            context.l10n.commonResources,
            style: Theme.of(context).textTheme.titleSmall?.copyWith(
                  color: Theme.of(context).colorScheme.onSurfaceVariant,
                ),
          ),
        ),
        Card(
          child: Column(
            children: [
              if (canViewDirectory) ...[
                ListTile(
                  leading: const Icon(Icons.local_shipping_outlined),
                  title: Text(context.l10n.navVehicles),
                  trailing: const Icon(Icons.chevron_right),
                  onTap: () => context.push(AppRoutes.vehicles),
                ),
                const Divider(height: 1, indent: 20, endIndent: 20),
                ListTile(
                  leading: const Icon(Icons.handyman_outlined),
                  title: Text(context.l10n.navTools),
                  trailing: const Icon(Icons.chevron_right),
                  onTap: () => context.push(AppRoutes.tools),
                ),
                const Divider(height: 1, indent: 20, endIndent: 20),
                ListTile(
                  leading: const Icon(Icons.inventory_2_outlined),
                  title: Text(context.l10n.navMaterials),
                  trailing: const Icon(Icons.chevron_right),
                  onTap: () => context.push(AppRoutes.materials),
                ),
                const Divider(height: 1, indent: 20, endIndent: 20),
                ListTile(
                  leading: const Icon(Icons.build_outlined),
                  title: Text(context.l10n.navToolExpenses),
                  trailing: const Icon(Icons.chevron_right),
                  onTap: () => context.push(AppRoutes.toolExpenses),
                ),
                const Divider(height: 1, indent: 20, endIndent: 20),
              ],
              // Whoever fills the tank is standing next to the receipt and the odometer. Foreman and
              // above may record any vehicle's costs; a Worker sees fuel for the vehicle in their hands
              // (the API enforces which).
              ListTile(
                leading: const Icon(Icons.local_gas_station_outlined),
                title: Text(context.l10n.navVehicleExpenses),
                trailing: const Icon(Icons.chevron_right),
                onTap: () => context.push(AppRoutes.vehicleExpenses),
              ),
              const Divider(height: 1, indent: 20, endIndent: 20),
              ListTile(
                leading: const Icon(Icons.qr_code_scanner_outlined),
                title: Text(context.l10n.scanTitle),
                subtitle: Text(context.l10n.toolByQrCode),
                trailing: const Icon(Icons.chevron_right),
                onTap: () => context.push(AppRoutes.scan),
              ),
            ],
          ),
        ),
      ],
    );
  }
}

/// Explains why push notifications are silent, when they are. The in-app
/// inbox keeps working either way, so this is informational only.
class _PushStatusNotice extends ConsumerWidget {
  const _PushStatusNotice();

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final push = ref.watch(pushControllerProvider);

    final l10n = context.l10n;

    final message = switch (push.status) {
      PushStatus.permissionDenied => l10n.notificationsBlockedBody,
      PushStatus.unconfigured => l10n.notificationsNotConfiguredBody,
      // Either a message of ours or, failing that, whatever the platform said.
      PushStatus.error =>
        push.message?.resolve(l10n) ?? push.failure?.describe(l10n) ?? push.detail,
      _ => null,
    };

    if (message == null) {
      return const SizedBox.shrink();
    }

    return Padding(
      padding: const EdgeInsets.only(top: 12),
      child: Card(
        child: ListTile(
          leading: const Icon(Icons.notifications_off_outlined),
          title: Text(
            message,
            style: Theme.of(context).textTheme.bodySmall,
          ),
        ),
      ),
    );
  }
}

class _ProfileCard extends StatelessWidget {
  const _ProfileCard({required this.user});

  final User user;

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);

    return Card(
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Row(
          children: [
            CircleAvatar(
              radius: 30,
              backgroundColor: theme.colorScheme.primaryContainer,
              child: Text(
                initialsOf(user.firstName, user.lastName, fallback: user.email),
                style: theme.textTheme.titleLarge?.copyWith(
                  color: theme.colorScheme.onPrimaryContainer,
                  fontWeight: FontWeight.w700,
                ),
              ),
            ),
            const SizedBox(width: 16),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  // An account with no name shows the address once, not as the name and again under it.
                  if (user.displayName != user.email) ...[
                    WordSafeText(
                      user.displayName,
                      textAlign: TextAlign.start,
                      style: theme.textTheme.titleMedium?.copyWith(
                        fontWeight: FontWeight.w700,
                      ),
                    ),
                    const SizedBox(height: 2),
                  ],
                  // An address has no spaces to wrap at: one line, ended with an ellipsis when it is too long
                  // (at the same readable size as the rest, not squeezed small).
                  Text(
                    user.email,
                    maxLines: 1,
                    overflow: TextOverflow.ellipsis,
                    style: user.displayName != user.email
                        ? theme.textTheme.bodySmall?.copyWith(color: theme.colorScheme.onSurfaceVariant)
                        : theme.textTheme.titleMedium?.copyWith(fontWeight: FontWeight.w700),
                  ),
                  const SizedBox(height: 10),
                  Chip(
                    label: Text(enumLabel(context.l10n, EnumKind.role, user.role)),
                    visualDensity: VisualDensity.compact,
                    padding: EdgeInsets.zero,
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}
