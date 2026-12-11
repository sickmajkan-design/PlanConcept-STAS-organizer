import { apiClient } from './client';
import { branchScope } from './branchScope';
import { listParams } from './resource';

export type ExportLanguage = 'sr' | 'en';

export interface ExportQuery {
  from: string;
  to: string;
  /** Headings in this language. Serbian when unset. */
  language?: ExportLanguage;
  /** One business unit; defaults to the one chosen in the header. */
  branchId?: string;
}

export interface TimeEntryExportQuery extends ExportQuery {
  employeeId?: string;
  projectId?: string;
  approvedOnly?: boolean;
}

export interface AbsenceExportQuery extends ExportQuery {
  employeeId?: string;
  status?: string;
  type?: string;
}

export interface FinanceEntryExportQuery extends ExportQuery {
  employeeId?: string;
  projectId?: string;
  kind?: string;
}

/** A snapshot of a directory as it stands now — no period, just its own filter. */
export interface DirectoryExportQuery {
  search?: string;
  status?: string;
  language?: ExportLanguage;
  /** One business unit; defaults to the one chosen in the header. */
  branchId?: string;
}

/**
 * Fetches a spreadsheet and hands it to the browser as a download.
 *
 * The endpoints need a bearer token, so a plain `<a href>` cannot reach them —
 * the browser would send that request without the token and get a 401. Going
 * through the authenticated client and wrapping the bytes in a blob URL is the
 * only way a private export downloads at all.
 *
 * The file name comes from the server rather than being guessed here, so the
 * period in the name always matches the period in the file.
 */
async function download(url: string, query: object, byBranch = false, aboutPeople = false): Promise<void> {
  const response = await apiClient.request<Blob>({
    method: 'GET',
    url,
    // An export that can be narrowed to a business unit follows the header's choice, unless the
    // caller names one.
    params: listParams(
      byBranch
        ? {
            branchId: branchScope.id,
            // Hours and pay can be counted by the unit that employed the person instead of the site.
            basis: aboutPeople && branchScope.id && branchScope.basis === 'Employer' ? 'Employer' : undefined,
            ...query,
          }
        : query,
    ),
    responseType: 'blob',
  });

  const objectUrl = URL.createObjectURL(response.data);

  try {
    const link = document.createElement('a');
    link.href = objectUrl;
    link.download = fileNameFrom(response.headers['content-disposition']) ?? 'export.xlsx';
    link.click();
  } finally {
    // Revoked immediately: the click has already handed the blob to the
    // download manager, and holding it would keep the whole file in memory
    // for as long as the tab is open.
    URL.revokeObjectURL(objectUrl);
  }
}

/**
 * Reads the file name out of `Content-Disposition`.
 *
 * Prefers `filename*`, which is the RFC 5987 form and the only one that
 * survives a non-ASCII name. Our names are ASCII by construction, so the plain
 * `filename` is the usual hit — but reading the encoded one first costs
 * nothing and stops this being wrong the day that changes.
 */
function fileNameFrom(header: unknown): string | null {
  if (typeof header !== 'string') return null;

  const encoded = /filename\*=UTF-8''([^;]+)/i.exec(header);
  if (encoded) return decodeURIComponent(encoded[1]);

  const plain = /filename="?([^";]+)"?/i.exec(header);
  return plain ? plain[1] : null;
}

export const exportsApi = {
  /** One month of the ledger, section by section, with the summary on a second sheet. */
  ledger: (id: string) => download(`/api/v1/ledgers/${id}/export`, {}),

  /** The book of money, as filtered on the screen, for the accountant. */
  book: (query: object) => download('/api/v1/book/entries/export', query, true),

  /** The book as filtered, plus the documents filed on its lines, as one ZIP. */
  bookPackage: (query: object) => download('/api/v1/book/entries/package', query, true),

  // `false` is sent as text: listParams drops a boolean false, and the server's default is approved only.
  timeEntries: (query: TimeEntryExportQuery) =>
    download(
      '/api/v1/exports/time-entries',
      { ...query, approvedOnly: query.approvedOnly === false ? 'false' : query.approvedOnly },
      true,
      true,
    ),

  projectCosts: (query: ExportQuery & { projectId?: string }) =>
    download('/api/v1/exports/project-costs', query, true),

  vehicleCosts: (query: ExportQuery & { vehicleId?: string }) =>
    download('/api/v1/exports/vehicle-costs', query, true),

  toolCosts: (query: ExportQuery & { toolId?: string }) =>
    download('/api/v1/exports/tool-costs', query, true),

  materialMovements: (query: ExportQuery & { materialId?: string; projectId?: string }) =>
    download('/api/v1/exports/material-movements', query, true),

  /** The schedule on paper: a row per person, a column per day, and what each site has each day. At most 62 days. */
  schedule: (query: ExportQuery) => download('/api/v1/exports/schedule', query, true),

  absences: (query: AbsenceExportQuery) => download('/api/v1/exports/absences', query),

  financeEntries: (query: FinanceEntryExportQuery) =>
    download('/api/v1/exports/finance-entries', query, true, true),

  employees: (query: DirectoryExportQuery) => download('/api/v1/exports/employees', query, true),

  projects: (query: DirectoryExportQuery) => download('/api/v1/exports/projects', query, true),

  vehicles: (query: DirectoryExportQuery) => download('/api/v1/exports/vehicles', query, true),

  tools: (query: DirectoryExportQuery) => download('/api/v1/exports/tools', query, true),
};
