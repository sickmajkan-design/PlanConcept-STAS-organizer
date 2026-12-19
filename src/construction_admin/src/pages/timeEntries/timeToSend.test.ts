import { describe, expect, it } from 'vitest';

import { timeToSend } from './TimeEntryFormPage';

describe('timeToSend', () => {
  const original = '2026-12-10T07:00:30.000Z';

  it('sends an untouched time exactly as it came, seconds included', async () => {
    const { toDateTimeInput } = await import('../../utils/companyTime');
    expect(timeToSend(toDateTimeInput(original), original)).toBe(original);
  });

  it('converts a changed time from the input', async () => {
    const { toDateTimeInput } = await import('../../utils/companyTime');
    const changed = toDateTimeInput('2026-12-10T09:15:00.000Z');
    expect(timeToSend(changed, original)).not.toBe(original);
  });

  it('sends nothing for an empty end time', () => {
    expect(timeToSend('', original)).toBeNull();
    expect(timeToSend('', null)).toBeNull();
  });
});
