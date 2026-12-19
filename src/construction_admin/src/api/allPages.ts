import type { PagedList } from './types';

/** A picker never needs more than this many pages; the cap stops a runaway loop, not a real list. */
const MAX_PAGES = 20;

/**
 * Every row of a list the API serves a page at a time (100 at most), as one list. A picker that read only the first
 * page could not offer the 101st employee, project or vehicle. The first page is fetched alone, so a short list costs
 * one request as before; the rest follow in order.
 */
export async function listAllPages<T>(
  load: (pageNumber: number) => Promise<PagedList<T>>,
  maxPages = MAX_PAGES,
): Promise<PagedList<T>> {
  const first = await load(1);
  const items = [...first.items];

  for (let page = 2; page <= Math.min(first.totalPages, maxPages); page++) {
    items.push(...(await load(page)).items);
  }

  return { ...first, items, pageSize: items.length, totalPages: 1, hasNextPage: false };
}
