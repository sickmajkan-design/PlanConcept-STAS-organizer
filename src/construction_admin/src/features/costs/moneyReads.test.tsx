/**
 * @vitest-environment jsdom
 */
import { screen, waitFor } from '@testing-library/react';
import { describe, expect, it } from 'vitest';

// First: it installs the fake adapter, which the app's HTTP client copies when the pages below import it.
import { installFakeNetwork, renderScreen, signedIn } from '../../test/renderScreen';
import { ToolDetailPage } from '../../pages/tools/ToolDetailPage';
import { VehicleDetailPage } from '../../pages/vehicles/VehicleDetailPage';

/** What the server refuses without the finance grant. Asking anyway put a refused attempt on the person's record. */
const MONEY = /(tool|vehicle)-(expenses|rentals-out|rental-rates)/;

const asset = { id: 'a1', name: 'Bušilica', registrationNumber: 'BL-1', status: 'Available', ownershipType: 'Rented', isKit: false, missingInfo: [] };

const screens = [
  { name: 'tool', url: '/tools/a1', page: <ToolDetailPage /> },
  { name: 'vehicle', url: '/vehicles/a1', page: <VehicleDetailPage /> },
];

describe.each(screens)('money on the $name page', ({ name, url, page }) => {
  function open(full: boolean) {
    const network = installFakeNetwork();
    network.reply(`/api/v1/${name}s/a1`, 200, asset);
    // Parts of the page read lists from these; the fake network's default is an empty object.
    network.reply('/attachments', 200, []);
    network.reply('/customers', 200, { items: [] });
    network.reply('/vehicletolls', 200, []);
    network.reply('vehiclefines', 200, []);
    network.reply(`/api/v1/${name}s`, 200, { items: [] });
    renderScreen(page, {
      route: url,
      path: `/${name}s/:id`,
      user: { ...signedIn('Admin'), financeAccess: full ? 'Full' : 'None' },
    });

    return network;
  }

  it('is neither asked for nor claimed to be empty without the grant', async () => {
    const network = open(false);

    expect((await screen.findAllByText('The list and amounts need full finance access.', {}, { timeout: 30_000 })).length).toBe(2);
    expect(network.calls.filter((c) => MONEY.test(c.url))).toEqual([]);
  }, 60_000);

  it('is read with the grant', async () => {
    const network = open(true);

    await waitFor(() => expect(network.calls.filter((c) => MONEY.test(c.url)).length).toBeGreaterThanOrEqual(3), { timeout: 30_000 });
  }, 60_000);
});
