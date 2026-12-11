import { Alert, Box, Button, Chip, MenuItem, Paper, Stack, Table, TableBody, TableCell, TableContainer, TableHead, TableRow, TextField, Typography } from '@mui/material';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { Link as RouterLink, useParams } from 'react-router-dom';

import { toApiError } from '../../api/apiError';
import { timeQualityApi } from '../../api/timeQuality';
import { ErrorState } from '../../components/ErrorState';
import { PageHeader } from '../../components/PageHeader';
import { useI18n } from '../../i18n/useI18n';
import { paths } from '../../routes/paths';
import { formatDate, formatDateTime, formatTimeOfDay, todayCompany } from '../../utils/formatting';

const DAY_MS = 24 * 60 * 60 * 1000;
const FLAG_LABELS = {
  running: 'timeQuality.flag.running',
  autoClosed: 'timeQuality.flag.autoClosed',
  long: 'timeQuality.flag.long',
  short: 'timeQuality.flag.short',
  noLocation: 'timeQuality.flag.noLocation',
  outside: 'timeQuality.flag.outside',
  late: 'timeQuality.flag.late',
} as const;
const REASONS = ['autoClosed', 'noLocation', 'long'] as const;
type Reason = (typeof REASONS)[number];

function isoDaysAgo(days: number): string {
  const [y, m, d] = todayCompany().split('-').map(Number);
  return new Date(Date.UTC(y, m - 1, d) - days * DAY_MS).toISOString().slice(0, 10);
}

/** "8 h 15 min", from the exact span; a running shift has none. */
function duration(startedAt: string, endedAt: string | null, breakMinutes: number): string | null {
  if (!endedAt) return null;
  const minutes = Math.floor((Date.parse(endedAt) - Date.parse(startedAt)) / 60000) - breakMinutes;
  if (minutes < 0) return null;
  return `${Math.floor(minutes / 60)} h ${String(minutes % 60).padStart(2, '0')} min`;
}

export function TimeQualityWorkerPage() {
  const { t } = useI18n();
  const { employeeId = '' } = useParams<{ employeeId: string }>();
  const queryClient = useQueryClient();
  const from = isoDaysAgo(29);
  const to = todayCompany();

  const [reason, setReason] = useState<Reason>('autoClosed');
  const [text, setText] = useState<string | null>(null);
  const [sent, setSent] = useState(false);

  const query = useQuery({
    queryKey: ['time-quality-worker', employeeId, from, to],
    queryFn: () => timeQualityApi.worker(employeeId, { from, to }),
    enabled: employeeId !== '',
  });

  const send = useMutation({
    mutationFn: (body: string) =>
      timeQualityApi.notify({ employeeId, title: t('timeQuality.msgTitle'), body, requiresAcknowledgment: false }),
    onSuccess: () => {
      setSent(true);
      setText(null);
      void queryClient.invalidateQueries({ queryKey: ['time-quality-worker', employeeId] });
    },
  });

  if (query.isError) return <ErrorState error={query.error} onRetry={() => void query.refetch()} />;
  const data = query.data;
  if (!data) return null;

  const message = text ?? t(`timeQuality.msg.${reason}`);
  const c = data.counts;
  const stats = [
    { label: t('timeQuality.colAuto'), value: c.autoClosed, sub: t('timeQuality.ofShifts', { n: c.finished + c.running }) },
    { label: t('timeQuality.colNoLocation'), value: c.endWithoutLocation, sub: t('timeQuality.ofShifts', { n: c.finished + c.running }) },
    { label: t('timeQuality.colLong'), value: c.long, sub: t('timeQuality.colShort') + ': ' + c.short },
    { label: t('timeQuality.viaWeb'), value: c.viaWeb, sub: t('timeQuality.ofShifts', { n: c.finished + c.running }) },
  ];

  return (
    <Box>
      <PageHeader title={data.name} description={t('timeQuality.workerDescription', { from: formatDate(data.from), to: formatDate(data.to) })}
        secondaryActions={<Button component={RouterLink} to={paths.timeQuality}>{t('timeQuality.back')}</Button>} />

      <Stack direction="row" sx={{ flexWrap: 'wrap', gap: 2, alignItems: 'flex-start' }}>
        <Stack sx={{ flex: '3 1 560px', minWidth: 0, gap: 2 }}>
          <Stack direction="row" sx={{ gap: 2, flexWrap: 'wrap' }}>
            {stats.map((s) => (
              <Paper key={s.label} sx={{ p: 2, flex: '1 1 150px' }}>
                <Typography variant="body2" color="text.secondary">{s.label}</Typography>
                <Typography variant="h4" sx={{ fontWeight: 700, my: 0.5 }}>{s.value}</Typography>
                <Typography variant="caption" color="text.secondary">{s.sub}</Typography>
              </Paper>
            ))}
          </Stack>

          <Paper>
            <Typography variant="h6" sx={{ p: 2, pb: 1 }}>{t('timeQuality.lastShifts')}</Typography>
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>{t('timeQuality.day')}</TableCell>
                    <TableCell>{t('timeQuality.in')}</TableCell>
                    <TableCell>{t('timeQuality.out')}</TableCell>
                    <TableCell>{t('timeQuality.duration')}</TableCell>
                    <TableCell>{t('timeQuality.site')}</TableCell>
                    <TableCell>{t('timeQuality.note')}</TableCell>
                  </TableRow>
                </TableHead>
                <TableBody>
                  {data.shifts.map((s) => (
                    <TableRow key={s.id} hover>
                      <TableCell>{formatDate(s.startedAt)}</TableCell>
                      <TableCell>{formatTimeOfDay(s.startedAt)}</TableCell>
                      <TableCell>{s.endedAt ? formatTimeOfDay(s.endedAt) : '—'}</TableCell>
                      <TableCell>{duration(s.startedAt, s.endedAt, s.breakMinutes) ?? '—'}</TableCell>
                      <TableCell>{s.site ?? '—'}</TableCell>
                      <TableCell>
                        <Stack direction="row" sx={{ gap: 0.5, flexWrap: 'wrap' }}>
                          {s.flags.length === 0 ? <Chip size="small" label={t('timeQuality.flag.ok')} /> : s.flags.map((f) => (
                            <Chip key={f} size="small" color={f === 'running' ? 'default' : 'warning'} variant={f === 'noLocation' ? 'outlined' : 'filled'} label={f in FLAG_LABELS ? t(FLAG_LABELS[f as keyof typeof FLAG_LABELS]) : f} />
                          ))}
                          {s.viaWeb && <Chip size="small" variant="outlined" label={t('timeQuality.flag.web')} />}
                        </Stack>
                      </TableCell>
                    </TableRow>
                  ))}
                  {data.shifts.length === 0 && (
                    <TableRow><TableCell colSpan={6}><Typography color="text.secondary" sx={{ textAlign: 'center' }}>{t('timeQuality.empty')}</Typography></TableCell></TableRow>
                  )}
                </TableBody>
              </Table>
            </TableContainer>
          </Paper>
        </Stack>

        <Stack sx={{ flex: '2 1 340px', minWidth: 0, gap: 2 }}>
          <Paper sx={{ p: 2.5 }}>
            <Typography variant="h6" sx={{ mb: 0.5 }}>{t('timeQuality.warnTitle')}</Typography>
            <Typography variant="body2" color="text.secondary" sx={{ mb: 2 }}>{t('timeQuality.warnHelp')}</Typography>
            {!data.canBeNotified ? (
              <Alert severity="info">{t('timeQuality.noAccount')}</Alert>
            ) : (
              <Stack sx={{ gap: 1.5 }}>
                <TextField select size="small" label={t('timeQuality.reason')} value={reason}
                  onChange={(e) => { setReason(e.target.value as Reason); setText(null); setSent(false); }}>
                  {REASONS.map((r) => <MenuItem key={r} value={r}>{t(`timeQuality.reason.${r}`)}</MenuItem>)}
                </TextField>
                <TextField multiline minRows={4} label={t('timeQuality.message')} value={message}
                  onChange={(e) => { setText(e.target.value); setSent(false); }} slotProps={{ htmlInput: { maxLength: 2000 } }} />
                {send.isError && <Alert severity="error">{toApiError(send.error).message}</Alert>}
                {sent && <Alert severity="success">{t('timeQuality.sent')}</Alert>}
                <Button variant="contained" disabled={send.isPending || message.trim() === ''} onClick={() => send.mutate(message.trim())}>
                  {t('timeQuality.send')}
                </Button>
              </Stack>
            )}
          </Paper>

          <Paper sx={{ p: 2.5 }}>
            <Typography variant="h6" sx={{ mb: 1 }}>{t('timeQuality.earlier')}</Typography>
            {data.messages.length === 0 ? (
              <Typography variant="body2" color="text.secondary">{t('timeQuality.noMessages')}</Typography>
            ) : (
              <Stack sx={{ gap: 1.5 }}>
                {data.messages.map((m) => (
                  <Box key={m.sentAt + m.title}>
                    <Typography variant="caption" color="text.secondary">
                      {formatDateTime(m.sentAt)} · {m.read ? t('timeQuality.read') : t('timeQuality.unread')}
                    </Typography>
                    <Typography variant="body2">{m.body}</Typography>
                  </Box>
                ))}
              </Stack>
            )}
          </Paper>
        </Stack>
      </Stack>
    </Box>
  );
}
