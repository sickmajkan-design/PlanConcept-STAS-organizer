// @vitest-environment jsdom
import { waitFor } from '@testing-library/react';
import { afterEach, describe, expect, it, vi } from 'vitest';

import { branchesApi } from '../../api/branches';
import type { Role } from '../../api/types';
import { renderScreen, signedIn } from '../../test/renderScreen';
import { useBranchesQuery } from './useBranches';

function Probe() {
  useBranchesQuery();
  return null;
}

describe('useBranchesQuery', () => {
  afterEach(() => vi.restoreAllMocks());

  // The server refuses these two and records the refusal, so the panel must not ask on their behalf.
  it.each<Role>(['Worker', 'Customer'])('does not ask for a %s', async (role) => {
    const list = vi.spyOn(branchesApi, 'list').mockResolvedValue([]);

    renderScreen(<Probe />, { user: signedIn(role) });
    await new Promise((resolve) => setTimeout(resolve, 50));

    expect(list).not.toHaveBeenCalled();
  });

  it.each<Role>(['Foreman', 'ProjectManager', 'Admin', 'SuperAdmin'])('asks for a %s', async (role) => {
    const list = vi.spyOn(branchesApi, 'list').mockResolvedValue([]);

    renderScreen(<Probe />, { user: signedIn(role) });

    await waitFor(() => expect(list).toHaveBeenCalled());
  });
});
