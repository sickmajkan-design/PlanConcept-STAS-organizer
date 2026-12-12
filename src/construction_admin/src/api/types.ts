/** Pagination envelope returned by every list endpoint. */
export interface PagedList<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

/** How much of the company's income, spending and profit an account may see. */
export const financeAccessLevels = ['None', 'StatisticsOnly', 'Full'] as const;
export type FinanceAccess = (typeof financeAccessLevels)[number];

export interface User {
  id: string;
  email: string;
  role: Role;
  employeeId: string | null;
  firstName: string | null;
  lastName: string | null;
  lastLoginAt: string | null;
  /** Whether this account may see a customer's tax ID, registration number and VAT number. */
  canViewCustomerTaxDetails: boolean;
  /** A SuperAdmin always reads "Full". */
  financeAccess: FinanceAccess;
  /** Whether the account may open the book of money (Evidencija). A SuperAdmin always may. */
  bookAccess?: boolean;
  /** Whether a foreman may move people within their own business unit. */
  canPlan?: boolean;
  /** Whether signing in needs a code from an authenticator app. */
  mfaEnabled?: boolean;
}

export interface AuthResponse {
  accessToken: string;
  accessTokenExpiresAt: string;
  refreshToken: string;
  refreshTokenExpiresAt: string;
  user: User;
  /**
   * The password was right but a code is still owed. The token fields are then
   * empty and `mfaToken` goes to the second step together with the code.
   */
  mfaRequired?: boolean;
  mfaToken?: string | null;
  /** This role is expected to use a second factor and has none yet. */
  mfaEnrollmentRequired?: boolean;
}

export interface MfaSetup {
  /** The shared secret, base32, for typing into an authenticator by hand. */
  secret: string;
  /** The `otpauth://` link a QR code carries. */
  provisioningUri: string;
}

export interface MfaStatus {
  /** The server has an encryption key, so a factor can be set up. */
  available: boolean;
  /** This account's role is expected to use one. */
  required: boolean;
}

export interface MfaEnabled {
  recoveryCodes: string[];
}

export const roles = [
  'SuperAdmin',
  'Admin',
  'ProjectManager',
  'Foreman',
  'Worker',
  'Customer',
] as const;

export type Role = (typeof roles)[number];

/** Org-chart ranks, most senior first — the order the Hierarchy page draws them in. */
export const organizationRanks = [
  'Owner',
  'ExecutiveDirector',
  'Director',
  'DeputyDirector',
  'FinanceManager',
  'ProcurementManager',
  'LogisticsManager',
  'HrManager',
  'ProjectManager',
  'Foreman',
  'Worker',
] as const;

export type OrganizationRank = (typeof organizationRanks)[number];

/** A staff login with no employee record behind it. Shown, but it cannot hold a rank. */
export interface UnlinkedAccount {
  userId: string;
  email: string;
  role: Role;
}

export interface OrganizationHierarchy {
  people: OrganizationHierarchyNode[];
  /** Filled for Admin and above only. */
  unlinkedAccounts: UnlinkedAccount[];
}

/** One person on the org chart. `role` is null for an employee with no login of their own. */
export interface OrganizationHierarchyNode {
  employeeId: string;
  fullName: string;
  position: string;
  /** Picked by hand; null means the page places them by `role` where that is unambiguous. */
  rank: OrganizationRank | null;
  role: Role | null;
  /** The business unit that employs the person now; null when none. */
  branchId: string | null;
}

export const employeeStatuses = [
  'Active',
  'OnLeave',
  'Suspended',
  'Terminated',
] as const;

export type EmployeeStatus = (typeof employeeStatuses)[number];

export const employeeTypes = ['Employee', 'Subcontractor'] as const;

export type EmployeeType = (typeof employeeTypes)[number];

export const projectStatuses = [
  'Planned',
  'Active',
  'OnHold',
  'Completed',
  'Cancelled',
] as const;

export type ProjectStatus = (typeof projectStatuses)[number];

export interface Employee {
  id: string;
  employeeNumber: string;
  firstName: string;
  lastName: string;
  fullName: string;
  phone: string | null;
  email: string | null;
  address: string | null;
  dateOfBirth: string | null;
  employmentDate: string;
  position: string;
  status: EmployeeStatus;
  /** Direct employee or subcontractor. */
  type: EmployeeType;
  /** The contractor's own firm; null for an employee. */
  contractorCompany: string | null;
  /** `YYYY-MM-DD`: end of a contractor's engagement (the start is employmentDate); null means open-ended. */
  engagementEndDate: string | null;
  /** Where they sit on the org chart, if somebody picked. */
  rank: OrganizationRank | null;
  /** Every project this employee is currently posted to. Empty means unassigned. */
  currentProjectNames: string[];
  /** The business unit that employs them now (poslovna jedinica); null when they are in none. */
  branchId: string | null;
  branchName: string | null;
  branchColor: string | null;
  createdAt: string;
  updatedAt: string | null;
}

/** One stretch of employment of a person in a business unit. */
export interface EmployeeBranchPeriod {
  id: string;
  branchId: string;
  branchName: string;
  branchColor: string;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while the employment in the unit is ongoing. */
  endDate: string | null;
}

export interface EmployeeProjectAssignment {
  projectId: string;
  projectName: string;
  projectStatus: ProjectStatus;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while the posting is still open. */
  endDate: string | null;
  assignedAt: string;
  /** Which of the client's companies this posting is worked for. Null: the client itself. */
  customerCompanyId: string | null;
  customerCompanyName: string | null;
  /** Hours paid for on this posting, from hourly finance entries. */
  workedHours: number;
  /** Days paid for on this posting, from daily finance entries. */
  workedDays: number;
  /** Null for a role the API doesn't show pay to. */
  totalPay: number | null;
}

export interface EmployeeDetail extends Employee {
  hasUserAccount: boolean;
  /** The units they have been employed in, most recent first. */
  branchHistory: EmployeeBranchPeriod[];
  projects: EmployeeProjectAssignment[];
  /** Postings that have ended, most recently closed first. */
  pastProjects: EmployeeProjectAssignment[];
}

export interface EmployeeInput {
  employeeNumber: string;
  firstName: string;
  lastName: string;
  phone?: string | null;
  email?: string | null;
  address?: string | null;
  dateOfBirth?: string | null;
  employmentDate: string;
  position: string;
  status: EmployeeStatus;
  type: EmployeeType;
  contractorCompany?: string | null;
  engagementEndDate?: string | null;
  /** On creation only: the unit that employs them, from their employment date. */
  branchId?: string | null;
}

export type ProjectKind = 'Main' | 'Sub';

export const projectBillingModes = ['Hourly', 'FlatRate', 'Measured'] as const;
export type ProjectBillingMode = (typeof projectBillingModes)[number];

export interface Project {
  id: string;
  name: string;
  description: string | null;
  customerId: string | null;
  customerName: string | null;
  /** The customer's country (two letters), not the site's. */
  customerCountryCode: string | null;
  /** The business unit (poslovna jedinica) the project belongs to. */
  branchId: string | null;
  branchName: string | null;
  branchColor: string | null;
  parentProjectId: string | null;
  parentProjectName: string | null;
  /** "Main" when this project has no parent, "Sub" otherwise. */
  kind: ProjectKind;
  /** How many sub-projects this project has. Always 0 for a Sub project. */
  subProjectCount: number;
  address: string | null;
  siteContactPhone: string | null;
  latitude: number | null;
  longitude: number | null;
  /** ISO 3166-1 alpha-2 (e.g. "BA") — which country's holiday calendar applies here. */
  countryCode: string | null;
  /** The site's expected daily clock-in time, in UTC (`HH:mm:ss`), if one is set. */
  shiftStartTime: string | null;
  /** The crew works Saturdays / Sundays here (weekdays always count). */
  worksSaturdays: boolean;
  worksSundays: boolean;
  startDate: string | null;
  endDate: string | null;
  status: ProjectStatus;
  /** Money: null unless the account holds the finance grant. */
  contractValue: number | null;
  /** What the client is charged per hour. Money: null unless the account has the finance grant. */
  clientHourlyRate: number | null;
  /** How the client is billed: by the hour, a fixed sum, or measured work. */
  billingMode: ProjectBillingMode;
  employeeCount: number;
  createdAt: string;
  updatedAt: string | null;
}

export interface ProjectEmployee {
  employeeId: string;
  employeeNumber: string;
  fullName: string;
  position: string;
  status: EmployeeStatus;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while the posting is still open. */
  endDate: string | null;
  assignedAt: string;
  /** Which of the client's companies this posting is worked for. Null: the client itself. */
  customerCompanyId: string | null;
  customerCompanyName: string | null;
  /** Hours paid for on this posting, from hourly finance entries. */
  workedHours: number;
  /** Days paid for on this posting, from daily finance entries. */
  workedDays: number;
  /** Null for a role the API doesn't show pay to. */
  totalPay: number | null;
}

export interface ProjectDetail extends Project {
  employees: ProjectEmployee[];
  /** Crew whose posting here has ended, most recently closed first. */
  pastEmployees: ProjectEmployee[];
}

export const branchKinds = ['LegalEntity', 'RepresentativeOffice'] as const;
export type BranchKind = (typeof branchKinds)[number];

/** One of the operator's own business units (poslovna jedinica) — never a client's company. */
export interface Branch {
  id: string;
  name: string;
  /** Hex colour (#RRGGBB) of the dot shown before the name. */
  color: string;
  isActive: boolean;
  /** A separate legal entity, or a representative office that uses the company's numbers where it has none. */
  kind: BranchKind;
  /** A unit with projects can only be switched off, not deleted. */
  projectCount: number;
  /** How many employees the unit employs now. */
  employeeCount: number;
  /** The unit this one stands under; null when it stands directly under the company. */
  parentBranchId: string | null;
  /** The employee who runs the unit. */
  headEmployeeId: string | null;
  headEmployeeName: string | null;
  /** The unit has its own logo, and optionally one for the dark theme. */
  hasLogo: boolean;
  hasDarkLogo: boolean;
  /** Changes whenever the logo does; goes into the picture's address so a new logo shows at once. */
  logoVersion: number | null;
  /** The unit whose logo stands for "all business units". At most one. */
  isMain: boolean;
  // The rest is for management only; anyone else gets null.
  legalName: string | null;
  address: string | null;
  city: string | null;
  postalCode: string | null;
  /** ISO 3166-1 alpha-2. */
  countryCode: string | null;
  /** Tax details: null unless the account may see them. */
  taxId: string | null;
  registrationNumber: string | null;
  vatNumber: string | null;
  ownerName: string | null;
  contactPerson: string | null;
  phone: string | null;
  email: string | null;
  note: string | null;
}

export interface BranchInput {
  name: string;
  color: string;
  isActive: boolean;
  kind: BranchKind;
  legalName?: string | null;
  address?: string | null;
  city?: string | null;
  postalCode?: string | null;
  countryCode?: string | null;
  /** Only a SuperAdmin writes the tax details; from anyone else the server keeps what is stored. */
  taxId?: string | null;
  registrationNumber?: string | null;
  vatNumber?: string | null;
  ownerName?: string | null;
  contactPerson?: string | null;
  phone?: string | null;
  email?: string | null;
  note?: string | null;
  /** The unit this one is placed under; null puts it directly under the company. */
  parentBranchId?: string | null;
  headEmployeeId?: string | null;
}

export interface ProjectInput {
  name: string;
  description?: string | null;
  customerId?: string | null;
  /** Business unit; a sub-project always takes its parent's. */
  branchId?: string | null;
  /** Set to make this a sub-project of another (Main) project. */
  parentProjectId?: string | null;
  address?: string | null;
  siteContactPhone?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  countryCode?: string | null;
  shiftStartTime?: string | null;
  worksSaturdays?: boolean;
  worksSundays?: boolean;
  startDate?: string | null;
  endDate?: string | null;
  status: ProjectStatus;
  /** Only the finance grant sets these two; for anybody else the server keeps what is stored. */
  contractValue?: number | null;
  clientHourlyRate?: number | null;
  billingMode?: ProjectBillingMode;
}

export interface Customer {
  id: string;
  name: string;
  contactPerson: string | null;
  phone: string | null;
  email: string | null;
  address: string | null;
  note: string | null;
  /** Two-letter country code of the customer, or null when it was never entered. */
  countryCode: string | null;
  /**
   * Null both when it was never set and when the signed-in user may not see
   * it — the two look the same on purpose, since the API never sends the
   * real value to someone without the grant in the first place.
   */
  taxId: string | null;
  registrationNumber: string | null;
  vatNumber: string | null;
  /** How many projects (Main and Sub together) currently belong to this customer. */
  projectCount: number;
  createdAt: string;
  updatedAt: string | null;
}

export interface CustomerInput {
  name: string;
  /** Two-letter code; blank clears it. */
  countryCode?: string | null;
  contactPerson?: string | null;
  phone?: string | null;
  email?: string | null;
  address?: string | null;
  note?: string | null;
  /** Only ever applied by the API when the caller is a SuperAdmin — sent by anyone else, silently ignored. */
  taxId?: string | null;
  registrationNumber?: string | null;
  vatNumber?: string | null;
}

/**
 * The platform's own company profile — a singleton, not a per-record
 * resource. Readable by any signed-in role; only a SuperAdmin may write it.
 */
export interface CompanySettings {
  name: string | null;
  address: string | null;
  taxId: string | null;
  registrationNumber: string | null;
  vatNumber: string | null;
  phone: string | null;
  email: string | null;
  weeklyReportsForwardEmail: string | null;
  hasLogo: boolean;
  /** The organisation's time zone (IANA id): the calendar the whole platform keeps for it. */
  timeZoneId: string;
  updatedAt: string | null;
}

export interface CompanySettingsInput {
  name: string;
  address?: string | null;
  taxId?: string | null;
  registrationNumber?: string | null;
  vatNumber?: string | null;
  phone?: string | null;
  email?: string | null;
  weeklyReportsForwardEmail?: string | null;
  /** Left out, the zone stays as it is. */
  timeZoneId?: string;
}

/**
 * What the pre-login screen and the app sidebar need — reached with no auth
 * token at all, so this carries nothing beyond name and whether a logo
 * exists.
 */
export interface PublicCompanyBranding {
  name: string | null;
  hasLogo: boolean;
  /** The time zone, which the panel needs before anything is shown: it decides what day it is. */
  timeZoneId: string;
}

export interface ProjectRevenue {
  id: string;
  projectId: string;
  projectName: string;
  amount: number;
  /** `YYYY-MM-DD`. */
  occurredOn: string;
  note: string | null;
  recordedByName: string | null;
  createdAt: string;
}

export interface ProjectRevenueInput {
  projectId: string;
  amount: number;
  occurredOn?: string | null;
  note?: string | null;
}

export interface AnnualRealizationRow {
  projectId: string;
  projectName: string;
  status: ProjectStatus;
  contractValue: number;
  realizedThisYear: number;
  realizedToDate: number;
  remaining: number;
  percentOfContract: number | null;
}

export interface AnnualRealizationPlan {
  year: number;
  rows: AnnualRealizationRow[];
  totalContractValue: number;
  totalRealizedThisYear: number;
  totalRealizedToDate: number;
  totalRemaining: number;
  percentRealized: number | null;
}

export interface AssignmentBoardPosting {
  projectId: string;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while the posting is open-ended. */
  endDate: string | null;
}

export interface AssignmentBoardEquipment {
  id: string;
  name: string;
}

export interface AssignmentBoardEmployee {
  id: string;
  fullName: string;
  employeeNumber: string;
  position: string;
  /** Every posting this employee currently holds — never just one. */
  postings: AssignmentBoardPosting[];
  assignedTools: AssignmentBoardEquipment[];
  assignedVehicles: AssignmentBoardEquipment[];
}

export interface AssignmentBoardProject {
  id: string;
  name: string;
  status: ProjectStatus;
  customerId: string | null;
  /** Null when the project has no customer set. */
  customerName: string | null;
  parentProjectId: string | null;
  parentProjectName: string | null;
  /** "Main" when this project has no parent, "Sub" otherwise. */
  kind: ProjectKind;
  toolCount: number;
  vehicleCount: number;
}

export interface AssignmentBoard {
  employees: AssignmentBoardEmployee[];
  projects: AssignmentBoardProject[];
}

export interface EmployeeLocation {
  employeeId: string;
  employeeNumber: string;
  fullName: string;
  position: string;
  latitude: number;
  longitude: number;
  accuracy: number | null;
  timestamp: string;
}

/** Query shared by the paged list endpoints. */
export interface ListQuery {
  pageNumber: number;
  pageSize: number;
  search?: string;
  sortBy?: string;
  sortDescending?: boolean;
}

export const vehicleStatuses = [
  'Available',
  'Assigned',
  'InService',
  'OutOfService',
  'RentedOut',
] as const;

export type VehicleStatus = (typeof vehicleStatuses)[number];

export const fuelTypes = ['Petrol', 'Diesel', 'Electric', 'Hybrid', 'Lpg'] as const;

export type FuelType = (typeof fuelTypes)[number];

export const vehicleOwnershipTypes = ['Owned', 'Rented', 'Leased'] as const;

export type VehicleOwnershipType = (typeof vehicleOwnershipTypes)[number];

export interface Vehicle {
  id: string;
  /** Only on the answer to assigning the vehicle: the person has no valid driving licence on record. */
  driverLicenceWarning?: 'Missing' | 'Expired' | null;
  /** The business unit the vehicle belongs to in its own right; null follows its project. */
  branchId: string | null;
  branchName: string | null;
  branchColor: string | null;
  brand: string;
  model: string;
  registrationNumber: string;
  /** The company's own vehicle number (TD). Null only for vehicles created before the field existed. */
  tdNumber: string | null;
  vin: string | null;
  qrCode: string | null;
  /** Name of whatever GPS tracking platform this vehicle's tracker reports to. Free text. */
  gpsProvider: string | null;
  /** Deep link to this vehicle on its GPS provider's own site. Opened in a new tab. */
  gpsTrackingUrl: string | null;
  /** The last day the registration is valid (`YYYY-MM-DD`). Null when not entered. */
  registrationValidUntil: string | null;
  /** The last day of the rental or lease. Null for an owned vehicle or when no end is agreed. */
  rentedUntil: string | null;
  /** The last day the technical inspection is valid (`YYYY-MM-DD`). Null when not entered. */
  technicalInspectionValidUntil: string | null;
  /** The last day the insurance is valid (`YYYY-MM-DD`). Null when not entered. */
  insuranceValidUntil: string | null;
  /** When the next service is due (`YYYY-MM-DD`). Null when not entered. */
  nextServiceDue: string | null;
  fuelType: FuelType;
  status: VehicleStatus;
  ownershipType: VehicleOwnershipType;
  /** The rate currently in force, when `ownershipType` is Rented or Leased. */
  currentRentalMonthlyAmount: number | null;
  currentRentalProvider: string | null;
  /** Set when this vehicle is currently loaned out to another company. */
  currentRentalOutRenterName: string | null;
  /** When the vehicle that is out is due back, if agreed. */
  currentRentalOutExpectedEndDate: string | null;
  currentRentalOutDailyRate: number | null;
  currentRentalOutStartDate: string | null;
  /** Renter on the most recently closed rental-out loan. Null if never loaned out. */
  lastRentalOutRenterName: string | null;
  lastRentalOutEndDate: string | null;
  assignedEmployeeId: string | null;
  assignedEmployeeName: string | null;
  assignedEmployeeNumber: string | null;
  assignedProjectId: string | null;
  assignedProjectName: string | null;
  /** True when a vignette/tunnel/passage on this vehicle is unpaid, expired or about to expire. */
  hasExpiredOrExpiringTolls: boolean;
  tollCount: number;
  unpaidTollCount: number;
  /** `YYYY-MM-DD`: the earliest end of validity among the paid tolls, which may be past. */
  nextTollValidUntil: string | null;
  openFineCount: number;
  openFineTotal: number;
  overdueFineCount: number;
  createdAt: string;
  updatedAt: string | null;
}

export const vehicleTollTypes = ['Vignette', 'Tunnel', 'Passage'] as const;

export type VehicleTollType = (typeof vehicleTollTypes)[number];

/** The state the API works out against today's date; what the badge is driven by. */
export type VehicleTollComputedState = 'Unpaid' | 'Paid' | 'ExpiringSoon' | 'Expired';

/** A vignette, tunnel toll or road-passage charge carried by a vehicle. */
export interface VehicleToll {
  id: string;
  vehicleId: string;
  type: VehicleTollType;
  country: string;
  routeSegment: string | null;
  /** Stored status. Display `computedState` instead — it accounts for the date. */
  status: 'Unpaid' | 'Paid';
  /** Date-only, `YYYY-MM-DD`. */
  validUntil: string | null;
  computedState: VehicleTollComputedState;
  /** E-mail of the account that recorded the payment. */
  paidByUserName: string | null;
  paidAt: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface VehicleTollInput {
  type: VehicleTollType;
  country: string;
  routeSegment?: string | null;
}

export interface AddVehicleTollInput extends VehicleTollInput {
  vehicleId: string;
  /** Records the toll already paid; `validUntil` is then required. */
  markPaid: boolean;
  validUntil?: string | null;
}

export interface MarkVehicleTollPaidInput {
  validUntil: string;
}

export interface VehicleInput {
  branchId?: string | null;
  brand: string;
  model: string;
  registrationNumber: string;
  tdNumber?: string;
  registrationValidUntil?: string | null;
  rentedUntil?: string | null;
  technicalInspectionValidUntil?: string | null;
  insuranceValidUntil?: string | null;
  nextServiceDue?: string | null;
  vin?: string | null;
  qrCode?: string | null;
  gpsProvider?: string | null;
  gpsTrackingUrl?: string | null;
  fuelType: FuelType;
  status: VehicleStatus;
  ownershipType: VehicleOwnershipType;
}

export const toolStatuses = [
  'Available',
  'Assigned',
  'UnderRepair',
  'Lost',
  'Retired',
  'RentedOut',
] as const;

export type ToolStatus = (typeof toolStatuses)[number];

export const toolOwnershipTypes = ['Owned', 'Rented', 'Leased'] as const;

/** The kind of equipment the Schedule draws an icon for. A kit (kofer) needs none: it is recognised by itself. */
export const toolGroups = ['Other', 'BatterySet', 'MeasuringSet', 'CableSet'] as const;
export type ToolGroup = (typeof toolGroups)[number];

export type ToolOwnershipType = (typeof toolOwnershipTypes)[number];

export interface Tool {
  group: ToolGroup;
  id: string;
  /** The business unit the tool belongs to in its own right; null follows its project. */
  branchId: string | null;
  branchName: string | null;
  branchColor: string | null;
  name: string;
  category: string | null;
  serialNumber: string | null;
  qrCode: string | null;
  status: ToolStatus;
  ownershipType: ToolOwnershipType;
  /** A case of tools with a list of what is inside it. */
  isKit: boolean;
  kitItemCount: number;
  /** Worth of everything the case is made of, whatever its state. */
  kitTotalValue: number;
  /** The rate currently in force, when `ownershipType` is Rented or Leased. */
  currentRentalMonthlyAmount: number | null;
  currentRentalProvider: string | null;
  /** Set when this tool is currently loaned out to another company. */
  currentRentalOutRenterName: string | null;
  currentRentalOutDailyRate: number | null;
  currentRentalOutStartDate: string | null;
  /** Renter on the most recently closed rental-out loan. Null if never loaned out. */
  lastRentalOutRenterName: string | null;
  lastRentalOutEndDate: string | null;
  assignedEmployeeId: string | null;
  assignedEmployeeName: string | null;
  assignedEmployeeNumber: string | null;
  assignedProjectId: string | null;
  assignedProjectName: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface ToolInput {
  /** Left out, an older value stays. */
  group?: ToolGroup;
  /** Only when creating: makes it a case of tools. Never changed afterwards. */
  isKit?: boolean;
  branchId?: string | null;
  name: string;
  category?: string | null;
  serialNumber?: string | null;
  qrCode?: string | null;
  status: ToolStatus;
  ownershipType: ToolOwnershipType;
}

export interface Material {
  id: string;
  name: string;
  unit: string;
  quantity: number;
  warehouse: string | null;
  /** Reference price per unit — a planning figure, not what any delivery actually cost. */
  unitPrice: number | null;
  /** Reorder level: the office is told when stock falls below it. */
  minimumQuantity: number | null;
  projectId: string | null;
  projectName: string | null;
  lastUpdated: string;
  createdAt: string;
  updatedAt: string | null;
}

export type AccommodationImportRowStatus =
  | 'Ready'
  | 'MissingAddress'
  | 'InvalidType'
  | 'InvalidNumber'
  | 'InvalidDate'
  | 'UnknownEmployee'
  | 'StayConflict'
  | 'AlreadyImported'
  | 'TooLong';

export interface AccommodationImportRow {
  rowNumber: number;
  address: string | null;
  name: string | null;
  city: string | null;
  type: AccommodationType;
  monthlyRent: number | null;
  employeeText: string | null;
  employeeName: string | null;
  projectText: string | null;
  /** `YYYY-MM-DD`. */
  moveIn: string | null;
  moveOut: string | null;
  createsAccommodation: boolean;
  createsStay: boolean;
  companyName: string | null;
  createsCustomer: boolean;
  createsProject: boolean;
  projectId?: string | null;
  status: AccommodationImportRowStatus;
}

export interface AccommodationImportPreview {
  totalRows: number;
  newAccommodationCount: number;
  newStayCount: number;
  newCustomerCount: number;
  newProjectCount: number;
  problemCount: number;
  rows: AccommodationImportRow[];
}

export interface AccommodationImportResult {
  totalRows: number;
  createdAccommodations: number;
  createdStays: number;
  createdCustomers: number;
  createdProjects: number;
  skippedCount: number;
  skipped: AccommodationImportRow[];
}

export type MaterialImportRowStatus =
  | 'Ready'
  | 'NewMaterial'
  | 'MissingMaterialName'
  | 'UnknownMaterialNoUnit'
  | 'InvalidQuantity'
  | 'InvalidPrice'
  | 'MissingInvoiceNumber'
  | 'InvalidDate'
  | 'AlreadyImported';

export interface MaterialImportRow {
  rowNumber: number;
  materialName: string | null;
  unit: string | null;
  quantity: number | null;
  unitPrice: number | null;
  invoiceNumber: string | null;
  supplier: string | null;
  /** `YYYY-MM-DD`. */
  occurredOn: string | null;
  note: string | null;
  materialId: string | null;
  status: MaterialImportRowStatus;
}

export interface MaterialImportPreview {
  totalRows: number;
  readyCount: number;
  newMaterialCount: number;
  problemCount: number;
  rows: MaterialImportRow[];
}

export interface MaterialImportResult {
  totalRows: number;
  createdDeliveries: number;
  createdMaterials: number;
  skippedCount: number;
  skipped: MaterialImportRow[];
}

/** What a material has actually cost, worked out from its deliveries. */
export interface MaterialPricing {
  lastPurchasePrice: number | null;
  /** `YYYY-MM-DD`. */
  lastPurchasedOn: string | null;
  lastSupplier: string | null;
  /** Weighted by quantity over every priced delivery. */
  averagePurchasePrice: number | null;
  totalReceived: number;
}

export interface MaterialInput {
  /** Edit only: the stock the form was opened with, so an untouched field does not undo a delivery. */
  expectedQuantity?: number;
  name: string;
  unit: string;
  quantity: number;
  warehouse?: string | null;
  unitPrice?: number | null;
  minimumQuantity?: number | null;
  projectId?: string | null;
  /** New material only: the delivery the starting stock came in on. */
  invoiceNumber?: string | null;
  supplier?: string | null;
  purchaseUnitPrice?: number | null;
  /** `YYYY-MM-DD`. */
  receivedOn?: string | null;
  receiptNote?: string | null;
}

/**
 * An account as the user-administration screens see it.
 *
 * Distinct from `User`, which is the signed-in operator's own profile from
 * `/api/v1/auth/me`. Keeping them apart stops "the current user" and "a row in
 * the accounts table" drifting into one type that is right for neither.
 */
export interface UserAccount {
  id: string;
  email: string;
  role: Role;
  isActive: boolean;
  lastLoginAt: string | null;
  lockoutEndsAt: string | null;
  employeeId: string | null;
  employeeName: string | null;
  /** Set only for a Customer-role account. */
  customerId: string | null;
  customerName: string | null;
  /** Days of warning before a document lapses. Null means the system default. Admin/SuperAdmin only. */
  documentExpiryReminderDays: number | null;
  /** Whether this account may see a customer's tax ID, registration number and VAT number. */
  canViewCustomerTaxDetails: boolean;
  financeAccess: FinanceAccess;
  bookAccess?: boolean;
  canPlan?: boolean;
  createdAt: string;
}

export interface UserAccountInput {
  email: string;
  role: Role;
  employeeId?: string | null;
  customerId?: string | null;
  documentExpiryReminderDays?: number | null;
  /** Only a SuperAdmin caller may actually change this — sent by anyone else, the API leaves it as it was. */
  canViewCustomerTaxDetails?: boolean;
  /** SuperAdmin only, like the flag above; omitted leaves it as it was. */
  financeAccess?: FinanceAccess;
  /** SuperAdmin only; omitted leaves it as it was. Opens the book of money (Evidencija). */
  bookAccess?: boolean;
  /** Lets a foreman move people within their own business unit. Ignored for any other role. */
  canPlan?: boolean;
}

export interface CreateUserAccountInput extends UserAccountInput {
  password: string;
}

export const timeEntryStatuses = [
  'InProgress',
  'Submitted',
  'Approved',
  'Rejected',
] as const;

export type TimeEntryStatus = (typeof timeEntryStatuses)[number];

export const workTypes = [
  'Regular',
  'Overtime',
  'Weekend',
  'PublicHoliday',
  'Travel',
] as const;

export type WorkType = (typeof workTypes)[number];

export interface TimeEntry {
  id: string;
  employeeId: string;
  employeeIsContractor: boolean;
  employeeName: string;
  projectId: string | null;
  projectName: string | null;
  startedAt: string;
  endedAt: string | null;
  breakMinutes: number;
  /** Null while the shift is still running. */
  workedMinutes: number | null;
  workType: WorkType;
  status: TimeEntryStatus;
  note: string | null;
  startLatitude: number | null;
  startLongitude: number | null;
  endLatitude: number | null;
  endLongitude: number | null;
  /** Null when the entry or the project has no coordinates to compare. */
  locationCorrect: boolean | null;
  /** Null when the project has no expected shift start time set. */
  timeCorrect: boolean | null;
  reviewedByName: string | null;
  reviewedAt: string | null;
  reviewNote: string | null;
  autoClosed: boolean;
  /** Started from the browser rather than the phone app. */
  viaWeb: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface TimeEntryInput {
  employeeId: string;
  projectId?: string | null;
  startedAt: string;
  endedAt?: string | null;
  breakMinutes: number;
  workType: WorkType;
  note?: string | null;
}

export interface TimeEntrySummaryRow {
  employeeId: string;
  employeeName: string;
  projectId: string | null;
  projectName: string | null;
  entryCount: number;
  totalMinutes: number;
  approvedMinutes: number;
  pendingCount: number;
}

export interface TimeEntrySummary {
  from: string;
  to: string;
  rows: TimeEntrySummaryRow[];
  totalMinutes: number;
  approvedMinutes: number;
  pendingCount: number;
}

export const attachmentOwnerTypes = [
  'Employee',
  'Project',
  'Vehicle',
  'Tool',
  'WorkItem',
  'VehicleExpense',
  'MaterialMovement',
  'EmployeeRate',
  'FinanceEntry',
  'ToolExpense',
  'VehicleRentalRate',
  'GeneralExpense',
  'Accommodation',
  'AccommodationRate',
  'ToolRentalRate',
  'Refund',
  'SignedTimesheet',
  'BookEntry',
] as const;

export type AttachmentOwnerType = (typeof attachmentOwnerTypes)[number];

export const attachmentCategories = [
  'Contract',
  'Certificate',
  'MedicalCheck',
  'Licence',
  'Insurance',
  'SiteDocument',
  'Photo',
  'Identity',
  'Visa',
  'Diploma',
  'Other',
] as const;

export type AttachmentCategory = (typeof attachmentCategories)[number];

export interface Attachment {
  id: string;
  fileName: string;
  contentType: string;
  sizeBytes: number;
  category: AttachmentCategory;
  description: string | null;
  /** A short heading shown instead of the file name when set. */
  title: string | null;
  /** Free labels for finding the document again. */
  tags: string[];
  /** `YYYY-MM-DD`, or null for anything that does not lapse. */
  expiresAt: string | null;
  /** `YYYY-MM-DD` — a legal retention requirement, null if none applies. */
  retainUntil: string | null;
  /** The document's own reminder lead times, days before it lapses; empty when the general rule applies. */
  reminderDays: number[];
  /** True when the person it is about (or the vehicle's driver) may open it in the app. */
  sharedWithEmployee: boolean;
  ownerType: AttachmentOwnerType;
  ownerId: string;
  ownerName: string | null;
  uploadedByName: string | null;
  createdAt: string;
}

export const workItemKinds = ['Task', 'Defect'] as const;

export type WorkItemKind = (typeof workItemKinds)[number];

export const workItemStatuses = [
  'Open',
  'InProgress',
  'Resolved',
  'Closed',
  'Cancelled',
] as const;

export type WorkItemStatus = (typeof workItemStatuses)[number];

export const workItemPriorities = ['Low', 'Normal', 'High', 'Urgent'] as const;

export type WorkItemPriority = (typeof workItemPriorities)[number];

export interface WorkItem {
  id: string;
  kind: WorkItemKind;
  title: string;
  description: string | null;
  projectId: string | null;
  projectName: string | null;
  assignedEmployeeId: string | null;
  assignedEmployeeName: string | null;
  priority: WorkItemPriority;
  status: WorkItemStatus;
  /** `YYYY-MM-DD`. */
  dueDate: string | null;
  latitude: number | null;
  longitude: number | null;
  requiresAcknowledgment: boolean;
  createdByName: string | null;
  resolvedByName: string | null;
  resolvedAt: string | null;
  attachmentCount: number;
  isFinished: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface WorkItemInput {
  kind: WorkItemKind;
  title: string;
  description?: string | null;
  projectId?: string | null;
  assignedEmployeeId?: string | null;
  priority: WorkItemPriority;
  dueDate?: string | null;
  latitude?: number | null;
  longitude?: number | null;
  requiresAcknowledgment?: boolean;
}

export const absenceTypes = [
  'AnnualLeave',
  'SickLeave',
  'UnpaidLeave',
  'PaidSpecialLeave',
  'Training',
  'Other',
] as const;

export type AbsenceType = (typeof absenceTypes)[number];

export const absenceStatuses = [
  'Requested',
  'Approved',
  'Rejected',
  'Cancelled',
] as const;

export type AbsenceStatus = (typeof absenceStatuses)[number];

export interface Absence {
  id: string;
  employeeId: string;
  employeeIsContractor: boolean;
  employeeName: string;
  type: AbsenceType;
  status: AbsenceStatus;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, inclusive. */
  endDate: string;
  /** Calendar days covered, both ends included. */
  dayCount: number;
  reason: string | null;
  requestedByName: string | null;
  reviewedByName: string | null;
  reviewedAt: string | null;
  reviewNote: string | null;
  /** `YYYY-MM-DD`. Set together with `proposedEndDate` while a change awaits confirmation. */
  proposedStartDate: string | null;
  /** `YYYY-MM-DD`, inclusive. */
  proposedEndDate: string | null;
  proposedReason: string | null;
  proposedByName: string | null;
  /** True when the employee proposed the change (so management must confirm it), false when management did (so the employee must). */
  proposedByEmployee: boolean;
  proposedAt: string | null;
  /** Derived from `proposedStartDate` — a convenience the DTO also computes. */
  hasPendingEdit: boolean;
  createdAt: string;
}

/** An employee's annual leave for one year, in working days. */
export interface AbsenceBalance {
  employeeId: string;
  year: number;
  /** Everything that may be used as of today: the year's right, corrections and carried-over days not yet expired. */
  allowanceDays: number;
  usedDays: number;
  remainingDays: number;
  /** The year's own right (pro rata in the year of starting). */
  entitlementDays: number;
  adjustmentDays: number;
  carriedOverDays: number;
  carriedOverUsedDays: number;
  carriedOverExpiredDays: number;
  /** `YYYY-MM-DD` — the first day a carried-over day can no longer be used. */
  carryOverExpiresOn: string;
  carryingIntoNextYearDays: number;
}

/** One manual correction of somebody's annual leave. */
export interface LeaveAdjustment {
  id: string;
  employeeId: string;
  year: number;
  days: number;
  reason: string;
  createdAt: string;
  createdBy: string | null;
}

export interface LeaveAdjustmentInput {
  employeeId: string;
  year: number;
  days: number;
  reason: string;
}

/** What the firm decided about leave. The amount is money, so it needs the finance grant. */
export interface LeaveSettings {
  annualLeaveDailyRate: number | null;
  holidayCountryCode: string | null;
}

export interface AbsenceInput {
  /** Omitted books the caller's own leave. */
  employeeId?: string | null;
  type: AbsenceType;
  startDate: string;
  endDate: string;
  reason?: string | null;
  /** Records it as already granted. Supervisors only. */
  approve?: boolean;
  /** With `approve`: take the person off their accommodation. Left out: annual leave does, others do not. */
  releaseAccommodation?: boolean;
  /** With `approve`: book them back into the same place the day after. Left out: yes. */
  returnToAccommodation?: boolean;
}

/**
 * A posting on the board, already clipped to the window being shown, so the
 * bar can be drawn without re-deriving where it starts.
 */
export interface ScheduleAssignment {
  id: string;
  projectId: string;
  projectName: string;
  from: string;
  to: string;
  /** True when the posting runs on past the end of the window. */
  continuesAfter: boolean;
}

export interface ScheduleAbsence {
  id: string;
  type: AbsenceType;
  from: string;
  to: string;
}

export interface ScheduleRow {
  employeeId: string;
  isContractor: boolean;
  employeeName: string;
  position: string;
  assignments: ScheduleAssignment[];
  /** Only granted leave. A request nobody has answered is not on the board. */
  absences: ScheduleAbsence[];
}

export interface Schedule {
  from: string;
  to: string;
  rows: ScheduleRow[];
}

export const materialMovementKinds = ['In', 'Out', 'Adjustment'] as const;

export type MaterialMovementKind = (typeof materialMovementKinds)[number];

export const toolExpenseKinds = ['Repair', 'Maintenance', 'Calibration', 'Other'] as const;

export type ToolExpenseKind = (typeof toolExpenseKinds)[number];

export interface ToolExpense {
  id: string;
  toolId: string;
  toolName: string;
  kind: ToolExpenseKind;
  amount: number;
  /** `YYYY-MM-DD`. */
  occurredOn: string;
  supplier: string | null;
  note: string | null;
  recordedByName: string | null;
  createdAt: string;
}

export interface ToolExpenseInput {
  toolId: string;
  kind: ToolExpenseKind;
  amount: number;
  occurredOn?: string | null;
  supplier?: string | null;
  note?: string | null;
}

export const vehicleExpenseKinds = [
  'Fuel',
  'Service',
  'Repair',
  'Insurance',
  'Registration',
  'Other',
] as const;

export type VehicleExpenseKind = (typeof vehicleExpenseKinds)[number];

export const vehicleExpenseStatuses = ['Pending', 'Approved', 'Rejected'] as const;

export type VehicleExpenseStatus = (typeof vehicleExpenseStatuses)[number];

export const rateTypes = ['Hourly', 'Daily'] as const;

export type RateType = (typeof rateTypes)[number];

export interface EmployeeRate {
  id: string;
  employeeId: string;
  employeeName: string;
  rateType: RateType;
  /** Set when `rateType` is Hourly; null otherwise. */
  hourlyRate: number | null;
  /** Cost per hour on a Saturday or Sunday. Null means no premium. Hourly only. */
  weekendHourlyRate: number | null;
  /** Cost per hour on a listed public holiday. Null means no premium. Hourly only. */
  holidayHourlyRate: number | null;
  /** Cost per hour for a shift tagged Overtime. Null means no premium. Hourly only. */
  overtimeHourlyRate: number | null;
  /** Cost per hour for a shift tagged Travel. Null means no premium. Hourly only. */
  travelHourlyRate: number | null;
  /** Set when `rateType` is Daily; null otherwise. */
  dailyRate: number | null;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while it is the rate in force. */
  endDate: string | null;
  note: string | null;
  setByName: string | null;
  createdAt: string;
}

export interface EmployeeRateInput {
  employeeId: string;
  rateType: RateType;
  /** Required when `rateType` is Hourly. */
  hourlyRate?: number | null;
  weekendHourlyRate?: number | null;
  holidayHourlyRate?: number | null;
  overtimeHourlyRate?: number | null;
  travelHourlyRate?: number | null;
  /** Required when `rateType` is Daily. */
  dailyRate?: number | null;
  startDate?: string | null;
  endDate?: string | null;
  note?: string | null;
}

export interface VehicleRentalRate {
  id: string;
  vehicleId: string;
  vehicleName: string;
  monthlyAmount: number;
  provider: string | null;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while it is the rate in force. */
  endDate: string | null;
  note: string | null;
  setByName: string | null;
  createdAt: string;
}

export interface VehicleRentalRateInput {
  vehicleId: string;
  monthlyAmount: number;
  provider?: string | null;
  startDate?: string | null;
  endDate?: string | null;
  note?: string | null;
}

export interface ToolRentalRate {
  id: string;
  toolId: string;
  toolName: string;
  monthlyAmount: number;
  provider: string | null;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while it is the rate in force. */
  endDate: string | null;
  note: string | null;
  setByName: string | null;
  createdAt: string;
}

export interface ToolRentalRateInput {
  toolId: string;
  monthlyAmount: number;
  provider?: string | null;
  startDate?: string | null;
  endDate?: string | null;
  note?: string | null;
}

/** The company's own vehicle loaned out to another company — the revenue direction, opposite `VehicleRentalRate`. */
export interface VehicleRentalOut {
  id: string;
  vehicleId: string;
  vehicleName: string;
  customerId: string | null;
  /** The linked customer's name when set, the free-text `renterName` otherwise. */
  renterDisplayName: string;
  renterName: string;
  dailyRate: number;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while the vehicle has not come back. */
  endDate: string | null;
  /** `YYYY-MM-DD`: when it is due back, if that was agreed. */
  expectedEndDate: string | null;
  isOpen: boolean;
  note: string | null;
  setByName: string | null;
  createdAt: string;
}

export interface VehicleRentalOutInput {
  vehicleId: string;
  customerId?: string | null;
  renterName: string;
  dailyRate: number;
  startDate?: string | null;
  expectedEndDate?: string | null;
  note?: string | null;
}

/** Narrow correction only — never touches `endDate` or the vehicle's status. Returning is a separate action. */
export interface UpdateVehicleRentalOutInput {
  customerId?: string | null;
  renterName: string;
  dailyRate: number;
  startDate: string;
  expectedEndDate?: string | null;
  note?: string | null;
}

/** Fields on a `PUT .../return`. */
export interface ReturnRentalOutInput {
  endDate?: string | null;
}

export interface VehicleRentalOutSummary {
  count: number;
  openCount: number;
  totalValue: number;
}

/** The company's own tool loaned out to another company. See `VehicleRentalOut` for the full shape. */
export interface ToolRentalOut {
  id: string;
  toolId: string;
  toolName: string;
  customerId: string | null;
  renterDisplayName: string;
  renterName: string;
  dailyRate: number;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while the tool has not come back. */
  endDate: string | null;
  isOpen: boolean;
  note: string | null;
  setByName: string | null;
  createdAt: string;
}

export interface ToolRentalOutInput {
  toolId: string;
  customerId?: string | null;
  renterName: string;
  dailyRate: number;
  startDate?: string | null;
  note?: string | null;
}

/** Narrow correction only — never touches `endDate` or the tool's status. Returning is a separate action. */
export interface UpdateToolRentalOutInput {
  customerId?: string | null;
  renterName: string;
  dailyRate: number;
  startDate: string;
  note?: string | null;
}

export interface ToolRentalOutSummary {
  count: number;
  openCount: number;
  totalValue: number;
}

export interface MaterialMovement {
  id: string;
  materialId: string;
  materialName: string;
  unit: string;
  kind: MaterialMovementKind;
  /** Positive for a delivery or an issue; signed for a correction. */
  quantity: number;
  unitPrice: number | null;
  totalCost: number | null;
  projectId: string | null;
  projectName: string | null;
  /** `YYYY-MM-DD`. */
  occurredOn: string;
  note: string | null;
  invoiceNumber: string | null;
  supplier: string | null;
  recordedByName: string | null;
  createdAt: string;
}

export interface MaterialMovementInput {
  materialId: string;
  kind: MaterialMovementKind;
  quantity: number;
  unitPrice?: number | null;
  projectId?: string | null;
  occurredOn?: string | null;
  note?: string | null;
  invoiceNumber?: string | null;
  supplier?: string | null;
}

export interface VehicleExpense {
  id: string;
  vehicleId: string;
  vehicleName: string;
  kind: VehicleExpenseKind;
  amount: number;
  /** `YYYY-MM-DD`. */
  occurredOn: string;
  /** Only ever set on a fill-up. */
  litres: number | null;
  pricePerLitre: number | null;
  odometerKm: number | null;
  /** What was pumped (diesel, AdBlue, ...). Only ever set on a fill-up. */
  fuelProductType: string | null;
  /** The fuel card the driver paid with, as typed. Only ever set on a fill-up. */
  fuelCardNumber?: string | null;
  supplier: string | null;
  note: string | null;
  recordedByName: string | null;
  createdAt: string;
  status: VehicleExpenseStatus;
  /** Set only on a rejection. */
  reviewNote: string | null;
  reviewedByName: string | null;
  reviewedAt: string | null;
}

export interface ReviewVehicleExpenseInput {
  approve: boolean;
  /** Required when `approve` is false. */
  note?: string | null;
  /** Required to reverse an earlier decision, rather than review a pending one. */
  confirm?: boolean;
}

/** A fill-up whose consumption looks off against that vehicle's own history. */
export interface FuelConsumptionFlag {
  expenseId: string;
  vehicleId: string;
  vehicleName: string;
  /** `YYYY-MM-DD`. */
  occurredOn: string;
  distanceKm: number;
  litres: number;
  litresPer100Km: number;
  /** The vehicle's own average over its prior fill-ups, before this one. */
  vehicleAverageLitresPer100Km: number;
  /** How far above (positive) or below (negative) that average this reading is. */
  deviationPercent: number;
}

export interface VehicleExpenseInput {
  vehicleId: string;
  kind: VehicleExpenseKind;
  amount: number;
  occurredOn?: string | null;
  litres?: number | null;
  odometerKm?: number | null;
  fuelProductType?: string | null;
  fuelCardNumber?: string | null;
  supplier?: string | null;
  note?: string | null;
}

export interface FuelCard {
  id: string;
  vehicleId: string;
  vehicleName: string;
  provider: string;
  cardNumber: string;
  /** `YYYY-MM-DD`. */
  issuedOn: string | null;
  note: string | null;
  createdAt: string;
}

export interface FuelCardInput {
  vehicleId: string;
  provider: string;
  cardNumber: string;
  issuedOn?: string | null;
  note?: string | null;
}

/** Which 0-based column of the uploaded statement holds which field. */
export interface FuelImportColumnMapping {
  cardNumberColumn: number;
  occurredOnColumn: number;
  amountColumn: number;
  litresColumn: number;
  supplierColumn?: number | null;
  noteColumn?: number | null;
  odometerColumn?: number | null;
  fuelProductTypeColumn?: number | null;
}

export const fuelImportRowStatuses = [
  'Ready',
  'MissingCardNumber',
  'NoMatchingCard',
  'InvalidDate',
  'InvalidAmount',
  'InvalidLitres',
  'AlreadyImported',
] as const;

export type FuelImportRowStatus = (typeof fuelImportRowStatuses)[number];

export interface FuelImportPreviewRow {
  rowNumber: number;
  cardNumber: string | null;
  vehicleId: string | null;
  vehicleName: string | null;
  occurredOn: string | null;
  amount: number | null;
  litres: number | null;
  odometerKm: number | null;
  fuelProductType: string | null;
  supplier: string | null;
  note: string | null;
  status: FuelImportRowStatus;
  reason: string | null;
}

export interface FuelImportPreviewResult {
  totalRows: number;
  readyCount: number;
  problemCount: number;
  rows: FuelImportPreviewRow[];
}

export interface FuelImportSkippedRow {
  rowNumber: number;
  cardNumber: string | null;
  reason: string;
}

export interface FuelImportResult {
  totalRows: number;
  createdCount: number;
  skippedCount: number;
  skipped: FuelImportSkippedRow[];
}

export const financeEntryKinds = [
  'WorkerPaymentHourly',
  'WorkerPaymentFixed',
  'WorkerPaymentDaily',
] as const;

export type FinanceEntryKind = (typeof financeEntryKinds)[number];

export interface FinanceEntry {
  id: string;
  employeeId: string;
  employeeName: string;
  kind: FinanceEntryKind;
  amount: number;
  /** `YYYY-MM-DD`. */
  occurredOn: string;
  projectId: string | null;
  projectName: string | null;
  /** The business unit it is booked to; null follows its project. */
  branchId: string | null;
  branchName: string | null;
  branchColor: string | null;
  /** Only ever set for `WorkerPaymentHourly`. */
  hoursWorked: number | null;
  note: string | null;
  recordedByName: string | null;
  createdAt: string;
}

export interface FinanceEntryInput {
  employeeId: string;
  kind: FinanceEntryKind;
  amount: number;
  occurredOn?: string | null;
  projectId?: string | null;
  branchId?: string | null;
  hoursWorked?: number | null;
  note?: string | null;
}

export const generalExpenseCategories = [
  'Housing',
  'Bookkeeping',
  'Damage',
  'Complaint',
  'WorkerOther',
  'Other',
] as const;

export type GeneralExpenseCategory = (typeof generalExpenseCategories)[number];

export interface GeneralExpense {
  id: string;
  category: GeneralExpenseCategory;
  amount: number;
  /** `YYYY-MM-DD`. */
  occurredOn: string;
  projectId: string | null;
  projectName: string | null;
  /** The business unit it is booked to; null follows its project. */
  branchId: string | null;
  branchName: string | null;
  branchColor: string | null;
  employeeId: string | null;
  employeeName: string | null;
  /** The accommodation a housing expense is for; null for every other category. */
  accommodationId: string | null;
  accommodationName: string | null;
  supplier: string | null;
  note: string | null;
  recordedByName: string | null;
  createdAt: string;
}

export interface GeneralExpenseInput {
  category: GeneralExpenseCategory;
  amount: number;
  occurredOn?: string | null;
  projectId?: string | null;
  branchId?: string | null;
  employeeId?: string | null;
  /** Required for a housing expense, and only for one. */
  accommodationId?: string | null;
  supplier?: string | null;
  note?: string | null;
}

export interface GeneralExpenseSummary {
  count: number;
  totalAmount: number;
}

export const accommodationTypes = ['Apartment', 'House', 'Room', 'Hotel', 'Other'] as const;

export type AccommodationType = (typeof accommodationTypes)[number];

/** How a charge is counted: per month for the unit, per person per day, or once. */
export const accommodationChargeKinds = ['Monthly', 'DailyPerPerson', 'OneOff'] as const;

export type AccommodationChargeKind = (typeof accommodationChargeKinds)[number];

export interface Accommodation {
  id: string;
  /** The business unit its rent is booked to. */
  branchId: string | null;
  branchName: string | null;
  branchColor: string | null;
  address: string;
  /** What people call it. The address is shown when this is empty. */
  name: string | null;
  type: AccommodationType;
  city: string | null;
  floor: string | null;
  rooms: number | null;
  /** How many people can sleep there; occupancy is measured against it. */
  beds: number | null;
  areaSquareMeters: number | null;
  landlordName: string | null;
  landlordPhone: string | null;
  landlordEmail: string | null;
  contractNumber: string | null;
  /** `YYYY-MM-DD`. */
  contractStart: string | null;
  contractEnd: string | null;
  depositAmount: number | null;
  utilitiesIncluded: boolean;
  /** False once the firm no longer rents it. */
  isActive: boolean;
  note: string | null;
  /** How many people live there today. */
  currentOccupants: number;
  /** Set when a monthly rate is currently in force. Null for one with no rate on file. */
  currentMonthlyAmount: number | null;
  currentProvider: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface AccommodationInput {
  branchId?: string | null;
  address: string;
  name?: string | null;
  type: AccommodationType;
  city?: string | null;
  floor?: string | null;
  rooms?: number | null;
  beds?: number | null;
  areaSquareMeters?: number | null;
  landlordName?: string | null;
  landlordPhone?: string | null;
  landlordEmail?: string | null;
  contractNumber?: string | null;
  contractStart?: string | null;
  contractEnd?: string | null;
  depositAmount?: number | null;
  utilitiesIncluded: boolean;
  isActive: boolean;
  note?: string | null;
}

export interface AccommodationRate {
  id: string;
  accommodationId: string;
  accommodationAddress: string;
  kind: AccommodationChargeKind;
  /** Per month, per person per day, or once, depending on `kind`. */
  amount: number;
  provider: string | null;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while it is the rate in force. */
  endDate: string | null;
  note: string | null;
  setByName: string | null;
  createdAt: string;
}

export interface AccommodationRateInput {
  accommodationId: string;
  kind: AccommodationChargeKind;
  amount: number;
  provider?: string | null;
  startDate?: string | null;
  endDate?: string | null;
  note?: string | null;
}

export interface AccommodationStay {
  id: string;
  accommodationId: string;
  accommodationName: string;
  accommodationAddress: string;
  employeeId: string;
  employeeName: string;
  /** Their phone, shown on current stays so the next person can call them. */
  employeePhone: string | null;
  /** `YYYY-MM-DD`. */
  startDate: string;
  /** `YYYY-MM-DD`, or null while they still live there. */
  endDate: string | null;
  projectId: string | null;
  projectName: string | null;
  note: string | null;
  createdAt: string;
}

export interface AccommodationStayInput {
  employeeId?: string;
  startDate?: string | null;
  endDate?: string | null;
  projectId?: string | null;
  note?: string | null;
}

export interface AccommodationEmployeeCost {
  employeeId: string;
  employeeName: string;
  personDays: number;
  cost: number;
}

export interface AccommodationProjectCost {
  projectId: string | null;
  projectName: string | null;
  cost: number;
}

export interface AccommodationCostSummary {
  from: string;
  to: string;
  days: number;
  total: number;
  monthlyPortion: number;
  dailyPortion: number;
  oneOffPortion: number;
  /** Monthly rent for days when the place stood empty. */
  vacancyCost: number;
  vacantDays: number;
  occupiedPersonDays: number;
  byEmployee: AccommodationEmployeeCost[];
  byProject: AccommodationProjectCost[];
}

export interface AccommodationChargeMonth {
  year: number;
  month: number;
  total: number;
  vacancyCost: number;
  personDays: number;
}

/** How one housing charge has played out so far. */
export interface AccommodationChargeTracking {
  rateId: string;
  accommodationId: string;
  accommodationName: string;
  kind: AccommodationChargeKind;
  amount: number;
  startDate: string;
  endDate: string | null;
  asOf: string;
  notStarted: boolean;
  elapsedDays: number;
  totalDays: number | null;
  chargedToDate: number;
  /** Null while the charge has no end date. */
  projectedTotal: number | null;
  vacancyCost: number;
  vacantDays: number;
  personDays: number;
  months: AccommodationChargeMonth[];
  byEmployee: { employeeId: string; employeeName: string; personDays: number; cost: number }[];
  byProject: { projectId: string | null; projectName: string | null; cost: number }[];
}

export interface AccommodationRateSummary {
  count: number;
  totalMonthlyAmount: number;
}

// ---- SuperAdmin ledger ("Evidencija") -------------------------------------

export const ledgerColumnDataTypes = ['Number', 'Currency', 'Text', 'Date'] as const;

export type LedgerColumnDataType = (typeof ledgerColumnDataTypes)[number];

export const ledgerColumnSourceMetrics = [
  'VehicleTotalCost',
  'ToolTotalCost',
  'MaterialCost',
] as const;

export type LedgerColumnSourceMetric = (typeof ledgerColumnSourceMetrics)[number];

export interface LedgerSummary {
  id: string;
  name: string;
  /** The business unit whose payroll this month is; null for a company-wide month. */
  branchId: string | null;
  branchName: string | null;
  branchColor: string | null;
  year: number;
  month: number;
  note: string | null;
  createdByName: string | null;
  createdAt: string;
}

export interface LedgerColumn {
  id: string;
  name: string;
  dataType: LedgerColumnDataType;
  /** Null for a manual/free-typed column (default); otherwise the metric its cells are computed from. */
  sourceMetric: LedgerColumnSourceMetric | null;
  /** Worked out from other columns of the row; typing into it is a manual override. */
  isFormula: boolean;
  /** What a template column is (hours, client rate, …), whatever it is called. */
  systemKey: string | null;
  sortOrder: number;
}

export interface LedgerCell {
  /** The real cell record's id — null for a computed (sourced) cell, which has no edit history. */
  id: string | null;
  columnId: string;
  value: string | null;
  /** Hex background color, or null for none. */
  colorTag: string | null;
  /** True when this value was computed from real platform data — never editable. */
  isComputed: boolean;
  /** A person typed a value over a computed column's calculation. */
  isOverride?: boolean;
  /** The weekly site report this value was entered from, or null when it was typed. */
  sourceReportId?: string | null;
}

/** How many of a month's weekly hours came from approved weekly site reports. */
export interface LedgerReportHours {
  approvedHours: number;
  typedHours: number;
  reportCount: number;
}

/** One thing worth a second look before a month is closed. */
export interface LedgerCheck {
  kind:
    | 'MissingClientRate'
    | 'ManualOverride'
    | 'HoursAcrossSections'
    | 'UnreviewedHours'
    | 'MissingContributions'
    | 'HoursDifferFromApp'
    | 'MissingInvoice'
    | 'MissingSignedTimesheet'
    | 'HoursDifferFromReport'
    | 'EmployeeInOtherUnit';
  sectionId: string;
  sectionName: string;
  rowId: string | null;
  rowLabel: string | null;
  columnName: string | null;
  amount: number | null;
  /** For the unit check: the unit that did employ the person that month, or null when none did. */
  otherBranchName?: string | null;
  /** What the app recorded, where the check compares two figures. */
  referenceAmount?: number | null;
  otherSections: string[];
}

export const payoutGroups = ['Workers', 'Subcontractors', 'Office'] as const;
export type PayoutGroup = (typeof payoutGroups)[number];

export interface LedgerRow {
  id: string;
  label: string;
  /** Who the row is paid as, so what a group earned is read from the rows. */
  payGroup: PayoutGroup;
  employeeId: string | null;
  employeeName: string | null;
  vehicleId: string | null;
  vehicleName: string | null;
  toolId: string | null;
  toolName: string | null;
  materialId: string | null;
  materialName: string | null;
  /** Set once this row was pushed through the real General Expense form. */
  promotedGeneralExpenseId: string | null;
  /** Set once this row was pushed through the real Accommodation-rate form. */
  promotedAccommodationRateId: string | null;
  sortOrder: number;
  /** Hex background color for the whole row, or null for none. */
  colorTag: string | null;
  cells: LedgerCell[];
}

export interface LedgerSection {
  id: string;
  name: string;
  projectId: string | null;
  projectName: string | null;
  sortOrder: number;
  /** Known even before this section's rows are loaded. */
  rowCount: number;
  /** Empty on the ledger shell — populated only once this section is opened and its rows are fetched. */
  rows: LedgerRow[];
}

/** One calendar week a project/month touches, flagged with whether its scan is filed. */
export interface SignedTimesheetWeek {
  isoWeek: number;
  /** The ISO week's own year — not always the ledger month's calendar year. */
  isoYear: number;
  /** `YYYY-MM-DD`. */
  from: string;
  /** `YYYY-MM-DD`. */
  to: string;
  /** Null until the week's row has been touched. */
  signedTimesheetId: string | null;
  hasAttachment: boolean;
}

export interface LedgerDetail {
  id: string;
  name: string;
  branchId: string | null;
  branchName: string | null;
  branchColor: string | null;
  year: number;
  month: number;
  note: string | null;
  createdByName: string | null;
  createdAt: string;
  updatedAt: string | null;
  /** Set when the month is closed; null while it can still be changed. */
  lockedAt: string | null;
  /** Why it was last reopened, when it has been. */
  unlockNote: string | null;
  columns: LedgerColumn[];
  sections: LedgerSection[];
}

export interface CreateLedgerInput {
  name: string;
  /** The business unit whose payroll this is. */
  branchId?: string | null;
  year: number;
  month: number;
  note?: string | null;
  /** When set, duplicates that ledger's columns/sections/rows structure (blank cells) into the new one. */
  copyFromLedgerId?: string | null;
  /** Starts from a ready-made layout instead of an empty table. */
  template?: 'Payroll' | 'PayrollAppHours' | null;
  /** With a template: a section per project with people on it, and a row for each. */
  populateFromProjects?: boolean;
}

export interface UpdateLedgerInput {
  name: string;
  branchId?: string | null;
  year: number;
  month: number;
  note?: string | null;
}

export interface LedgerColumnInput {
  name: string;
  dataType: LedgerColumnDataType;
  sourceMetric?: LedgerColumnSourceMetric | null;
}

/** One box of a ledger's month-summary panel, with its current computed value. */
export interface LedgerSummaryBox {
  id: string;
  label: string;
  sourceColumnId: string | null;
  sourceColumnName: string | null;
  manualValue: number | null;
  /** +1 adds this box to the net total, -1 subtracts it. */
  sign: 1 | -1;
  color: string | null;
  sortOrder: number;
  /** The live sum of `sourceColumnId` across the ledger, or `manualValue` when there's no source column. */
  value: number;
}

export interface LedgerSummaryPanel {
  boxes: LedgerSummaryBox[];
  /** Sum of every box's `value * sign`. */
  netTotal: number;
}

/** One row with no Employee/Vehicle/Tool/Material link. */
export interface LedgerUnlinkedRow {
  rowId: string;
  rowLabel: string;
  sectionId: string;
  sectionName: string;
}

/** One row already pushed through to a real General Expense or Accommodation rate. */
export interface LedgerPromotion {
  rowId: string;
  rowLabel: string;
  sectionName: string;
  target: 'GeneralExpense' | 'AccommodationRate';
  targetId: string;
  amount: number;
  /** `YYYY-MM-DD`. */
  occurredOn: string;
}

export interface LedgerSummaryBoxInput {
  label: string;
  sourceColumnId?: string | null;
  manualValue?: number | null;
  sign: 1 | -1;
  color?: string | null;
}

export interface LedgerSectionInput {
  name: string;
  projectId?: string | null;
}

export interface LedgerRowInput {
  label: string;
  /** Omitted keeps what it was (workers for a new row). */
  payGroup?: PayoutGroup;
  employeeId?: string | null;
  vehicleId?: string | null;
  toolId?: string | null;
  materialId?: string | null;
}

export interface PromoteLedgerRowToGeneralExpenseInput {
  category: GeneralExpenseCategory;
  amount: number;
  occurredOn?: string | null;
  projectId?: string | null;
  employeeId?: string | null;
  supplier?: string | null;
  note?: string | null;
}

export interface PromoteLedgerRowToAccommodationRateInput {
  accommodationId: string;
  monthlyAmount: number;
  provider?: string | null;
  startDate?: string | null;
  endDate?: string | null;
}

export interface ProjectCostRow {
  projectId: string;
  projectName: string;
  /** Approved hours only. */
  labourMinutes: number;
  labourCost: number;
  /** Hours no rate covered — reported rather than treated as free. */
  unpricedMinutes: number;
  materialCost: number;
  /**
   * Value of material currently assigned to this site (quantity × reference
   * price), whether or not it has been used yet. Not part of `total` — see
   * the field of the same name on `ProjectCostReport`.
   */
  materialsOnSiteValue: number;
  /**
   * Manually entered pay (FinanceEntry) attributed to this site over the
   * period. Not part of `total` — a manual entry is often a correction to
   * hours already clocked and priced there, so adding both would risk
   * counting the same work twice.
   */
  manualPayAmount: number;
  /**
   * General expenses (housing, bookkeeping, damage, and the like) tied to
   * this project over the period. Part of `total` — unlike `manualPayAmount`,
   * there's no other source this could double-count against.
   */
  generalExpenseCost: number;
  /** This site's share of the rent for housing its people stayed in. Part of `total`. */
  accommodationCost: number;
  total: number;
}

export const labourBases = [
  'Regular',
  'Weekend',
  'Holiday',
  'Overtime',
  'Travel',
  'DailyRate',
  'NoRate',
] as const;

export type LabourBasis = (typeof labourBases)[number];

export interface LabourDay {
  /** `YYYY-MM-DD`. */
  date: string;
  minutes: number;
  cost: number;
  basis: LabourBasis;
  /** The hourly (or daily) rate used; null when no rate covered the day. */
  rate: number | null;
}

export interface LabourLine {
  employeeId: string;
  employeeName: string;
  minutes: number;
  cost: number;
  unpricedMinutes: number;
  /** Day by day, newest first. */
  days: LabourDay[];
}

export interface MaterialLine {
  id: string;
  /** `YYYY-MM-DD`. */
  occurredOn: string;
  materialName: string;
  unit: string;
  quantity: number;
  /** Null when the material had no price at issue: it is not in the total. */
  unitPrice: number | null;
  total: number | null;
  note: string | null;
}

export interface GeneralExpenseLine {
  id: string;
  occurredOn: string;
  category: GeneralExpenseCategory;
  amount: number;
  employeeName: string | null;
  supplier: string | null;
  note: string | null;
}

export interface AccommodationPersonLine {
  employeeId: string;
  employeeName: string;
  personDays: number;
  cost: number;
}

export interface AccommodationLine {
  accommodationId: string;
  accommodationName: string;
  cost: number;
  people: AccommodationPersonLine[];
}

/** A vehicle or tool assigned to the site right now, with its cost for the period. */
export interface AssignedAssetLine {
  kind: 'vehicle' | 'tool';
  id: string;
  name: string;
  cost: number;
}

export interface ManualPayLine {
  id: string;
  occurredOn: string;
  employeeName: string;
  kind: FinanceEntryKind;
  hoursWorked: number | null;
  amount: number;
  note: string | null;
}

/** Every cost behind one row of the project cost report, itemised. */
export interface ProjectCostBreakdown {
  from: string;
  to: string;
  projectId: string;
  projectName: string;
  includesLabour: boolean;
  /** The same figures the report shows for this site. */
  summary: ProjectCostRow;
  labour: LabourLine[];
  materials: MaterialLine[];
  generalExpenses: GeneralExpenseLine[];
  accommodation: AccommodationLine[];
  manualPay: ManualPayLine[];
  assignedAssets: AssignedAssetLine[];
}

/** What the whole company spent in a period, whether or not it belongs to a project. */
export interface CompanyCostReport {
  from: string;
  to: string;
  /** False when the caller may not see pay rates; the pay figures are then zero. */
  includesLabour: boolean;
  labour: number;
  manualPay: number;
  material: number;
  generalExpenses: number;
  accommodation: number;
  vehicles: number;
  tools: number;
  total: number;
  unpricedMinutes: number;
}

export interface ProjectCostReport {
  from: string;
  to: string;
  /** False when the caller may not see pay rates; every labour figure is zero. */
  includesLabour: boolean;
  rows: ProjectCostRow[];
  totalLabourCost: number;
  totalMaterialCost: number;
  totalMaterialsOnSiteValue: number;
  totalManualPayAmount: number;
  totalGeneralExpenseCost: number;
  totalAccommodationCost: number;
  total: number;
}

export interface VehicleCostRow {
  vehicleId: string;
  vehicleName: string;
  fuelCost: number;
  litres: number;
  serviceCost: number;
  otherCost: number;
  rentalCost: number;
  total: number;
  revenue: number;
  profit: number;
  distanceKm: number | null;
  litresPer100Km: number | null;
}

export interface VehicleCostReport {
  from: string;
  to: string;
  rows: VehicleCostRow[];
  total: number;
  totalFuelCost: number;
  totalLitres: number;
  totalRentalCost: number;
  totalRevenue: number;
  totalProfit: number;
}

export interface ToolCostRow {
  toolId: string;
  toolName: string;
  repairCost: number;
  maintenanceCost: number;
  otherCost: number;
  rentalCost: number;
  total: number;
  revenue: number;
  profit: number;
}

export interface ToolCostReport {
  from: string;
  to: string;
  rows: ToolCostRow[];
  total: number;
  totalRentalCost: number;
  totalRevenue: number;
  totalProfit: number;
}

/** The totals for whatever filter is currently applied to the list, not just the page on screen. */
export interface EmployeeRateSummary {
  count: number;
  averageHourlyRate: number | null;
}

export interface VehicleRentalRateSummary {
  count: number;
  totalMonthlyAmount: number;
}

export interface ToolRentalRateSummary {
  count: number;
  totalMonthlyAmount: number;
}

export interface MaterialMovementSummary {
  count: number;
  totalCost: number;
}

export interface VehicleExpenseSummary {
  count: number;
  totalAmount: number;
  totalLitres: number;
}

export interface FinanceEntrySummary {
  count: number;
  totalAmount: number;
  totalHoursWorked: number;
}

export interface ToolExpenseSummary {
  count: number;
  totalAmount: number;
}

export const notificationTypes = [
  'ProjectAssigned',
  'EmployeeAssigned',
  'VehicleAssigned',
  'ToolAssigned',
  'GeneralAnnouncement',
  'DocumentExpiring',
  'TaskAssigned',
  'DefectAssigned',
  'WorkItemDue',
  'ShiftAutoClosed',
  'BulletinPosted',
  'AbsenceEditProposed',
  'WeeklyReportDue',
  'EmployeeClockedIn',
  'EmployeeClockedOut',
  'UnassignedProjectClockIn',
  'DefectReported',
  'AbsenceRequested',
  'AbsenceNeedsCover',
  'DkvStatementMismatch',
  'DocumentRetentionEnded',
  'DirectMessage',
  'ClockInLocationMismatch',
  'VehicleExpenseRejected',
  'VehicleExpenseSubmitted',
  'TimeEntryRejected',
  'AbsenceDecided',
  'MaterialLowStock',
  'AccommodationContractExpiring',
  'AccommodationAssigned',
  'ArticleOrderRequested',
  'ArticleOrderStatusChanged',
  'RefundRequested',
  'RefundDecided',
  'VehicleTollExpiring',
  'VehicleDateExpiring',
  'VehicleFineAdded',
  'VehicleFineDue',
  'EmployeeBranchChanged',
  'DocumentRequested',
  'DocumentSubmitted',
  'DocumentAccepted',
  'DocumentReturned',
  'DocumentRequestCancelled',
  'DocumentRequestDue',
  'DocumentRequestOverdue',
  'WeeklyReportSubmitted',
  'WeeklyReportCorrection',
  'WeeklyReportApproved',
  'WeeklyReportEnteredByOffice',
] as const;

export type NotificationType = (typeof notificationTypes)[number];

export interface Notification {
  id: string;
  type: NotificationType;
  title: string;
  body: string;
  /** Deep-link payload the mobile app uses; the panel only shows the text. */
  dataJson: string | null;
  isRead: boolean;
  readAt: string | null;
  requiresAcknowledgment: boolean;
  acknowledgedAt: string | null;
  createdAt: string;
}

export interface AnnouncementInput {
  title: string;
  body: string;
  /** Narrows the audience to one role. */
  role?: Role | null;
  /** Narrows it to the crew of one site. */
  projectId?: string | null;
  /** Narrows it to the members of one notification group. */
  groupId?: string | null;
  /** Narrows it to the people one business unit employs now. */
  branchId?: string | null;
  /** Recipients must confirm they saw it before doing anything else in the app. */
  requiresAcknowledgment?: boolean;
}

export interface NotificationGroup {
  id: string;
  name: string;
  memberCount: number;
  createdAt: string;
  updatedAt: string | null;
}

export interface NotificationGroupDetail extends NotificationGroup {
  memberEmployeeIds: string[];
}

export interface NotificationGroupInput {
  name: string;
  employeeIds: string[];
}

export interface AuditChange {
  from: string | null;
  to: string | null;
}

/** One recorded change to a record — who, when, and which fields moved. */
export const auditActions = ['Created', 'Updated', 'Deleted', 'Viewed', 'Exported'] as const;
export type AuditAction = (typeof auditActions)[number];

export interface AuditEntry {
  id: number;
  occurredAt: string;
  action: string;
  entityName: string;
  entityId: string;
  userId: string | null;
  userEmail: string | null;
  userRole: string | null;
  ipAddress: string | null;
  changes: Record<string, AuditChange>;
}

/**
 * A date priced like a holiday, wherever a pay rate sets a holiday premium —
 * for a project whose own country matches this one.
 */
export interface PublicHoliday {
  id: string;
  /** `YYYY-MM-DD`. */
  date: string;
  name: string;
  /** ISO 3166-1 alpha-2, e.g. "BA". */
  countryCode: string;
}

export interface PublicHolidayInput {
  date: string;
  name: string;
  countryCode: string;
}

/** One holiday fetched from the internet for a chosen country/year, offered up for review before importing. */
export interface PublicHolidayCandidate {
  /** `YYYY-MM-DD`. */
  date: string;
  name: string;
  /** Already on the calendar — importing it again is a silent no-op. */
  alreadyOnCalendar: boolean;
}

export interface BulletinPost {
  id: string;
  title: string;
  body: string;
  createdByName: string;
  createdAt: string;
  viewCount: number;
  /** Whether the current user has already viewed this post. */
  viewed: boolean;
}

export interface BulletinPostInput {
  title: string;
  body: string;
}

export interface BulletinViewer {
  userId: string;
  userEmail: string;
  viewedAt: string;
}

export const scheduledReportTypes = [
  'TimeEntries',
  'ProjectCosts',
  'VehicleCosts',
  'MaterialMovements',
  'Absences',
  'FinanceEntries',
] as const;

export type ScheduledReportType = (typeof scheduledReportTypes)[number];

export const scheduledReportCadences = ['Weekly', 'Monthly'] as const;

export type ScheduledReportCadence = (typeof scheduledReportCadences)[number];

export const weekDays = [
  'Monday',
  'Tuesday',
  'Wednesday',
  'Thursday',
  'Friday',
  'Saturday',
  'Sunday',
] as const;

export type WeekDay = (typeof weekDays)[number];

export interface ScheduledReportSubscription {
  id: string;
  recipientEmail: string;
  reportType: ScheduledReportType;
  cadence: ScheduledReportCadence;
  dayOfWeek: WeekDay | null;
  dayOfMonth: number | null;
  language: string;
  nextRunAtUtc: string;
  createdByEmail: string;
}

export interface ScheduledReportSubscriptionInput {
  recipientEmail?: string | null;
  reportType: ScheduledReportType;
  cadence: ScheduledReportCadence;
  dayOfWeek?: WeekDay | null;
  dayOfMonth?: number | null;
  language?: string | null;
}

export const weeklyReportTypes = ['SignedHours', 'Aufmass', 'Other'] as const;

export type WeeklyReportType = (typeof weeklyReportTypes)[number];

/** `Processed` is what the office sees as "Odobreno": the name is older than the review. */
/** Where a weekly report came from: the foreman sent it, or the office entered it (e-mail, phone, paper). */
export type WeeklyReportSource = 'App' | 'Office';

export const weeklyReportStatuses = ['Submitted', 'Processed', 'CorrectionRequested'] as const;

export type WeeklyReportStatus = (typeof weeklyReportStatuses)[number];

export interface WeeklySiteReport {
  id: string;
  projectId: string;
  projectName: string;
  submittedByEmployeeId: string;
  submittedByEmployeeName: string;
  isoYear: number;
  isoWeek: number;
  type: WeeklyReportType;
  quantity: number | null;
  note: string | null;
  fileName: string;
  /** How many pictures the report has, and how many workers are listed in it. */
  pageCount: number;
  lineCount: number;
  source: WeeklyReportSource;
  /** For an office entry, what the office said about where it came from. */
  sourceNote: string | null;
  enteredByEmail: string | null;
  status: WeeklyReportStatus;
  processedAt: string | null;
  processedByEmail: string | null;
  /** Why the office sent the report back, while it waits for a new one. */
  reviewNote: string | null;
  createdAt: string;
}

export interface WeeklyReportPage {
  id: string;
  fileName: string;
  contentType: string;
  sizeBytes: number;
}

/** One worker's hours in the report's week; `hoursSecondMonth` is the part that falls in the later month. */
export interface WeeklyReportLine {
  id: string;
  employeeId: string;
  employeeName: string;
  hours: number;
  hoursSecondMonth: number;
  /** What the monthly sheet holds now for this worker, or null for an empty cell. */
  existingFirstMonth: number | null;
  existingSecondMonth: number | null;
}

export interface WeeklyReportMonth {
  year: number;
  month: number;
  /** Whether there is a monthly sheet with a column for the week to enter the hours into. */
  ledgerFound: boolean;
  ledgerName: string | null;
  locked: boolean;
}

export interface WeeklySiteReportDetail extends WeeklySiteReport {
  pages: WeeklyReportPage[];
  lines: WeeklyReportLine[];
  firstMonth: WeeklyReportMonth;
  secondMonth: WeeklyReportMonth | null;
}

/** A worker and hours as they are sent to the server. */
export interface WeeklyReportLineInput {
  employeeId: string;
  hours: number;
  hoursSecondMonth: number;
}

export interface ApproveWeeklySiteReportResult {
  cellsWritten: number;
  cellsUnchanged: number;
  cellsKept: number;
}

export interface WeeklySiteReportWaiting {
  id: string;
  projectName: string;
  isoYear: number;
  isoWeek: number;
  submittedByEmployeeName: string;
  createdAt: string;
}

export interface WeeklySiteReportOverdue {
  projectId: string;
  projectName: string;
  foremanNames: string[];
}

/** What the office has to do about weekly reports right now. */
export interface WeeklySiteReportsSummary {
  awaitingReview: number;
  correctionRequested: number;
  waiting: WeeklySiteReportWaiting[];
  isoYear: number;
  isoWeek: number;
  deadlineUtc: string;
  overdue: WeeklySiteReportOverdue[];
}

export interface WeeklySiteReportListQuery extends ListQuery {
  branchId?: string;
  projectId?: string;
  isoYear?: number;
  isoWeek?: number;
  status?: WeeklyReportStatus | '';
}

export interface ReportableProject {
  id: string;
  name: string;
}

export const articleOrderStatuses = [
  'Requested',
  'Ordered',
  'InDelivery',
  'Delivered',
  'Rejected',
  'Cancelled',
] as const;

export type ArticleOrderStatus = (typeof articleOrderStatuses)[number];

export interface ArticleOrderItem {
  id: string;
  name: string;
  quantity: number;
  unit: string | null;
  note: string | null;
}

/** A request for articles a person needs for the job (work trousers, boots, a helmet, a tool). */
export interface ArticleOrder {
  id: string;
  status: ArticleOrderStatus;
  urgent: boolean;
  note: string | null;
  reviewNote: string | null;
  requestedByUserId: string;
  requestedByName: string;
  projectId: string | null;
  projectName: string | null;
  handledByName: string | null;
  orderedAt: string | null;
  shippedAt: string | null;
  deliveredAt: string | null;
  createdAt: string;
  items: ArticleOrderItem[];
}

export interface ArticleOrderInput {
  projectId?: string | null;
  urgent: boolean;
  note?: string | null;
  items: { name: string; quantity: number; unit?: string | null; note?: string | null }[];
}

export const refundStatuses = ['Requested', 'Approved', 'Rejected', 'Cancelled'] as const;

export type RefundStatus = (typeof refundStatuses)[number];

/** Money a person spent for the firm and asks to get back, with the reason. Paid with a payroll month once approved. */
export interface Refund {
  id: string;
  employeeId: string;
  employeeName: string;
  requestedByUserId: string;
  projectId: string | null;
  projectName: string | null;
  amount: number;
  currency: string;
  /** `YYYY-MM-DD`. */
  expenseDate: string;
  description: string;
  status: RefundStatus;
  reviewedByName: string | null;
  reviewedAt: string | null;
  reviewNote: string | null;
  payrollYear: number | null;
  payrollMonth: number | null;
  createdAt: string;
}

export interface RefundInput {
  amount: number;
  currency: string;
  expenseDate: string;
  description: string;
  projectId?: string | null;
}

/** What one choice of the audience of an announcement stands for. */
export type AudienceKind = 'Everyone' | 'Employee' | 'Group' | 'Project' | 'Branch' | 'Role';

/** One choice of the audience; several are summed and each person is counted once. */
export interface AudienceTarget {
  kind: AudienceKind;
  /** The employee, group, project or business unit chosen. */
  id?: string | null;
  /** For `Role`: the role. */
  role?: Role | null;
}

/** A choice as it is shown: its name and how many people it stands for. */
export interface AudienceChip extends AudienceTarget {
  label: string;
  count: number;
}

export interface AudiencePerson {
  employeeId: string | null;
  userId: string | null;
  name: string;
  role: string;
  /** Without an account nothing can be sent to the person. */
  hasAccount: boolean;
  /** The choices that reach the person. */
  via: string[];
}

export interface AudiencePreview {
  people: AudiencePerson[];
  chips: AudienceChip[];
  total: number;
  reachable: number;
  withoutAccount: number;
}

export interface SendBroadcastInput {
  title: string;
  body: string;
  targets: AudienceTarget[];
  requiresAcknowledgment: boolean;
}

export interface SendBroadcastResult {
  broadcastId: string;
  recipients: number;
  withoutAccount: number;
}

export interface BroadcastListItem {
  id: string;
  title: string;
  preview: string;
  audience: AudienceChip[];
  sentAt: string;
  sentBy: string | null;
  requiresAcknowledgment: boolean;
  recipients: number;
  read: number;
  acknowledged: number;
}

export interface BroadcastListQuery {
  pageNumber: number;
  pageSize: number;
  search?: string;
  requiresAcknowledgment?: boolean;
  notAllRead?: boolean;
}

export interface BroadcastRecipient {
  userId: string;
  name: string;
  role: string;
  /** Through which choice of the audience the person was reached. */
  via: string | null;
  /** Whether a phone is registered for push; without one the notice is only in the bell. */
  hasDevice: boolean;
  isRead: boolean;
  readAt: string | null;
  acknowledgedAt: string | null;
  reminders: number;
}

export interface BroadcastDetail {
  id: string;
  title: string;
  body: string;
  audience: AudienceChip[];
  sentAt: string;
  sentBy: string | null;
  requiresAcknowledgment: boolean;
  withoutAccount: number;
  lastReminderAt: string | null;
  recipients: BroadcastRecipient[];
}
