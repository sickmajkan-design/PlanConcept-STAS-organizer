import { CloseOutlined, PrintOutlined } from '@mui/icons-material';
import {
  Box,
  Button,
  Checkbox,
  CircularProgress,
  Dialog,
  FormControlLabel,
  GlobalStyles,
  IconButton,
  Stack,
  Toolbar,
  Typography,
} from '@mui/material';
import { useState } from 'react';

import type { DiaryDay } from '../../api/siteDiary';
import { useCompanyBrandingQuery } from '../../features/companySettings/useCompanySettings';
import { useDiaryDayQueries } from '../../features/siteDiary/useSiteDiary';
import { useT } from '../../i18n/useI18n';
import { formatDate } from '../../utils/formatting';
import { DiaryPicture, hoursText } from './diaryParts';

/** On paper there is only the diary. */
const PRINT_STYLES = {
  '@media print': {
    '#root': { display: 'none !important' },
    '.MuiDialog-root, .MuiDialog-container, .MuiDialog-paper': {
      position: 'static !important',
      overflow: 'visible !important',
      height: 'auto !important',
      maxHeight: 'none !important',
      boxShadow: 'none !important',
    },
    '.MuiPaper-root.MuiDialog-paper': { boxShadow: 'none !important', backgroundImage: 'none !important' },
    '.MuiBackdrop-root': { display: 'none !important' },
    '.no-print': { display: 'none !important' },
    '@page': { size: 'A4', margin: '14mm' },
  },
} as const;

/** One day on a sheet. Trades and how many, never names. */
function Sheet({ day, company, incidents }: { day: DiaryDay; company: string; incidents: boolean }) {
  const t = useT();
  const numbers = day.snapshot ?? day.live;

  const block = (title: string, text: string | null) =>
    text ? (
      <Box sx={{ breakInside: 'avoid' }}>
        <Typography sx={{ fontWeight: 700 }}>{title}</Typography>
        <Typography variant="body2" sx={{ whiteSpace: 'pre-wrap' }}>
          {text}
        </Typography>
      </Box>
    ) : null;

  // Always paper: in the dark theme the text would otherwise print white on white.
  return (
    <Stack
      spacing={2}
      sx={{ bgcolor: '#fff', color: '#111', p: { xs: 2, sm: 4 }, mb: 3, breakAfter: 'page', '&:last-of-type': { breakAfter: 'auto' }, '@media print': { p: 0, mb: 0 } }}
    >
      <Stack direction="row" sx={{ justifyContent: 'space-between', alignItems: 'flex-end', borderBottom: 2, borderColor: 'primary.main', pb: 1.5 }}>
        <Box>
          <Typography variant="caption">{company}</Typography>
          <Typography variant="h5" sx={{ fontWeight: 700 }}>
            {t('diary.printTitle')}
          </Typography>
        </Box>
        <Box sx={{ textAlign: 'right' }}>
          <Typography sx={{ fontWeight: 700 }}>{day.projectName}</Typography>
          <Typography variant="body2">
            {[formatDate(day.date), day.weather ? t(`diary.weather.${day.weather}`) : null, day.status === 'Draft' ? t('diary.state.Draft') : null]
              .filter(Boolean)
              .join(' · ')}
          </Typography>
        </Box>
      </Stack>

      {block(
        t('diary.workersAndHours'),
        [
          numbers.positions.map((p) => `${p.position} ${p.count}`).join(' · '),
          t('diary.totalLine', { workers: numbers.workers, hours: hoursText(numbers.minutes) }),
        ]
          .filter(Boolean)
          .join('\n'),
      )}
      {block(t('diary.equipment'), numbers.equipment.join(', '))}
      {block(
        t('diary.work'),
        [day.workTypes.map((w) => t(`diary.workType.${w}`)).join(', '), day.workText].filter(Boolean).join('\n'),
      )}
      {block(t('diary.material'), day.materialNote)}
      {block(
        t('diary.stall'),
        day.stalls
          .map((s) => [`${t(`diary.stallReason.${s.reason}`)}: ${hoursText(s.minutes)}`, s.note].filter(Boolean).join(', '))
          .join('\n'),
      )}
      {block(t('diary.visitors'), day.visitorsNote)}
      {incidents && block(t('diary.incident'), day.incidentNote)}

      {day.photos.length > 0 && (
        <Box sx={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 1.25 }}>
          {day.photos.map((photo) => (
            <DiaryPicture key={photo.id} projectId={day.projectId} date={day.date} photo={photo} height={170} />
          ))}
        </Box>
      )}

      <Box sx={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: 5, pt: 4, breakInside: 'avoid' }}>
        {[t('diary.signSite'), t('diary.signCustomer')].map((label) => (
          <Box key={label}>
            <Typography variant="body2" sx={{ mb: 4 }}>
              {label}
            </Typography>
            <Box sx={{ borderTop: 1, borderColor: '#777' }} />
          </Box>
        ))}
      </Box>
      <Typography variant="caption" sx={{ color: '#555' }}>
        {t('diary.printFooter')}
      </Typography>
    </Stack>
  );
}

export function DiaryPrintDialog({ projectId, dates, onClose }: { projectId: string; dates: string[]; onClose: () => void }) {
  const t = useT();
  const branding = useCompanyBrandingQuery();
  const days = useDiaryDayQueries(projectId, dates);
  const loading = days.some((d) => d.isLoading);
  const [incidents, setIncidents] = useState(false);

  return (
    <Dialog open onClose={onClose} fullScreen>
      <GlobalStyles styles={PRINT_STYLES} />
      <Toolbar className="no-print" sx={{ gap: 1, borderBottom: 1, borderColor: 'divider', flexWrap: 'wrap' }}>
        <Typography variant="h6" sx={{ flex: 1 }}>
          {t('diary.print')}
        </Typography>
        <FormControlLabel
          control={<Checkbox checked={incidents} onChange={(e) => setIncidents(e.target.checked)} />}
          label={t('diary.printIncidents')}
        />
        <Button variant="contained" startIcon={<PrintOutlined />} onClick={() => window.print()} disabled={loading}>
          {t('diary.print')}
        </Button>
        <IconButton onClick={onClose} aria-label={t('common.close')}>
          <CloseOutlined />
        </IconButton>
      </Toolbar>
      <Box sx={{ overflow: 'auto', '@media print': { overflow: 'visible' } }}>
        <Box sx={{ maxWidth: 794, mx: 'auto', p: { xs: 2, sm: 5 }, '@media print': { p: 0, maxWidth: 'none' } }}>
          {loading && (
            <Stack sx={{ alignItems: 'center', py: 6 }}>
              <CircularProgress />
            </Stack>
          )}
          {!loading &&
            days.map((d) =>
              d.data ? <Sheet key={d.data.date} day={d.data} company={branding.data?.name ?? ''} incidents={incidents} /> : null,
            )}
        </Box>
      </Box>
    </Dialog>
  );
}
