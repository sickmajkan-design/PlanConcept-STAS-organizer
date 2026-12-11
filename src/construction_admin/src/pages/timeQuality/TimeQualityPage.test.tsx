/**
 * @vitest-environment jsdom
 */
import { screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

import { installFakeNetwork, renderScreen, signedIn } from '../../test/renderScreen';
import { percent, TimeQualityPage } from './TimeQualityPage';

const counts = (over: object = {}) => ({
  finished: 0, running: 0, autoClosed: 0, endWithoutLocation: 0, endWithLocation: 0, endInside: 0, endOutside: 0,
  long: 0, short: 0, viaWeb: 0, late: 0, lateJudged: 0, ...over,
});

describe('TimeQualityPage', () => {
  it('says "not enough data" instead of guessing, and shows the gaps in the data', async () => {
    const network = installFakeNetwork();
    network.reply('/timeentries/quality', 200, {
      from: '2026-11-12', to: '2026-12-11',
      totals: counts({ finished: 10, autoClosed: 4, endWithoutLocation: 5, endWithLocation: 1 }),
      workers: [{ employeeId: 'e1', name: 'Pera Perić', counts: counts({ finished: 3, autoClosed: 2 }) }],
      sites: [{ projectId: 'p1', name: 'Most', hasCoordinates: false, startTime: null, counts: counts({ finished: 3 }) }],
      sitesInPeriod: 1, sitesWithCoordinates: 0, sitesWithStartTime: 0,
    });

    renderScreen(<TimeQualityPage />, { user: signedIn('Admin') });

    expect(await screen.findByText('Pera Perić')).toBeDefined();
    expect(screen.getByText(/Part of the statistics cannot be worked out exactly yet/)).toBeDefined();
    expect(screen.getByText('waiting for site coordinates')).toBeDefined();
    expect(screen.getAllByText('Most').length).toBeGreaterThan(0);
  }, 60_000);

  it('gives a share only from five shifts up', () => {
    expect(percent(1, 4)).toBeNull();
    expect(percent(1, 5)).toBe('20%');
  });
});
