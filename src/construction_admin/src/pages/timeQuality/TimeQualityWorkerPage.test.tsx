/**
 * @vitest-environment jsdom
 */
import { screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';

import { installFakeNetwork, renderScreen, signedIn } from '../../test/renderScreen';
import { TimeQualityWorkerPage } from './TimeQualityWorkerPage';

const counts = { finished: 3, running: 0, autoClosed: 2, endWithoutLocation: 1, endWithLocation: 0, endInside: 0, endOutside: 0,
  long: 0, short: 0, viaWeb: 0, late: 0, lateJudged: 0 };

const detail = (over: object = {}) => ({
  employeeId: 'e1', name: 'Pera Perić', canBeNotified: true, from: '2026-11-12', to: '2026-12-11', counts,
  shifts: [{ id: 's1', startedAt: '2026-12-08T05:00:00Z', endedAt: '2026-12-08T13:00:00Z', breakMinutes: 0, site: 'Most', viaWeb: false, flags: ['autoClosed'] }],
  messages: [{ sentAt: '2026-12-03T08:00:00Z', title: 'Clock-out reminder', body: 'Earlier text', read: true }],
  ...over,
});

describe('TimeQualityWorkerPage', () => {
  it('shows the shifts with their flags and sends the chosen message to the worker', async () => {
    const network = installFakeNetwork();
    network.reply('/timeentries/quality/e1', 200, detail());
    const user = userEvent.setup();

    renderScreen(<TimeQualityWorkerPage />, { user: signedIn('Admin'), route: '/time-entries/quality/e1', path: '/time-entries/quality/:employeeId' });

    expect((await screen.findAllByText('Closed by system')).length).toBeGreaterThan(0);
    expect(screen.getByText('Earlier text')).toBeDefined();

    await user.click(screen.getByRole('button', { name: 'Send to worker' }));

    expect(await screen.findByText('The message was sent.')).toBeDefined();
    const post = network.calls.find((c) => c.url.includes('notify-employee'));
    expect(post?.method.toLowerCase()).toBe('post');
    expect(post?.body).toMatchObject({ employeeId: 'e1', title: 'Clock-out reminder', requiresAcknowledgment: false });
  }, 60_000);

  it('does not offer a message to a worker without an app account', async () => {
    const network = installFakeNetwork();
    network.reply('/timeentries/quality/e1', 200, detail({ canBeNotified: false }));

    renderScreen(<TimeQualityWorkerPage />, { user: signedIn('Admin'), route: '/time-entries/quality/e1', path: '/time-entries/quality/:employeeId' });

    expect(await screen.findByText(/has no app account/)).toBeDefined();
    expect(screen.queryByRole('button', { name: 'Send to worker' })).toBeNull();
  }, 60_000);
});
