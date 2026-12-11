import 'dart:async';

import 'package:flutter/material.dart';
import 'package:flutter/services.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import 'core/l10n/app_locales.dart';
import 'core/l10n/latin_serbian.dart';
import 'core/l10n/locale_controller.dart';
import 'core/router/app_router.dart';
import 'core/theme/app_theme.dart';
import 'core/time/company_time_sync.dart';
import 'core/widgets/status_banners.dart';
import 'features/location/presentation/location_tracking_controller.dart';
import 'features/outbox/outbox_controller.dart';
import 'features/presence/presence_reporter.dart';
import 'features/time_entries/presentation/shift_controller.dart';
import 'l10n/app_localizations.dart';

class ConstructionApp extends ConsumerStatefulWidget {
  const ConstructionApp({super.key});

  @override
  ConsumerState<ConstructionApp> createState() => _ConstructionAppState();
}

class _ConstructionAppState extends ConsumerState<ConstructionApp>
    with WidgetsBindingObserver {
  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addObserver(this);
    ref.read(presenceReporterProvider).start();
    // Which time zone the organisation chose: asked once now and again each time the app comes back to the foreground.
    ref.read(companyTimeSyncProvider);
  }

  @override
  void dispose() {
    WidgetsBinding.instance.removeObserver(this);
    super.dispose();
  }

  @override
  void didChangeAppLifecycleState(AppLifecycleState state) {
    // A clock action queued while offline only ever gets sent from
    // `ShiftController.build()` — otherwise it sits until the worker happens
    // to reopen the shift screen. Signal usually comes back while the phone
    // is still in a pocket, not at the exact moment someone looks at it, so
    // this is the one moment worth re-triggering that build on its own:
    // coming back to the app is also the moment it is worth checking again.
    if (state == AppLifecycleState.resumed) {
      ref.invalidate(shiftControllerProvider);
      ref.invalidate(companyTimeSyncProvider);
      ref.read(companyTimeSyncProvider);
      // Same moment, same reason, for reports and leave requests made with no
      // signal.
      unawaited(ref.read(outboxControllerProvider.notifier).flush());
      ref.read(presenceReporterProvider).start();
    } else {
      // Not in the foreground: not "online". See PresenceReporter.
      ref.read(presenceReporterProvider).stop();
    }
  }

  @override
  Widget build(BuildContext context) {
    // Null means "follow the device", which is the state until someone picks
    // a language explicitly. While the stored choice is still being read the
    // app follows the device too, rather than flashing the wrong language.
    final selected = ref.watch(localeControllerProvider).value;

    // Held for the life of the app so what is waiting is sent even if nobody
    // opens the screen that made it. Selecting a constant means the app is not
    // rebuilt every time the outbox changes.
    ref.watch(outboxControllerProvider.select((_) => 0));

    // Also held here: watched only by a card on Home, tracking stopped following the shift whenever another screen
    // covered it, and kept reporting after a clock-out made there.
    ref.watch(locationTrackingProvider.select((_) => 0));

    return MaterialApp.router(
      title: 'QPlan',
      debugShowCheckedModeBanner: false,
      theme: AppTheme.light(),
      darkTheme: AppTheme.dark(),
      themeMode: ThemeMode.system,
      locale: selected,
      supportedLocales: supportedLocales,
      localizationsDelegates: [
        ...latinSerbianDelegates,
        ...AppLocalizations.localizationsDelegates,
      ],
      localeResolutionCallback: (deviceLocale, supported) =>
          resolveLocale(deviceLocale, supported),
      routerConfig: ref.watch(routerProvider),
      builder: (context, child) {
        // The picture and the page run up under the status bar; its icons follow the theme so they stay readable.
        final dark = Theme.of(context).brightness == Brightness.dark;

        return AnnotatedRegion<SystemUiOverlayStyle>(
          value: SystemUiOverlayStyle(
            statusBarColor: Colors.transparent,
            statusBarIconBrightness: dark ? Brightness.light : Brightness.dark,
            statusBarBrightness: dark ? Brightness.dark : Brightness.light,
          ),
          child: StatusBanners(child: child ?? const SizedBox.shrink()),
        );
      },
    );
  }
}
