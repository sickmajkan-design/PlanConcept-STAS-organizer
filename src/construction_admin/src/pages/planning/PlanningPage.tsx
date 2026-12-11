import { AssignmentTurnedInOutlined, CheckCircleOutlineOutlined, CloseOutlined, EuroOutlined, ExpandMoreOutlined, GridViewOutlined, ListOutlined, PersonSearchOutlined, TimelineOutlined } from '@mui/icons-material';
import { Alert, Box, Button, ButtonBase, Chip, CircularProgress, Collapse, IconButton, Paper, Snackbar, Stack, TextField, ToggleButton, ToggleButtonGroup, Tooltip, Typography } from '@mui/material';
import { ChevronLeftOutlined, ChevronRightOutlined } from '@mui/icons-material';
import { useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';

import { toApiError } from '../../api/apiError';
import { exportsApi } from '../../api/exports';
import { canSeeLabourCost } from '../../auth/authHelpers';
import { useAuth } from '../../auth/useAuth';
import { ErrorState } from '../../components/ErrorState';
import { ExportButton } from '../../components/ExportButton';
import { MoreActionsMenu } from '../../components/MoreActionsMenu';
import { PageHeader } from '../../components/PageHeader';
import {
  addDays,
  awayItems,
  candidates,
  conflicts,
  freeCount,
  mondayOf,
  missing,
  unconfirmedCount,
  periodBounds,
  segmentsOf,
  diffDays,
  weekday,
  workdayIndexes,
  type AwayItem,
  type Conflict,
  type Plan,
  type RangeMode,
} from '../../features/planning/planningLogic';
import { awayKey, conflictKey, useHiddenAlerts } from '../../features/planning/useHiddenAlerts';
import { CAPACITY_WEEKS } from '../../features/planning/planner';
import { conflictText } from './conflictText';
import { PlannerView } from './PlannerView';
import { AttentionCard, type AttentionItem } from './AttentionCard';
import { equipmentOnDay, equipmentSummary, heldBy, type BoardAlert } from '../../features/planning/equipment';
import type { NameOrder } from '../../features/planning/planningLogic';
import { attendanceMap, isLate, isWrongPlace, type PersonAttendance } from '../../features/planning/attendance';
import { MAX_WINDOW_DAYS, usePlanningActions, usePlanningAttendance, usePlanningEquipmentOn, usePlanningQuery } from '../../features/planning/usePlanning';
import { useEnumLabel } from '../../i18n/enumLabels';
import { useI18n, useT } from '../../i18n/useI18n';
import { paths } from '../../routes/paths';
import { formatDate } from '../../utils/formatting';
import { CostView } from './CostView';
import { DayView } from './DayView';
import { ListView } from './ListView';
import { NeedView } from './NeedView';
import { HistoryDialog } from './HistoryDialog';
import { EquipmentDecisionDialog } from './EquipmentDecisionDialog';
import { MoveDialog } from './MoveDialog';
import { NeedsDialog, ReplaceDialog, SiteDialog, WorkerDialog, type PlanningActions } from './PlanningDialogs';
import { PlanningDndProvider, type DropTarget } from './planningDnd';
import { TimelineView } from './TimelineView';
import { PlanningTour } from './PlanningTour';
import { fetchWindow, shortDate, WEEKDAYS } from './planningUi';
import { companyNow } from '../../utils/companyTime';

type View = 'planner' | 'day' | 'timeline' | 'need' | 'list' | 'cost';

const VIEWS: readonly View[] = ['planner', 'day', 'timeline', 'need', 'list', 'cost'];

/** A view name read back from this browser's storage, or null when it is missing, unknown or not allowed for the account. */
function storedView(key: string, allowCost: boolean): View | null {
  try {
    const saved = window.localStorage.getItem(key);
    const found = VIEWS.find((v) => v === saved);

    return found && (found !== 'cost' || allowCost) ? found : null;
  } catch {
    return null;
  }
}

type Panel =
  | { kind: 'worker'; personId: string; from: string; to: string }
  | { kind: 'site'; projectId: string; from: string; to: string; position?: string }
  | { kind: 'move'; personId: string; target: DropTarget; from: string; to: string }
  | { kind: 'replace'; item: AwayItem }
  | { kind: 'needs'; projectId: string };

const todayCompany = (): string => {
  const d = companyNow();
  const pad = (n: number) => String(n).padStart(2, '0');
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
};

function rangeFor(mode: RangeMode, anchor: string, current: { from: string; to: string }): { from: string; to: string } {
  if (mode === 'W') return { from: mondayOf(anchor), to: addDays(mondayOf(anchor), 6) };
  if (mode === '2W') return { from: mondayOf(anchor), to: addDays(mondayOf(anchor), 13) };
  if (mode === 'M' || mode === 'Q') {
    const [from, to] = periodBounds(mode, anchor);
    return { from, to };
  }
  return current;
}

/**
 * Scheduling in one place: who is on which site over any stretch of days, where the sites are short
 * of people or of a skill, and who can stand in for somebody who is away.
 */
export function PlanningPage() {
  const { t, locale } = useI18n();
  const navigate = useNavigate();
  const today = useMemo(todayCompany, []);

  // "Who is on which site" is the question people come with, so the by-site view opens first, on a desk and on a
  // phone alike. A view picked by hand is remembered in this browser.
  const { user } = useAuth();
  const viewKey = `planning.view.${user?.id ?? ''}`;
  // A tab the person chose to open on always wins; without one the last tab used is opened, and the by-site view for a first visit.
  const startKey = `planning.startView.${user?.id ?? ''}`;
  const [startView, setStartViewState] = useState<View | null>(() => storedView(startKey, canSeeLabourCost(user)));
  const [view, setViewState] = useState<View>(() => storedView(startKey, canSeeLabourCost(user)) ?? storedView(viewKey, canSeeLabourCost(user)) ?? 'day');
  const setStartView = (next: View | null) => {
    setStartViewState(next);
    try {
      if (next) window.localStorage.setItem(startKey, next);
      else window.localStorage.removeItem(startKey);
    } catch {
      /* the choice simply is not remembered */
    }
  };
  const setView = (next: View) => {
    setViewState(next);
    try {
      window.localStorage.setItem(viewKey, next);
    } catch {
      /* the choice simply is not remembered */
    }
  };
  const nameKey = `planning.nameOrder.${user?.id ?? ''}`;
  const [nameOrder, setNameOrderState] = useState<NameOrder>(() => {
    try {
      return window.localStorage.getItem(nameKey) === 'last' ? 'last' : 'first';
    } catch {
      return 'first';
    }
  });
  const setNameOrder = (next: NameOrder) => {
    setNameOrderState(next);
    try {
      window.localStorage.setItem(nameKey, next);
    } catch {
      /* the choice simply is not remembered */
    }
  };
  const [focusDay, setFocusDay] = useState(today);
  const [mode, setMode] = useState<RangeMode>('M');
  const [range, setRange] = useState(() => rangeFor('M', today, { from: today, to: today }));
  const [panel, setPanel] = useState<Panel | null>(null);
  /** An equipment alert the planner clicked: the day view highlights what it concerns. */
  const [eqAlert, setEqAlert] = useState<BoardAlert | null>(null);
  /** Somebody whose equipment the planner is to decide about: just freed, or away. */
  const [equipmentFor, setEquipmentFor] = useState<string | null>(null);
  /** A move that frees somebody who holds equipment waits here for the decision about it; the move is made when it is given. */
  const [moveAsk, setMoveAsk] = useState<{ personId: string; from: string; proceed: () => Promise<void>; done: () => void } | null>(null);
  const [undo, setUndo] = useState<{ message: string; run: () => Promise<void> } | null>(null);
  const [problem, setProblem] = useState<string | null>(null);
  const tourKey = `planning.tour.seen.${user?.id ?? ''}`;
  const [tourOpen, setTourOpen] = useState(false);
  const [historyOpen, setHistoryOpen] = useState(false);
  const [offerTour, setOfferTour] = useState(() => {
    try {
      return window.localStorage.getItem(tourKey) !== '1';
    } catch {
      return false;
    }
  });

  const rememberTour = () => {
    setOfferTour(false);
    try {
      window.localStorage.setItem(tourKey, '1');
    } catch {
      /* the offer simply shows again next time */
    }
  };

  // The Planner looks eight weeks ahead of the week on screen for its capacity table.
  const plannerRange = { from: mondayOf(focusDay), to: addDays(mondayOf(focusDay), CAPACITY_WEEKS * 7 - 1) };
  const window_ = fetchWindow(view === 'planner' ? plannerRange : range, focusDay, today, MAX_WINDOW_DAYS);
  const { plan, error, isLoading, refetch } = usePlanningQuery(window_.from, window_.to, nameOrder);
  const mutations = usePlanningActions();

  const periodView = view === 'timeline' || view === 'need' || view === 'cost';

  /* ---- actions, each remembering how to be taken back ---- */
  const actions: PlanningActions | null = plan
    ? {
        assign: async (personId, projectId, from, to, options) => {
          const person = plan.people.find((p) => p.id === personId);
          const before = segmentsOf(plan, personId, from, to);

          const move = () => mutations.assign.mutateAsync({ employeeId: personId, projectId, from, to, onlyFreeDays: options?.onlyFree });

          // Freed from a site while holding equipment: ask what to do with it first, rather than leave it quietly with them.
          // Declining the question leaves everything as it was.
          if (projectId === null && heldBy(plan, personId).length > 0) {
            let moved = false;

            await new Promise<void>((resolve) =>
              setMoveAsk({
                personId,
                from,
                proceed: async () => {
                  await move();
                  moved = true;
                },
                done: resolve,
              }),
            );

            if (!moved) return;
          } else {
            await move();
          }

          const site = projectId ? plan.projectById.get(projectId)?.name : null;
          setUndo({
            message: site
              ? t('planning.msg.assigned', { name: person?.name ?? '', site, from: formatDate(from), to: formatDate(to) })
              : t('planning.msg.freed', { name: person?.name ?? '', from: formatDate(from), to: formatDate(to) }),
            run: async () => {
              await mutations.assign.mutateAsync({ employeeId: personId, projectId: null, from, to });
              for (const seg of before) {
                if (seg.projectId) {
                  await mutations.assign.mutateAsync({ employeeId: personId, projectId: seg.projectId, from: seg.from, to: seg.to });
                }
              }
            },
          });
        },
        swap: async (aId, bId, from, to) => {
          const a = plan.people.find((p) => p.id === aId);
          const b = plan.people.find((p) => p.id === bId);

          await mutations.swap.mutateAsync({ employeeAId: aId, employeeBId: bId, from, to });

          setUndo({
            message: t('planning.msg.swapped', { a: a?.name ?? '', b: b?.name ?? '', from: formatDate(from), to: formatDate(to) }),
            run: async () => {
              await mutations.swap.mutateAsync({ employeeAId: aId, employeeBId: bId, from, to });
            },
          });
        },
        saveNeeds: async (projectId, needs, requiredCertificates) => {
          const before = plan.projectById.get(projectId)?.needs ?? [];
          const beforeCertificates = plan.projectById.get(projectId)?.requiredCertificates ?? [];

          await mutations.setNeeds.mutateAsync({ projectId, needs, requiredCertificates });

          setUndo({
            message: t('planning.msg.needsSaved'),
            run: async () => {
              await mutations.setNeeds.mutateAsync({ projectId, needs: before, requiredCertificates: beforeCertificates });
            },
          });
        },
      }
    : null;

  const attemptQuiet = async (action: () => Promise<void>) => {
    try {
      await action();
    } catch (e) {
      setProblem(toApiError(e).message);
    }
  };

  const runUndo = async () => {
    if (!undo) return;
    const current = undo;
    setUndo(null);
    await attemptQuiet(current.run);
  };

  /* ---- controls ---- */
  const chooseMode = (next: RangeMode) => {
    const anchor = range.from <= today && range.to >= today ? today : range.from;
    setMode(next);
    setRange(rangeFor(next, anchor, range));
  };

  const step = (direction: 1 | -1) => {
    if (mode === 'M' || mode === 'Q') {
      const [from, to] = periodBounds(mode, direction === 1 ? addDays(range.to, 1) : addDays(range.from, -1));
      setRange({ from, to });
    } else {
      const length = diffDays(range.from, range.to) + 1;
      setRange({ from: addDays(range.from, direction * length), to: addDays(range.to, direction * length) });
    }
  };

  const rangeLabel = (): string => {
    if (mode === 'M') {
      return new Date(`${range.from}T00:00:00Z`).toLocaleDateString(locale === 'sr' ? 'sr-Latn' : 'en', { month: 'long', year: 'numeric', timeZone: 'UTC' });
    }
    if (mode === 'Q') {
      return t('planning.quarter', { n: Math.floor((Number(range.from.slice(5, 7)) - 1) / 3) + 1, year: range.from.slice(0, 4) });
    }
    return `${formatDate(range.from)} – ${formatDate(range.to)}`;
  };

  const dayIndex = plan ? plan.indexOf(focusDay) : -1;

  // Who held which equipment on the day shown: the plan carries only today's state.
  const shownDate = plan && view === 'day' && dayIndex >= 0 ? plan.date(dayIndex) : null;
  const equipmentOn = usePlanningEquipmentOn(shownDate).data;
  const dayPlan = useMemo(() => {
    if (!plan || !equipmentOn || !shownDate || equipmentOn.date !== shownDate) return plan;
    if (shownDate === plan.today) return plan;

    return { ...plan, equipment: equipmentOnDay(plan.equipment, equipmentOn, shownDate < plan.today) };
  }, [plan, equipmentOn, shownDate]);

  // Clock-in and position only mean something for today, so they are asked for only while today is on screen.
  const showAttendance = (view === 'day' || view === 'planner') && !!plan && dayIndex >= 0 && plan.date(dayIndex) === plan.today;
  const attendanceData = usePlanningAttendance(showAttendance).data;
  const attendance = useMemo(
    () => (showAttendance && plan ? attendanceMap(plan, attendanceData, dayIndex) : undefined),
    [showAttendance, plan, attendanceData, dayIndex],
  );

  // What goes on paper: the period on screen (as much of it as fits a page), or the week around the day shown.
  const exportRange = periodView
    ? { from: range.from, to: diffDays(range.from, range.to) + 1 > 62 ? addDays(range.from, 61) : range.to }
    : { from: mondayOf(focusDay), to: addDays(mondayOf(focusDay), 6) };

  // A foreman without the right to move people sees the same screen with nothing to press.
  const readOnly = !!plan && !plan.canEdit;

  const openWorker = (personId: string, from: string, to: string) => {
    if (!readOnly) setPanel({ kind: 'worker', personId, from, to });
  };
  const openSite = (projectId: string, from: string, to: string, position?: string) => {
    if (!readOnly) setPanel({ kind: 'site', projectId, from, to, position });
  };

  return (
    <Box>
      <PageHeader
        title={t('planning.title')}
        description={t('planning.description')}
        secondaryActions={
          <Stack direction="row" spacing={1} sx={{ alignItems: 'center' }}>
            <ExportButton onExport={(language) => exportsApi.schedule({ ...exportRange, language })} />
            <MoreActionsMenu
              label={t('nav.more')}
              actions={[
                { key: 'history', label: t('planning.history.button'), onClick: () => setHistoryOpen(true) },
                ...(readOnly
                  ? []
                  : [{ key: 'tour', label: t('planning.tour.button'), onClick: () => { rememberTour(); setTourOpen(true); } }]),
                ...(startView !== view
                  ? [{ key: 'start', label: t('planner.start.set', { view: t(`planning.tab.${view}Short`) }), onClick: () => setStartView(view) }]
                  : []),
                ...(startView ? [{ key: 'startClear', label: t('planner.start.clear'), onClick: () => setStartView(null) }] : []),
              ]}
            />
          </Stack>
        }
      />

      {plan && (readOnly || plan.isScoped) && (
        <Alert severity="info" sx={{ mb: 2 }}>
          {plan.scopeBranchName
            ? t(readOnly ? 'planning.readOnly.unit' : 'planning.scoped.unit', { unit: plan.scopeBranchName })
            : t('planning.readOnly.noUnit')}
        </Alert>
      )}

      {offerTour && !readOnly && (
        <Alert
          severity="info"
          sx={{ mb: 2 }}
          action={
            <Stack direction="row" spacing={1}>
              <Button color="inherit" size="small" onClick={rememberTour}>
                {t('planning.tour.dismiss')}
              </Button>
              <Button variant="contained" size="small" onClick={() => { rememberTour(); setTourOpen(true); }}>
                {t('planning.tour.start')}
              </Button>
            </Stack>
          }
        >
          {t('planning.tour.offer')}
        </Alert>
      )}

      {/* One short word and an icon per view, on one line, however narrow the window: the full name and what the view
          is for are in the tooltip and in the accessible name. A narrower window loses the words, never the buttons. */}
      <ToggleButtonGroup
        data-tour="tabs"
        exclusive
        size="small"
        value={view}
        onChange={(_, next: View | null) => next && setView(next)}
        sx={{ mb: 2, maxWidth: '100%', '& .MuiToggleButton-root': { textTransform: 'none', whiteSpace: 'nowrap', gap: 0.75, px: { xs: 1.25, md: 2 }, py: 0.75, fontWeight: 600 } }}
      >
        {(canSeeLabourCost(user) ? (['planner', 'day', 'timeline', 'need', 'cost', 'list'] as const) : (['planner', 'day', 'timeline', 'need', 'list'] as const)).map((v) => (
          <Tooltip key={v} title={`${t(`planning.tab.${v}`)}: ${t(`planning.tab.${v}Hint`)}`} enterDelay={400}>
            <ToggleButton value={v} aria-label={t(`planning.tab.${v}`)}>
              {VIEW_ICONS[v]}
              <Box component="span" sx={{ display: { xs: 'none', md: 'inline' } }}>
                {t(`planning.tab.${v}Short`)}
              </Box>
            </ToggleButton>
          </Tooltip>
        ))}
      </ToggleButtonGroup>

      <ToggleButtonGroup size="small" exclusive value={nameOrder} onChange={(_, next: NameOrder | null) => next && setNameOrder(next)} aria-label={t('planning.nameOrder')} sx={{ mb: 2, ml: { sm: 2 }, '& .MuiToggleButton-root': { textTransform: 'none', px: 1.5, py: 0.75 } }}>
        <ToggleButton value="first">{t('planning.nameOrder.first')}</ToggleButton>
        <ToggleButton value="last">{t('planning.nameOrder.last')}</ToggleButton>
      </ToggleButtonGroup>

      {plan && (
        <Box data-tour="banner">
          <AlertsBar
            plan={plan}
            today={today}
            until={[view === 'planner' ? plannerRange.to : range.to, focusDay, addDays(today, 30)].sort().reverse()[0]}
            onFind={readOnly ? undefined : (item) => setPanel({ kind: 'replace', item })}
            onOpen={readOnly ? undefined : (c) => openWorker(c.person.id, c.from, c.to)}
          />
        </Box>
      )}

      <Stack data-tour="controls" direction="row" spacing={1.5} useFlexGap sx={{ flexWrap: 'wrap', alignItems: 'center', justifyContent: 'space-between', my: 2 }}>
        {periodView ? (
          <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: 'wrap', alignItems: 'center' }}>
            <ToggleButtonGroup size="small" exclusive value={mode} onChange={(_, next: RangeMode | null) => next && chooseMode(next)} sx={{ maxWidth: '100%', '& .MuiToggleButton-root': { px: { xs: 0.75, sm: 1.5 } } }}>
              {(['W', '2W', 'M', 'Q', 'C'] as const).map((m) => (
                <ToggleButton key={m} value={m} sx={{ textTransform: 'none' }}>
                  {t(`planning.range.${m}`)}
                </ToggleButton>
              ))}
            </ToggleButtonGroup>
            <Button size="small" variant="outlined" color="inherit" onClick={() => step(-1)} aria-label={t('planning.prev')}>
              <ChevronLeftOutlined fontSize="small" />
            </Button>
            <Typography sx={{ fontWeight: 600, fontVariantNumeric: 'tabular-nums', textTransform: 'capitalize' }}>{rangeLabel()}</Typography>
            <Button size="small" variant="outlined" color="inherit" onClick={() => step(1)} aria-label={t('planning.next')}>
              <ChevronRightOutlined fontSize="small" />
            </Button>
            {mode === 'C' && (
              <>
                <TextField type="date" size="small" label={t('planning.from')} value={range.from} onChange={(e) => e.target.value && setRange({ from: e.target.value, to: e.target.value > range.to ? e.target.value : range.to })} slotProps={{ inputLabel: { shrink: true } }} />
                <TextField type="date" size="small" label={t('planning.to')} value={range.to} onChange={(e) => e.target.value && setRange({ from: e.target.value < range.from ? e.target.value : range.from, to: e.target.value })} slotProps={{ inputLabel: { shrink: true } }} />
              </>
            )}
            {view === 'need' && !readOnly && !plan?.isScoped && (
              <Button variant="contained" size="small" onClick={() => navigate(paths.projectNew)}>
                {t('planning.n.newProject')}
              </Button>
            )}
          </Stack>
        ) : (
          <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: 'wrap', alignItems: 'center' }}>
            <Button size="small" variant="outlined" color="inherit" onClick={() => setFocusDay(addDays(focusDay, -1))} aria-label={t('planning.prev')}>
              <ChevronLeftOutlined fontSize="small" />
            </Button>
            <Typography sx={{ fontWeight: 600, fontVariantNumeric: 'tabular-nums' }}>
              {WEEKDAYS[weekday(focusDay)]} {shortDate(focusDay)}
              {focusDay === today ? t('planning.todayTag') : ''}
            </Typography>
            <Button size="small" variant="outlined" color="inherit" onClick={() => setFocusDay(addDays(focusDay, 1))} aria-label={t('planning.next')}>
              <ChevronRightOutlined fontSize="small" />
            </Button>
            <Button size="small" variant="outlined" color="inherit" onClick={() => setFocusDay(today)}>
              {t('planning.today')}
            </Button>
            <TextField type="date" size="small" value={focusDay} onChange={(e) => e.target.value && setFocusDay(e.target.value)} slotProps={{ htmlInput: { 'aria-label': t('planning.pickDay') } }} />
          </Stack>
        )}

        {plan && (
          <Box data-tour="summary">
            <Summary plan={dayPlan ?? plan} view={view} day={dayIndex} range={range} />
          </Box>
        )}
        {plan && view === 'day' && dayIndex >= 0 && plan.isWork[dayIndex] && (
          <AttentionCard items={attentionItems(dayPlan ?? plan, dayIndex, attendance, t)} active={eqAlert} onPick={setEqAlert} />
        )}
      </Stack>

      {error && !plan && <ErrorState error={error} onRetry={() => void refetch()} />}
      {isLoading && !plan && (
        <Box sx={{ py: 8, display: 'flex', justifyContent: 'center' }}>
          <CircularProgress />
        </Box>
      )}

      {plan && actions && (
        <PlanningDndProvider
          plan={plan}
          enabled={!readOnly && (view === 'day' || view === 'timeline')}
          onDrop={(payload, target) => !readOnly && setPanel({ kind: 'move', personId: payload.personId, target, from: payload.from, to: payload.to })}
        >
          {view === 'planner' && dayIndex >= 0 && (
            <PlannerView
              plan={dayPlan ?? plan}
              day={dayIndex}
              focusDay={focusDay}
              setFocusDay={setFocusDay}
              readOnly={readOnly}
              attendance={attendance}
              openWorker={openWorker}
              openSite={openSite}
              onFind={(item) => setPanel({ kind: 'replace', item })}
              onPickAlert={(alert) => {
                setEqAlert(alert);
                setView('day');
              }}
            />
          )}
          {view === 'day' && dayIndex >= 0 && <DayView readOnly={readOnly} eqAlert={eqAlert} attendance={attendance} onDecideEquipment={setEquipmentFor} plan={dayPlan ?? plan} planned={equipmentOn?.planned} day={dayIndex} openWorker={openWorker} openSite={openSite} editNeeds={(id) => setPanel({ kind: 'needs', projectId: id })} />}
          {view === 'timeline' && <TimelineView readOnly={readOnly} plan={plan} range={range} openWorker={openWorker} openSite={openSite} editNeeds={(id) => setPanel({ kind: 'needs', projectId: id })} />}
          {view === 'cost' && canSeeLabourCost(user) && <CostView range={range} />}
          {view === 'need' && <NeedView readOnly={readOnly} plan={plan} range={range} openWorker={openWorker} openSite={openSite} editNeeds={(id) => setPanel({ kind: 'needs', projectId: id })} />}
          {view === 'list' && dayIndex >= 0 && (
            <ListView
              readOnly={readOnly}
              plan={plan}
              day={dayIndex}
              openWorker={openWorker}
              openSite={openSite}
              editNeeds={(id) => setPanel({ kind: 'needs', projectId: id })}
              setSite={(personId, projectId) => void attemptQuiet(() => actions.assign(personId, projectId, focusDay, focusDay))}
            />
          )}

          {panel?.kind === 'worker' && <WorkerDialog key={`${panel.personId}${panel.from}${panel.to}`} plan={plan} personId={panel.personId} from={panel.from} to={panel.to} actions={actions} onClose={() => setPanel(null)} />}
          {panel?.kind === 'site' && <SiteDialog key={`${panel.projectId}${panel.from}${panel.to}${panel.position ?? ''}`} plan={plan} projectId={panel.projectId} from={panel.from} to={panel.to} position={panel.position} actions={actions} onClose={() => setPanel(null)} />}
          {panel?.kind === 'move' && <MoveDialog key={`${panel.personId}${panel.from}${panel.to}${panel.target.kind}`} plan={plan} personId={panel.personId} target={panel.target} from={panel.from} to={panel.to} actions={actions} onClose={() => setPanel(null)} />}
          {moveAsk && (
            <EquipmentDecisionDialog
              key={`move-${moveAsk.personId}`}
              plan={plan}
              personId={moveAsk.personId}
              day={Math.max(0, plan.indexOf(moveAsk.from))}
              move={{ from: moveAsk.from, proceed: moveAsk.proceed }}
              onClose={() => {
                moveAsk.done();
                setMoveAsk(null);
              }}
            />
          )}
          {equipmentFor && <EquipmentDecisionDialog key={equipmentFor} plan={plan} personId={equipmentFor} day={Math.max(0, dayIndex)} onClose={() => setEquipmentFor(null)} />}
          {panel?.kind === 'replace' && <ReplaceDialog plan={plan} item={panel.item} actions={actions} onClose={() => setPanel(null)} />}
          {panel?.kind === 'needs' && <NeedsDialog key={panel.projectId} plan={plan} projectId={panel.projectId} actions={actions} onClose={() => setPanel(null)} />}
        </PlanningDndProvider>
      )}

      {historyOpen && <HistoryDialog onClose={() => setHistoryOpen(false)} />}
      <PlanningTour open={tourOpen} onClose={() => setTourOpen(false)} setView={setView} />

      <Snackbar
        open={!!undo}
        autoHideDuration={8000}
        onClose={(_, reason) => reason !== 'clickaway' && setUndo(null)}
        message={undo?.message}
        action={
          <Button color="inherit" size="small" onClick={() => void runUndo()}>
            {t('planning.undo')}
          </Button>
        }
      />
      <Snackbar open={!!problem} autoHideDuration={8000} onClose={() => setProblem(null)}>
        <Alert severity="error" onClose={() => setProblem(null)}>
          {problem}
        </Alert>
      </Snackbar>
    </Box>
  );
}

const VIEW_ICONS: Record<View, React.ReactElement> = {
  planner: <AssignmentTurnedInOutlined fontSize="small" />,
  day: <GridViewOutlined fontSize="small" />,
  timeline: <TimelineOutlined fontSize="small" />,
  need: <PersonSearchOutlined fontSize="small" />,
  cost: <EuroOutlined fontSize="small" />,
  list: <ListOutlined fontSize="small" />,
};

/** What needs a second look on the day shown, in the order the planner should see it; kinds with nothing to show are left out. */
function attentionItems(plan: Plan, day: number, attendance: Map<string, PersonAttendance> | undefined, t: ReturnType<typeof useT>): AttentionItem[] {
  const eq = equipmentSummary(plan, day);
  const att = attendance ? [...attendance.values()] : [];
  const unconfirmed = plan.date(day) >= plan.today ? unconfirmedCount(plan, day) : 0;
  const all: AttentionItem[] = [
    { key: 'late', label: t('planning.attn.late'), count: att.filter(isLate).length, tone: 'warning' },
    { key: 'wrong', label: t('planning.attn.wrong'), count: att.filter(isWrongPlace).length, tone: 'error' },
    { key: 'unconfirmed', label: t('planning.attn.unconfirmed'), count: unconfirmed, tone: 'warning' },
    { key: 'free', label: t('planning.attn.free'), count: eq.free, tone: 'warning' },
    { key: 'mismatch', label: t('planning.attn.mismatch'), count: eq.mismatch, tone: 'warning' },
    { key: 'short', label: t('planning.attn.short'), count: missing(plan, day), tone: 'error' },
    { key: 'idle', label: t('planning.attn.idle'), count: eq.idle, tone: 'warning' },
  ];

  return all.filter((item) => item.count > 0);
}

const wrapChip = { height: 'auto', '& .MuiChip-label': { whiteSpace: 'normal', py: 0.5 } } as const;

function Summary({
  plan,
  view,
  day,
  range,
}: {
  plan: Plan;
  view: View;
  day: number;
  range: { from: string; to: string };
}) {
  const t = useT();

  // The Planner shows its own figures.
  if (view === 'planner') return null;

  if (view === 'day' || view === 'list') {
    if (day < 0) return null;
    if (!plan.isWork[day]) return <Chip label={plan.holidayNames.get(plan.date(day)) ?? t('planning.pill.weekend')} />;

    const free = freeCount(plan, day);
    const away = plan.people.filter((p) => p.cells[day].away).length;
    const miss = missing(plan, day);

    return (
      <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: 'wrap' }}>
        <Chip label={t('planning.pill.assigned', { count: plan.people.length - free - away })} variant="outlined" />
        <Chip label={t('planning.pill.free', { count: free })} variant="outlined" />
        <Chip label={t('planning.pill.away', { count: away })} color={away ? 'warning' : 'default'} variant={away ? 'filled' : 'outlined'} />
        <Chip label={miss ? t('planning.pill.openSlots', { count: miss }) : t('planning.pill.allFilled')} color={miss ? 'error' : 'success'} />
      </Stack>
    );
  }

  const days = workdayIndexes(plan, plan.indexOf(range.from), plan.indexOf(range.to));
  let worst = 0;
  let worstDay = -1;
  for (const i of days) {
    const m = missing(plan, i);
    if (m > worst) {
      worst = m;
      worstDay = i;
    }
  }

  const idle = plan.people.filter((p) => days.length > 0 && days.every((i) => !p.cells[i].project)).length;
  const unfillable = [...new Map(plan.people.map((p) => [p.key, p.position])).entries()]
    .map(([key, position]) => [position, Math.max(0, ...days.map((i) => missing(plan, i, key) - freeCount(plan, i, key)))] as const)
    .filter(([, n]) => n > 0);

  return (
    <Stack direction="row" spacing={1} useFlexGap sx={{ flexWrap: 'wrap' }}>
      <Chip sx={wrapChip} color={worst ? 'error' : 'success'} label={worst ? t('planning.pill.worst', { count: worst, date: formatDate(plan.date(worstDay)) }) : t('planning.pill.noShortage')} />
      <Chip sx={wrapChip} color={idle ? 'warning' : 'default'} variant={idle ? 'filled' : 'outlined'} label={t('planning.pill.idle', { count: idle })} />
      {unfillable.length > 0 && <Chip sx={wrapChip} color="error" label={t('planning.pill.cannotFill', { list: unfillable.map(([p, n]) => `${p} ${n}`).join(', ') })} />}
    </Stack>
  );
}

/**
 * Everything that needs a second look, in one quiet line: a coloured dot and a count per kind. Opening it lists the
 * items; each can be dismissed, and a dismissal is remembered in this browser until the problem itself changes.
 */
function AlertsBar({
  plan,
  today,
  until,
  onFind,
  onOpen,
}: {
  plan: Plan;
  today: string;
  /** Conflicts are listed up to this day; the plan itself reaches further so those days can be filled in. */
  until: string;
  onFind?: (item: AwayItem) => void;
  onOpen?: (conflict: Conflict) => void;
}) {
  const t = useT();
  const enumLabel = useEnumLabel();
  const { user } = useAuth();
  const { hidden, hide, restore } = useHiddenAlerts(user?.id, today);
  const [open, setOpen] = useState(false);

  const from = Math.max(0, plan.indexOf(today));
  const allAway = awayItems(plan, from, Math.min(plan.days - 1, from + 30));
  const allFound = conflicts(plan, from, Math.min(plan.days - 1, plan.indexOf(until)));
  const away = allAway.filter((i) => !hidden.has(awayKey(i)));
  const found = allFound.filter((c) => !hidden.has(conflictKey(c)));
  const hiddenCount = allAway.length - away.length + allFound.length - found.length;
  const count = away.length + found.length;

  const text = (c: Conflict): string => conflictText(plan, c, t);

  const dot = (color: string) => <Box component="span" aria-hidden sx={{ width: 7, height: 7, borderRadius: '50%', bgcolor: color, flexShrink: 0 }} />;

  const dismiss = (key: string) => (
    <Tooltip title={t('planning.alerts.hide')}>
      <IconButton
        size="small"
        aria-label={t('planning.alerts.hide')}
        onClick={() => hide(key)}
        sx={{ opacity: 0.55, transition: 'opacity 150ms ease-out', '&:hover, &:focus-visible': { opacity: 1 } }}
      >
        <CloseOutlined sx={{ fontSize: 16 }} />
      </IconButton>
    </Tooltip>
  );

  const rowSx = (i: number) => ({ py: 0.25, borderTop: i ? 1 : 0, borderColor: 'divider', alignItems: 'center', justifyContent: 'space-between' });

  return (
    <Box sx={{ mt: 1.5 }} role="status">
      <Stack direction="row" spacing={1.5} useFlexGap sx={{ flexWrap: 'wrap', alignItems: 'center' }}>
        {count > 0 && (
          <ButtonBase
            onClick={() => setOpen(!open)}
            aria-expanded={open}
            sx={{
              gap: 1.25,
              px: 1.5,
              py: 0.5,
              borderRadius: 5,
              border: 1,
              borderColor: 'divider',
              fontSize: 13,
              color: 'text.secondary',
              transition: 'background-color 150ms ease-out',
              '&:hover': { bgcolor: 'action.hover' },
              '&:active': { transform: 'scale(0.98)' },
            }}
          >
            {found.length > 0 && (
              <Stack direction="row" spacing={0.75} sx={{ alignItems: 'center' }}>
                {dot('warning.main')}
                <span>{t('planning.conflict.title')}</span>
                <b>{found.length}</b>
              </Stack>
            )}
            {away.length > 0 && (
              <Stack direction="row" spacing={0.75} sx={{ alignItems: 'center' }}>
                {dot('info.main')}
                <span>{t('planning.replace.title')}</span>
                <b>{away.length}</b>
              </Stack>
            )}
            <ExpandMoreOutlined sx={{ fontSize: 18, transform: open ? 'rotate(180deg)' : 'none', transition: 'transform 200ms ease-out', '@media (prefers-reduced-motion: reduce)': { transition: 'none' } }} />
          </ButtonBase>
        )}
        {allAway.length === 0 && (
          <Typography variant="caption" color="text.secondary" sx={{ display: 'inline-flex', alignItems: 'center', gap: 0.5 }}>
            <CheckCircleOutlineOutlined sx={{ fontSize: 15, color: 'success.main' }} />
            {t('planning.replace.allCovered')}
          </Typography>
        )}
        {hiddenCount > 0 && (
          <Button size="small" color="inherit" onClick={restore} sx={{ color: 'text.secondary', fontWeight: 500 }}>
            {t('planning.alerts.restore', { count: hiddenCount })}
          </Button>
        )}
      </Stack>

      <Collapse in={open && count > 0} unmountOnExit>
        <Paper variant="outlined" sx={{ borderRadius: 2.5, px: 1.5, py: 0.75, mt: 1 }}>
          {found.map((c, i) => (
            <Stack key={conflictKey(c)} direction="row" spacing={1} useFlexGap sx={rowSx(i)}>
              <Stack direction="row" spacing={1} sx={{ alignItems: 'center', minWidth: 0 }}>
                {dot('warning.main')}
                <Typography variant="body2">{text(c)}</Typography>
              </Stack>
              <Stack direction="row" spacing={0.5} sx={{ alignItems: 'center' }}>
                {onOpen && (
                  <Button size="small" onClick={() => onOpen(c)}>
                    {t('planning.conflict.open')}
                  </Button>
                )}
                {dismiss(conflictKey(c))}
              </Stack>
            </Stack>
          ))}
          {away.map((item, i) => (
            <Stack key={awayKey(item)} direction="row" spacing={1} useFlexGap sx={rowSx(found.length + i)}>
              <Stack direction="row" spacing={1} sx={{ alignItems: 'center', minWidth: 0 }}>
                {dot('info.main')}
                <Typography variant="body2">
                  <b>{item.person.name}</b>{' '}
                  <Typography component="span" variant="caption" color="text.secondary">
                    {item.person.position} · {plan.projectById.get(item.projectId)?.name} · {enumLabel('absenceType', item.type)} {formatDate(item.from)} – {formatDate(item.to)}
                  </Typography>
                </Typography>
              </Stack>
              <Stack direction="row" spacing={0.5} sx={{ alignItems: 'center' }}>
                <SuggestionCount plan={plan} item={item} />
                {onFind && (
                  <Button size="small" variant="outlined" onClick={() => onFind(item)}>
                    {t('planning.replace.find')}
                  </Button>
                )}
                {dismiss(awayKey(item))}
              </Stack>
            </Stack>
          ))}
        </Paper>
      </Collapse>
    </Box>
  );
}


function SuggestionCount({ plan, item }: { plan: Plan; item: AwayItem }) {
  const t = useT();
  const good = candidates(plan, item.person.id, item.projectId, item.days).filter((c) => c.tier <= 3).length;

  return good > 0 ? (
    <Chip size="small" color="success" label={t('planning.replace.suggestions', { count: good })} />
  ) : (
    <Chip size="small" color="error" label={t('planning.replace.none')} />
  );
}
