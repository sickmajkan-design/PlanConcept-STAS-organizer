import { ChevronLeftOutlined, ChevronRightOutlined, PrintOutlined } from '@mui/icons-material';
import {
  Box,
  Button,
  Card,
  CardContent,
  Chip,
  CircularProgress,
  IconButton,
  List,
  ListItemButton,
  ListItemText,
  Stack,
  Typography,
} from '@mui/material';
import { useState } from 'react';
import { Link as RouterLink, useParams, useSearchParams } from 'react-router-dom';

import type { DiaryMonthDay } from '../../api/siteDiary';
import { ConfirmDialog } from '../../components/ConfirmDialog';
import { ErrorState } from '../../components/ErrorState';
import { PageHeader } from '../../components/PageHeader';
import { useProjectQuery } from '../../features/projects/useProjects';
import { useDiaryDayQuery, useDiaryMonthQuery } from '../../features/siteDiary/useSiteDiary';
import { useT } from '../../i18n/useI18n';
import { paths } from '../../routes/paths';
import { todayCompany } from '../../utils/companyTime';
import { formatDate } from '../../utils/formatting';
import { DiaryDayPanel } from './DiaryDayPanel';
import { DiaryPrintDialog } from './DiaryPrintDialog';
import { hoursText } from './diaryParts';

const shiftMonth = (month: string, by: number) => {
  const [y = 0, m = 1] = month.split('-').map(Number);
  return new Date(Date.UTC(y, m - 1 + by, 1)).toISOString().slice(0, 7);
};

export function DiaryPage() {
  const { id = '' } = useParams<{ id: string }>();
  const t = useT();
  const [params, setParams] = useSearchParams();
  const today = todayCompany();
  const date = params.get('date') ?? today;
  const month = date.slice(0, 7);
  const [year = 0, monthNumber = 1] = month.split('-').map(Number);

  const project = useProjectQuery(id);
  const days = useDiaryMonthQuery(id, year, monthNumber);
  const day = useDiaryDayQuery(id, date);

  const [dirty, setDirty] = useState(false);
  const [pending, setPending] = useState<string | null>(null);
  const [printing, setPrinting] = useState<string[] | null>(null);

  const open = (next: string) => {
    setDirty(false);
    setPending(null);
    setParams({ date: next }, { replace: true });
  };
  // What is typed is not thrown away without asking.
  const choose = (next: string) => (dirty ? setPending(next) : open(next));

  const written = (days.data ?? []).filter((d) => d.exists);
  const worked = (days.data ?? []).filter((d) => d.exists || d.workers > 0);

  const monthTo = (by: number) => {
    const next = shiftMonth(month, by);
    if (next > today.slice(0, 7)) return;
    choose(next === today.slice(0, 7) ? today : `${next}-01`);
  };

  const state = (d: DiaryMonthDay) =>
    d.exists
      ? { label: t(`diary.state.${d.status}`), color: d.status === 'Locked' ? ('success' as const) : ('default' as const) }
      : d.workers > 0
        ? { label: t('diary.state.Missing'), color: 'error' as const }
        : null;

  if (days.isError) {
    return <ErrorState error={days.error} onRetry={() => void days.refetch()} />;
  }

  return (
    <Box>
      <PageHeader
        title={t('diary.title')}
        description={project.data?.name}
        secondaryActions={
          <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: 'wrap' }}>
            <Button component={RouterLink} to={paths.projectDetail(id)}>
              {t('diary.toProject')}
            </Button>
            <Button component={RouterLink} to={paths.diaryOverview}>
              {t('diary.allSites')}
            </Button>
            <Button startIcon={<PrintOutlined />} disabled={!day.data?.exists} onClick={() => setPrinting([date])}>
              {t('diary.printDay')}
            </Button>
            <Button
              startIcon={<PrintOutlined />}
              disabled={written.length === 0}
              onClick={() => setPrinting(written.map((d) => d.date).reverse())}
            >
              {t('diary.printMonth')}
            </Button>
          </Stack>
        }
      />

      <Stack direction={{ xs: 'column', md: 'row' }} spacing={2} sx={{ alignItems: 'flex-start' }}>
        <Card sx={{ width: { xs: '100%', md: 320 }, flexShrink: 0 }}>
          <CardContent sx={{ px: 1 }}>
            <Stack direction="row" sx={{ alignItems: 'center', justifyContent: 'space-between' }}>
              <IconButton aria-label={t('diary.previousMonth')} onClick={() => monthTo(-1)}>
                <ChevronLeftOutlined />
              </IconButton>
              <Typography sx={{ fontWeight: 700 }}>{`${monthNumber}. ${year}.`}</Typography>
              <IconButton aria-label={t('diary.nextMonth')} disabled={month >= today.slice(0, 7)} onClick={() => monthTo(1)}>
                <ChevronRightOutlined />
              </IconButton>
            </Stack>
            <Typography variant="body2" color="text.secondary" sx={{ px: 1 }}>
              {t('diary.lockedOf', { locked: worked.filter((d) => d.status === 'Locked').length, total: worked.length })}
            </Typography>
            {days.isLoading && <CircularProgress sx={{ display: 'block', mx: 'auto', my: 3 }} />}
            <List dense sx={{ maxHeight: { xs: 260, md: 620 }, overflow: 'auto' }}>
              {(days.data ?? []).map((d) => {
                const chip = state(d);
                return (
                  <ListItemButton key={d.date} selected={d.date === date} onClick={() => choose(d.date)} sx={{ borderRadius: 2 }}>
                    <ListItemText
                      primary={formatDate(d.date)}
                      secondary={
                        d.workers > 0 ? t('diary.totalLine', { workers: d.workers, hours: hoursText(d.minutes) }) : t('diary.state.NoWork')
                      }
                    />
                    {chip && <Chip size="small" label={chip.label} color={chip.color} variant="outlined" />}
                  </ListItemButton>
                );
              })}
            </List>
          </CardContent>
        </Card>

        <Card sx={{ flex: 1, minWidth: 0, width: '100%' }}>
          <CardContent>
            {day.isError ? (
              <ErrorState error={day.error} onRetry={() => void day.refetch()} />
            ) : day.data ? (
              <DiaryDayPanel key={`${day.data.date}:${day.data.status}`} day={day.data} onDirty={setDirty} />
            ) : (
              <CircularProgress sx={{ display: 'block', mx: 'auto', my: 6 }} />
            )}
          </CardContent>
        </Card>
      </Stack>

      <ConfirmDialog
        open={pending !== null}
        title={t('diary.leaveTitle')}
        description={t('diary.leaveMessage')}
        confirmLabel={t('diary.leaveConfirm')}
        onConfirm={() => {
          if (pending) open(pending);
        }}
        onCancel={() => setPending(null)}
      />
      {printing && <DiaryPrintDialog projectId={id} dates={printing} onClose={() => setPrinting(null)} />}
    </Box>
  );
}
