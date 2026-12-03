import { PersonName } from '../../../components/PersonName';
import { AccessTimeOutlined } from '@mui/icons-material';
import { Avatar, Box, Stack, Typography } from '@mui/material';

import { config } from '../../../config';
import { useTimeEntrySummaryQuery } from '../../timeEntries/useTimeEntries';
import { useFormatRelative } from '../../../i18n/useFormatRelative';
import { useT } from '../../../i18n/useI18n';
import { paths } from '../../../routes/paths';
import { formatTimeOfDay, initialsOf, companyDayBounds, splitMinutes } from '../../../utils/formatting';
import { useActiveEmployeesCount, useOpenTimeEntries } from '../dashboardData';
import type { DashboardWidgetProps } from '../widgetTypes';
import { WidgetShell } from './WidgetShell';
import { Ring } from './widgetCharts';
import { EmptyNote, InsetList, InsetRow, MoreLink, Pill } from './widgetUi';

const SHOWN = 8;

/** Minutes a shift that has not ended has run so far, less its break. Never negative. */
function runningMinutes(entry: { startedAt: string; breakMinutes: number }, now: number): number {
  return Math.max(0, Math.floor((now - new Date(entry.startedAt).getTime()) / 60_000) - entry.breakMinutes);
}

function splitName(fullName: string): [string, string] {
  const [first, ...rest] = fullName.trim().split(/\s+/);
  return [first ?? '', rest.join(' ')];
}

/**
 * Who's actually clocked in right now, and today's totals — the same
 * `openOnly` query and polling interval the Work Time board itself uses, so
 * this reads as live rather than a stale morning snapshot.
 *
 * The hours are those of the shifts that started today: the finished ones (the server's summary, which leaves a
 * running shift out since it has no duration yet) plus how long each running one has run. A shift belongs to the day it
 * started, as in the summary, the book and the costs, so a night shift from yesterday is on the list but not in today's
 * hours; its running time is shown on a line of its own. Today is the company's day, from its own midnight to the next. Both queries poll together: if only the running
 * ones did, a clock-out would take its hours off the total until the page was loaded again.
 */
export function TodayAttendanceWidget({ instanceId: _instanceId, onRemove, onExpandWidth }: DashboardWidgetProps) {
  const t = useT();
  const formatRelative = useFormatRelative();
  const day = companyDayBounds();

  const openQuery = useOpenTimeEntries();
  // Who the ring is measured against: everyone who works here. The same query the key figures use, so one fetch.
  const activeQuery = useActiveEmployeesCount();
  const summaryQuery = useTimeEntrySummaryQuery({ from: day.from, to: day.to }, true, config.workTimeRefreshMs);

  const isLoading = openQuery.isLoading || summaryQuery.isLoading;
  const error = openQuery.error ?? summaryQuery.error;

  const running = openQuery.data?.items ?? [];
  const onSiteNow = openQuery.data?.totalCount ?? 0;
  const entries = [...running].sort((a, b) => a.startedAt.localeCompare(b.startedAt)).slice(0, SHOWN);

  // The moment of the last poll. Reading it also redraws the widget on every poll, even when the same people are still
  // clocked in, so the running time keeps moving.
  const now = openQuery.dataUpdatedAt || Date.now();
  const startedToday = running.filter((entry) => Date.parse(entry.startedAt) >= Date.parse(day.from));
  const minutesOf = (entries: typeof running) => entries.reduce((sum, entry) => sum + runningMinutes(entry, now), 0);
  const totalToday = splitMinutes((summaryQuery.data?.totalMinutes ?? 0) + minutesOf(startedToday));
  // Running since an earlier day: not in today's hours, so said beside them rather than left out in silence.
  const earlier = running.filter((entry) => !startedToday.includes(entry));
  const earlierTime = splitMinutes(minutesOf(earlier));
  const pendingCount = summaryQuery.data?.pendingCount ?? 0;

  return (
    <WidgetShell title={t('dashboard.widget.TodayAttendance')} isLoading={isLoading} error={error} onRemove={onRemove} onExpandWidth={onExpandWidth}>
      <Stack spacing={1.5} sx={{ flex: 1, minHeight: 0 }}>
        <Stack direction="row" sx={{ alignItems: 'center', gap: 2, flexWrap: 'wrap', flexShrink: 0 }}>
          <Ring
            value={onSiteNow}
            total={Math.max(activeQuery.data ?? 0, onSiteNow)}
            center={onSiteNow}
            caption={t('dashboard.todayAttendance.ofActive', { count: Math.max(activeQuery.data ?? 0, onSiteNow) })}
          />
          <Stack sx={{ gap: 1, alignItems: 'flex-start' }}>
            <Pill tone="accent" sx={{ fontSize: '0.85rem', px: 1.5, py: 0.25 }}>
              {t('dashboard.todayAttendance.onSiteNow', { count: onSiteNow })}
            </Pill>
            <Pill sx={{ fontSize: '0.85rem', px: 1.5, py: 0.25 }}>
              {t('dashboard.todayAttendance.hoursToday', { hours: totalToday.hours, minutes: totalToday.minutes })}
            </Pill>
            {earlier.length > 0 && (
              <Typography variant="caption" color="text.secondary">
                {t('dashboard.todayAttendance.earlier', { count: earlier.length, hours: earlierTime.hours, minutes: earlierTime.minutes })}
              </Typography>
            )}
            {pendingCount > 0 && (
              <Pill tone="warn" sx={{ fontSize: '0.85rem', px: 1.5, py: 0.25 }}>
                {t('dashboard.todayAttendance.pending', { count: pendingCount })}
              </Pill>
            )}
          </Stack>
        </Stack>

        {entries.length === 0 ? (
          <EmptyNote>{t('dashboard.todayAttendance.empty')}</EmptyNote>
        ) : (
          <Box sx={{ flex: 1, minHeight: 0, overflow: 'auto' }}>
            <InsetList>
              {entries.map((entry) => (
                <InsetRow
                  key={entry.id}
                  leading={
                    <Avatar sx={{ width: 32, height: 32, fontSize: 13, bgcolor: 'primary.main' }}>
                      {initialsOf(...splitName(entry.employeeName))}
                    </Avatar>
                  }
                  primary={<PersonName id={entry.employeeId} name={entry.employeeName} isContractor={entry.employeeIsContractor} />}
                  secondary={`${entry.projectName ?? '—'} · ${formatTimeOfDay(entry.startedAt)} (${formatRelative(entry.startedAt)})`}
                  action={<AccessTimeOutlined fontSize="small" sx={{ color: 'text.disabled', flexShrink: 0 }} />}
                />
              ))}
            </InsetList>
          </Box>
        )}

        <MoreLink to={paths.timeEntries}>{t('common.viewAll')}</MoreLink>
      </Stack>
    </WidgetShell>
  );
}
