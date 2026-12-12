import { CircularProgress } from '@mui/material';
import { lazy, Suspense } from 'react';
import { Navigate, Route, Routes, useLocation } from 'react-router-dom';

import { ErrorBoundary } from './components/ErrorBoundary';
import { RouteErrorFallback } from './components/RouteErrorFallback';
import { AppLayout } from './layout/AppLayout';
import { BillingSettingsLayout, CostRecordsLayout } from './layout/SectionTabs';
import { canManageAssignments, canViewFinance } from './auth/authHelpers';
import { useAuth } from './auth/useAuth';
import { ChangePasswordPage } from './pages/auth/ChangePasswordPage';
import { TwoStepPage } from './pages/auth/TwoStepPage';
import { ForgotPasswordPage } from './pages/auth/ForgotPasswordPage';
import { LoginPage } from './pages/auth/LoginPage';
import { AcceptInvitationPage } from './pages/auth/AcceptInvitationPage';
import { ResetPasswordPage } from './pages/auth/ResetPasswordPage';
import { HomePage } from './pages/HomePage';
import { MyWorkPage } from './pages/myWork/MyWorkPage';
import { MyAbsencesPage, MyDocumentsPage, MyHousingPage, MyRefundsPage, MyTasksPage, MyTimePage } from './pages/myWork/MyRecordsPages';
import { paths } from './routes/paths';
import {
  RequireAccountAdmin,
  RequireAuth,
  RequireCustomer,
  RequireDirectoryAccess,
  RequireBookAccess,
  RequireFinanceAccess,
  RequireInvoiceAccess,
  RequireLabourCostAccess,
  RequireNotCustomer,
  RequireSuperAdmin,
  RequireGuest,
} from './routes/RequireAuth';

// Code-split the heaviest dependencies (DataGrid, Google Maps) out of the
// initial bundle — they only load when the operator actually visits them.
const EmployeesListPage = lazy(() =>
  import('./pages/employees/EmployeesListPage').then((m) => ({
    default: m.EmployeesListPage,
  })),
);
const EmployeeFormPage = lazy(() =>
  import('./pages/employees/EmployeeFormPage').then((m) => ({
    default: m.EmployeeFormPage,
  })),
);
const HierarchyPage = lazy(() =>
  import('./pages/employees/HierarchyPage').then((m) => ({
    default: m.HierarchyPage,
  })),
);
const EmployeeDetailPage = lazy(() =>
  import('./pages/employees/EmployeeDetailPage').then((m) => ({
    default: m.EmployeeDetailPage,
  })),
);
const ProjectsListPage = lazy(() =>
  import('./pages/projects/ProjectsListPage').then((m) => ({
    default: m.ProjectsListPage,
  })),
);
const ProjectFormPage = lazy(() =>
  import('./pages/projects/ProjectFormPage').then((m) => ({
    default: m.ProjectFormPage,
  })),
);
const ProjectDetailPage = lazy(() =>
  import('./pages/projects/ProjectDetailPage').then((m) => ({
    default: m.ProjectDetailPage,
  })),
);
const UsersListPage = lazy(() =>
  import('./pages/users/UsersListPage').then((m) => ({ default: m.UsersListPage })),
);
const UserFormPage = lazy(() =>
  import('./pages/users/UserFormPage').then((m) => ({ default: m.UserFormPage })),
);
import { BranchFilterProvider } from './features/branches/BranchContext';

const OrganizationPage = lazy(() =>
  import('./pages/settings/OrganizationPage').then((m) => ({ default: m.OrganizationPage })),
);
const NotificationGroupsListPage = lazy(() =>
  import('./pages/notificationGroups/NotificationGroupsListPage').then((m) => ({
    default: m.NotificationGroupsListPage,
  })),
);
const NotificationGroupFormPage = lazy(() =>
  import('./pages/notificationGroups/NotificationGroupFormPage').then((m) => ({
    default: m.NotificationGroupFormPage,
  })),
);
const LiveMapPage = lazy(() =>
  import('./pages/map/LiveMapPage').then((m) => ({ default: m.LiveMapPage })),
);
const ScheduledReportsListPage = lazy(() =>
  import('./pages/scheduledReports/ScheduledReportsListPage').then((m) => ({
    default: m.ScheduledReportsListPage,
  })),
);
const QuickEntryPage = lazy(() =>
  import('./pages/quickEntry/QuickEntryPage').then((m) => ({
    default: m.QuickEntryPage,
  })),
);
const EmployeeRatesQuickEntryPage = lazy(() =>
  import('./pages/quickEntry/EmployeeRatesQuickEntryPage').then((m) => ({
    default: m.EmployeeRatesQuickEntryPage,
  })),
);
const VehiclesListPage = lazy(() =>
  import('./pages/vehicles/VehiclesListPage').then((m) => ({
    default: m.VehiclesListPage,
  })),
);
const VehicleFormPage = lazy(() =>
  import('./pages/vehicles/VehicleFormPage').then((m) => ({
    default: m.VehicleFormPage,
  })),
);
const VehicleDetailPage = lazy(() =>
  import('./pages/vehicles/VehicleDetailPage').then((m) => ({
    default: m.VehicleDetailPage,
  })),
);
const ToolsListPage = lazy(() =>
  import('./pages/tools/ToolsListPage').then((m) => ({ default: m.ToolsListPage })),
);
const ToolFormPage = lazy(() =>
  import('./pages/tools/ToolFormPage').then((m) => ({ default: m.ToolFormPage })),
);
const ToolDetailPage = lazy(() =>
  import('./pages/tools/ToolDetailPage').then((m) => ({ default: m.ToolDetailPage })),
);
const WorkItemsListPage = lazy(() =>
  import('./pages/workItems/WorkItemsListPage').then((m) => ({
    default: m.WorkItemsListPage,
  })),
);
const WorkItemFormPage = lazy(() =>
  import('./pages/workItems/WorkItemFormPage').then((m) => ({
    default: m.WorkItemFormPage,
  })),
);
const SchedulePage = lazy(() =>
  import('./pages/schedule/SchedulePage').then((m) => ({
    default: m.SchedulePage,
  })),
);
const RefundsPage = lazy(() =>
  import('./pages/refunds/RefundsPage').then((m) => ({
    default: m.RefundsPage,
  })),
);
const InvoicesPage = lazy(() =>
  import('./pages/invoices/InvoicesPage').then((m) => ({
    default: m.InvoicesPage,
  })),
);
const ArticleOrdersPage = lazy(() =>
  import('./pages/articleOrders/ArticleOrdersPage').then((m) => ({
    default: m.ArticleOrdersPage,
  })),
);
const AbsencesListPage = lazy(() =>
  import('./pages/absences/AbsencesListPage').then((m) => ({
    default: m.AbsencesListPage,
  })),
);
const DiaryPage = lazy(() => import('./pages/diary/DiaryPage').then((m) => ({ default: m.DiaryPage })));
const DiaryOverviewPage = lazy(() =>
  import('./pages/diary/DiaryOverviewPage').then((m) => ({ default: m.DiaryOverviewPage })),
);
const WeeklySiteReportsListPage = lazy(() =>
  import('./pages/weeklySiteReports/WeeklySiteReportsListPage').then((m) => ({
    default: m.WeeklySiteReportsListPage,
  })),
);
/**
 * The billing-settings tab that opens first: the rates, for whoever may see
 * money, and otherwise the public holidays — the one tab left that holds none.
 */
function BillingSettingsHome() {
  const { user } = useAuth();
  return <Navigate to={canViewFinance(user) ? paths.rates : paths.publicHolidays} replace />;
}

/**
 * The schedule: the full planning screen for whoever may staff sites, and the read-only view of who
 * is posted where for everybody else, as it has always been.
 */
function ScheduleRoute() {
  const { user } = useAuth();
  // A foreman gets the same screen, held to their own business unit; whether it lets them move people is the API's say.
  return canManageAssignments(user) || user?.role === 'Foreman' ? <PlanningPage /> : <SchedulePage />;
}

const CompanyRevenuesPage = lazy(() =>
  import('./pages/finance/CompanyRevenuesPage').then((m) => ({ default: m.CompanyRevenuesPage })),
);
const HelpPage = lazy(() => import('./pages/help/HelpPage').then((m) => ({ default: m.HelpPage })));
const BookGuidePage = lazy(() =>
  import('./pages/book/BookGuidePage').then((m) => ({ default: m.BookGuidePage })),
);
const BookOverviewPage = lazy(() =>
  import('./pages/book/BookOverviewPage').then((m) => ({ default: m.BookOverviewPage })),
);
const BookEntriesPage = lazy(() =>
  import('./pages/book/BookEntriesPage').then((m) => ({ default: m.BookEntriesPage })),
);
const BookReceivablesPage = lazy(() =>
  import('./pages/book/BookReceivablesPage').then((m) => ({ default: m.BookReceivablesPage })),
);
const BookSettlementPage = lazy(() =>
  import('./pages/book/BookSettlementPage').then((m) => ({ default: m.BookSettlementPage })),
);
const BookPayoutsPage = lazy(() =>
  import('./pages/book/BookPayoutsPage').then((m) => ({ default: m.BookPayoutsPage })),
);
const BookRecurringPage = lazy(() =>
  import('./pages/book/BookRecurringPage').then((m) => ({ default: m.BookRecurringPage })),
);
const BookImportPage = lazy(() =>
  import('./pages/book/BookImportPage').then((m) => ({ default: m.BookImportPage })),
);
const BookCategoriesPage = lazy(() =>
  import('./pages/book/BookCategoriesPage').then((m) => ({ default: m.BookCategoriesPage })),
);
const CostsPage = lazy(() =>
  import('./pages/costs/CostsPage').then((m) => ({ default: m.CostsPage })),
);
const StockMovementsPage = lazy(() =>
  import('./pages/costs/StockMovementsPage').then((m) => ({
    default: m.StockMovementsPage,
  })),
);
const MaterialDeliveryImportPage = lazy(() =>
  import('./pages/costs/MaterialDeliveryImportPage').then((m) => ({
    default: m.MaterialDeliveryImportPage,
  })),
);
const VehicleExpensesPage = lazy(() =>
  import('./pages/costs/VehicleExpensesPage').then((m) => ({
    default: m.VehicleExpensesPage,
  })),
);
const ToolExpensesPage = lazy(() =>
  import('./pages/costs/ToolExpensesPage').then((m) => ({
    default: m.ToolExpensesPage,
  })),
);
const FuelReconciliationPage = lazy(() =>
  import('./pages/costs/FuelReconciliationPage').then((m) => ({
    default: m.FuelReconciliationPage,
  })),
);
const FuelImportPage = lazy(() =>
  import('./pages/costs/FuelImportPage').then((m) => ({
    default: m.FuelImportPage,
  })),
);
const RatesPage = lazy(() =>
  import('./pages/costs/RatesPage').then((m) => ({ default: m.RatesPage })),
);
const PublicHolidaysPage = lazy(() =>
  import('./pages/costs/PublicHolidaysPage').then((m) => ({
    default: m.PublicHolidaysPage,
  })),
);
const FinanceEntriesPage = lazy(() =>
  import('./pages/costs/FinanceEntriesPage').then((m) => ({
    default: m.FinanceEntriesPage,
  })),
);
const GeneralExpensesPage = lazy(() =>
  import('./pages/costs/GeneralExpensesPage').then((m) => ({
    default: m.GeneralExpensesPage,
  })),
);
const AccommodationCostsPage = lazy(() =>
  import('./pages/costs/AccommodationCostsPage').then((m) => ({
    default: m.AccommodationCostsPage,
  })),
);
const AccommodationImportPage = lazy(() =>
  import('./pages/accommodations/AccommodationImportPage').then((m) => ({
    default: m.AccommodationImportPage,
  })),
);
const AccommodationsListPage = lazy(() =>
  import('./pages/accommodations/AccommodationsListPage').then((m) => ({
    default: m.AccommodationsListPage,
  })),
);
const AccommodationFormPage = lazy(() =>
  import('./pages/accommodations/AccommodationFormPage').then((m) => ({
    default: m.AccommodationFormPage,
  })),
);
const AccommodationDetailPage = lazy(() =>
  import('./pages/accommodations/AccommodationDetailPage').then((m) => ({
    default: m.AccommodationDetailPage,
  })),
);
const LedgersListPage = lazy(() =>
  import('./pages/ledgers/LedgersListPage').then((m) => ({
    default: m.LedgersListPage,
  })),
);
const LedgerDetailPage = lazy(() =>
  import('./pages/ledgers/LedgerDetailPage').then((m) => ({
    default: m.LedgerDetailPage,
  })),
);
const AnnualRealizationPlanPage = lazy(() =>
  import('./pages/projects/AnnualRealizationPlanPage').then((m) => ({
    default: m.AnnualRealizationPlanPage,
  })),
);
const PlanningPage = lazy(() =>
  import('./pages/planning/PlanningPage').then((m) => ({
    default: m.PlanningPage,
  })),
);
const ExpiringDocumentsPage = lazy(() =>
  import('./pages/documents/ExpiringDocumentsPage').then((m) => ({
    default: m.ExpiringDocumentsPage,
  })),
);
const DocumentRequestsPage = lazy(() =>
  import('./pages/documents/DocumentRequestsPage').then((m) => ({
    default: m.DocumentRequestsPage,
  })),
);
const DataQualityPage = lazy(() =>
  import('./pages/dataQuality/DataQualityPage').then((m) => ({
    default: m.DataQualityPage,
  })),
);
const ServerStatusPage = lazy(() =>
  import('./pages/system/ServerStatusPage').then((m) => ({
    default: m.ServerStatusPage,
  })),
);
const TimeQualityPage = lazy(() =>
  import('./pages/timeQuality/TimeQualityPage').then((m) => ({ default: m.TimeQualityPage })),
);
const TimeQualityWorkerPage = lazy(() =>
  import('./pages/timeQuality/TimeQualityWorkerPage').then((m) => ({ default: m.TimeQualityWorkerPage })),
);
const ActivityPage = lazy(() =>
  import('./pages/activity/ActivityPage').then((m) => ({ default: m.ActivityPage })),
);
const AuditPage = lazy(() =>
  import('./pages/audit/AuditPage').then((m) => ({
    default: m.AuditPage,
  })),
);
const PresencePage = lazy(() =>
  import('./pages/presence/PresencePage').then((m) => ({
    default: m.PresencePage,
  })),
);
const TimeEntriesListPage = lazy(() =>
  import('./pages/timeEntries/TimeEntriesListPage').then((m) => ({
    default: m.TimeEntriesListPage,
  })),
);
const TimeEntryFormPage = lazy(() =>
  import('./pages/timeEntries/TimeEntryFormPage').then((m) => ({
    default: m.TimeEntryFormPage,
  })),
);
const TimeEntrySummaryPage = lazy(() =>
  import('./pages/timeEntries/TimeEntrySummaryPage').then((m) => ({
    default: m.TimeEntrySummaryPage,
  })),
);
const NotificationsPage = lazy(() =>
  import('./pages/notifications/NotificationsPage').then((m) => ({
    default: m.NotificationsPage,
  })),
);
const NewAnnouncementPage = lazy(() =>
  import('./pages/notifications/NewAnnouncementPage').then((m) => ({ default: m.NewAnnouncementPage })),
);
const BroadcastsListPage = lazy(() =>
  import('./pages/notifications/BroadcastsListPage').then((m) => ({ default: m.BroadcastsListPage })),
);
const BroadcastDetailPage = lazy(() =>
  import('./pages/notifications/BroadcastDetailPage').then((m) => ({ default: m.BroadcastDetailPage })),
);
const BulletinPage = lazy(() =>
  import('./pages/bulletin/BulletinPage').then((m) => ({ default: m.BulletinPage })),
);
const MaterialsListPage = lazy(() =>
  import('./pages/materials/MaterialsListPage').then((m) => ({
    default: m.MaterialsListPage,
  })),
);
const MaterialFormPage = lazy(() =>
  import('./pages/materials/MaterialFormPage').then((m) => ({
    default: m.MaterialFormPage,
  })),
);
const MaterialDetailPage = lazy(() =>
  import('./pages/materials/MaterialDetailPage').then((m) => ({
    default: m.MaterialDetailPage,
  })),
);
const CustomersListPage = lazy(() =>
  import('./pages/customers/CustomersListPage').then((m) => ({
    default: m.CustomersListPage,
  })),
);
const CustomerFormPage = lazy(() =>
  import('./pages/customers/CustomerFormPage').then((m) => ({
    default: m.CustomerFormPage,
  })),
);
const CustomerPortalPage = lazy(() =>
  import('./pages/customerPortal/CustomerPortalPage').then((m) => ({
    default: m.CustomerPortalPage,
  })),
);

function RouteFallback() {
  return (
    <div style={{ display: 'flex', justifyContent: 'center', paddingTop: 96 }}>
      <CircularProgress />
    </div>
  );
}

function Layout() {
  const location = useLocation();

  return (
    <BranchFilterProvider>
    <AppLayout>
      {/* Inside the layout, so a screen that throws leaves the drawer and the
          app bar standing and the operator can navigate away from it. Keyed on
          the path so that navigating away *is* the recovery — otherwise React
          keeps the fallback mounted no matter where they go next. */}
      <ErrorBoundary
        resetKey={location.pathname}
        fallback={(props) => <RouteErrorFallback {...props} />}
      >
        <Suspense fallback={<RouteFallback />}>
          <Routes>
            <Route path={paths.home} element={<HomePage />} />
            <Route path={paths.myWork} element={<MyWorkPage />} />
            <Route path={paths.myTime} element={<MyTimePage />} />
            <Route path={paths.myAbsences} element={<MyAbsencesPage />} />
            <Route path={paths.myDocuments} element={<MyDocumentsPage />} />
            <Route path={paths.myRefunds} element={<MyRefundsPage />} />
            <Route path={paths.myHousing} element={<MyHousingPage />} />
            <Route path={paths.myTasks} element={<MyTasksPage />} />
            <Route path={paths.changePassword} element={<ChangePasswordPage />} />
            <Route path={paths.twoStep} element={<TwoStepPage />} />
            {/* Everyone with an account has an inbox, including a worker who
                only ever signs in to read one. */}
            <Route path={paths.notifications} element={<NotificationsPage />} />
            <Route path={paths.bulletin} element={<BulletinPage />} />

            <Route element={<RequireDirectoryAccess />}>
              <Route path={paths.map} element={<LiveMapPage />} />
              <Route path={paths.employees} element={<EmployeesListPage />} />
              <Route path={paths.employeeNew} element={<EmployeeFormPage />} />
              <Route path={paths.employeesQuickEntry} element={<QuickEntryPage kind="employees" />} />
              <Route path={`${paths.employees}/:id`} element={<EmployeeDetailPage />} />
              <Route path={`${paths.employees}/:id/edit`} element={<EmployeeFormPage />} />
              <Route path={paths.hierarchy} element={<HierarchyPage />} />

              <Route path={paths.projects} element={<ProjectsListPage />} />
              <Route path={paths.projectNew} element={<ProjectFormPage />} />
              <Route path={`${paths.projects}/:id`} element={<ProjectDetailPage />} />
              <Route path={`${paths.projects}/:id/edit`} element={<ProjectFormPage />} />

              <Route path={paths.vehicles} element={<VehiclesListPage />} />
              <Route path={paths.vehicleNew} element={<VehicleFormPage />} />
              <Route path={paths.vehiclesQuickEntry} element={<QuickEntryPage kind="vehicles" />} />
              <Route path={`${paths.vehicles}/:id`} element={<VehicleDetailPage />} />
              <Route path={`${paths.vehicles}/:id/edit`} element={<VehicleFormPage />} />

              <Route path={paths.tools} element={<ToolsListPage />} />
              <Route path={paths.toolNew} element={<ToolFormPage />} />
              <Route path={paths.toolsQuickEntry} element={<QuickEntryPage kind="tools" />} />
              <Route path={`${paths.tools}/:id`} element={<ToolDetailPage />} />
              <Route path={`${paths.tools}/:id/edit`} element={<ToolFormPage />} />

              <Route path={paths.materials} element={<MaterialsListPage />} />
              <Route path={paths.materialNew} element={<MaterialFormPage />} />
              <Route path={`${paths.materials}/:id`} element={<MaterialDetailPage />} />
              <Route path={`${paths.materials}/:id/edit`} element={<MaterialFormPage />} />

              <Route path={paths.customers} element={<CustomersListPage />} />
              <Route path={paths.customerNew} element={<CustomerFormPage />} />
              <Route path={`${paths.customers}/:id/edit`} element={<CustomerFormPage />} />

              {/* `summary` is declared before the `:id` routes so it is matched
                  as a page rather than as an entry id. */}
              <Route path={paths.workItems} element={<WorkItemsListPage />} />
              <Route path={paths.workItemNew} element={<WorkItemFormPage />} />
              <Route path={`${paths.workItems}/:id/edit`} element={<WorkItemFormPage />} />

              <Route element={<RequireFinanceAccess />}>
                <Route path={paths.employeeRatesQuickEntry} element={<EmployeeRatesQuickEntryPage />} />
                <Route path={paths.costs} element={<CostsPage />} />
                <Route path={paths.companyRevenues} element={<CompanyRevenuesPage />} />
              </Route>
              <Route path={paths.help} element={<HelpPage />} />
              <Route path={`${paths.help}/:topicId`} element={<HelpPage />} />

              <Route element={<RequireBookAccess />}>
                <Route path={paths.bookOverview} element={<BookOverviewPage />} />
                <Route path={paths.bookGuide} element={<BookGuidePage />} />
                <Route path={paths.bookEntries} element={<BookEntriesPage />} />
                <Route path={paths.bookCategories} element={<BookCategoriesPage />} />
                <Route path={paths.bookReceivables} element={<BookReceivablesPage />} />
                <Route path={paths.bookPayouts} element={<BookPayoutsPage />} />
                <Route path={paths.bookRecurring} element={<BookRecurringPage />} />
              </Route>
              <Route
                path={paths.costRecords}
                element={<Navigate to={paths.vehicleExpenses} replace />}
              />

              {/* One menu entry, a tab strip between the ledgers. Reading any of these back is
                  money now (`FinanceRules.CanSeeSpendingAsync`), so the tabs that read it are
                  gated the same way `/costs` is; fuel cards alone stay outside it, since
                  `GetFuelCardsQuery` was deliberately left on the role check, not the grant. */}
              <Route element={<CostRecordsLayout />}>
                <Route element={<RequireFinanceAccess />}>
                  <Route path={paths.stockMovements} element={<StockMovementsPage />} />
                  <Route
                    path={paths.materialDeliveryImport}
                    element={<MaterialDeliveryImportPage />}
                  />
                  <Route path={paths.vehicleExpenses} element={<VehicleExpensesPage />} />
                  <Route path={paths.toolExpenses} element={<ToolExpensesPage />} />
                  <Route path={paths.generalExpenses} element={<GeneralExpensesPage />} />
                  <Route path={paths.accommodationCosts} element={<AccommodationCostsPage />} />
                </Route>
                <Route path={paths.fuelImport} element={<FuelImportPage />} />
                <Route path={paths.fuelReconciliation} element={<FuelReconciliationPage />} />
              </Route>

              {/* The housing register: places, who lives in them, contracts. It sits with
                  the directory; what housing costs is the Costs section's tab above. */}
              <Route path={paths.accommodations} element={<AccommodationsListPage />} />
              <Route path={paths.accommodationNew} element={<AccommodationFormPage />} />
              <Route path={paths.accommodationImport} element={<AccommodationImportPage />} />
              <Route path={`${paths.accommodations}/:id`} element={<AccommodationDetailPage />} />
              <Route path={`${paths.accommodations}/:id/edit`} element={<AccommodationFormPage />} />

              <Route path={paths.schedule} element={<ScheduleRoute />} />
              <Route path={paths.absences} element={<AbsencesListPage />} />
              <Route path={paths.articleOrders} element={<ArticleOrdersPage />} />
              <Route path={paths.refunds} element={<RefundsPage />} />
              <Route element={<RequireInvoiceAccess />}>
                <Route path={paths.invoices} element={<InvoicesPage />} />
              </Route>
              <Route path={paths.weeklyReports} element={<WeeklySiteReportsListPage />} />
              <Route path={paths.diaryOverview} element={<DiaryOverviewPage />} />
              <Route path={`${paths.projects}/:id/diary`} element={<DiaryPage />} />

              <Route path={paths.timeEntrySummary} element={<TimeEntrySummaryPage />} />
              <Route path={paths.timeQuality} element={<TimeQualityPage />} />
              <Route path="/time-entries/quality/:employeeId" element={<TimeQualityWorkerPage />} />
              <Route path={paths.timeEntries} element={<TimeEntriesListPage />} />
              <Route path={paths.timeEntryNew} element={<TimeEntryFormPage />} />
              <Route path={`${paths.timeEntries}/:id/edit`} element={<TimeEntryFormPage />} />
            </Route>

            {/* Pay rates are narrower than the directory screens but wider
                than account administration: project managers price jobs. */}
            {/* Reading the roster is directory access; moving people between
                sites is a staffing call, so it gets its own narrower gate. */}
            {/* The two older boards were folded into the schedule; old links and bookmarks land there. */}
            <Route path={paths.assignmentBoard} element={<Navigate to={paths.schedule} replace />} />
            <Route path={paths.assignmentBoardClassic} element={<Navigate to={paths.schedule} replace />} />

            <Route element={<RequireLabourCostAccess />}>
              <Route path={paths.billingSettings} element={<BillingSettingsHome />} />
              <Route element={<BillingSettingsLayout />}>
                <Route element={<RequireFinanceAccess />}>
                  <Route path={paths.rates} element={<RatesPage />} />
                  <Route
                    path={paths.annualRealization}
                    element={<AnnualRealizationPlanPage />}
                  />
                </Route>
                <Route path={paths.publicHolidays} element={<PublicHolidaysPage />} />
              </Route>
              <Route element={<CostRecordsLayout />}>
                <Route element={<RequireFinanceAccess />}>
                  <Route path={paths.financeEntries} element={<FinanceEntriesPage />} />
                </Route>
              </Route>
            </Route>

            {/* Account administration is Admin and above, a narrower set than
                the directory screens above. */}
            <Route element={<RequireAccountAdmin />}>
              {/* Expiry spans every record type and includes employee
                  documents, so it sits with account administration rather than
                  with the directory screens. */}
              <Route path={paths.expiringDocuments} element={<ExpiringDocumentsPage />} />
              <Route path={paths.documentRequests} element={<DocumentRequestsPage />} />
              <Route path={paths.audit} element={<AuditPage />} />
              <Route path={paths.dataQuality} element={<DataQualityPage />} />
              <Route path={paths.presence} element={<PresencePage />} />
              <Route path={paths.users} element={<UsersListPage />} />
              <Route path={paths.userNew} element={<UserFormPage />} />
              <Route path={`${paths.users}/:id/edit`} element={<UserFormPage />} />
              <Route path={paths.notificationsNew} element={<NewAnnouncementPage />} />
              <Route path={paths.notificationsSent} element={<BroadcastsListPage />} />
              <Route path={`${paths.notificationsSent}/:id`} element={<BroadcastDetailPage />} />
              <Route path={paths.notificationGroups} element={<NotificationGroupsListPage />} />
              <Route path={paths.notificationGroupNew} element={<NotificationGroupFormPage />} />
              <Route
                path={`${paths.notificationGroups}/:id/edit`}
                element={<NotificationGroupFormPage />}
              />
              <Route path={paths.organization} element={<OrganizationPage />} />
              <Route path={paths.branches} element={<Navigate to={paths.organizationBranches} replace />} />
              <Route path={paths.companySettings} element={<Navigate to={paths.organizationCompany} replace />} />
              <Route path={paths.scheduledReports} element={<ScheduledReportsListPage />} />
            </Route>

            {/* The SuperAdmin's own free-form ledger — narrower than account
                administration; not even Admin reaches this one. */}
            <Route element={<RequireSuperAdmin />}>
              <Route path={paths.ledgers} element={<LedgersListPage />} />
              <Route path={paths.bookImport} element={<BookImportPage />} />
              <Route path={paths.bookSettlement} element={<BookSettlementPage />} />
              <Route path={paths.system} element={<ServerStatusPage />} />
              <Route path={paths.activity} element={<ActivityPage />} />
              <Route path={`${paths.ledgers}/:id`} element={<LedgerDetailPage />} />
            </Route>

            <Route path="*" element={<Navigate to={paths.home} replace />} />
          </Routes>
        </Suspense>
      </ErrorBoundary>
    </AppLayout>
    </BranchFilterProvider>
  );
}

export function App() {
  return (
    <Routes>
      {/* Open to anyone holding the link, signed in or not. */}
      <Route path={paths.inviteRoute} element={<AcceptInvitationPage />} />

      <Route element={<RequireGuest />}>
        <Route path={paths.login} element={<LoginPage />} />
        <Route path={paths.forgotPassword} element={<ForgotPasswordPage />} />
        <Route path={paths.resetPassword} element={<ResetPasswordPage />} />
      </Route>

      <Route element={<RequireAuth />}>
        <Route element={<RequireCustomer />}>
          <Route path={paths.customerPortal} element={<CustomerPortalPage />} />
        </Route>

        {/* Guards the entire internal app in one place, rather than on every
            route inside `Layout` — a customer login must never render so
            much as the sidebar, not just be refused the pages behind it. */}
        <Route element={<RequireNotCustomer />}>
          <Route path="/*" element={<Layout />} />
        </Route>
      </Route>
    </Routes>
  );
}
