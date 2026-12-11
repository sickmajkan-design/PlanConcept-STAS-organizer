// @vitest-environment jsdom
import { beforeEach, describe, expect, it } from 'vitest';

import { ApiError } from '../../api/apiError';
import { alreadyDone, loadOps, noAnswer, saveOps, viewShift, type OutboxOp } from './shiftOutbox';

const none = () => null;
const op = (kind: 'in' | 'out', at: string, projectId?: string): OutboxOp => ({ id: `${kind}-${at}`, kind, occurredAt: at, input: kind === 'in' ? { projectId } : { breakMinutes: 0 } });

describe('what the server answered', () => {
  const refusal = (status: number, message: string) => new ApiError(message, status);

  it('keeps what nobody decided on', () => {
    for (const status of [401, 408, 429, 500, 503]) expect(noAnswer(refusal(status, 'x'))).toBe(true);
    expect(noAnswer(refusal(409, 'A request with this idempotency key is still being processed. Retry shortly.'))).toBe(true);
    expect(noAnswer(refusal(409, 'You are already clocked in.'))).toBe(false);
  });

  it('is silent only about "already / not clocked in", and tells about every other 409', () => {
    expect(alreadyDone(refusal(409, 'You are already clocked in.'))).toBe(true);
    expect(alreadyDone(refusal(409, 'You are not clocked in.'))).toBe(true);
    expect(alreadyDone(refusal(409, 'This shift overlaps one already recorded.'))).toBe(false);
  });
});

describe('shift outbox', () => {
  beforeEach(() => localStorage.clear());

  it('shows the server shift untouched when nothing waits', () => {
    expect(viewShift({ startedAt: 'A', projectName: 'Site' }, [], none)).toEqual({ startedAt: 'A', projectName: 'Site', pending: false });
    expect(viewShift(null, [], none)).toBeNull();
  });

  it('a start that waits shows as a running shift from the moment of the press', () => {
    expect(viewShift(null, [op('in', 'T1', 'p1')], (id) => (id === 'p1' ? 'Site 1' : null))).toEqual({ startedAt: 'T1', projectName: 'Site 1', pending: true });
  });

  it('an end that waits closes the shift it follows', () => {
    expect(viewShift({ startedAt: 'A', projectName: null }, [op('out', 'T2')], none)).toBeNull();
    expect(viewShift(null, [op('in', 'T1'), op('out', 'T2')], none)).toBeNull();
  });

  it('applies the actions in order', () => {
    expect(viewShift(null, [op('in', 'T1'), op('out', 'T2'), op('in', 'T3')], none)?.startedAt).toBe('T3');
  });

  it('keeps what was saved and survives damaged storage', () => {
    saveOps('u1', [op('in', 'T1')]);
    expect(loadOps('u1')).toHaveLength(1);
    expect(loadOps('u2')).toEqual([]);

    localStorage.setItem('shiftOutbox.v1.u3', '{not json');
    expect(loadOps('u3')).toEqual([]);

    localStorage.setItem('shiftOutbox.v1.u4', JSON.stringify([{ kind: 'in' }, { id: 'x', kind: 'out', occurredAt: 'T' }]));
    expect(loadOps('u4')).toHaveLength(1);
  });
});
