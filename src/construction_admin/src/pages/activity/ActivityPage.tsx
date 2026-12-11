import {
  Alert,
  Box,
  Button,
  Chip,
  MenuItem,
  Paper,
  Stack,
  Tab,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Tabs,
  TextField,
  Typography,
  useMediaQuery,
  useTheme,
} from '@mui/material';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useState, type ReactNode } from 'react';

import { activityApi, type ActivityEvent } from '../../api/activity';
import { ErrorState } from '../../components/ErrorState';
import { PageHeader } from '../../components/PageHeader';
import { useEnumLabel } from '../../i18n/enumLabels';
import { translateServerMessage } from '../../i18n/serverMessages.sr';
import { useI18n } from '../../i18n/useI18n';
import { companyDayBounds, formatDateTime, todayCompany } from '../../utils/formatting';
import { companyDateOf } from '../../utils/companyTime';
import { deniedLabel } from './deniedLabel';

const ROLES = ['SuperAdmin', 'Admin', 'ProjectManager', 'Foreman', 'Worker', 'Customer'];
const DAY_MS = 24 * 60 * 60 * 1000;

type View = 'people' | 'log' | 'denied';
type Period = '1' | '7' | '30' | 'custom';

interface Column<T> {
  label: string;
  render: (row: T) => ReactNode;
}

/** A table on a wide screen, one card per row on a phone. */
function Rows<T>({ rows, columns, rowKey, empty }: { rows: T[]; columns: Column<T>[]; rowKey: (row: T, i: number) => string; empty: string }) {
  const theme = useTheme();
  const phone = useMediaQuery(theme.breakpoints.down('md'));

  if (rows.length === 0) {
    return (
      <Paper sx={{ p: 3 }}>
        <Typography color="text.secondary" sx={{ textAlign: 'center' }}>{empty}</Typography>
      </Paper>
    );
  }

  if (phone) {
    return (
      <Stack spacing={1}>
        {rows.map((row, i) => (
          <Paper key={rowKey(row, i)} sx={{ p: 2 }}>
            {columns.map((column) => (
              <Stack key={column.label} direction="row" sx={{ justifyContent: 'space-between', gap: 2, py: 0.25, alignItems: 'center' }}>
                <Typography variant="caption" color="text.secondary">{column.label}</Typography>
                <Box sx={{ typography: 'body2', textAlign: 'right', minWidth: 0, overflowWrap: 'anywhere' }}>{column.render(row)}</Box>
              </Stack>
            ))}
          </Paper>
        ))}
      </Stack>
    );
  }

  return (
    <TableContainer component={Paper}>
      <Table size="small">
        <TableHead>
          <TableRow>
            {columns.map((column) => <TableCell key={column.label}>{column.label}</TableCell>)}
          </TableRow>
        </TableHead>
        <TableBody>
          {rows.map((row, i) => (
            <TableRow key={rowKey(row, i)}>
              {columns.map((column) => <TableCell key={column.label} sx={{ py: 1.25 }}>{column.render(row)}</TableCell>)}
            </TableRow>
          ))}
        </TableBody>
      </Table>
    </TableContainer>
  );
}

/**
 * Who did what, who signed in and what the system refused. SuperAdmin only; read-only, and it never restricts
 * anybody by itself.
 */
export function ActivityPage() {
  const { t, locale } = useI18n();
  const enumLabel = useEnumLabel();
  const [view, setView] = useState<View>('people');
  const [role, setRole] = useState('');
  const [period, setPeriod] = useState<Period>('7');
  const [fromDay, setFromDay] = useState(() => todayCompany());
  const [toDay, setToDay] = useState(() => todayCompany());
  const [person, setPerson] = useState<{ id: string; name: string } | null>(null);

  // Whole company days, today included.
  const today = todayCompany();
  const first = period === 'custom' ? fromDay : companyDateOf(Date.parse(companyDayBounds(today).from) - (Number(period) - 1) * DAY_MS + DAY_MS / 2);
  const last = period === 'custom' ? toDay : today;
  const valid = !!first && !!last && first <= last;
  const params = valid
    ? { from: companyDayBounds(first).from, to: companyDayBounds(last).to, role: role || undefined, userId: person?.id }
    : null;

  const query = useQuery({
    queryKey: ['activity', params],
    queryFn: () => activityApi.get(params!),
    enabled: !!params,
    placeholderData: keepPreviousData,
    refetchInterval: 60_000,
  });
  const data = query.data;

  const choose = (next: { id: string; name: string }, to: View) => {
    setPerson(next);
    setView(to);
  };

  // The server writes the reason in English; older records have none.
  const reasonText = (reason: string | null): string =>
    reason ? ((locale === 'sr' && translateServerMessage(reason)) || reason) : t('activity.noReason');

  const what = (event: ActivityEvent): string => {
    if (event.kind === 'Login') return event.client === 'app' ? t('presence.clientApp') : t('presence.clientWeb');
    if (event.kind === 'Denied') return `${deniedLabel(t, event.method ?? '', event.route ?? '')}. ${reasonText(event.reason)}`;
    if (event.kind === 'Export') return `${enumLabel('auditAction', 'Exported')}: ${event.subject ?? ''}`;

    const parts = [enumLabel('auditEntity', event.entity)];
    if (event.subject) parts.push(event.subject);
    const text = `${enumLabel('auditAction', event.action)}: ${parts.join(' · ')}`;
    return event.fields?.length ? `${text} (${event.fields.join(', ')})` : text;
  };

  const kindChip = (kind: ActivityEvent['kind']) => (
    <Chip size="small" color={kind === 'Denied' ? 'error' : 'default'} label={t(`activity.kind.${kind}`)} />
  );

  const stats = [
    [t('activity.stat.people'), data?.activePeople],
    [t('activity.stat.changes'), data?.changes],
    [t('activity.stat.logins'), data ? `${data.logins} / ${data.failedLogins}` : undefined],
    [t('activity.stat.denied'), data?.denied],
  ] as const;

  return (
    <Box>
      <PageHeader title={t('activity.title')} description={t('activity.description')} />

      <Stack direction="row" sx={{ gap: 2, mb: 2, flexWrap: 'wrap', alignItems: 'center' }}>
        <TextField select size="small" label={t('activity.role')} value={role}
          onChange={(event) => { setRole(event.target.value); setPerson(null); }}
          sx={{ minWidth: 180, flex: { xs: '1 1 calc(50% - 8px)', sm: '0 1 auto' } }}
          slotProps={{ select: { displayEmpty: true }, inputLabel: { shrink: true } }}>
          <MenuItem value="">{t('activity.allRoles')}</MenuItem>
          {ROLES.map((value) => <MenuItem key={value} value={value}>{enumLabel('role', value)}</MenuItem>)}
        </TextField>
        <TextField select size="small" label={t('presence.period')} value={period}
          onChange={(event) => setPeriod(event.target.value as Period)}
          sx={{ minWidth: 180, flex: { xs: '1 1 calc(50% - 8px)', sm: '0 1 auto' } }}>
          <MenuItem value="1">{t('activity.today')}</MenuItem>
          <MenuItem value="7">{t('presence.lastDays', { count: 7 })}</MenuItem>
          <MenuItem value="30">{t('presence.lastDays', { count: 30 })}</MenuItem>
          <MenuItem value="custom">{t('activity.customDates')}</MenuItem>
        </TextField>
        {period === 'custom' && (
          <>
            <TextField type="date" size="small" label={t('audit.from')} value={fromDay} onChange={(event) => setFromDay(event.target.value)} slotProps={{ inputLabel: { shrink: true } }} />
            <TextField type="date" size="small" label={t('audit.to')} value={toDay} error={!valid} onChange={(event) => setToDay(event.target.value)} slotProps={{ inputLabel: { shrink: true } }} />
          </>
        )}
        {person && <Chip color="primary" label={person.name} onDelete={() => setPerson(null)} />}
      </Stack>

      {query.isError ? (
        <ErrorState error={query.error} onRetry={() => void query.refetch()} />
      ) : (
        <Stack spacing={2}>
          {data?.alerts.map((alert) => (
            <Alert key={alert.userId} severity="warning"
              action={<Button color="inherit" onClick={() => choose({ id: alert.userId, name: alert.name }, 'denied')}>{t('activity.alert.show')}</Button>}
              sx={{ flexWrap: 'wrap', '& .MuiAlert-action': { alignItems: 'center' } }}>
              <Typography sx={{ fontWeight: 700 }}>{t('activity.alert.title', { count: alert.count })}</Typography>
              <Typography variant="body2">
                {t('activity.alert.text', { name: alert.name, role: enumLabel('role', alert.role), from: formatDateTime(alert.from), to: formatDateTime(alert.to) })}
              </Typography>
            </Alert>
          ))}

          <Box sx={{ display: 'grid', gridTemplateColumns: { xs: 'repeat(2, minmax(0, 1fr))', md: 'repeat(4, minmax(0, 1fr))' }, gap: 1.5 }}>
            {stats.map(([label, value]) => (
              <Paper key={label} sx={{ p: 2 }}>
                <Typography variant="caption" color="text.secondary">{label}</Typography>
                <Typography variant="h5">{value ?? '—'}</Typography>
              </Paper>
            ))}
          </Box>

          <Tabs value={view} onChange={(_, next: View) => setView(next)} variant="scrollable" allowScrollButtonsMobile>
            <Tab value="people" label={t('activity.tab.people')} />
            <Tab value="log" label={t('activity.tab.log')} />
            <Tab value="denied" label={t('activity.tab.denied')} />
          </Tabs>

          {view === 'people' && (
            <Rows
              rows={data?.people ?? []}
              rowKey={(row) => row.userId}
              empty={query.isLoading ? t('common.loading') : t('activity.empty')}
              columns={[
                { label: t('presence.user'), render: (r) => <><Typography variant="body2" sx={{ fontWeight: 600 }}>{r.name}</Typography><Typography variant="caption" color="text.secondary">{r.email}</Typography></> },
                { label: t('presence.role'), render: (r) => enumLabel('role', r.role) },
                { label: t('activity.lastLogin'), render: (r) => (r.lastLoginAt ? formatDateTime(r.lastLoginAt) : '—') },
                { label: t('activity.stat.changes'), render: (r) => r.changes },
                { label: t('activity.denied'), render: (r) => <Chip size="small" color={r.denied >= 5 ? 'error' : 'default'} label={r.denied} /> },
                { label: '', render: (r) => <Button variant="outlined" size="small" onClick={() => choose({ id: r.userId, name: r.name }, 'log')}>{t('activity.tab.log')}</Button> },
              ]}
            />
          )}

          {view === 'log' && (
            <>
              <Rows
                rows={data?.log ?? []}
                rowKey={(row, i) => `${row.occurredAt}-${row.userId}-${i}`}
                empty={query.isLoading ? t('common.loading') : t('activity.empty')}
                columns={[
                  { label: t('audit.occurredAt'), render: (r) => formatDateTime(r.occurredAt) },
                  { label: t('presence.user'), render: (r) => <Typography variant="body2" sx={{ fontWeight: 600 }}>{r.name}</Typography> },
                  { label: t('activity.kindColumn'), render: (r) => kindChip(r.kind) },
                  { label: t('activity.what'), render: what },
                ]}
              />
              {data?.logTruncated && <Typography variant="body2" color="text.secondary">{t('activity.truncated')}</Typography>}
            </>
          )}

          {view === 'denied' && (
            <Rows
              rows={data?.deniedRequests ?? []}
              rowKey={(row) => `${row.userId}-${row.method}-${row.route}-${row.reason}`}
              empty={query.isLoading ? t('common.loading') : t('activity.noDenied')}
              columns={[
                { label: t('activity.lastTime'), render: (r) => formatDateTime(r.lastAt) },
                { label: t('presence.user'), render: (r) => <Typography variant="body2" sx={{ fontWeight: 600 }}>{r.name}</Typography> },
                { label: t('presence.role'), render: (r) => enumLabel('role', r.role) },
                { label: t('activity.attempted'), render: (r) => <Typography variant="body2" title={`${r.method} ${r.route}`}>{deniedLabel(t, r.method, r.route)}</Typography> },
                { label: t('activity.reason'), render: (r) => <Typography variant="body2">{reasonText(r.reason)}</Typography> },
                { label: t('activity.times'), render: (r) => `${r.count} ×` },
              ]}
            />
          )}

          <Typography variant="body2" color="text.secondary">{t('activity.footnote')}</Typography>
        </Stack>
      )}
    </Box>
  );
}
