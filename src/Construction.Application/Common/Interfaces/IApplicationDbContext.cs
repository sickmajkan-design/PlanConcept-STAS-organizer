using Construction.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Construction.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<User> Users { get; }

    DbSet<RefreshToken> RefreshTokens { get; }

    DbSet<UserSession> UserSessions { get; }

    DbSet<FailedLogin> FailedLogins { get; }

    DbSet<DeniedRequest> DeniedRequests { get; }

    DbSet<ServiceOutage> ServiceOutages { get; }

    DbSet<ServiceHeartbeat> ServiceHeartbeats { get; }

    DbSet<ServerAlertSetting> ServerAlertSettings { get; }

    DbSet<ServerError> ServerErrors { get; }

    DbSet<PasswordResetToken> PasswordResetTokens { get; }

    DbSet<MfaRecoveryCode> MfaRecoveryCodes { get; }

    DbSet<MfaChallenge> MfaChallenges { get; }

    DbSet<Employee> Employees { get; }

    DbSet<Project> Projects { get; }

    DbSet<Customer> Customers { get; }

    DbSet<CompanySettings> CompanySettings { get; }

    DbSet<DashboardLayout> DashboardLayouts { get; }

    DbSet<DashboardSnapshot> DashboardSnapshots { get; }

    DbSet<GeneralExpense> GeneralExpenses { get; }

    DbSet<Accommodation> Accommodations { get; }

    DbSet<AccommodationRate> AccommodationRates { get; }

    DbSet<AccommodationStay> AccommodationStays { get; }

    DbSet<Ledger> Ledgers { get; }

    DbSet<LedgerColumn> LedgerColumns { get; }

    DbSet<LedgerSection> LedgerSections { get; }

    DbSet<LedgerRow> LedgerRows { get; }

    DbSet<LedgerCell> LedgerCells { get; }

    DbSet<LedgerSummaryBox> LedgerSummaryBoxes { get; }

    DbSet<EmployeeProject> EmployeeProjects { get; }

    DbSet<ProjectStaffingNeed> ProjectStaffingNeeds { get; }

    DbSet<EmployeeCertificate> EmployeeCertificates { get; }

    DbSet<ProjectCertificateRequirement> ProjectCertificateRequirements { get; }

    DbSet<Vehicle> Vehicles { get; }

    DbSet<Tool> Tools { get; }

    DbSet<Material> Materials { get; }

    DbSet<LocationRecord> LocationRecords { get; }

    DbSet<DeviceToken> DeviceTokens { get; }

    DbSet<Notification> Notifications { get; }

    DbSet<EmployeeInvitation> EmployeeInvitations { get; }

    DbSet<NotificationGroup> NotificationGroups { get; }

    DbSet<NotificationGroupMember> NotificationGroupMembers { get; }

    DbSet<TimeEntry> TimeEntries { get; }

    DbSet<Attachment> Attachments { get; }

    DbSet<AttachmentExpiryReminder> AttachmentExpiryReminders { get; }

    DbSet<AttachmentRetentionReminder> AttachmentRetentionReminders { get; }

    DbSet<WorkItem> WorkItems { get; }

    DbSet<Absence> Absences { get; }

    DbSet<ArticleOrder> ArticleOrders { get; }

    DbSet<ArticleOrderItem> ArticleOrderItems { get; }

    DbSet<Refund> Refunds { get; }

    DbSet<DocumentRequest> DocumentRequests { get; }

    DbSet<DocumentRequestEvent> DocumentRequestEvents { get; }

    DbSet<DocumentRequestReminder> DocumentRequestReminders { get; }
    DbSet<LeaveAdjustment> LeaveAdjustments { get; }
    DbSet<CustomerCompany> CustomerCompanies { get; }
    DbSet<Invoice> Invoices { get; }
    DbSet<InvoiceShare> InvoiceShares { get; }

    DbSet<SignedTimesheet> SignedTimesheets { get; }

    DbSet<EmployeeRate> EmployeeRates { get; }

    DbSet<MaterialMovement> MaterialMovements { get; }

    DbSet<VehicleExpense> VehicleExpenses { get; }

    DbSet<FuelCard> FuelCards { get; }

    DbSet<VehicleDateReminder> VehicleDateReminders { get; }

    DbSet<FuelTransaction> FuelTransactions { get; }

    DbSet<FuelImportBatch> FuelImportBatches { get; }

    DbSet<VehicleRentalRate> VehicleRentalRates { get; }

    DbSet<VehicleToll> VehicleTolls { get; }

    DbSet<VehicleTollPayment> VehicleTollPayments { get; }

    DbSet<VehicleTollExpiryReminder> VehicleTollExpiryReminders { get; }

    DbSet<VehicleFine> VehicleFines { get; }

    DbSet<VehicleFineReminder> VehicleFineReminders { get; }

    DbSet<VehicleRentalOut> VehicleRentalsOut { get; }

    DbSet<ToolExpense> ToolExpenses { get; }

    DbSet<ToolKitItem> ToolKitItems { get; }

    DbSet<ToolKitEvent> ToolKitEvents { get; }

    DbSet<EquipmentHold> EquipmentHolds { get; }

    DbSet<PlannedEquipmentChange> PlannedEquipmentChanges { get; }

    DbSet<Crew> Crews { get; }

    DbSet<CrewMember> CrewMembers { get; }

    DbSet<ScheduleTemplate> ScheduleTemplates { get; }

    DbSet<SchedulePublication> SchedulePublications { get; }

    DbSet<ToolRentalRate> ToolRentalRates { get; }

    DbSet<ToolRentalOut> ToolRentalsOut { get; }

    DbSet<PublicHoliday> PublicHolidays { get; }

    DbSet<Branch> Branches { get; }

    DbSet<EmployeeBranch> EmployeeBranches { get; }

    DbSet<BulletinPost> BulletinPosts { get; }

    DbSet<BulletinView> BulletinViews { get; }

    DbSet<FinanceEntry> FinanceEntries { get; }

    DbSet<ProjectRevenue> ProjectRevenues { get; }

    DbSet<CompanyRevenue> CompanyRevenues { get; }

    DbSet<BookCategory> BookCategories { get; }

    DbSet<BookCategoryRule> BookCategoryRules { get; }

    DbSet<BookEntry> BookEntries { get; }

    DbSet<InvoicePayment> InvoicePayments { get; }

    DbSet<WagePayout> WagePayouts { get; }

    DbSet<RecurringExpense> RecurringExpenses { get; }

    DbSet<BookImportBatch> BookImportBatches { get; }

    DbSet<OutboxMessage> OutboxMessages { get; }

    DbSet<ScheduledReportSubscription> ScheduledReportSubscriptions { get; }

    DbSet<NotificationBroadcast> NotificationBroadcasts { get; }

    DbSet<WeeklySiteReport> WeeklySiteReports { get; }

    DbSet<WeeklySiteReportPage> WeeklySiteReportPages { get; }

    DbSet<WeeklySiteReportLine> WeeklySiteReportLines { get; }

    DbSet<SiteDiaryDay> SiteDiaryDays { get; }

    DbSet<SiteDiaryStall> SiteDiaryStalls { get; }

    DbSet<SiteDiaryPhoto> SiteDiaryPhotos { get; }

    DbSet<WeeklyReportReminder> WeeklyReportReminders { get; }

    DbSet<AuditEntry> AuditEntries { get; }

    DbSet<IdempotencyRecord> IdempotencyRecords { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops tracking an entity that was added but never saved, so a failed save does not leave it to fail again in
    /// whatever saves next.
    /// </summary>
    void Detach(object entity);

    /// <summary>
    /// Runs <paramref name="action"/> so that everything it writes lands
    /// together or not at all.
    /// </summary>
    /// <remarks>
    /// Almost every handler needs no transaction: a single
    /// <see cref="SaveChangesAsync"/> is already atomic, and asking for one
    /// around it would be noise. This exists for the handful that mix a
    /// tracked insert with an <c>ExecuteUpdate</c> — those bypass the change
    /// tracker and go straight to the database, so without this they are two
    /// statements that can half-succeed.
    ///
    /// Nesting is safe: an <c>action</c> that runs when a transaction is
    /// already open joins it rather than starting a second one.
    /// </remarks>
    Task ExecuteInTransactionAsync(
        Func<CancellationToken, Task> action,
        CancellationToken cancellationToken = default);
}
