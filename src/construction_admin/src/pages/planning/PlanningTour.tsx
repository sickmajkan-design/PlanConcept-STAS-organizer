import { useCallback, useMemo } from 'react';

import { GuidedTour } from '../../components/GuidedTour';
import type { MessageKey } from '../../i18n/en';
import { useT } from '../../i18n/useI18n';

export type TourView = 'day' | 'timeline' | 'need' | 'list';

interface TourStep {
  view: TourView;
  /** CSS selector of the part of the page to light up. Without one the card sits in the middle. */
  target?: string;
  key: string;
}

export const TOUR_STEPS: TourStep[] = [
  { view: 'timeline', key: 'welcome' },
  { view: 'timeline', target: '[data-tour="tabs"]', key: 'tabs' },
  { view: 'timeline', target: '[data-tour="controls"]', key: 'controls' },
  { view: 'timeline', target: '[data-tour="summary"]', key: 'summary' },
  { view: 'timeline', target: '[data-tour="timeline"]', key: 'timeline' },
  { view: 'timeline', target: '[data-tour="timeline"] tbody tr:first-child button', key: 'bar' },
  { view: 'timeline', target: '[data-tour="site-tray"]', key: 'dragTimeline' },
  { view: 'need', target: '[data-tour="need-table"]', key: 'need' },
  { view: 'need', target: '[data-tour="need-table"] tbody tr:first-child td:first-child button:last-of-type', key: 'editNeeds' },
  { view: 'need', target: '[data-tour="skills"]', key: 'skills' },
  { view: 'need', target: '[data-tour="banner"]', key: 'cover' },
  { view: 'day', target: '[data-tour="day-sites"]', key: 'day' },
  { view: 'day', target: '[data-tour="day-sites"]', key: 'dragDay' },
  { view: 'list', target: '[data-tour="list"]', key: 'list' },
  { view: 'timeline', key: 'done' },
];

/** The guided walk through the schedule; it switches views as it goes. */
export function PlanningTour({
  open,
  onClose,
  setView,
}: {
  open: boolean;
  onClose: () => void;
  setView: (view: TourView) => void;
}) {
  const t = useT();
  const steps = useMemo(
    () =>
      TOUR_STEPS.map((step) => ({
        target: step.target,
        title: t(`planning.tour.${step.key}.title` as MessageKey),
        body: t(`planning.tour.${step.key}.body` as MessageKey),
      })),
    [t],
  );
  const onStep = useCallback((index: number) => setView(TOUR_STEPS[index].view), [setView]);

  return <GuidedTour open={open} onClose={onClose} steps={steps} label={t('planning.tour.button')} onStep={onStep} />;
}
