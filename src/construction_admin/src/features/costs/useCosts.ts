import { useQuery } from '@tanstack/react-query';

import { useBranchScoped } from '../branches/BranchContext';
import {
  costsApi,
  type AccommodationRateListQuery,
  type CostReportQuery,
  type EmployeeRateListQuery,
  type FinanceEntryListQuery,
  type FuelConsumptionFlagsQuery,
  type GeneralExpenseListQuery,
  type MaterialMovementListQuery,
  type ToolExpenseListQuery,
  type ToolRentalOutListQuery,
  type ToolRentalRateListQuery,
  type VehicleExpenseListQuery,
  type VehicleRentalOutListQuery,
  type VehicleRentalRateListQuery,
} from '../../api/costs';
import type {
  AccommodationRateInput,
  EmployeeRateInput,
  FinanceEntryInput,
  GeneralExpenseInput,
  ListQuery,
  MaterialMovementInput,
  ReturnRentalOutInput,
  ReviewVehicleExpenseInput,
  ToolExpenseInput,
  ToolRentalOutInput,
  ToolRentalRateInput,
  UpdateToolRentalOutInput,
  UpdateVehicleRentalOutInput,
  VehicleExpenseInput,
  VehicleRentalOutInput,
  VehicleRentalRateInput,
} from '../../api/types';
import { createResourceKeys, useResourceList, useResourceMutation } from '../resourceQueries';
import { materialKeys } from '../materials/useMaterials';
import { vehicleKeys } from '../vehicles/useVehicles';
import { toolKeys } from '../tools/useTools';
import { canSeeSpending } from '../../auth/authHelpers';
import { useAuth } from '../../auth/useAuth';

export const rateKeys = createResourceKeys<EmployeeRateListQuery>('employeeRates');
export const movementKeys = createResourceKeys<MaterialMovementListQuery>('materialMovements');
export const vehicleExpenseKeys = createResourceKeys<VehicleExpenseListQuery>('vehicleExpenses');
export const vehicleRentalRateKeys =
  createResourceKeys<VehicleRentalRateListQuery>('vehicleRentalRates');
export const vehicleRentalOutKeys =
  createResourceKeys<VehicleRentalOutListQuery>('vehicleRentalsOut');
export const toolExpenseKeys = createResourceKeys<ToolExpenseListQuery>('toolExpenses');
export const toolRentalRateKeys =
  createResourceKeys<ToolRentalRateListQuery>('toolRentalRates');
export const toolRentalOutKeys =
  createResourceKeys<ToolRentalOutListQuery>('toolRentalsOut');
export const financeEntryKeys = createResourceKeys<FinanceEntryListQuery>('financeEntries');
export const generalExpenseKeys = createResourceKeys<GeneralExpenseListQuery>('generalExpenses');
export const accommodationRateKeys =
  createResourceKeys<AccommodationRateListQuery>('accommodationRates');

export const costReportKeys = {
  all: ['costReports'] as const,
  projects: (query: object) => ['costReports', 'projects', query] as const,
  vehicles: (query: object) => ['costReports', 'vehicles', query] as const,
  tools: (query: object) => ['costReports', 'tools', query] as const,
};

/** The filter half of a list query, with paging/sorting stripped for a summary call. */
function summaryParams<TQuery extends ListQuery>(
  query: TQuery,
): Omit<TQuery, keyof ListQuery> {
  const { pageNumber: _pageNumber, pageSize: _pageSize, search: _search,
    sortBy: _sortBy, sortDescending: _sortDescending, ...rest } = query;
  return rest;
}

// ---- pay rates -------------------------------------------------------------

/**
 * Reading amounts back needs the finance grant. Asked here rather than on each screen: a screen that forgets sends a
 * request the server refuses, and the refusal is written down as the person's attempt.
 */
function useCanReadSpending(): boolean {
  return canSeeSpending(useAuth().user);
}

export function useEmployeeRatesQuery(query: EmployeeRateListQuery) {
  return useResourceList(rateKeys, costsApi.rates.list, query);
}

export function useEmployeeRatesSummaryQuery(query: EmployeeRateListQuery) {
  const params = summaryParams(query);
  return useQuery({
    queryKey: [...rateKeys.all, 'summary', params],
    queryFn: () => costsApi.rates.summary(params),
  });
}

export function useSetEmployeeRate() {
  return useResourceMutation(
    (input: EmployeeRateInput, key: string) => costsApi.rates.set(input, key),
    // A new rate changes both the rate list and every report that prices
    // hours with it.
    [rateKeys.all, costReportKeys.all],
  );
}

export function useUpdateEmployeeRate() {
  return useResourceMutation(
    (variables: { id: string; input: EmployeeRateInput }, key: string) =>
      costsApi.rates.update(variables.id, variables.input, key),
    [rateKeys.all, costReportKeys.all],
  );
}

export function useDeleteEmployeeRate() {
  return useResourceMutation((id: string) => costsApi.rates.remove(id), [
    rateKeys.all,
    costReportKeys.all,
  ]);
}

// ---- stock movements -------------------------------------------------------

export function useMaterialMovementsQuery(query: MaterialMovementListQuery, enabled = true) {
  const canRead = useCanReadSpending();
  const scoped = useBranchScoped(query);
  return useResourceList(movementKeys, costsApi.movements.list, scoped, { enabled: enabled && canRead });
}

export function useMovementSuppliersQuery(enabled = true) {
  return useQuery({
    queryKey: [...movementKeys.all, 'suppliers'],
    queryFn: () => costsApi.movements.suppliers(),
    enabled,
    staleTime: 60_000,
  });
}

export function useMaterialMovementsSummaryQuery(query: MaterialMovementListQuery) {
  const canRead = useCanReadSpending();
  const scoped = useBranchScoped(query);
  const params = summaryParams(scoped);
  return useQuery({
    queryKey: [...movementKeys.all, 'summary', params],
    queryFn: () => costsApi.movements.summary(params),
    enabled: canRead,
  });
}

/**
 * A movement also moves the stock, so the materials list is refreshed
 * alongside it — otherwise the quantity on the stock screen stays at whatever
 * it was before the delivery was recorded.
 */
const movementCaches = [movementKeys.all, materialKeys.all, costReportKeys.all];

export function useRecordMaterialMovement() {
  return useResourceMutation(
    (input: MaterialMovementInput, key: string) =>
      costsApi.movements.record(input, key),
    movementCaches,
  );
}

export function useUpdateMaterialMovement() {
  return useResourceMutation(
    (variables: { id: string; input: MaterialMovementInput }, key: string) =>
      costsApi.movements.update(variables.id, variables.input, key),
    movementCaches,
  );
}

export function useDeleteMaterialMovement() {
  return useResourceMutation(
    (id: string) => costsApi.movements.remove(id),
    movementCaches,
  );
}

// ---- vehicle expenses ------------------------------------------------------

export function useVehicleExpensesQuery(query: VehicleExpenseListQuery, enabled = true) {
  const canRead = useCanReadSpending();
  const scoped = useBranchScoped(query);
  return useResourceList(vehicleExpenseKeys, costsApi.vehicleExpenses.list, scoped, { enabled: enabled && canRead });
}

export function useVehicleExpensesSummaryQuery(query: VehicleExpenseListQuery) {
  const canRead = useCanReadSpending();
  const scoped = useBranchScoped(query);
  const params = summaryParams(scoped);
  return useQuery({
    queryKey: [...vehicleExpenseKeys.all, 'summary', params],
    queryFn: () => costsApi.vehicleExpenses.summary(params),
    enabled: canRead,
  });
}

export function useRecordVehicleExpense() {
  return useResourceMutation(
    (input: VehicleExpenseInput, key: string) =>
      costsApi.vehicleExpenses.record(input, key),
    [vehicleExpenseKeys.all, costReportKeys.all],
  );
}

export function useUpdateVehicleExpense() {
  return useResourceMutation(
    (variables: { id: string; input: VehicleExpenseInput }, key: string) =>
      costsApi.vehicleExpenses.update(variables.id, variables.input, key),
    [vehicleExpenseKeys.all, costReportKeys.all],
  );
}

export function useDeleteVehicleExpense() {
  return useResourceMutation((id: string) => costsApi.vehicleExpenses.remove(id), [
    vehicleExpenseKeys.all,
    costReportKeys.all,
  ]);
}

export function useReviewVehicleExpense() {
  return useResourceMutation(
    (variables: { id: string; input: ReviewVehicleExpenseInput }) =>
      costsApi.vehicleExpenses.review(variables.id, variables.input),
    [vehicleExpenseKeys.all, costReportKeys.all],
  );
}

export function useReopenVehicleExpense() {
  return useResourceMutation(
    (id: string) => costsApi.vehicleExpenses.reopen(id),
    [vehicleExpenseKeys.all, costReportKeys.all],
  );
}

/**
 * Fill-ups that look off against that vehicle's own history — a small,
 * always-on check rather than a page of its own, so a leak or a bad injector
 * surfaces on the screen an office worker is already looking at.
 */
export function useFuelConsumptionFlagsQuery(query: FuelConsumptionFlagsQuery) {
  return useQuery({
    queryKey: [...vehicleExpenseKeys.all, 'fuelConsumptionFlags', query],
    queryFn: () => costsApi.vehicleExpenses.fuelConsumptionFlags(query),
  });
}

// ---- vehicle rental/lease rates ---------------------------------------------

export function useVehicleRentalRatesQuery(query: VehicleRentalRateListQuery) {
  const canRead = useCanReadSpending();
  return useResourceList(vehicleRentalRateKeys, costsApi.vehicleRentalRates.list, query, { enabled: canRead });
}

export function useVehicleRentalRatesSummaryQuery(query: VehicleRentalRateListQuery) {
  const canRead = useCanReadSpending();
  const params = summaryParams(query);
  return useQuery({
    queryKey: [...vehicleRentalRateKeys.all, 'summary', params],
    queryFn: () => costsApi.vehicleRentalRates.summary(params),
    enabled: canRead,
  });
}

export function useSetVehicleRentalRate() {
  return useResourceMutation(
    (input: VehicleRentalRateInput, key: string) =>
      costsApi.vehicleRentalRates.set(input, key),
    [vehicleRentalRateKeys.all, costReportKeys.all],
  );
}

export function useUpdateVehicleRentalRate() {
  return useResourceMutation(
    (variables: { id: string; input: VehicleRentalRateInput }, key: string) =>
      costsApi.vehicleRentalRates.update(variables.id, variables.input, key),
    [vehicleRentalRateKeys.all, costReportKeys.all],
  );
}

export function useDeleteVehicleRentalRate() {
  return useResourceMutation((id: string) => costsApi.vehicleRentalRates.remove(id), [
    vehicleRentalRateKeys.all,
    costReportKeys.all,
  ]);
}

// ---- vehicles rented out to other companies ---------------------------------

export function useVehicleRentalsOutQuery(query: VehicleRentalOutListQuery) {
  const canRead = useCanReadSpending();
  return useResourceList(vehicleRentalOutKeys, costsApi.vehicleRentalsOut.list, query, { enabled: canRead });
}

export function useVehicleRentalsOutSummaryQuery(
  query: Omit<VehicleRentalOutListQuery, keyof ListQuery>,
) {
  const canRead = useCanReadSpending();
  return useQuery({
    queryKey: [...vehicleRentalOutKeys.all, 'summary', query],
    queryFn: () => costsApi.vehicleRentalsOut.summary(query),
    enabled: canRead,
  });
}

export function useRecordVehicleRentalOut() {
  return useResourceMutation(
    (input: VehicleRentalOutInput, key: string) => costsApi.vehicleRentalsOut.record(input, key),
    // The vehicle's own status flips to RentedOut, so its detail/list caches
    // need refreshing alongside the loans-out list.
    [vehicleRentalOutKeys.all, vehicleKeys.all, costReportKeys.all],
  );
}

export function useReturnVehicleRentalOut() {
  return useResourceMutation(
    (variables: { id: string; input: ReturnRentalOutInput }) =>
      costsApi.vehicleRentalsOut.return(variables.id, variables.input),
    [vehicleRentalOutKeys.all, vehicleKeys.all, costReportKeys.all],
  );
}

export function useUpdateVehicleRentalOut() {
  return useResourceMutation(
    (variables: { id: string; input: UpdateVehicleRentalOutInput }) =>
      costsApi.vehicleRentalsOut.update(variables.id, variables.input),
    [vehicleRentalOutKeys.all, costReportKeys.all],
  );
}

export function useDeleteVehicleRentalOut() {
  return useResourceMutation((id: string) => costsApi.vehicleRentalsOut.remove(id), [
    vehicleRentalOutKeys.all,
    vehicleKeys.all,
    costReportKeys.all,
  ]);
}

// ---- tool expenses ----------------------------------------------------------

export function useToolExpensesQuery(query: ToolExpenseListQuery) {
  const canRead = useCanReadSpending();
  const scoped = useBranchScoped(query);
  return useResourceList(toolExpenseKeys, costsApi.toolExpenses.list, scoped, { enabled: canRead });
}

export function useToolExpensesSummaryQuery(query: ToolExpenseListQuery) {
  const canRead = useCanReadSpending();
  const scoped = useBranchScoped(query);
  const params = summaryParams(scoped);
  return useQuery({
    queryKey: [...toolExpenseKeys.all, 'summary', params],
    queryFn: () => costsApi.toolExpenses.summary(params),
    enabled: canRead,
  });
}

export function useRecordToolExpense() {
  return useResourceMutation(
    (input: ToolExpenseInput, key: string) => costsApi.toolExpenses.record(input, key),
    [toolExpenseKeys.all, costReportKeys.all],
  );
}

export function useUpdateToolExpense() {
  return useResourceMutation(
    (variables: { id: string; input: ToolExpenseInput }, key: string) =>
      costsApi.toolExpenses.update(variables.id, variables.input, key),
    [toolExpenseKeys.all, costReportKeys.all],
  );
}

export function useDeleteToolExpense() {
  return useResourceMutation((id: string) => costsApi.toolExpenses.remove(id), [
    toolExpenseKeys.all,
    costReportKeys.all,
  ]);
}

// ---- tool rental/lease rates -------------------------------------------------

export function useToolRentalRatesQuery(query: ToolRentalRateListQuery) {
  const canRead = useCanReadSpending();
  return useResourceList(toolRentalRateKeys, costsApi.toolRentalRates.list, query, { enabled: canRead });
}

export function useToolRentalRatesSummaryQuery(query: ToolRentalRateListQuery) {
  const canRead = useCanReadSpending();
  const params = summaryParams(query);
  return useQuery({
    queryKey: [...toolRentalRateKeys.all, 'summary', params],
    queryFn: () => costsApi.toolRentalRates.summary(params),
    enabled: canRead,
  });
}

export function useSetToolRentalRate() {
  return useResourceMutation(
    (input: ToolRentalRateInput, key: string) => costsApi.toolRentalRates.set(input, key),
    [toolRentalRateKeys.all, costReportKeys.all],
  );
}

export function useUpdateToolRentalRate() {
  return useResourceMutation(
    (variables: { id: string; input: ToolRentalRateInput }, key: string) =>
      costsApi.toolRentalRates.update(variables.id, variables.input, key),
    [toolRentalRateKeys.all, costReportKeys.all],
  );
}

export function useDeleteToolRentalRate() {
  return useResourceMutation((id: string) => costsApi.toolRentalRates.remove(id), [
    toolRentalRateKeys.all,
    costReportKeys.all,
  ]);
}

// ---- tools rented out to other companies -------------------------------------

export function useToolRentalsOutQuery(query: ToolRentalOutListQuery) {
  const canRead = useCanReadSpending();
  return useResourceList(toolRentalOutKeys, costsApi.toolRentalsOut.list, query, { enabled: canRead });
}

export function useToolRentalsOutSummaryQuery(
  query: Omit<ToolRentalOutListQuery, keyof ListQuery>,
) {
  const canRead = useCanReadSpending();
  return useQuery({
    queryKey: [...toolRentalOutKeys.all, 'summary', query],
    queryFn: () => costsApi.toolRentalsOut.summary(query),
    enabled: canRead,
  });
}

export function useRecordToolRentalOut() {
  return useResourceMutation(
    (input: ToolRentalOutInput, key: string) => costsApi.toolRentalsOut.record(input, key),
    // The tool's own status flips to RentedOut, so its detail/list caches
    // need refreshing alongside the loans-out list.
    [toolRentalOutKeys.all, toolKeys.all, costReportKeys.all],
  );
}

export function useReturnToolRentalOut() {
  return useResourceMutation(
    (variables: { id: string; input: ReturnRentalOutInput }) =>
      costsApi.toolRentalsOut.return(variables.id, variables.input),
    [toolRentalOutKeys.all, toolKeys.all, costReportKeys.all],
  );
}

export function useUpdateToolRentalOut() {
  return useResourceMutation(
    (variables: { id: string; input: UpdateToolRentalOutInput }) =>
      costsApi.toolRentalsOut.update(variables.id, variables.input),
    [toolRentalOutKeys.all, costReportKeys.all],
  );
}

export function useDeleteToolRentalOut() {
  return useResourceMutation((id: string) => costsApi.toolRentalsOut.remove(id), [
    toolRentalOutKeys.all,
    toolKeys.all,
    costReportKeys.all,
  ]);
}

// ---- finance entries --------------------------------------------------------

export function useFinanceEntriesQuery(query: FinanceEntryListQuery) {
  const scoped = useBranchScoped(query, { people: true });
  return useResourceList(financeEntryKeys, costsApi.financeEntries.list, scoped);
}

export function useFinanceEntriesSummaryQuery(query: FinanceEntryListQuery) {
  const scoped = useBranchScoped(query, { people: true });
  const params = summaryParams(scoped);
  return useQuery({
    queryKey: [...financeEntryKeys.all, 'summary', params],
    queryFn: () => costsApi.financeEntries.summary(params),
  });
}

export function useRecordFinanceEntry() {
  return useResourceMutation(
    (input: FinanceEntryInput, key: string) => costsApi.financeEntries.record(input, key),
    [financeEntryKeys.all, costReportKeys.all],
  );
}

export function useUpdateFinanceEntry() {
  return useResourceMutation(
    (variables: { id: string; input: FinanceEntryInput }, key: string) =>
      costsApi.financeEntries.update(variables.id, variables.input, key),
    [financeEntryKeys.all, costReportKeys.all],
  );
}

export function useDeleteFinanceEntry() {
  return useResourceMutation((id: string) => costsApi.financeEntries.remove(id), [
    financeEntryKeys.all,
    costReportKeys.all,
  ]);
}

// ---- general expenses --------------------------------------------------------

export function useGeneralExpensesQuery(query: GeneralExpenseListQuery) {
  const canRead = useCanReadSpending();
  const scoped = useBranchScoped(query);
  return useResourceList(generalExpenseKeys, costsApi.generalExpenses.list, scoped, { enabled: canRead });
}

export function useGeneralExpensesSummaryQuery(query: GeneralExpenseListQuery) {
  const canRead = useCanReadSpending();
  const scoped = useBranchScoped(query);
  const params = summaryParams(scoped);
  return useQuery({
    queryKey: [...generalExpenseKeys.all, 'summary', params],
    queryFn: () => costsApi.generalExpenses.summary(params),
    enabled: canRead,
  });
}

export function useRecordGeneralExpense() {
  return useResourceMutation(
    (input: GeneralExpenseInput, key: string) => costsApi.generalExpenses.record(input, key),
    [generalExpenseKeys.all, costReportKeys.all],
  );
}

export function useUpdateGeneralExpense() {
  return useResourceMutation(
    (variables: { id: string; input: GeneralExpenseInput }, key: string) =>
      costsApi.generalExpenses.update(variables.id, variables.input, key),
    [generalExpenseKeys.all, costReportKeys.all],
  );
}

export function useDeleteGeneralExpense() {
  return useResourceMutation((id: string) => costsApi.generalExpenses.remove(id), [
    generalExpenseKeys.all,
    costReportKeys.all,
  ]);
}

// ---- accommodation rates -------------------------------------------------

export function useAccommodationRatesQuery(query: AccommodationRateListQuery) {
  const canRead = useCanReadSpending();
  return useResourceList(accommodationRateKeys, costsApi.accommodationRates.list, query, { enabled: canRead });
}

export function useAccommodationRatesSummaryQuery(query: AccommodationRateListQuery) {
  const canRead = useCanReadSpending();
  const params = summaryParams(query);
  return useQuery({
    queryKey: [...accommodationRateKeys.all, 'summary', params],
    queryFn: () => costsApi.accommodationRates.summary(params),
    enabled: canRead,
  });
}

/** Every cost behind one site's row of the project report. */
export function useProjectCostBreakdownQuery(
  projectId: string | undefined,
  period: { from: string; to: string },
) {
  return useQuery({
    queryKey: [...costReportKeys.all, 'projectBreakdown', projectId, period.from, period.to],
    queryFn: () => costsApi.projectBreakdown(projectId!, period),
    enabled: !!projectId,
  });
}

/** One charge's cost to date, projection, monthly trail and who it was for. */
export function useAccommodationChargeTrackingQuery(id: string | undefined) {
  return useQuery({
    queryKey: [...accommodationRateKeys.all, 'tracking', id],
    queryFn: () => costsApi.accommodationRates.tracking(id!),
    enabled: !!id,
  });
}

export function useSetAccommodationRate() {
  return useResourceMutation(
    (input: AccommodationRateInput, key: string) =>
      costsApi.accommodationRates.set(input, key),
    [accommodationRateKeys.all, costReportKeys.all],
  );
}

export function useUpdateAccommodationRate() {
  return useResourceMutation(
    (variables: { id: string; input: AccommodationRateInput }, key: string) =>
      costsApi.accommodationRates.update(variables.id, variables.input, key),
    [accommodationRateKeys.all, costReportKeys.all],
  );
}

export function useDeleteAccommodationRate() {
  return useResourceMutation((id: string) => costsApi.accommodationRates.remove(id), [
    accommodationRateKeys.all,
    costReportKeys.all,
  ]);
}

// ---- the reports -----------------------------------------------------------

export function useProjectCostReport(query: CostReportQuery & { projectId?: string; branchId?: string }) {
  const scoped = useBranchScoped(query);
  return useQuery({
    queryKey: costReportKeys.projects(scoped),
    queryFn: () => costsApi.projectReport(scoped),
  });
}

export function useVehicleCostReport(query: CostReportQuery & { vehicleId?: string }) {
  const scoped = useBranchScoped(query);
  return useQuery({
    queryKey: costReportKeys.vehicles(scoped),
    queryFn: () => costsApi.vehicleReport(scoped),
  });
}

export function useToolCostReport(query: CostReportQuery & { toolId?: string }) {
  const scoped = useBranchScoped(query);
  return useQuery({
    queryKey: costReportKeys.tools(scoped),
    queryFn: () => costsApi.toolReport(scoped),
  });
}
