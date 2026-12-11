import { describe, expect, it } from 'vitest';

import { fetchWindow } from './planningUi';

describe('fetchWindow', () => {
  const month = { from: '2026-12-01', to: '2026-12-31' };

  it('reaches 90 days ahead of today whatever shorter period is on screen', () => {
    expect(fetchWindow(month, '2026-12-11', '2026-12-11', 400)).toEqual({ from: '2026-12-01', to: '2027-03-11' });
  });

  it('still follows a period further ahead than that', () => {
    expect(fetchWindow({ from: '2027-05-01', to: '2027-05-31' }, '2026-12-11', '2026-12-11', 400).to).toBe('2027-05-31');
  });
});
