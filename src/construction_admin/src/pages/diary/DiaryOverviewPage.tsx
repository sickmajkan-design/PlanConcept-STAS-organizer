import {
  Box,
  Card,
  CircularProgress,
  Link,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Typography,
} from '@mui/material';
import { Link as RouterLink } from 'react-router-dom';

import type { DiaryCellState } from '../../api/siteDiary';
import { ErrorState } from '../../components/ErrorState';
import { PageHeader } from '../../components/PageHeader';
import { useDiaryOverviewQuery } from '../../features/siteDiary/useSiteDiary';
import { useT } from '../../i18n/useI18n';
import { paths } from '../../routes/paths';

const COLORS: Record<DiaryCellState, string> = {
  Locked: 'success.main',
  Draft: 'warning.main',
  Missing: 'error.main',
  NoWork: 'text.disabled',
};

/** On a phone the seven days are dots, so that today fits beside the site's name. */
function Dot({ state }: { state: DiaryCellState }) {
  const hollow = state === 'NoWork';
  return (
    <Box
      component="span"
      sx={{ display: { xs: 'inline-block', md: 'none' }, width: 12, height: 12, borderRadius: '50%', border: 2, borderColor: COLORS[state], bgcolor: hollow ? 'transparent' : COLORS[state] }}
    />
  );
}

/** `17.06.` */
const shortDate = (date: string) => `${date.slice(8)}.${date.slice(5, 7)}.`;

export function DiaryOverviewPage() {
  const t = useT();
  const { data, isLoading, isError, error, refetch } = useDiaryOverviewQuery();

  if (isError) return <ErrorState error={error} onRetry={() => void refetch()} />;

  const last = data ? data.days.length - 1 : 0;
  const openToday = data?.sites.filter((s) => s.days[last] === 'Missing' || s.days[last] === 'Draft').length ?? 0;
  const missing = data?.sites.reduce((n, s) => n + s.days.slice(0, last).filter((d) => d === 'Missing').length, 0) ?? 0;

  return (
    <Box>
      <PageHeader
        title={t('diary.overviewTitle')}
        description={data ? t('diary.overviewSummary', { open: openToday, missing }) : undefined}
      />
      {isLoading && <CircularProgress sx={{ display: 'block', mx: 'auto', my: 6 }} />}
      {data && data.sites.length === 0 && <Typography color="text.secondary">{t('diary.overviewEmpty')}</Typography>}
      {data && data.sites.length > 0 && (
        <Card>
          <TableContainer>
            <Table size="small" sx={{ '& .MuiTableCell-root': { px: { xs: 0.25, md: 2 } }, '& tr > :first-of-type': { pl: { xs: 1.5, md: 2 } } }}>
              <TableHead>
                <TableRow>
                  <TableCell>{t('diary.site')}</TableCell>
                  {data.days.map((day) => (
                    <TableCell key={day} align="center">
                      <Box component="span" sx={{ display: { xs: 'none', md: 'inline' } }}>
                        {shortDate(day)}
                      </Box>
                      <Box component="span" sx={{ display: { md: 'none' } }}>{`${day.slice(8)}.`}</Box>
                    </TableCell>
                  ))}
                </TableRow>
              </TableHead>
              <TableBody>
                {data.sites.map((site) => (
                  <TableRow key={site.projectId} hover>
                    <TableCell component="th" scope="row">
                      <Link component={RouterLink} to={paths.diary(site.projectId)}>
                        {site.projectName}
                      </Link>
                    </TableCell>
                    {site.days.map((state, i) => (
                      <TableCell key={data.days[i]} align="center">
                        <Link
                          component={RouterLink}
                          to={`${paths.diary(site.projectId)}?date=${data.days[i]}`}
                          underline="hover"
                          aria-label={`${site.projectName}, ${shortDate(data.days[i] ?? '')}: ${t(`diary.state.${state}`)}`}
                          sx={{ display: 'inline-block', minWidth: 30, py: { xs: 1.5, md: 0 }, color: COLORS[state], fontWeight: 600, fontSize: 13, whiteSpace: 'nowrap' }}
                        >
                          <Dot state={state} />
                          <Box component="span" sx={{ display: { xs: 'none', md: 'inline' } }}>
                            {t(`diary.state.${state}`)}
                          </Box>
                        </Link>
                      </TableCell>
                    ))}
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </TableContainer>
          <Stack direction="row" useFlexGap sx={{ display: { md: 'none' }, flexWrap: 'wrap', gap: 2, p: 1.5 }}>
            {(Object.keys(COLORS) as DiaryCellState[]).map((state) => (
              <Stack key={state} direction="row" spacing={0.75} sx={{ alignItems: 'center' }}>
                <Dot state={state} />
                <Typography variant="caption">{t(`diary.state.${state}`)}</Typography>
              </Stack>
            ))}
          </Stack>
        </Card>
      )}
    </Box>
  );
}
