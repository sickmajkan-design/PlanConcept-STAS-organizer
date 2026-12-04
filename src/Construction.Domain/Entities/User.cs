using Construction.Domain.Common;
using Construction.Domain.Enums;

namespace Construction.Domain.Entities;

/// <summary>
/// Application account used for authentication and authorization.
/// A user may optionally be linked to an <see cref="Employee"/> record.
/// </summary>
public class User : BaseEntity, IAuditable
{
    public string Email { get; set; } = null!;

    [NotAudited]
    public string PasswordHash { get; set; } = null!;

    /// <summary>
    /// When the password was last set by a person. The hash is never recorded; this is how the audit trail says who set
    /// whose password. Not named "password...": the trail drops any column that is.
    /// </summary>
    public DateTime? PassChangedAt { get; set; }

    public UserRole Role { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Consecutive failed sign-ins since the last success. Reset on any
    /// successful sign-in or password change.
    /// </summary>
    public int FailedLoginAttempts { get; set; }

    /// <summary>
    /// When set and in the future, sign-in is refused regardless of the
    /// password. Tracked per account rather than per address because an
    /// attacker chooses their address but not the account they are attacking.
    /// </summary>
    public DateTime? LockoutEndsAt { get; set; }

    /// <summary>Whether sign-in is currently barred by lockout.</summary>
    public bool IsLockedOut(DateTime utcNow) => LockoutEndsAt is { } until && until > utcNow;

    /// <summary>
    /// How many days before a document lapses this admin wants to hear about
    /// it. Only meaningful for <see cref="UserRole.SuperAdmin"/>/
    /// <see cref="UserRole.Admin"/> — the only roles the sweep ever notifies.
    /// Null means the system default (see
    /// <c>SendExpiryRemindersCommand.DefaultReminderDays</c>).
    /// </summary>
    public int? DocumentExpiryReminderDays { get; set; }

    /// <summary>
    /// Whether this account may see a customer's tax ID, registration number
    /// and VAT number. False by default — a SuperAdmin always sees these
    /// regardless of this flag; anyone else only once one grants it here.
    /// </summary>
    public bool CanViewCustomerTaxDetails { get; set; }

    /// <summary>
    /// How much of the company's income, spending and profit this account may
    /// see. <see cref="FinanceAccess.None"/> by default — a SuperAdmin always
    /// sees everything regardless of this value; anyone else only once one
    /// grants it here. Changes are audited like any other column on the user.
    /// </summary>
    public FinanceAccess FinanceAccess { get; set; } = FinanceAccess.None;

    /// <summary>
    /// Whether this account may open the book of money (Evidencija). False by default: the book is closed to
    /// everybody except a SuperAdmin until one grants it here. Separate from <see cref="FinanceAccess"/> so
    /// that the finance grants given for the older pages do not open it by themselves.
    /// </summary>
    public bool BookAccess { get; set; }

    /// <summary>
    /// Lets a foreman move people between sites, within their own business unit. A foreman may always see
    /// the schedule of that unit; this is the extra right to change it, given here by an administrator.
    /// Meaningless for any other role, which either may already or may not.
    /// </summary>
    public bool CanPlan { get; set; }

    /// <summary>
    /// ISO 639-1 code ("sr", "en") for the language a push notification's
    /// text should be rendered in. Null means unset — the same "assume
    /// Serbian" default the mobile app itself falls back to for a device
    /// whose own locale it does not ship (see mobile's <c>resolveLocale</c>),
    /// since the people using this are on sites in the region.
    /// </summary>
    public string? PreferredLanguage { get; set; }

    public Guid? EmployeeId { get; set; }

    public Employee? Employee { get; set; }

    /// <summary>
    /// Set only for <see cref="UserRole.Customer"/> accounts — which of the
    /// company's clients this login may see the portal's read-only project
    /// status for. Null for every internal-staff role, the same way
    /// <see cref="EmployeeId"/> is null for an account with no linked
    /// employee.
    /// </summary>
    public Guid? CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();

    /// <summary>
    /// The authenticator secret, encrypted (never the raw bytes). Set while an
    /// enrolment is pending as well as once it is confirmed; <see cref="MfaEnabledAt"/>
    /// says which.
    /// </summary>
    public string? MfaSecretProtected { get; set; }

    /// <summary>When the second factor was confirmed. Null means none is required at sign-in.</summary>
    public DateTime? MfaEnabledAt { get; set; }

    /// <summary>The last time step a code was accepted for, so one code cannot be used twice.</summary>
    public long? MfaLastUsedStep { get; set; }

    public bool HasMfa => MfaEnabledAt is not null && MfaSecretProtected is not null;

    public ICollection<MfaRecoveryCode> MfaRecoveryCodes { get; set; } = new List<MfaRecoveryCode>();

    public ICollection<MfaChallenge> MfaChallenges { get; set; } = new List<MfaChallenge>();

    public ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();

    public ICollection<DeviceToken> DeviceTokens { get; set; } = new List<DeviceToken>();

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
