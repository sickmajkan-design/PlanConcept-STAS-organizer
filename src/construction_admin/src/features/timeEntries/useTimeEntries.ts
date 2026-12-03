import { useBranchScoped } from '../branches/BranchContext';
import { useQuery } from '@tanstack/react-query';

import {
  timeEntriesApi,
  type ReviewTimeEntryInput,
  type TimeEntryListQuery,
  type TimeEntrySummaryQuery,
} from '../../api/timeEntries';
import type { TimeEntryInput } from '../../api/types';
import { config } from '../../config';
import {
  createResourceKeys,
  useResourceDetail,
  useResourceList,
  useResourceMutation,
} from '../resourceQueries';

export const timeEntryKeys = createResourceKeys<TimeEntryListQuery>('timeEntries');

/** Kept under the same root so any write invalidates the summary too. */
const summaryKey = (query: TimeEntrySummaryQuery) => [
  ...timeEntryKeys.all,
  'summary',
  query,
];

/**
 * `timeEntryKeys.all` is a prefix of every `useTimeEntriesQuery` call,
 * including the nav badge's own Submitted-count query — so reviewing,
 * editing, or deleting an entry drops "Radno vrijeme" the instant the write
 * succeeds, with nothing extra to list here.
 */
const timeEntryCaches = [timeEntryKeys.all];

/**
 * Polls rather than loading once: the Work Time board is how the office
 * finds out someone clocked in or out, and a screen that only updates on a
 * manual refresh would defeat that — the same reasoning behind the live
 * map's own `refetchInterval`.
 */
export function useTimeEntriesQuery(query: TimeEntryListQuery, enabled = true) {
  const scoped = useBranchScoped(query, { people: true });
  return useResourceList(timeEntryKeys, timeEntriesApi.list, scoped, {
    refetchInterval: config.workTimeRefreshMs,
    enabled,
  });
}

export function useTimeEntryQuery(id: string | undefined) {
  return useResourceDetail(timeEntryKeys, timeEntriesApi.get, id);
}

export function useTimeEntrySummaryQuery(
  query: TimeEntrySummaryQuery,
  enabled = true,
  refetchInterval?: number,
) {
  const scoped = useBranchScoped(query, { people: true });
  return useQuery({
    queryKey: summaryKey(scoped),
    queryFn: () => timeEntriesApi.summary(scoped),
    enabled,
    refetchInterval,
  });
}

export function useCreateTimeEntry() {
  return useResourceMutation(
    (input: TimeEntryInput) => timeEntriesApi.create(input),
    timeEntryCaches,
  );
}

export function useUpdateTimeEntry(id: string) {
  return useResourceMutation(
    (input: TimeEntryInput) => timeEntriesApi.update(id, input),
    timeEntryCaches,
  );
}

export function useReviewTimeEntry(id: string) {
  return useResourceMutation(
    (input: ReviewTimeEntryInput) => timeEntriesApi.review(id, input),
    timeEntryCaches,
  );
}

export function useDeleteTimeEntry() {
  return useResourceMutation((id: string) => timeEntriesApi.remove(id), timeEntryCaches);
}
