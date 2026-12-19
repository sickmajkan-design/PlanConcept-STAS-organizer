import { listAllPages } from '../../api/allPages';
import { useBranchFilter } from '../branches/BranchContext';
import { useQuery } from '@tanstack/react-query';

import {
  projectsApi,
  realizationApi,
  type ProjectListQuery,
  type ProjectRevenueListQuery,
} from '../../api/projects';
import type { ProjectInput, ProjectRevenueInput } from '../../api/types';
import {
  createResourceKeys,
  useResourceDetail,
  useResourceList,
  useResourceMutation,
} from '../resourceQueries';

export const projectKeys = createResourceKeys<ProjectListQuery>('projects');
export const projectRevenueKeys = createResourceKeys<ProjectRevenueListQuery>('projectRevenues');

export const realizationKeys = {
  all: ['realization'] as const,
  plan: (year: number, branchId?: string) => ['realization', 'plan', year, branchId ?? null] as const,
};

/** The largest page the API will serve, used by the picker queries below. */
const PICKER_QUERY: ProjectListQuery = {
  pageNumber: 1,
  pageSize: 100,
  sortBy: 'name',
};

export function useProjectsQuery(query: ProjectListQuery) {
  // The header's business-unit filter narrows the list unless the caller asks for a unit itself.
  const { branchId } = useBranchFilter();
  return useResourceList(projectKeys, projectsApi.list, { ...query, branchId: query.branchId ?? branchId });
}

export function useProjectQuery(id: string | undefined) {
  return useResourceDetail(projectKeys, projectsApi.get, id);
}

/**
 * All projects for the assign-to-project pickers. Kept separate from
 * `useProjectsQuery` because it is cached for a minute rather than paged: a
 * picker is opened repeatedly and its contents rarely change mid-session.
 */
export function useAllProjectsQuery() {
  return useQuery({
    queryKey: projectKeys.list(PICKER_QUERY),
    queryFn: () => listAllPages((pageNumber) => projectsApi.list({ ...PICKER_QUERY, pageNumber })),
    staleTime: 60_000,
  });
}

const MAIN_PROJECTS_PICKER_QUERY: ProjectListQuery = { ...PICKER_QUERY, kind: 'Main' };

/** Main projects only, for the "which Main project is this a sub-project of" picker. */
export function useAllMainProjectsQuery() {
  return useQuery({
    queryKey: projectKeys.list(MAIN_PROJECTS_PICKER_QUERY),
    queryFn: () => listAllPages((pageNumber) => projectsApi.list({ ...MAIN_PROJECTS_PICKER_QUERY, pageNumber })),
    staleTime: 60_000,
  });
}

const EVERY_MAIN_PROJECT_QUERY: ProjectListQuery = { ...MAIN_PROJECTS_PICKER_QUERY, pageSize: 500 };

/** Every Main project the API will serve in one page (its cap is 500), for bulk assignment. */
export function useEveryMainProjectQuery() {
  return useQuery({
    queryKey: projectKeys.list(EVERY_MAIN_PROJECT_QUERY),
    queryFn: () => projectsApi.list(EVERY_MAIN_PROJECT_QUERY),
    staleTime: 60_000,
  });
}

export function useCreateProject() {
  return useResourceMutation(
    (input: ProjectInput) => projectsApi.create(input),
    [projectKeys.all],
  );
}

export function useUpdateProject(id: string) {
  return useResourceMutation(
    (input: ProjectInput) => projectsApi.update(id, input),
    [projectKeys.all],
  );
}

export function useDeleteProject() {
  return useResourceMutation((id: string) => projectsApi.remove(id), [
    projectKeys.all,
  ]);
}

// ---- annual realization -----------------------------------------------

export function useAnnualRealizationPlanQuery(year: number) {
  const { branchId } = useBranchFilter();

  return useQuery({
    queryKey: realizationKeys.plan(year, branchId),
    queryFn: () => realizationApi.plan(year, branchId),
  });
}

export function useProjectRevenuesQuery(query: ProjectRevenueListQuery) {
  return useResourceList(projectRevenueKeys, realizationApi.revenues.list, query);
}

const revenueCaches = [projectRevenueKeys.all, realizationKeys.all];

export function useRecordProjectRevenue() {
  return useResourceMutation(
    (input: ProjectRevenueInput, key: string) => realizationApi.revenues.record(input, key),
    revenueCaches,
  );
}

export function useDeleteProjectRevenue() {
  return useResourceMutation(
    (id: string) => realizationApi.revenues.remove(id),
    revenueCaches,
  );
}
