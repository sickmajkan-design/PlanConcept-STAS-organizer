import type { MessageKey } from '../../i18n/en';

/** The menu's own name for the area a refused route belongs to. */
const AREAS: Record<string, MessageKey> = {
  users: 'nav.users',
  employees: 'nav.employees',
  projects: 'nav.projects',
  customers: 'nav.customers',
  vehicles: 'nav.vehicles',
  tools: 'nav.tools',
  materials: 'nav.materials',
  invoices: 'nav.invoices',
  timeentries: 'nav.timeEntries',
  attachments: 'nav.documents',
  planning: 'nav.schedule',
  absences: 'nav.absences',
  costs: 'nav.costs',
  book: 'nav.ledgers',
  ledgers: 'nav.ledgers',
  audit: 'nav.audit',
  activity: 'nav.activity',
  presence: 'nav.presence',
  accommodations: 'nav.accommodations',
  finance: 'nav.financeEntries',
};

/** Money areas whose first segment says nothing a person would recognise. */
const MONEY_AREAS: Record<string, MessageKey> = {
  'tool-expenses': 'nav.toolExpenses',
  'vehicle-expenses': 'nav.vehicleExpenses',
  'tool-rentals-out': 'activity.area.toolRentalsOut',
  'vehicle-rentals-out': 'activity.area.vehicleRentalsOut',
  'tool-rental-rates': 'activity.area.toolRentalRates',
  'vehicle-rental-rates': 'activity.area.vehicleRentalRates',
};

const VERBS: Record<string, MessageKey> = {
  GET: 'activity.verb.open',
  POST: 'activity.verb.act',
  PUT: 'activity.verb.change',
  PATCH: 'activity.verb.change',
  DELETE: 'activity.verb.delete',
};

/** "Users: opening", with the route itself for anything the menu has no name for. */
export function deniedLabel(t: (key: MessageKey) => string, method: string, route: string): string {
  const segment = (route.split('/')[0] ?? '').replace(/-/g, '').toLowerCase();
  const key = MONEY_AREAS[route.split('/')[0] ?? ''] ?? AREAS[segment];

  return `${key ? t(key) : route}: ${t(VERBS[method] ?? 'activity.verb.act')}`;
}
