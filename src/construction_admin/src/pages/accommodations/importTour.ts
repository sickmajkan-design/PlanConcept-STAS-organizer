import type { AccommodationImportPreview, AccommodationImportRow } from '../../api/types';

/** The steps of the guide through the import, with what each one lights up. */
export const IMPORT_TOUR = [
  { key: 'welcome' },
  { key: 'employees' },
  { key: 'template', target: '[data-tour="template"]' },
  { key: 'rows' },
  { key: 'choose', target: '[data-tour="choose"]' },
  { key: 'summary', target: '[data-tour="summary"]' },
  { key: 'creates', target: '[data-tour="preview"] tbody tr:first-child td:nth-child(6)' },
  { key: 'problem', target: '[data-tour="preview"] tbody tr:last-child td:last-child' },
  { key: 'commit', target: '[data-tour="commit"]' },
  { key: 'done' },
] as const;

/** From this step on the page shows the example below, so there is something to point at without a file. */
export const IMPORT_TOUR_PREVIEW_FROM = IMPORT_TOUR.findIndex((step) => step.key === 'summary');

const row: AccommodationImportRow = {
  rowNumber: 2,
  address: 'Gartenstraße 18, 68219 Mannheim',
  name: null,
  city: 'Mannheim',
  type: 'Apartment',
  monthlyRent: 950,
  employeeText: 'Amar Hodžić',
  employeeName: 'Amar Hodžić',
  companyName: 'SPIE GmbH',
  projectText: 'Škola Lindenweg',
  moveIn: '2026-12-01',
  moveOut: null,
  createsAccommodation: true,
  createsStay: true,
  createsCustomer: true,
  createsProject: true,
  status: 'Ready',
};

const second = { createsAccommodation: false, createsCustomer: false, createsProject: false };

/** Made-up rows: never sent to the server, and the import button stays off while they are shown. */
export const EXAMPLE_PREVIEW: AccommodationImportPreview = {
  totalRows: 3,
  newAccommodationCount: 1,
  newStayCount: 2,
  newCustomerCount: 1,
  newProjectCount: 1,
  problemCount: 1,
  rows: [
    row,
    { ...row, ...second, employeeText: 'Ivan Marić', employeeName: 'Ivan Marić' },
    {
      ...row,
      ...second,
      rowNumber: 3,
      employeeText: 'Petar Kovac',
      employeeName: null,
      createsStay: false,
      status: 'UnknownEmployee',
    },
  ],
};
