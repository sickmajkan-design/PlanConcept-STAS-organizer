import { Alert, Box, LinearProgress, Link, MenuItem, Paper, Stack, Table, TableBody, TableCell, TableContainer, TableHead, TableRow, TextField, Typography } from '@mui/material';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { Link as RouterLink } from 'react-router-dom';

import { timeQualityApi, type TimeQualityCounts } from '../../api/timeQuality';
import { ErrorState } from '../../components/ErrorState';
import { PageHeader } from '../../components/PageHeader';
import { useI18n } from '../../i18n/useI18n';
import { paths } from '../../routes/paths';
import { todayCompany } from '../../utils/formatting';

/** Fewer shifts than this and a share says nothing, so the screen says "not enough data" instead. */
export const MIN_FOR_SHARE = 5;

const DAY_MS = 24 * 60 * 60 * 1000;

function isoDaysAgo(days: number): string {
  const [y, m, d] = todayCompany().split('-').map(Number);
  return new Date(Date.UTC(y, m - 1, d) - days * DAY_MS).toISOString().slice(0, 10);
}

export function percent(part: number, whole: number): string | null {
  return whole < MIN_FOR_SHARE ? null : `${Math.round((part / whole) * 100)}%`;
}

function Stat({ label, value, sub }: { label: string; value: string; sub: string }) {
  return (
    <Paper sx={{ p: 2, flex: '1 1 180px', minWidth: 0 }}>
      <Typography variant="body2" color="text.secondary">{label}</Typography>
      <Typography variant="h4" sx={{ fontWeight: 700, my: 0.5 }}>{value}</Typography>
      <Typography variant="caption" color="text.secondary">{sub}</Typography>
    </Paper>
  );
}

function Gap({ label, value, whole, hint }: { label: string; value: number; whole: number; hint: string }) {
  return (
    <Paper variant="outlined" sx={{ p: 1.5, flex: '1 1 220px' }}>
      <Stack direction="row" sx={{ justifyContent: 'space-between' }}>
        <Typography variant="body2" sx={{ fontWeight: 600 }}>{label}</Typography>
        <Typography variant="body2" color="text.secondary">{value} / {whole}</Typography>
      </Stack>
      <LinearProgress variant="determinate" value={whole === 0 ? 0 : (value / whole) * 100} sx={{ my: 1, height: 6, borderRadius: 3 }} />
      <Typography variant="caption" color="text.secondary">{hint}</Typography>
    </Paper>
  );
}

export function TimeQualityPage() {
  const { t } = useI18n();
  const [days, setDays] = useState('30');
  const from = isoDaysAgo(Number(days) - 1);
  const to = todayCompany();

  const query = useQuery({
    queryKey: ['time-quality', from, to],
    queryFn: () => timeQualityApi.get({ from, to }),
    placeholderData: keepPreviousData,
  });

  if (query.isError) return <ErrorState error={query.error} onRetry={() => void query.refetch()} />;
  const data = query.data;
  const n = (c: TimeQualityCounts) => c.finished;
  const dash = t('timeQuality.noData');

  return (
    <Box>
      <PageHeader title={t('timeQuality.title')} description={t('timeQuality.description')} />

      <Stack direction="row" sx={{ gap: 2, mb: 2 }}>
        <TextField select size="small" label={t('timeQuality.period')} value={days} onChange={(e) => setDays(e.target.value)} sx={{ minWidth: 200 }}>
          <MenuItem value="7">{t('timeQuality.days7')}</MenuItem>
          <MenuItem value="30">{t('timeQuality.days30')}</MenuItem>
          <MenuItem value="90">{t('timeQuality.days90')}</MenuItem>
        </TextField>
      </Stack>

      {data && (
        <Stack sx={{ gap: 2 }}>
          {(data.sitesWithCoordinates < data.sitesInPeriod || data.sitesWithStartTime < data.sitesInPeriod) && (
            <Alert severity="info">
              <Typography variant="body2" sx={{ fontWeight: 600, mb: 1 }}>{t('timeQuality.gapsTitle')}</Typography>
              <Stack direction="row" sx={{ gap: 1.5, flexWrap: 'wrap' }}>
                <Gap label={t('timeQuality.gapCoords')} value={data.sitesWithCoordinates} whole={data.sitesInPeriod} hint={t('timeQuality.gapCoordsHint')} />
                <Gap label={t('timeQuality.gapStart')} value={data.sitesWithStartTime} whole={data.sitesInPeriod} hint={t('timeQuality.gapStartHint')} />
                <Gap label={t('timeQuality.gapEnd')} value={data.totals.endWithLocation} whole={data.totals.endWithLocation + data.totals.endWithoutLocation} hint={t('timeQuality.gapEndHint')} />
              </Stack>
            </Alert>
          )}

          <Stack direction="row" sx={{ gap: 2, flexWrap: 'wrap' }}>
            <Stat label={t('timeQuality.finished')} value={String(data.totals.finished)}
              sub={t('timeQuality.finishedSub', { running: data.totals.running })} />
            <Stat label={t('timeQuality.autoClosed')} value={String(data.totals.autoClosed)}
              sub={percent(data.totals.autoClosed, n(data.totals)) ?? dash} />
            <Stat label={t('timeQuality.noLocation')} value={String(data.totals.endWithoutLocation)}
              sub={percent(data.totals.endWithoutLocation, n(data.totals) - data.totals.autoClosed) ?? dash} />
            <Stat label={t('timeQuality.inside')}
              value={percent(data.totals.endInside, data.totals.endInside + data.totals.endOutside) ?? '—'}
              sub={data.totals.endInside + data.totals.endOutside === 0 ? t('timeQuality.needCoords') : t('timeQuality.insideSub', { n: data.totals.endInside + data.totals.endOutside })} />
            <Stat label={t('timeQuality.viaWeb')} value={percent(data.totals.viaWeb, data.totals.finished + data.totals.running) ?? '—'}
              sub={t('timeQuality.viaWebSub', { n: data.totals.viaWeb })} />
          </Stack>

          <Paper>
            <Typography variant="h6" sx={{ p: 2, pb: 1 }}>{t('timeQuality.workers')}</Typography>
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>{t('timeQuality.worker')}</TableCell>
                    <TableCell align="right">{t('timeQuality.shifts')}</TableCell>
                    <TableCell align="right">{t('timeQuality.colAuto')}</TableCell>
                    <TableCell align="right">{t('timeQuality.colNoLocation')}</TableCell>
                    <TableCell align="right">{t('timeQuality.colLong')}</TableCell>
                    <TableCell align="right">{t('timeQuality.colShort')}</TableCell>
                    <TableCell align="right">{t('timeQuality.colLate')}</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {data.workers.map((w) => (
                    <TableRow key={w.employeeId} hover>
                      <TableCell><Link component={RouterLink} to={paths.timeQualityWorker(w.employeeId)} underline="hover" sx={{ fontWeight: 600 }}>{w.name}</Link></TableCell>
                      <TableCell align="right">{w.counts.finished + w.counts.running}</TableCell>
                      <TableCell align="right">{w.counts.autoClosed}</TableCell>
                      <TableCell align="right">{w.counts.endWithoutLocation}</TableCell>
                      <TableCell align="right">{w.counts.long}</TableCell>
                      <TableCell align="right">{w.counts.short}</TableCell>
                      <TableCell align="right">{w.counts.lateJudged === 0 ? '—' : w.counts.late}</TableCell>
                    </TableRow>
                  ))}
                  {data.workers.length === 0 && (
                    <TableRow><TableCell colSpan={7}><Typography color="text.secondary" sx={{ textAlign: 'center' }}>{t('timeQuality.empty')}</Typography></TableCell></TableRow>
                  )}
                </TableBody>
              </Table>
            </TableContainer>
          </Paper>

          <Paper>
            <Typography variant="h6" sx={{ p: 2, pb: 1 }}>{t('timeQuality.sites')}</Typography>
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>{t('timeQuality.site')}</TableCell>
                    <TableCell>{t('timeQuality.coords')}</TableCell>
                    <TableCell>{t('timeQuality.startTime')}</TableCell>
                    <TableCell align="right">{t('timeQuality.shifts')}</TableCell>
                    <TableCell align="right">{t('timeQuality.colInside')}</TableCell>
                    <TableCell align="right">{t('timeQuality.colLate')}</TableCell>
                    <TableCell align="right">{t('timeQuality.colAuto')}</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {data.sites.map((s) => {
                    const judged = s.counts.endInside + s.counts.endOutside;
                    return (
                      <TableRow key={s.projectId ?? s.name} hover>
                        <TableCell>{s.name}</TableCell>
                        <TableCell>{s.hasCoordinates ? t('timeQuality.yes') : t('timeQuality.no')}</TableCell>
                        <TableCell>{s.startTime ? s.startTime.slice(0, 5) : '—'}</TableCell>
                        <TableCell align="right">{s.counts.finished + s.counts.running}</TableCell>
                        <TableCell align="right">{!s.hasCoordinates ? '—' : (percent(s.counts.endInside, judged) ?? t('timeQuality.tooFew'))}</TableCell>
                        <TableCell align="right">{s.counts.lateJudged === 0 ? '—' : `${s.counts.late} / ${s.counts.lateJudged}`}</TableCell>
                        <TableCell align="right">{s.counts.autoClosed}</TableCell>
                      </TableRow>
                    );
                  })}
                </TableBody>
              </Table>
            </TableContainer>
          </Paper>

          <Typography variant="caption" color="text.secondary">{t('timeQuality.rules')}</Typography>
        </Stack>
      )}
    </Box>
  );
}
