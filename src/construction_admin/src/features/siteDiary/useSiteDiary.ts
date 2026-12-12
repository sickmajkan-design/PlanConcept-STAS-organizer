import { useQueries, useQuery } from '@tanstack/react-query';

import { siteDiaryApi, type DiaryFields } from '../../api/siteDiary';
import { useUnitParams } from '../branches/BranchContext';
import { useResourceMutation } from '../resourceQueries';

const ALL = ['siteDiary'] as const;

const dayKey = (projectId: string, date: string) => [...ALL, 'day', projectId, date];

export function useDiaryMonthQuery(projectId: string, year: number, month: number) {
  return useQuery({
    queryKey: [...ALL, 'month', projectId, year, month],
    queryFn: () => siteDiaryApi.month(projectId, year, month),
  });
}

export function useDiaryDayQuery(projectId: string, date: string) {
  return useQuery({ queryKey: dayKey(projectId, date), queryFn: () => siteDiaryApi.day(projectId, date) });
}

/** The written days of a month, one by one, for printing them together. */
export function useDiaryDayQueries(projectId: string, dates: string[]) {
  return useQueries({
    queries: dates.map((date) => ({ queryKey: dayKey(projectId, date), queryFn: () => siteDiaryApi.day(projectId, date) })),
  });
}

export function useDiaryOverviewQuery() {
  const { branchId } = useUnitParams();

  return useQuery({
    queryKey: [...ALL, 'overview', branchId ?? null],
    queryFn: () => siteDiaryApi.overview(branchId),
  });
}

export function useSaveDiaryDay(projectId: string, date: string) {
  return useResourceMutation(
    (fields: DiaryFields & { version: number | null }, key: string) => siteDiaryApi.save(projectId, date, fields, key),
    [ALL],
  );
}

export function useLockDiaryDay(projectId: string, date: string) {
  return useResourceMutation(() => siteDiaryApi.lock(projectId, date), [ALL]);
}

export function useUnlockDiaryDay(projectId: string, date: string) {
  return useResourceMutation((reason: string) => siteDiaryApi.unlock(projectId, date, reason), [ALL]);
}

export function useAddDiaryPhoto(projectId: string, date: string) {
  return useResourceMutation(
    (input: { file: File; clientId: string }) => siteDiaryApi.addPhoto(projectId, date, input.file, input.clientId),
    [ALL],
  );
}

export function useDeleteDiaryPhoto(projectId: string, date: string) {
  return useResourceMutation((photoId: string) => siteDiaryApi.deletePhoto(projectId, date, photoId), [ALL]);
}
