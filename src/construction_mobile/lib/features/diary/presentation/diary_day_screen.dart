import 'dart:io';

import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:geolocator/geolocator.dart';
import 'package:image_picker/image_picker.dart';
import 'package:path/path.dart' as p;
import 'package:path_provider/path_provider.dart';

import '../../../core/l10n/api_failure_text.dart';
import '../../../core/l10n/app_locales.dart';
import '../../../core/network/api_exception.dart';
import '../../../core/network/idempotency.dart';
import '../../../core/utils/formatting.dart';
import '../../../core/widgets/confirm_dialog.dart';
import '../../../core/widgets/failure_view.dart';
import '../../../l10n/app_localizations.dart';
import '../data/diary_draft_store.dart';
import '../data/diary_models.dart';
import '../data/diary_repository.dart';
import 'diary_sync.dart';

/// One day of one site's diary. Everything typed here is on the phone at once and goes to the server by itself.
class DiaryDayScreen extends ConsumerStatefulWidget {
  const DiaryDayScreen({super.key, required this.projectId, required this.date, this.openCamera = false});

  final String projectId;

  /// `yyyy-MM-dd`.
  final String date;
  final bool openCamera;

  @override
  ConsumerState<DiaryDayScreen> createState() => _DiaryDayScreenState();
}

class _DiaryDayScreenState extends ConsumerState<DiaryDayScreen> {
  final _text = TextEditingController();
  final _material = TextEditingController();
  final _visitors = TextEditingController();
  final _incident = TextEditingController();
  final _open = <String>{};

  /// The server's day the text on screen started from.
  DiaryDay? _seed;
  DiaryFields _fields = const DiaryFields();
  bool _cameraOpened = false;
  bool _seeding = false;

  DiaryDayKey get _key => (projectId: widget.projectId, date: widget.date);

  @override
  void dispose() {
    for (final c in [_text, _material, _visitors, _incident]) {
      c.dispose();
    }
    super.dispose();
  }

  DiaryDraft? _draftIn(List<DiaryDraft> drafts) =>
      drafts.where((d) => d.projectId == widget.projectId && d.date == widget.date).firstOrNull;

  void _fill(DiaryFields fields) {
    // Left alone when it says the same, so the cursor does not jump under someone who is typing.
    void set(TextEditingController c, String? value) {
      if (c.text.trim() != (value ?? '')) c.text = value ?? '';
    }

    _fields = fields;
    set(_text, fields.workText);
    set(_material, fields.materialNote);
    set(_visitors, fields.visitorsNote);
    set(_incident, fields.incidentNote);
    _open.addAll([
        if (fields.stalls.isNotEmpty) 'stall',
        if (fields.materialNote != null) 'material',
        if (fields.visitorsNote != null) 'visitors',
        if (fields.incidentNote != null) 'incident',
      ]);
  }

  void _start(DiaryDay day, DiaryDraft? draft, {required bool live}) {
    _seed = day;
    final sync = ref.read(diarySyncProvider.notifier);
    if (live) sync.opened(widget.projectId, widget.date);

    final unsent = draft != null && (draft.dirty || draft.conflict || draft.problem != null);
    _fill(unsent ? draft.fields : day.fields);

    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (!mounted) return;
      if (!day.exists && draft == null) _weatherAsLastTime();
      if (widget.openCamera && !_cameraOpened && !day.locked) {
        _cameraOpened = true;
        _takePhoto(ImageSource.camera);
      }
    });
  }

  /// The last day before this one that has an entry, this month or the one before.
  Future<DiaryDay?> _previous() async {
    final date = DateTime.parse(widget.date);
    final api = ref.read(diaryRepositoryProvider);

    for (final month in [date, DateTime(date.year, date.month - 1)]) {
      final days = await api.month(widget.projectId, month.year, month.month);
      final earlier = days.where((d) => d.exists && d.date.compareTo(widget.date) < 0).toList()
        ..sort((a, b) => b.date.compareTo(a.date));

      if (earlier.isNotEmpty) return api.day(widget.projectId, earlier.first.date);
    }

    return null;
  }

  Future<void> _weatherAsLastTime() async {
    try {
      final weather = (await _previous())?.fields.weather;
      if (mounted && weather != null && _fields.weather == null) {
        setState(() => _fields = _fields.copyWith(weather: weather));
      }
    } on ApiException {
      // Only a convenience.
    }
  }

  Future<void> _asLastTime() async {
    final messenger = ScaffoldMessenger.of(context);
    final l10n = context.l10n;

    try {
      final previous = await _previous();
      if (previous == null || !mounted) return;

      _text.text = previous.fields.workText ?? '';
      _change(_fields.copyWith(workTypes: previous.fields.workTypes, workText: _text.text));
    } on ApiException catch (exception) {
      messenger.showSnackBar(SnackBar(content: Text(exception.describe(l10n))));
    }
  }

  void _change(DiaryFields fields) {
    setState(() => _fields = fields);
    ref.read(diarySyncProvider.notifier).edit(widget.projectId, _seed!, fields);
  }

  Future<void> _takePhoto(ImageSource source) async {
    // Re-encoded smaller: a full frame is over the server's limit and more than a diary needs.
    final picked = await ImagePicker().pickImage(source: source, maxWidth: 2048, maxHeight: 2048, imageQuality: 85);
    if (picked == null || !mounted) return;

    final clientId = _guid();
    final directory = Directory(p.join((await getApplicationSupportDirectory()).path, 'diary-photos'));
    await directory.create(recursive: true);

    // A copy of our own: what the camera hands over lives in a cache the system may empty.
    final kept = p.join(directory.path, '$clientId.jpg');
    await File(picked.path).copy(kept);

    final position = await _position();
    if (!mounted) return;

    await ref.read(diarySyncProvider.notifier).addPhoto(
          widget.projectId,
          _seed!,
          DraftPhoto(
            clientId: clientId,
            path: kept,
            takenAt: DateTime.now().toUtc(),
            latitude: position?.latitude,
            longitude: position?.longitude,
          ),
        );
  }

  /// The place, only if the app was already allowed to know it. Never asks.
  Future<Position?> _position() async {
    try {
      final permission = await Geolocator.checkPermission();

      if (permission == LocationPermission.denied || permission == LocationPermission.deniedForever) return null;

      return await Geolocator.getLastKnownPosition();
    } catch (_) {
      return null;
    }
  }

  static String _guid() {
    final h = newIdempotencyKey();

    return '${h.substring(0, 8)}-${h.substring(8, 12)}-${h.substring(12, 16)}-${h.substring(16, 20)}-${h.substring(20)}';
  }

  Future<void> _removePhoto({DraftPhoto? unsent, DiaryPhoto? sent}) async {
    final l10n = context.l10n;
    final messenger = ScaffoldMessenger.of(context);

    if (!await showConfirmDialog(context, title: l10n.diaryRemovePhoto, body: '', destructive: true)) return;

    if (unsent != null) {
      await ref.read(diarySyncProvider.notifier).removePhoto(widget.projectId, widget.date, unsent.clientId);
      return;
    }

    try {
      await ref.read(diaryRepositoryProvider).deletePhoto(widget.projectId, widget.date, sent!.id);
      ref.invalidate(diaryDayProvider(_key));
    } on ApiException catch (exception) {
      messenger.showSnackBar(SnackBar(content: Text(exception.describe(l10n))));
    }
  }

  Future<void> _undo(DiaryDraft? draft) async {
    final l10n = context.l10n;
    final messenger = ScaffoldMessenger.of(context);

    if (draft?.lockRequested ?? false) {
      await ref.read(diarySyncProvider.notifier).cancelLock(widget.projectId, widget.date);
      return;
    }

    try {
      await ref.read(diaryRepositoryProvider).unlock(widget.projectId, widget.date);
      ref.invalidate(diaryDayProvider(_key));
      ref.invalidate(diaryMonthProvider);
      // The day is opened afresh, so the next change builds on the unlocked version.
      _seed = null;
    } on ApiException catch (exception) {
      messenger.showSnackBar(SnackBar(content: Text(exception.describe(l10n))));
    }
  }

  @override
  Widget build(BuildContext context) {
    final l10n = context.l10n;
    final server = ref.watch(diaryDayProvider(_key));
    final drafts = ref.watch(diarySyncProvider);
    final draft = _draftIn(drafts);
    final error = server.error;
    final offline = error is ApiException && error.isRetryable;

    // With no signal and nothing cached the day is written from empty; if it turns out to exist, the
    // server says so and the person chooses.
    final day = server.value ?? (offline ? DiaryDay(date: widget.date) : null);

    // After the frame, because filling the text boxes during a build is not allowed. A reload is waited
    // for, so that a day is not filled from the copy that was just found to be out of date.
    if (day != null &&
        !server.isLoading &&
        !_seeding &&
        (_seed == null || (!_seed!.exists && day.exists && draft == null))) {
      _seeding = true;
      final live = server.value != null;
      WidgetsBinding.instance.addPostFrameCallback((_) {
        _seeding = false;
        if (mounted) setState(() => _start(day, draft, live: live));
      });
    }

    final locked = (day?.locked ?? false) || (draft?.lockRequested ?? false);

    return Scaffold(
      appBar: AppBar(title: Text(formatDate(DateTime.parse(widget.date)))),
      body: SafeArea(
        child: day == null || _seed == null
            ? day == null && error != null
                ? FailureView(error: error, onRetry: () => ref.invalidate(diaryDayProvider(_key)))
                : const Center(child: CircularProgressIndicator())
            : Column(
                children: [
                  Expanded(child: _form(context, l10n, day, draft, locked, server.value == null)),
                  _bottom(context, l10n, day, draft, locked),
                ],
              ),
      ),
    );
  }

  Widget _form(
      BuildContext context, AppLocalizations l10n, DiaryDay day, DiaryDraft? draft, bool locked, bool offline) {
    final theme = Theme.of(context);
    final numbers = day.numbers;
    // A locked day shows what the server froze; while the lock is still on the phone, what was typed.
    final fields = day.locked ? day.fields : _fields;
    final stall = fields.stalls.firstOrNull;

    Widget chips(List<String> values, bool Function(String) selected, String Function(String) label,
            void Function(String) onTap) =>
        Wrap(
          spacing: 8,
          runSpacing: 4,
          children: [
            for (final value in values)
              FilterChip(
                label: Text(label(value)),
                selected: selected(value),
                onSelected: locked ? null : (_) => onTap(value),
              ),
          ],
        );

    Widget note(String key, String label, TextEditingController controller,
            DiaryFields Function(String) apply, {String? helper}) =>
        Padding(
          padding: const EdgeInsets.only(top: 12),
          child: TextField(
            controller: controller,
            readOnly: locked,
            maxLines: null,
            minLines: 2,
            maxLength: 2000,
            textCapitalization: TextCapitalization.sentences,
            decoration: InputDecoration(labelText: label, helperText: helper, helperMaxLines: 2, counterText: ''),
            onChanged: (value) => _change(apply(value)),
          ),
        );

    return ListView(
      padding: const EdgeInsets.all(16),
      children: [
        if (offline) _Note(text: l10n.diaryOffline),
        if (draft?.conflict ?? false)
          _Note(
            text: '${l10n.diaryConflict}\n${l10n.diaryTheirs(day.fields.workText ?? '—')}',
            actions: [
              TextButton(
                onPressed: () async {
                  await ref.read(diarySyncProvider.notifier).keepTheirs(widget.projectId, widget.date);
                  if (mounted) setState(() => _seed = null);
                },
                child: Text(l10n.diaryKeepTheirs),
              ),
              FilledButton(
                style: FilledButton.styleFrom(minimumSize: const Size(0, 40)),
                onPressed: () => ref.read(diarySyncProvider.notifier).keepMine(widget.projectId, widget.date),
                child: Text(l10n.diaryKeepMine),
              ),
            ],
          ),
        if (draft?.problem != null)
          _Note(
            text: l10n.diaryRefused(draft!.problem!),
            actions: [
              TextButton(
                onPressed: () async {
                  if (!await showConfirmDialog(context,
                      title: l10n.diaryDiscard, body: l10n.diaryDiscardConfirm, destructive: true)) {
                    return;
                  }
                  await ref.read(diarySyncProvider.notifier).discard(widget.projectId, widget.date);
                  if (mounted) setState(() => _seed = null);
                },
                child: Text(l10n.diaryDiscard),
              ),
            ],
          ),
        _photos(context, l10n, day, draft, locked),
        const SizedBox(height: 16),
        Row(
          children: [
            Expanded(child: Text(l10n.diaryWhatDone, style: theme.textTheme.titleMedium)),
            if (!locked) TextButton(onPressed: _asLastTime, child: Text(l10n.diaryAsYesterday)),
          ],
        ),
        chips(
          diaryWorkTypes,
          fields.workTypes.contains,
          (w) => diaryWorkLabel(l10n, w),
          (w) => _change(_fields.copyWith(
            workTypes: _fields.workTypes.contains(w)
                ? [for (final x in _fields.workTypes) if (x != w) x]
                : [..._fields.workTypes, w],
          )),
        ),
        const SizedBox(height: 8),
        TextField(
          controller: _text,
          readOnly: locked,
          maxLines: null,
          minLines: 2,
          maxLength: 4000,
          textCapitalization: TextCapitalization.sentences,
          decoration: InputDecoration(hintText: l10n.diaryDetail, counterText: ''),
          onChanged: (value) => _change(_fields.copyWith(workText: value)),
        ),
        if (numbers != null) ...[
          const SizedBox(height: 16),
          Card(
            child: ExpansionTile(
              shape: const Border(),
              title: Text([
                l10n.diarySummary(numbers.workers, diaryHours(numbers.minutes)),
                if (numbers.runningShifts > 0) l10n.diaryRunning(numbers.runningShifts),
              ].join(' · ')),
              subtitle: day.noShift.isEmpty ? null : Text(l10n.diaryNoShift(day.noShift.join(', '))),
              childrenPadding: const EdgeInsets.fromLTRB(16, 0, 16, 12),
              expandedCrossAxisAlignment: CrossAxisAlignment.start,
              children: [
                if (numbers.positions.isNotEmpty) Text(numbers.positions.join(' · ')),
                if (numbers.equipment.isNotEmpty) Text(numbers.equipment.join(', ')),
                if (day.notScheduled.isNotEmpty) Text(l10n.diaryNotScheduled(day.notScheduled.join(', '))),
              ],
            ),
          ),
        ],
        const SizedBox(height: 16),
        Text(l10n.diaryWeather, style: theme.textTheme.titleSmall),
        const SizedBox(height: 4),
        chips(
          diaryWeathers,
          (w) => fields.weather == w,
          (w) => diaryWeatherLabel(l10n, w),
          (w) => _change(_fields.copyWith(weather: w, clearWeather: _fields.weather == w)),
        ),
        const SizedBox(height: 16),
        chips(
          const ['stall', 'material', 'visitors', 'incident'],
          _open.contains,
          (k) => switch (k) {
            'stall' => l10n.diaryStall,
            'material' => l10n.diaryMaterial,
            'visitors' => l10n.diaryVisitors,
            _ => l10n.diaryIncident,
          },
          (k) {
            final closing = _open.contains(k);
            setState(() => closing ? _open.remove(k) : _open.add(k));

            // Closing a part takes away what was in it, so nothing hidden goes to the server.
            if (k == 'stall') {
              _change(_fields.copyWith(stalls: closing ? const [] : const [DiaryStall(reason: 'Weather', minutes: 60)]));
            } else if (closing) {
              final controller = k == 'material' ? _material : k == 'visitors' ? _visitors : _incident;
              controller.clear();
              _change(switch (k) {
                'material' => _fields.copyWith(materialNote: ''),
                'visitors' => _fields.copyWith(visitorsNote: ''),
                _ => _fields.copyWith(incidentNote: ''),
              });
            }
          },
        ),
        if (_open.contains('stall') && stall != null) ...[
          const SizedBox(height: 12),
          chips(
            diaryStallReasons,
            (r) => stall.reason == r,
            (r) => diaryReasonLabel(l10n, r),
            (r) => _change(_fields.copyWith(stalls: [stall.copyWith(reason: r), ..._fields.stalls.skip(1)])),
          ),
          const SizedBox(height: 4),
          chips(
            // What was entered in the panel stays among the choices.
            {'30', '60', '90', '120', '180', '240', '${stall.minutes}'}.toList(),
            (m) => '${stall.minutes}' == m,
            (m) => diaryHours(int.parse(m)),
            (m) => _change(
                _fields.copyWith(stalls: [stall.copyWith(minutes: int.parse(m)), ..._fields.stalls.skip(1)])),
          ),
          for (final other in fields.stalls.skip(1))
            Text('${diaryReasonLabel(l10n, other.reason)}: ${diaryHours(other.minutes)}'),
        ],
        if (_open.contains('material'))
          note('material', l10n.diaryMaterial, _material, (v) => _fields.copyWith(materialNote: v)),
        if (_open.contains('visitors'))
          note('visitors', l10n.diaryVisitors, _visitors, (v) => _fields.copyWith(visitorsNote: v)),
        if (_open.contains('incident'))
          note('incident', l10n.diaryIncident, _incident, (v) => _fields.copyWith(incidentNote: v),
              helper: l10n.diaryIncidentHelp),
      ],
    );
  }

  Widget _photos(BuildContext context, AppLocalizations l10n, DiaryDay day, DiaryDraft? draft, bool locked) {
    Widget tile(Widget image, {VoidCallback? onRemove, bool waiting = false}) => Padding(
          padding: const EdgeInsets.only(right: 8),
          child: GestureDetector(
            onLongPress: onRemove,
            child: ClipRRect(
              borderRadius: BorderRadius.circular(12),
              child: SizedBox(
                width: 96,
                height: 96,
                child: Stack(
                  fit: StackFit.expand,
                  children: [
                    image,
                    if (onRemove != null)
                      Align(
                        alignment: Alignment.topRight,
                        child: IconButton.filledTonal(
                          visualDensity: VisualDensity.compact,
                          iconSize: 16,
                          tooltip: l10n.diaryRemovePhoto,
                          onPressed: onRemove,
                          icon: const Icon(Icons.close),
                        ),
                      ),
                    if (waiting)
                      const Align(alignment: Alignment.bottomLeft, child: Icon(Icons.schedule, color: Colors.white)),
                  ],
                ),
              ),
            ),
          ),
        );

    return SizedBox(
      height: 96,
      child: ListView(
        scrollDirection: Axis.horizontal,
        children: [
          if (!locked)
            Padding(
              padding: const EdgeInsets.only(right: 8),
              child: SizedBox(
                width: 96,
                child: FilledButton(
                  style: FilledButton.styleFrom(
                    padding: EdgeInsets.zero,
                    shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
                  ),
                  onPressed: () => _takePhoto(ImageSource.camera),
                  child: Column(
                    mainAxisAlignment: MainAxisAlignment.center,
                    children: [
                      const Icon(Icons.photo_camera_outlined),
                      Text(l10n.diaryTakePhoto, textAlign: TextAlign.center),
                    ],
                  ),
                ),
              ),
            ),
          for (final photo in draft?.photos ?? const <DraftPhoto>[])
            tile(
              Image.file(File(photo.path), fit: BoxFit.cover, cacheWidth: 256),
              waiting: true,
              onRemove: locked ? null : () => _removePhoto(unsent: photo),
            ),
          for (final photo in day.photos.reversed)
            tile(
              _ServerPhoto(projectId: widget.projectId, date: widget.date, id: photo.id),
              onRemove: locked ? null : () => _removePhoto(sent: photo),
            ),
          if (!locked)
            IconButton(
              tooltip: l10n.diaryFromGallery,
              onPressed: () => _takePhoto(ImageSource.gallery),
              icon: const Icon(Icons.photo_library_outlined),
            ),
        ],
      ),
    );
  }

  Widget _bottom(BuildContext context, AppLocalizations l10n, DiaryDay day, DiaryDraft? draft, bool locked) {
    final describes = _fields.describesWork;
    final lockedAt = day.lockedAt;
    final canUndo = (draft?.lockRequested ?? false) ||
        (lockedAt != null && DateTime.now().toUtc().difference(lockedAt).inMinutes < 10);

    final hint = locked
        ? day.locked
            ? day.lockedByName == null
                ? l10n.diaryIsLocked
                : l10n.diaryLockedBy(day.lockedByName!)
            : l10n.diaryLockWaiting
        : !describes
            ? l10n.diaryStillNeeds
            : draft != null
                ? l10n.diarySavedPhone
                : day.exists
                    ? l10n.diarySaved
                    : '';

    return Padding(
      padding: const EdgeInsets.fromLTRB(16, 8, 16, 12),
      child: Column(
        children: [
          Row(
            children: [
              Expanded(child: Text(hint, style: Theme.of(context).textTheme.bodySmall)),
              if (locked && canUndo) TextButton(onPressed: () => _undo(draft), child: Text(l10n.diaryUndo)),
            ],
          ),
          const SizedBox(height: 4),
          FilledButton(
            style: FilledButton.styleFrom(minimumSize: const Size.fromHeight(52)),
            onPressed: locked || !describes
                ? null
                : () => ref.read(diarySyncProvider.notifier).requestLock(widget.projectId, _seed!),
            child: Text(locked ? l10n.diaryIsLocked : l10n.diaryLock),
          ),
        ],
      ),
    );
  }
}

class _ServerPhoto extends ConsumerWidget {
  const _ServerPhoto({required this.projectId, required this.date, required this.id});

  final String projectId;
  final String date;
  final String id;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final bytes = ref.watch(diaryPhotoProvider((projectId: projectId, date: date, id: id))).value;

    return bytes == null
        ? ColoredBox(
            color: Theme.of(context).colorScheme.surfaceContainerHighest,
            child: const Icon(Icons.image_outlined),
          )
        : Image.memory(bytes, fit: BoxFit.cover, cacheWidth: 256);
  }
}

class _Note extends StatelessWidget {
  const _Note({required this.text, this.actions = const []});

  final String text;
  final List<Widget> actions;

  @override
  Widget build(BuildContext context) => Card(
        color: Theme.of(context).colorScheme.secondaryContainer,
        child: Padding(
          padding: const EdgeInsets.all(12),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.stretch,
            children: [
              Text(text),
              if (actions.isNotEmpty) Wrap(alignment: WrapAlignment.end, spacing: 8, children: actions),
            ],
          ),
        ),
      );
}

String diaryWorkLabel(AppLocalizations l10n, String value) => switch (value) {
      'Rebar' => l10n.diaryWorkRebar,
      'Masonry' => l10n.diaryWorkMasonry,
      'Concrete' => l10n.diaryWorkConcrete,
      'Formwork' => l10n.diaryWorkFormwork,
      'Excavation' => l10n.diaryWorkExcavation,
      _ => l10n.diaryWorkPlaster,
    };

String diaryWeatherLabel(AppLocalizations l10n, String value) => switch (value) {
      'Sunny' => l10n.diaryWeatherSunny,
      'Cloudy' => l10n.diaryWeatherCloudy,
      'Rain' => l10n.diaryWeatherRain,
      _ => l10n.diaryWeatherSnow,
    };

String diaryReasonLabel(AppLocalizations l10n, String value) => switch (value) {
      'Weather' => l10n.diaryReasonWeather,
      'Material' => l10n.diaryReasonMaterial,
      'Breakdown' => l10n.diaryReasonBreakdown,
      'Customer' => l10n.diaryReasonCustomer,
      _ => l10n.diaryReasonOther,
    };
