using Construction.Application.Features.FuelCards.Import;
using Construction.Application.Features.Materials.Import;
using Construction.Domain.Enums;

namespace Construction.Application.Features.Accommodations.Import;

/// <summary>An existing stay, as far as the importer needs to know it.</summary>
public readonly record struct KnownStay(Guid EmployeeId, Guid AccommodationId, DateOnly Start, DateOnly? End);

/// <summary>
/// Reads the rows of an uploaded housing list: one row per person staying (or
/// per accommodation, when the person column is empty). The columns are found by
/// name, Serbian or English, like the delivery import.
/// </summary>
public static class AccommodationRowResolver
{
    private static readonly Dictionary<string, string[]> Aliases = new()
    {
        ["address"] = ["address", "adresa", "ulica", "adresastana", "ulicaibrojstana"],
        ["name"] = ["name", "naziv", "smjestaj", "smestaj", "objekat"],
        ["city"] = ["city", "grad", "mjesto"],
        ["zipcity"] = ["postanskibrojigradstana"],
        ["type"] = ["type", "tip", "vrsta", "vrstasmjestaja"],
        ["floor"] = ["floor", "sprat", "kat"],
        ["rooms"] = ["rooms", "sobe", "brojsoba"],
        ["beds"] = ["beds", "lezajevi", "kreveti", "brojlezaja", "brojkreveta"],
        ["rent"] = ["rent", "monthlyrent", "kirija", "mjesecnakirija", "najam", "mjesecnakirijaeur"],
        ["employee"] = ["employee", "radnik", "zaposleni", "brojradnika", "employeenumber", "sifraradnika", "imeiprezimeradnika"],
        ["movein"] = ["movein", "from", "od", "useljenje", "datumuseljenja", "pocetak"],
        ["moveout"] = ["moveout", "to", "do", "iseljenje", "datumiseljenja", "kraj"],
        ["project"] = ["project", "gradiliste", "projekat", "projekt", "imegradilista"],
        ["landlordphone"] = ["landlordphone", "brojgazdestana", "brojgazde", "telefongazde", "telefonvlasnika", "telefonvlasnikastana"],
        ["company"] = ["company", "nazivfirme", "imefirme", "firma"],
        ["companystreet"] = ["ulicaibrojfirme", "adresafirme"],
        ["companyzip"] = ["postanskibrojigradfirme"],
        ["projectstreet"] = ["ulicaibrojgradilista", "adresagradilista"],
        ["projectzip"] = ["postanskibrojigradgradilista"],
        ["sitephone"] = ["telefonnadredeneosobenagradilistu", "telefonnadredeneosobe"],
    };

    private static readonly Dictionary<string, AccommodationType> Types = new()
    {
        ["stan"] = AccommodationType.Apartment,
        ["apartman"] = AccommodationType.Apartment,
        ["apartment"] = AccommodationType.Apartment,
        ["kuca"] = AccommodationType.House,
        ["house"] = AccommodationType.House,
        ["soba"] = AccommodationType.Room,
        ["room"] = AccommodationType.Room,
        ["hotel"] = AccommodationType.Hotel,
        ["pansion"] = AccommodationType.Hotel,
        ["hostel"] = AccommodationType.Hotel,
        ["ostalo"] = AccommodationType.Other,
        ["other"] = AccommodationType.Other,
    };

    /// <summary>Lowercase, spaces and commas collapsed: "Ulica  1, Grad" and "ulica 1 grad" name the same place.</summary>
    public static string AddressKey(string address) =>
        string.Join(' ', address.ToLowerInvariant().Split([' ', ','], StringSplitOptions.RemoveEmptyEntries));

    /// <summary>How a person is looked up: without diacritics, and "Djukić" is "Đukić".</summary>
    public static string NameKey(string name) => MaterialDeliveryRowResolver.Normalise(name).Replace("dj", "d");

    public static IReadOnlyList<AccommodationImportRowResult> Resolve(
        IReadOnlyList<IReadOnlyList<string>> rows,
        IReadOnlyDictionary<string, Guid> accommodationIdsByAddress,
        IReadOnlyDictionary<string, (Guid Id, string Name)> employeesByKey,
        IReadOnlyDictionary<string, Guid> projectIdsByName,
        IReadOnlyCollection<KnownStay> existingStays,
        DateOnly today,
        IReadOnlyDictionary<string, Guid>? customerIdsByName = null)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var header = rows[0];
        var columns = new Dictionary<string, int>();

        for (var i = 0; i < header.Count; i++)
        {
            var name = MaterialDeliveryRowResolver.Normalise(header[i]);

            foreach (var (field, names) in Aliases)
            {
                if (!columns.ContainsKey(field) && names.Contains(name))
                {
                    columns[field] = i;
                }
            }
        }

        string? Cell(IReadOnlyList<string> row, string field)
        {
            var text = columns.TryGetValue(field, out var index) && index < row.Count
                ? row[index].Trim()
                : null;

            return string.IsNullOrWhiteSpace(text) ? null : text;
        }

        var results = new List<AccommodationImportRowResult>();
        var newAddresses = new HashSet<string>();
        var newCompanies = new HashSet<string>();
        var newSites = new HashSet<string>();
        var stays = existingStays.ToList();

        for (var i = 1; i < rows.Count; i++)
        {
            var row = rows[i];

            // "Gartenstr. 1" + "68219 Mannheim" make one address, so the same street in two towns stays two flats.
            var zipCity = Cell(row, "zipcity");
            var address = JoinAddress(Cell(row, "address"), zipCity);
            var city = Cell(row, "city") ?? TownOf(zipCity);
            var company = Cell(row, "company");
            var companyAddress = JoinAddress(Cell(row, "companystreet"), Cell(row, "companyzip"));
            var projectAddress = JoinAddress(Cell(row, "projectstreet"), Cell(row, "projectzip"));
            var sitePhone = Cell(row, "sitephone");
            var typeText = Cell(row, "type");
            var roomsText = Cell(row, "rooms");
            var bedsText = Cell(row, "beds");
            var rentText = Cell(row, "rent");
            var phone = Cell(row, "landlordphone");
            var projectText = Cell(row, "project");
            var moveInText = Cell(row, "movein");
            var moveOutText = Cell(row, "moveout");

            // A cell may name everybody in the flat ("Ana Anić, Marko Marković"): one result each.
            var people = Cell(row, "employee")?
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var employeeText in people is { Length: > 0 } ? people : new string?[] { null })
            {
                var status = AccommodationImportRowStatus.Ready;
                var type = AccommodationType.Apartment;
                int? rooms = null;
                int? beds = null;
                decimal? rent = null;
                DateOnly? moveIn = null;
                DateOnly? moveOut = null;
                (Guid Id, string Name)? employee = null;
                Guid? projectId = null;
                var creates = false;
                var createsStay = false;
                Guid? customerId = null;
                var createsCustomer = false;
                var createsProject = false;

                if (address is null || Cell(row, "address") is null)
                {
                    status = AccommodationImportRowStatus.MissingAddress;
                }
                else if (address.Length > 512 || city?.Length > 120 || Cell(row, "name")?.Length > 200
                    || Cell(row, "floor")?.Length > 40 || company?.Length > 256 || companyAddress?.Length > 512
                    || projectText?.Length > 256 || projectAddress?.Length > 512 || sitePhone?.Length > 64)
                {
                    status = AccommodationImportRowStatus.TooLong;
                }
                else if (typeText is not null
                    && !Types.TryGetValue(MaterialDeliveryRowResolver.Normalise(typeText), out type))
                {
                    status = AccommodationImportRowStatus.InvalidType;
                }
                else if ((roomsText is not null && !TryPositiveInt(roomsText, out rooms))
                    || (bedsText is not null && !TryPositiveInt(bedsText, out beds))
                    || (rentText is not null
                        && !(FuelStatementValueParser.TryParseDecimal(rentText, out var parsedRent)
                             && (rent = parsedRent) > 0))
                    || phone?.Length > 60)
                {
                    status = AccommodationImportRowStatus.InvalidNumber;
                }
                else if ((moveInText is not null && !TryDate(moveInText, out moveIn))
                    || (moveOutText is not null && !TryDate(moveOutText, out moveOut))
                    || (moveOut is not null && moveOut < (moveIn ?? today)))
                {
                    status = AccommodationImportRowStatus.InvalidDate;
                }
                else if (employeeText is not null)
                {
                    if (employeesByKey.TryGetValue(NameKey(employeeText), out var found))
                    {
                        employee = found;
                    }
                    else
                    {
                        status = AccommodationImportRowStatus.UnknownEmployee;
                    }
                }

                if (projectText is not null
                    && projectIdsByName.TryGetValue(MaterialDeliveryRowResolver.Normalise(projectText), out var foundProject))
                {
                    projectId = foundProject;
                }

                if (status == AccommodationImportRowStatus.Ready)
                {
                    var key = AddressKey(address!);
                    var knownId = accommodationIdsByAddress.TryGetValue(key, out var existingId) ? existingId : (Guid?)null;
                    creates = knownId is null && !newAddresses.Contains(key);
                    createsStay = employee is not null;

                    if (employee is { } person)
                    {
                        var start = moveIn ?? today;

                        // A row for a new address has no id yet; the address key stands in for it.
                        var accommodationId = knownId ?? Guid.Empty;

                        var sameAgain = knownId is not null && stays.Any(s =>
                            s.EmployeeId == person.Id && s.AccommodationId == knownId && s.Start == start);

                        if (sameAgain)
                        {
                            status = AccommodationImportRowStatus.AlreadyImported;
                        }
                        else if (stays.Any(s => s.EmployeeId == person.Id
                            && s.Start <= (moveOut ?? DateOnly.MaxValue)
                            && (s.End ?? DateOnly.MaxValue) >= start))
                        {
                            status = AccommodationImportRowStatus.StayConflict;
                        }
                        else
                        {
                            stays.Add(new KnownStay(person.Id, accommodationId, start, moveOut));
                        }
                    }
                    else if (!creates)
                    {
                        status = AccommodationImportRowStatus.AlreadyImported;
                    }

                    if (status == AccommodationImportRowStatus.Ready && creates)
                    {
                        newAddresses.Add(key);
                    }

                    if (company is not null)
                    {
                        var companyKey = MaterialDeliveryRowResolver.Normalise(company);
                        customerId = customerIdsByName is not null && customerIdsByName.TryGetValue(companyKey, out var known)
                            ? known
                            : null;
                        createsCustomer = status == AccommodationImportRowStatus.Ready
                            && customerId is null && newCompanies.Add(companyKey);
                    }

                    if (projectText is not null)
                    {
                        createsProject = status == AccommodationImportRowStatus.Ready && projectId is null
                            && newSites.Add(MaterialDeliveryRowResolver.Normalise(projectText));
                    }
                }

                results.Add(new AccommodationImportRowResult
                {
                    RowNumber = i + 1,
                    Address = address,
                    Name = Cell(row, "name"),
                    City = city,
                    CompanyName = company,
                    CompanyAddress = companyAddress,
                    CustomerId = customerId,
                    CreatesCustomer = createsCustomer,
                    ProjectAddress = projectAddress,
                    SiteContactPhone = sitePhone,
                    CreatesProject = createsProject,
                    Type = type,
                    Floor = Cell(row, "floor"),
                    Rooms = rooms,
                    Beds = beds,
                    MonthlyRent = rent,
                    EmployeeText = employeeText,
                    EmployeeId = employee?.Id,
                    EmployeeName = employee?.Name,
                    ProjectText = projectText,
                    ProjectId = projectId,
                    MoveIn = moveIn,
                    MoveOut = moveOut,
                    LandlordPhone = phone,
                    CreatesAccommodation = status == AccommodationImportRowStatus.Ready && creates,
                    CreatesStay = status == AccommodationImportRowStatus.Ready && createsStay,
                    Status = status
                });
            }
        }

        return results;
    }

    private static string? JoinAddress(string? street, string? zipCity) =>
        street is null ? zipCity : zipCity is null ? street : $"{street}, {zipCity}";

    /// <summary>"68219 Mannheim" is Mannheim.</summary>
    private static string? TownOf(string? zipCity)
    {
        var town = zipCity?.TrimStart("0123456789- ".ToCharArray());
        return string.IsNullOrEmpty(town) ? null : town;
    }

    private static bool TryPositiveInt(string text, out int? value)
    {
        if (int.TryParse(text, out var parsed) && parsed > 0)
        {
            value = parsed;
            return true;
        }

        value = null;
        return false;
    }

    private static bool TryDate(string text, out DateOnly? value)
    {
        if (FuelStatementValueParser.TryParseDate(text, out var parsed))
        {
            value = parsed;
            return true;
        }

        value = null;
        return false;
    }
}
