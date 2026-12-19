import { describe, expect, it } from 'vitest';

import { listAllPages } from './allPages';
import type { PagedList } from './types';

function page(pageNumber: number, totalPages: number, items: number[]): PagedList<number> {
  return { items, pageNumber, pageSize: 2, totalCount: 5, totalPages, hasNextPage: pageNumber < totalPages, hasPreviousPage: pageNumber > 1 };
}

describe('listAllPages', () => {
  it('asks once when everything fits on the first page', async () => {
    let calls = 0;
    const all = await listAllPages(async () => { calls++; return page(1, 1, [1, 2]); });
    expect(calls).toBe(1);
    expect(all.items).toEqual([1, 2]);
  });

  it('joins the pages in order and reports one page', async () => {
    const pages = [page(1, 3, [1, 2]), page(2, 3, [3, 4]), page(3, 3, [5])];
    const all = await listAllPages(async (n) => pages[n - 1]);
    expect(all.items).toEqual([1, 2, 3, 4, 5]);
    expect(all.totalPages).toBe(1);
    expect(all.hasNextPage).toBe(false);
    expect(all.totalCount).toBe(5);
  });

  it('stops at the page cap', async () => {
    let calls = 0;
    await listAllPages(async (n) => { calls++; return page(n, 100, [n]); }, 3);
    expect(calls).toBe(3);
  });
});
