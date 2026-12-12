import { AddPhotoAlternateOutlined, LockOpenOutlined, LockOutlined } from '@mui/icons-material';
import {
  Alert,
  Box,
  Button,
  Chip,
  MenuItem,
  Stack,
  TextField,
  ToggleButton,
  ToggleButtonGroup,
  Typography,
} from '@mui/material';
import { useState, type ReactNode } from 'react';

import { toApiError } from '../../api/apiError';
import {
  DIARY_STALL_REASONS,
  DIARY_WEATHER,
  DIARY_WORK_TYPES,
  siteDiaryApi,
  type DiaryDay,
  type DiaryFields,
  type DiaryNumbers,
} from '../../api/siteDiary';
import { ReasonDialog } from '../../components/ReasonDialog';
import {
  useAddDiaryPhoto,
  useDeleteDiaryPhoto,
  useLockDiaryDay,
  useSaveDiaryDay,
  useUnlockDiaryDay,
} from '../../features/siteDiary/useSiteDiary';
import { useI18n } from '../../i18n/useI18n';
import { formatDate, formatDateTime } from '../../utils/formatting';
import { DiaryPicture, hoursText } from './diaryParts';

/** Several can be chosen at once, so the chosen ones carry the accent rather than the theme's quiet pill. */
const CHOSEN_SX = {
  flexWrap: 'wrap',
  '& .MuiToggleButtonGroup-grouped.Mui-selected, & .MuiToggleButtonGroup-grouped.Mui-selected:hover': {
    bgcolor: 'primary.main',
    color: 'primary.contrastText',
  },
} as const;

function Numbers({ day }: { day: DiaryDay }) {
  const { t } = useI18n();
  const shown: DiaryNumbers = day.snapshot ?? day.live;
  const changed =
    day.snapshot &&
    (day.snapshot.minutes !== day.live.minutes || day.snapshot.workers !== day.live.workers);

  const tile = (label: string, value: ReactNode, under: string) => (
    <Box sx={{ bgcolor: 'action.hover', borderRadius: 2, p: 1.5 }}>
      <Typography variant="caption" color="text.secondary">
        {label}
      </Typography>
      <Typography variant="h5" sx={{ fontWeight: 700, fontVariantNumeric: 'tabular-nums' }}>
        {value}
      </Typography>
      <Typography variant="caption" color="text.secondary">
        {under}
      </Typography>
    </Box>
  );

  return (
    <Stack spacing={1}>
      {changed && (
        <Alert severity="warning">
          {t('diary.changedAfterLock', {
            then: hoursText(day.snapshot!.minutes),
            now: hoursText(day.live.minutes),
          })}
        </Alert>
      )}
      <Box sx={{ display: 'grid', gridTemplateColumns: 'repeat(3, minmax(0, 1fr))', gap: 1.25 }}>
        {tile(t('diary.workers'), shown.workers, shown.positions.map((p) => `${p.position} ${p.count}`).join(' · '))}
        {tile(
          day.snapshot ? t('diary.hoursAtLock') : t('diary.hours'),
          hoursText(shown.minutes),
          shown.runningShifts > 0 ? t('diary.running', { count: shown.runningShifts }) : t('diary.hoursRule'),
        )}
        {tile(t('diary.equipment'), shown.equipment.length, shown.equipment.join(', '))}
      </Box>
      {day.mismatch.scheduledWithoutShift.length > 0 && (
        <Alert severity="warning">
          {t('diary.noShift', { names: day.mismatch.scheduledWithoutShift.map((p) => p.name).join(', ') })}
        </Alert>
      )}
      {day.mismatch.shiftWithoutSchedule.length > 0 && (
        <Alert severity="info">
          {t('diary.notScheduled', { names: day.mismatch.shiftWithoutSchedule.map((p) => p.name).join(', ') })}
        </Alert>
      )}
    </Stack>
  );
}

const fieldsOf = (day: DiaryDay): DiaryFields => ({
  workText: day.workText,
  workTypes: day.workTypes,
  weather: day.weather,
  materialNote: day.materialNote,
  visitorsNote: day.visitorsNote,
  incidentNote: day.incidentNote,
  stalls: day.stalls,
});

/** One day: what is filled in by itself, what is written, and the pictures. Mounted anew for every day. */
export function DiaryDayPanel({ day, onDirty }: { day: DiaryDay; onDirty: (dirty: boolean) => void }) {
  const { t } = useI18n();
  const locked = day.status === 'Locked';
  const save = useSaveDiaryDay(day.projectId, day.date);
  const lock = useLockDiaryDay(day.projectId, day.date);
  const unlock = useUnlockDiaryDay(day.projectId, day.date);
  const addPhoto = useAddDiaryPhoto(day.projectId, day.date);
  const deletePhoto = useDeleteDiaryPhoto(day.projectId, day.date);

  const [fields, setFields] = useState<DiaryFields>(() => fieldsOf(day));
  const [version, setVersion] = useState(day.version);
  const [dirty, setDirty] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [busy, setBusy] = useState(false);
  const [unlocking, setUnlocking] = useState(false);

  const mark = (value: boolean) => {
    setDirty(value);
    onDirty(value);
  };

  const change = (patch: Partial<DiaryFields>) => {
    setFields((current) => ({ ...current, ...patch }));
    mark(true);
  };

  /** Saves what is typed and takes the new version, so the next change is not refused as stale. */
  const persist = async () => {
    await save.mutateAsync({ ...fields, stalls: fields.stalls.filter((s) => s.minutes > 0), version });
    setVersion((await siteDiaryApi.day(day.projectId, day.date)).version);
    mark(false);
  };

  const run = async (action: () => Promise<unknown>) => {
    setError(null);
    setBusy(true);
    try {
      await action();
    } catch (failure) {
      setError(toApiError(failure).message);
    } finally {
      setBusy(false);
    }
  };

  const addPhotos = (files: File[]) =>
    run(async () => {
      // A day has to exist before a picture can be put on it.
      if (!day.exists || dirty) await persist();
      for (const file of files) await addPhoto.mutateAsync({ file, clientId: crypto.randomUUID() });
    });

  const canLock = !!fields.workText?.trim() || fields.workTypes.length > 0;

  const note = (key: 'materialNote' | 'visitorsNote' | 'incidentNote', label: string, help?: string) => (
    <TextField
      label={label}
      helperText={help}
      value={fields[key] ?? ''}
      onChange={(e) => change({ [key]: e.target.value })}
      multiline
      minRows={2}
      fullWidth
    />
  );

  const readBlock = (label: string, value: string | null) =>
    value ? (
      <Box key={label}>
        <Typography variant="subtitle2">{label}</Typography>
        <Typography variant="body2" sx={{ whiteSpace: 'pre-wrap' }}>
          {value}
        </Typography>
      </Box>
    ) : null;

  return (
    <Stack spacing={2.5}>
      <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: 'wrap', alignItems: 'center' }}>
        <Typography variant="h6" sx={{ fontWeight: 700 }}>
          {formatDate(day.date)}
        </Typography>
        <Chip
          size="small"
          color={locked ? 'success' : 'default'}
          label={locked ? t('diary.state.Locked') : day.exists ? t('diary.state.Draft') : t('diary.notStarted')}
        />
        <Box sx={{ flex: 1 }} />
        {locked && (
          <Button startIcon={<LockOpenOutlined />} onClick={() => setUnlocking(true)}>
            {t('diary.unlock')}
          </Button>
        )}
      </Stack>

      {locked && day.lockedByName && (
        <Typography variant="body2" color="text.secondary">
          {t('diary.lockedBy', { name: day.lockedByName, when: formatDateTime(day.lockedAt) })}
        </Typography>
      )}
      {!locked && day.unlockReason && <Alert severity="info">{t('diary.unlockedBecause', { reason: day.unlockReason })}</Alert>}

      <Numbers day={day} />

      {locked ? (
        <Stack spacing={1.5}>
          {readBlock(
            t('diary.work'),
            [day.workTypes.map((w) => t(`diary.workType.${w}`)).join(', '), day.workText].filter(Boolean).join('\n'),
          )}
          {readBlock(t('diary.weather'), day.weather ? t(`diary.weather.${day.weather}`) : null)}
          {readBlock(
            t('diary.stall'),
            day.stalls
              .map((s) => [`${t(`diary.stallReason.${s.reason}`)}: ${hoursText(s.minutes)}`, s.note].filter(Boolean).join(', '))
              .join('\n'),
          )}
          {readBlock(t('diary.material'), day.materialNote)}
          {readBlock(t('diary.visitors'), day.visitorsNote)}
          {readBlock(t('diary.incident'), day.incidentNote)}
        </Stack>
      ) : (
        <Stack spacing={2}>
          <Box>
            <Typography variant="subtitle2" sx={{ mb: 0.5 }}>
              {t('diary.work')}
            </Typography>
            <ToggleButtonGroup
              size="small"
              value={fields.workTypes}
              onChange={(_, value) => change({ workTypes: value })}
              sx={CHOSEN_SX}
            >
              {DIARY_WORK_TYPES.map((w) => (
                <ToggleButton key={w} value={w}>
                  {t(`diary.workType.${w}`)}
                </ToggleButton>
              ))}
            </ToggleButtonGroup>
          </Box>
          <TextField
            label={t('diary.workText')}
            value={fields.workText ?? ''}
            onChange={(e) => change({ workText: e.target.value })}
            multiline
            minRows={3}
            fullWidth
          />
          <Box>
            <Typography variant="subtitle2" sx={{ mb: 0.5 }}>
              {t('diary.weather')}
            </Typography>
            <ToggleButtonGroup size="small" exclusive value={fields.weather} onChange={(_, value) => change({ weather: value })} sx={CHOSEN_SX}>
              {DIARY_WEATHER.map((w) => (
                <ToggleButton key={w} value={w}>
                  {t(`diary.weather.${w}`)}
                </ToggleButton>
              ))}
            </ToggleButtonGroup>
          </Box>

          <Stack spacing={1}>
            <Typography variant="subtitle2">{t('diary.stall')}</Typography>
            {fields.stalls.map((stall, index) => {
              const update = (patch: Partial<typeof stall>) =>
                change({ stalls: fields.stalls.map((s, i) => (i === index ? { ...s, ...patch } : s)) });

              return (
                <Stack key={index} direction={{ xs: 'column', sm: 'row' }} spacing={1}>
                  <TextField
                    select
                    size="small"
                    label={t('diary.stallWhy')}
                    value={stall.reason}
                    onChange={(e) => update({ reason: e.target.value as typeof stall.reason })}
                    sx={{ minWidth: 150 }}
                  >
                    {DIARY_STALL_REASONS.map((r) => (
                      <MenuItem key={r} value={r}>
                        {t(`diary.stallReason.${r}`)}
                      </MenuItem>
                    ))}
                  </TextField>
                  <TextField
                    size="small"
                    type="number"
                    label={t('diary.stallMinutes')}
                    value={stall.minutes || ''}
                    onChange={(e) => update({ minutes: Math.min(1440, Math.max(0, Math.trunc(Number(e.target.value)))) })}
                    sx={{ width: { sm: 130 } }}
                  />
                  <TextField
                    size="small"
                    label={t('diary.stallNote')}
                    value={stall.note ?? ''}
                    onChange={(e) => update({ note: e.target.value })}
                    fullWidth
                  />
                  <Button color="inherit" onClick={() => change({ stalls: fields.stalls.filter((_, i) => i !== index) })}>
                    {t('common.delete')}
                  </Button>
                </Stack>
              );
            })}
            <Box>
              <Button onClick={() => change({ stalls: [...fields.stalls, { reason: 'Weather', minutes: 60, note: null }] })}>
                {t('diary.addStall')}
              </Button>
            </Box>
          </Stack>

          {note('materialNote', t('diary.material'))}
          {note('visitorsNote', t('diary.visitors'))}
          {note('incidentNote', t('diary.incident'), t('diary.incidentHelp'))}
        </Stack>
      )}

      <Box>
        <Typography variant="subtitle2" sx={{ mb: 1 }}>
          {t('diary.photos', { count: day.photos.length })}
        </Typography>
        <Box sx={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(140px, 1fr))', gap: 1.25 }}>
          {day.photos.map((photo) => (
            <DiaryPicture
              key={photo.id}
              projectId={day.projectId}
              date={day.date}
              photo={photo}
              height={110}
              onDelete={locked ? undefined : () => void run(() => deletePhoto.mutateAsync(photo.id))}
            />
          ))}
          {!locked && (
            <Button component="label" variant="outlined" disabled={busy} sx={{ height: 110, borderRadius: 2, borderStyle: 'dashed', flexDirection: 'column' }}>
              <AddPhotoAlternateOutlined />
              {t('diary.addPhotos')}
              <input
                hidden
                type="file"
                multiple
                accept="image/jpeg,image/png,image/webp,image/heic"
                onChange={(e) => {
                  const files = Array.from(e.target.files ?? []);
                  e.target.value = '';
                  if (files.length) void addPhotos(files);
                }}
              />
            </Button>
          )}
        </Box>
      </Box>

      {error && <Alert severity="error">{error}</Alert>}

      {!locked && (
        <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: 'wrap', alignItems: 'center', justifyContent: 'flex-end' }}>
          {!canLock && (
            <Typography variant="body2" color="text.secondary">
              {t('diary.missingWork')}
            </Typography>
          )}
          <Button variant="outlined" disabled={busy || (!dirty && day.exists)} onClick={() => void run(persist)}>
            {t('common.save')}
          </Button>
          <Button
            variant="contained"
            startIcon={<LockOutlined />}
            disabled={busy || !canLock}
            onClick={() =>
              void run(async () => {
                if (dirty || !day.exists) await persist();
                await lock.mutateAsync(undefined);
              })
            }
          >
            {t('diary.lock')}
          </Button>
        </Stack>
      )}

      <ReasonDialog
        open={unlocking}
        title={t('diary.unlock')}
        hint={t('diary.unlockHint')}
        label={t('diary.unlockReason')}
        submitLabel={t('diary.unlock')}
        onClose={() => setUnlocking(false)}
        onSubmit={async (reason) => {
          await unlock.mutateAsync(reason);
          setUnlocking(false);
        }}
      />
    </Stack>
  );
}
