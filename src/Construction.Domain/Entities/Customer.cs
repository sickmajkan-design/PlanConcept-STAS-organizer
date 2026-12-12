using Construction.Domain.Common;

namespace Construction.Domain.Entities;

public class Customer : BaseEntity, ISoftDeletable, IAuditable
{
    public string Name { get; set; } = null!;

    public string? ContactPerson { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    /// <summary>Street and number, postal code and town of the company's seat, as one line.</summary>
    public string? Address { get; set; }

    public string? Note { get; set; }

    /// <summary>
    /// The country the customer is from (ISO 3166-1 alpha-2, upper case). Not the country of the site: a Swiss customer
    /// can build in Germany, and the site's own code (<see cref="Project.CountryCode"/>) decides the holidays.
    /// </summary>
    public string? CountryCode { get; set; }

    /// <summary>
    /// Tax identification number — JIB, PIB, OIB, Steuernummer, whatever the
    /// customer's own country calls it. Visible only to a SuperAdmin, or to
    /// a user a SuperAdmin has explicitly granted
    /// <see cref="User.CanViewCustomerTaxDetails"/>.
    /// </summary>
    public string? TaxId { get; set; }

    /// <summary>Business/company registration number (matični broj). Same visibility as <see cref="TaxId"/>.</summary>
    public string? RegistrationNumber { get; set; }

    /// <summary>VAT number, for a customer registered for it. Same visibility as <see cref="TaxId"/>.</summary>
    public string? VatNumber { get; set; }

    public bool IsDeleted { get; set; }

    public DateTime? DeletedAt { get; set; }

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
