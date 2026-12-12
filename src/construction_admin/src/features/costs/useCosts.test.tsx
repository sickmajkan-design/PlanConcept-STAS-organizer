// @vitest-environment jsdom
import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { renderHook, waitFor } from '@testing-library/react';
import type { ReactNode } from 'react';
import { afterEach, describe, expect, it, vi } from 'vitest';

import { costsApi } from '../../api/costs';
import * as costs from './useCosts';

const page = { pageNumber: 1, pageSize: 20 };
const user = { role: 'Admin', financeAccess: 'Full' };
vi.mock('../../auth/useAuth', () => ({ useAuth: () => ({ user }) }));
vi.mock('../branches/BranchContext', () => ({ useBranchScoped: (query: object) => query }));

/** The queries the server refuses without the finance grant. A request sent without it is logged as an attempt. */
function useGated() {
  costs.useMaterialMovementsQuery(page);
  costs.useMaterialMovementsSummaryQuery(page);
  costs.useVehicleExpensesSummaryQuery(page);
  costs.useVehicleRentalRatesSummaryQuery(page);
  costs.useToolExpensesSummaryQuery(page);
  costs.useToolRentalRatesSummaryQuery(page);
  costs.useGeneralExpensesQuery(page);
  costs.useGeneralExpensesSummaryQuery(page);
  costs.useAccommodationRatesSummaryQuery(page);
}

const requests = () => [
  vi.spyOn(costsApi.movements, 'list'),
  vi.spyOn(costsApi.movements, 'summary'),
  vi.spyOn(costsApi.vehicleExpenses, 'summary'),
  vi.spyOn(costsApi.vehicleRentalRates, 'summary'),
  vi.spyOn(costsApi.toolExpenses, 'summary'),
  vi.spyOn(costsApi.toolRentalRates, 'summary'),
  vi.spyOn(costsApi.generalExpenses, 'list'),
  vi.spyOn(costsApi.generalExpenses, 'summary'),
  vi.spyOn(costsApi.accommodationRates, 'summary'),
].map((spy) => spy.mockResolvedValue({} as never));

function wrapper({ children }: { children: ReactNode }) {
  return <QueryClientProvider client={new QueryClient()}>{children}</QueryClientProvider>;
}

afterEach(() => vi.restoreAllMocks());

describe('cost queries and the finance grant', () => {
  it('sends nothing for an account without it', async () => {
    user.financeAccess = 'StatisticsOnly';
    const spies = requests();

    renderHook(useGated, { wrapper });
    await new Promise((resolve) => setTimeout(resolve, 20));

    spies.forEach((spy) => expect(spy).not.toHaveBeenCalled());
  });

  it('asks as usual for an account with it', async () => {
    user.financeAccess = 'Full';
    const spies = requests();

    renderHook(useGated, { wrapper });

    await waitFor(() => spies.forEach((spy) => expect(spy).toHaveBeenCalled()));
  });
});
