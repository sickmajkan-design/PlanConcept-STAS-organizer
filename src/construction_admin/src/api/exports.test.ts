// @vitest-environment jsdom
import { describe, expect, it, vi } from 'vitest';
import { apiClient } from './client';
import { exportsApi } from './exports';

describe('hours export', () => {
  it.each([
    [false, 'false'],
    [true, true],
  ])('tells the server approvedOnly=%s', async (approvedOnly, sent) => {
    const request = vi.spyOn(apiClient, 'request').mockResolvedValue({ data: new Blob(), headers: {} });
    URL.createObjectURL = vi.fn(() => 'blob:x');
    URL.revokeObjectURL = vi.fn();

    await exportsApi.timeEntries({ from: '2026-11-01', to: '2026-11-30', approvedOnly });

    expect((request.mock.calls[0][0].params as Record<string, unknown>).approvedOnly).toBe(sent);
    request.mockRestore();
  });
});
