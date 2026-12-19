import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';

import { queryClient, refreshAfterChange } from './queryClient';

describe('refreshAfterChange', () => {
  let invalidate: ReturnType<typeof vi.spyOn>;

  beforeEach(() => {
    vi.useFakeTimers();
    invalidate = vi.spyOn(queryClient, 'invalidateQueries').mockResolvedValue();
  });

  afterEach(() => {
    vi.runAllTimers();
    vi.useRealTimers();
    invalidate.mockRestore();
  });

  it('refreshes at once for a single change', () => {
    refreshAfterChange();
    expect(invalidate).toHaveBeenCalledTimes(1);
  });

  it('folds a burst of changes into one closing refresh', () => {
    refreshAfterChange();
    refreshAfterChange();
    refreshAfterChange();
    expect(invalidate).toHaveBeenCalledTimes(1);
    vi.advanceTimersByTime(1_000);
    expect(invalidate).toHaveBeenCalledTimes(2);
    vi.advanceTimersByTime(5_000);
    expect(invalidate).toHaveBeenCalledTimes(2);
  });

  it('refreshes at once again after a quiet spell', () => {
    refreshAfterChange();
    vi.advanceTimersByTime(1_000);
    refreshAfterChange();
    expect(invalidate).toHaveBeenCalledTimes(2);
  });
});
