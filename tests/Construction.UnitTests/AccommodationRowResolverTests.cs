using Construction.Application.Features.Accommodations.Import;
using Xunit;

namespace Construction.UnitTests;

public class AccommodationRowResolverTests
{
    private static readonly DateOnly Today = new(2026, 9, 20);
    private static readonly Guid Ana = Guid.NewGuid();
    private static readonly Guid Marko = Guid.NewGuid();
    private static readonly Guid Site = Guid.NewGuid();
    private static readonly Guid Existing = Guid.NewGuid();

    private static readonly Dictionary<string, (Guid Id, string Name)> Employees = new()
    {
        ["e1"] = (Ana, "Ana Anić"),
        ["anaanic"] = (Ana, "Ana Anić"),
        ["e2"] = (Marko, "Marko Marković"),
    };

    private static IReadOnlyList<AccommodationImportRowResult> Resolve(
        string[][] rows,
        IReadOnlyCollection<KnownStay>? stays = null) =>
        AccommodationRowResolver.Resolve(
            rows.Select(r => (IReadOnlyList<string>)r).ToList(),
            new Dictionary<string, Guid> { ["ulica 5"] = Existing },
            Employees,
            new Dictionary<string, Guid> { ["most"] = Site },
            stays ?? [],
            Today);

    private static readonly string[] Header =
        ["Adresa", "Naziv", "Tip", "Kirija", "Radnik", "Useljenje", "Iseljenje", "Gradilište"];

    [Fact]
    public void A_new_address_with_two_people_creates_one_accommodation_and_two_stays()
    {
        var rows = Resolve([
            Header,
            ["Ulica 1", "Stan 1", "Stan", "450,50", "E-1", "01.09.2026", "", "Most"],
            ["ulica  1", "", "", "", "E-2", "01.09.2026", "", ""]]);

        Assert.All(rows, r => Assert.True(r.WillImport));
        Assert.Single(rows, r => r.CreatesAccommodation);
        Assert.Equal(2, rows.Count(r => r.CreatesStay));
        Assert.Equal(450.50m, rows[0].MonthlyRent);
        Assert.Equal(Site, rows[0].ProjectId);
    }

    [Fact]
    public void A_person_already_living_elsewhere_in_those_dates_is_a_conflict()
    {
        var rows = Resolve(
            [Header, ["Ulica 1", "", "", "", "E-1", "05.09.2026", "", ""]],
            [new KnownStay(Ana, Guid.NewGuid(), new DateOnly(2026, 8, 1), null)]);

        Assert.Equal(AccommodationImportRowStatus.StayConflict, rows[0].Status);
    }

    [Fact]
    public void Running_the_same_list_again_adds_nothing()
    {
        var rows = Resolve(
            [Header, ["Ulica 5", "", "", "", "E-1", "01.09.2026", "", ""]],
            [new KnownStay(Ana, Existing, new DateOnly(2026, 9, 1), null)]);

        Assert.Equal(AccommodationImportRowStatus.AlreadyImported, rows[0].Status);
    }

    [Fact]
    public void An_existing_address_without_a_person_adds_nothing()
    {
        var rows = Resolve([Header, ["Ulica 5", "", "", "", "", "", "", ""]]);

        Assert.Equal(AccommodationImportRowStatus.AlreadyImported, rows[0].Status);
    }

    [Fact]
    public void Unknown_people_projects_and_bad_values_are_reported_per_row()
    {
        var rows = Resolve([
            Header,
            ["", "", "", "", "", "", "", ""],
            ["Ulica 2", "", "Dvorac", "", "", "", "", ""],
            ["Ulica 3", "", "", "abc", "", "", "", ""],
            ["Ulica 4", "", "", "", "E-9", "", "", ""],
            ["Ulica 7", "", "", "", "", "10.09.2026", "01.09.2026", ""]]);

        Assert.Equal(
            [
                AccommodationImportRowStatus.MissingAddress,
                AccommodationImportRowStatus.InvalidType,
                AccommodationImportRowStatus.InvalidNumber,
                AccommodationImportRowStatus.UnknownEmployee,
                AccommodationImportRowStatus.InvalidDate
            ],
            rows.Select(r => r.Status).ToArray());
    }

    [Fact]
    public void Everybody_named_in_one_cell_gets_a_stay_and_the_flat_is_created_once()
    {
        var rows = Resolve([
            ["Adresa stana", "Naziv firme", "Radnik", "Broj gazde stana", "Useljenje", "Gradilište"],
            ["Ulica 1", "Firma", "Ana Anic,  Nepoznat Neko, E-2", "+49 171 000", "10.11.2026", "Nema ga"]]);

        Assert.Equal([Ana, null, Marko], rows.Select(r => r.EmployeeId).ToArray());
        Assert.Equal(AccommodationImportRowStatus.UnknownEmployee, rows[1].Status);
        Assert.Equal(2, rows.Count(r => r.CreatesStay));
        Assert.Single(rows, r => r.CreatesAccommodation);
        Assert.All(rows, r => Assert.Equal(("Firma", "+49 171 000", 2), (r.CompanyName, r.LandlordPhone, r.RowNumber)));
        Assert.Null(rows[0].ProjectId);
    }

    [Fact]
    public void The_new_columns_build_full_addresses_and_say_what_will_be_created()
    {
        var rows = Resolve([
            ["Ulica i broj stana", "Poštanski broj i grad stana", "Ime i prezime radnika", "Ime firme", "Ime gradilišta", "Telefon nadređene osobe na gradilištu"],
            ["Ulica 1", "68219 Mannheim", "E-1, E-2", "Firma", "Novo", "+49 1"],
            ["Ulica 1", "80331 München", "", "firma", "Most", ""],
            ["", "68219 Mannheim", "", "", "", ""],
            ["Ulica 2", "", "", new string('x', 257), "", ""]]);

        Assert.Equal(("Ulica 1, 68219 Mannheim", "Mannheim", "+49 1"), (rows[0].Address, rows[0].City, rows[0].SiteContactPhone));
        Assert.Equal((true, true), (rows[0].CreatesCustomer, rows[0].CreatesProject));
        Assert.Equal((false, false), (rows[1].CreatesCustomer, rows[1].CreatesProject));
        Assert.True(rows[2].CreatesAccommodation); // the same street in another town is another flat
        Assert.False(rows[2].CreatesProject);
        Assert.Equal(AccommodationImportRowStatus.MissingAddress, rows[3].Status);
        Assert.Equal(AccommodationImportRowStatus.TooLong, rows[4].Status);
        Assert.False(rows[4].CreatesCustomer);
    }

    [Fact]
    public void The_excel_separator_hint_line_of_a_template_is_not_read_as_data()
    {
        var csv = "﻿sep=;\r\nAdresa;Radnik\r\nUlica 1;E-1\r\n";

        var parsed = Construction.Application.Features.FuelCards.Import.FuelStatementFileParser.Parse(
            "sablon.csv", new MemoryStream(System.Text.Encoding.UTF8.GetBytes(csv)), null!);

        Assert.Equal(2, parsed.Rows.Count);
        Assert.Equal("Adresa", parsed.Rows[0][0]);
        Assert.Equal("E-1", parsed.Rows[1][1]);
    }
}
