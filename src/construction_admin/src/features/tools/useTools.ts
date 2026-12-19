import { listAllPages } from '../../api/allPages';
import { useBranchFilter } from '../branches/BranchContext';
import { useQuery } from '@tanstack/react-query';

import {
  toolsApi,
  type CopyToolInput,
  type ToolKitActionInput,
  type ToolKitItemInput,
  type ToolListQuery,
} from '../../api/tools';
import type { Tool, ToolInput } from '../../api/types';
import {
  createResourceKeys,
  useResourceDetail,
  useResourceList,
  useResourceMutation,
} from '../resourceQueries';

export const toolKeys = createResourceKeys<ToolListQuery>('tools');

// Written as literals rather than importing `employeeKeys`/`assignmentBoardKeys`
// from their own feature modules — those modules import `toolKeys` from here,
// and importing back would make them circular.
const employeeKey = ['employees'] as const;
const assignmentBoardKey = ['assignmentBoard'] as const;

// Assigning or unassigning a tool's employee changes what that employee's
// card shows on the Assignment Board (and, once a project owns the tool via
// EmployeeEquipmentSync, what their project crew list shows too).
const employeeAssignmentCaches = [employeeKey, assignmentBoardKey];

/** The largest page the API will serve, used by the picker query below. */
const PICKER_QUERY: ToolListQuery = {
  pageNumber: 1,
  pageSize: 100,
};

export function useToolsQuery(query: ToolListQuery) {
  // The header's business-unit filter narrows the list unless the caller asks for a unit itself.
  const { branchId } = useBranchFilter();
  return useResourceList(toolKeys, toolsApi.list, { ...query, branchId: query.branchId ?? branchId });
}

export function useToolQuery(id: string | undefined) {
  return useResourceDetail(toolKeys, toolsApi.get, id);
}

/** All tools for the expense picker. Cached like the other pickers. */
export function useAllToolsQuery() {
  return useQuery({
    queryKey: toolKeys.list(PICKER_QUERY),
    queryFn: () => listAllPages((pageNumber) => toolsApi.list({ ...PICKER_QUERY, pageNumber })),
    staleTime: 60_000,
  });
}

export function useCreateTool() {
  return useResourceMutation(
    (input: ToolInput) => toolsApi.create(input),
    [toolKeys.all],
  );
}

export function useUpdateTool(id: string) {
  return useResourceMutation(
    (input: ToolInput) => toolsApi.update(id, input),
    [toolKeys.all],
  );
}

export function useDeleteTool() {
  return useResourceMutation((id: string) => toolsApi.remove(id), [
    toolKeys.all,
  ]);
}

export function useAssignToolEmployee(id: string) {
  return useResourceMutation(
    (employeeId: string, key: string) => toolsApi.assignEmployee(id, employeeId, key),
    [toolKeys.all, ...employeeAssignmentCaches],
  );
}

// `void` is explicit: the callback takes no argument, so there is nothing for
// the variables type to be inferred from, and the call site invokes `mutate()`.
export function useUnassignToolEmployee(id: string) {
  return useResourceMutation<void, Tool>((_, key) => toolsApi.unassignEmployee(id, key), [
    toolKeys.all,
    ...employeeAssignmentCaches,
  ]);
}

export function useAssignToolProject(id: string) {
  return useResourceMutation(
    (projectId: string, key: string) => toolsApi.assignProject(id, projectId, key),
    [toolKeys.all, ...employeeAssignmentCaches],
  );
}

export function useUnassignToolProject(id: string) {
  return useResourceMutation<void, Tool>((_, key) => toolsApi.unassignProject(id, key), [
    toolKeys.all,
    ...employeeAssignmentCaches,
  ]);
}

// Same relationship, initiated from the project's side: the project is fixed,
// the tool is chosen — the reverse of the two hooks above.
export function useAssignProjectTool(projectId: string) {
  return useResourceMutation(
    (toolId: string, key: string) => toolsApi.assignProject(toolId, projectId, key),
    [toolKeys.all, ...employeeAssignmentCaches],
  );
}

export function useUnassignProjectTool() {
  return useResourceMutation(
    (toolId: string, key: string) => toolsApi.unassignProject(toolId, key),
    [toolKeys.all, ...employeeAssignmentCaches],
  );
}

// ---- cases of tools ----------------------------------------------------------------------------------------------

export function useToolKitQuery(id: string | undefined) {
  return useQuery({
    queryKey: [...toolKeys.all, 'kit', id],
    queryFn: () => toolsApi.kit(id!),
    enabled: !!id,
  });
}

const kitCaches = (id: string) => [[...toolKeys.all, 'kit', id] as const, toolKeys.all];

export function useAddKitItem(id: string) {
  return useResourceMutation((input: ToolKitItemInput) => toolsApi.addKitItem(id, input), kitCaches(id));
}

export function useUpdateKitItem(id: string) {
  return useResourceMutation(
    (v: { itemId: string; input: ToolKitItemInput }) => toolsApi.updateKitItem(id, v.itemId, v.input),
    kitCaches(id),
  );
}

export function useRemoveKitItem(id: string) {
  return useResourceMutation((itemId: string) => toolsApi.removeKitItem(id, itemId), kitCaches(id));
}

export function useActOnKitItem(id: string) {
  return useResourceMutation(
    (v: { itemId: string; input: ToolKitActionInput }, key: string) => toolsApi.actOnKitItem(id, v.itemId, v.input, key),
    kitCaches(id),
  );
}

export function useSettleKitEvent(id: string) {
  return useResourceMutation((eventId: string, key: string) => toolsApi.settleKitEvent(id, eventId, key), kitCaches(id));
}

export function useCopyTool(id: string) {
  return useResourceMutation((input: CopyToolInput, key: string) => toolsApi.copy(id, input, key), [toolKeys.all]);
}
