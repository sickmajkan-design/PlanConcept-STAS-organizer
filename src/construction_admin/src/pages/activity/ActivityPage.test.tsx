/**
 * @vitest-environment jsdom
 */
import { screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';

import { installFakeNetwork, renderScreen, signedIn } from '../../test/renderScreen';
import { ActivityPage } from './ActivityPage';

const activity = {
  activePeople: 1, changes: 3, logins: 2, failedLogins: 1, denied: 11,
  people: [{ userId: 'u1', name: 'Pera Perić', email: 'pera@example.test', role: 'Foreman', lastLoginAt: null, changes: 3, denied: 11 }],
  log: [{ occurredAt: '2026-12-04T08:00:00Z', userId: 'u1', name: 'Pera Perić', kind: 'Change', action: 'Updated', entity: 'Project', subject: 'Most', fields: ['Name'], method: null, route: null, client: null }],
  logTruncated: false,
  deniedRequests: [{ userId: 'u1', name: 'Pera Perić', role: 'Foreman', method: 'GET', route: 'users', count: 11, lastAt: '2026-12-04T08:05:00Z', reason: "The account's role is not allowed to use this part of the system." }],
  alerts: [{ userId: 'u1', name: 'Pera Perić', role: 'Foreman', count: 11, from: '2026-12-04T08:00:00Z', to: '2026-12-04T08:05:00Z' }],
};

describe('ActivityPage', () => {
  it('warns about a burst of refusals and narrows to the person and their attempts', async () => {
    const network = installFakeNetwork();
    network.reply('/activity', 200, activity);
    const user = userEvent.setup();

    renderScreen(<ActivityPage />, { user: signedIn('SuperAdmin') });

    const alert = await screen.findByRole('alert');
    await user.click(within(alert).getByRole('button', { name: 'Show attempts' }));

    expect(await screen.findByText('User accounts: opening')).toBeDefined();
    expect(network.calls.at(-1)?.params.userId).toBe('u1');
    expect(screen.getByText("The account's role is not allowed to use this part of the system.")).toBeDefined();

    await user.click(screen.getByRole('tab', { name: 'Journal' }));
    expect(await screen.findByText(/Most.*Name/)).toBeDefined();
  }, 60_000);
});
