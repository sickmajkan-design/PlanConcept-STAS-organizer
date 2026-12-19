/**
 * @vitest-environment jsdom
 */
import { describe, expect, it, vi } from 'vitest';

import { installFakeNetwork, renderScreen, signedIn } from '../../test/renderScreen';
import { MyTimePage } from './MyRecordsPages';

describe('MyTimePage', () => {
  it('asks only for the signed-in person’s own shifts, also for an office role', async () => {
    const network = installFakeNetwork();
    network.reply('/timeentries', 200, { items: [], totalCount: 0, pageNumber: 1, pageSize: 100 });

    renderScreen(<MyTimePage />, { user: { ...signedIn('Foreman'), employeeId: 'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb' } });

    await vi.waitFor(() => expect(network.calls.length).toBeGreaterThan(0));
    const call = network.calls.find((c) => c.url.includes('timeentries'));
    expect(call?.params.employeeId).toBe('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb');
  }, 60_000);

  it('asks for nothing when the account has no employee record', async () => {
    const network = installFakeNetwork();

    renderScreen(<MyTimePage />, { user: signedIn('Admin') });

    await new Promise((resolve) => setTimeout(resolve, 200));
    expect(network.calls.some((c) => c.url.includes('timeentries'))).toBe(false);
  }, 60_000);
});
