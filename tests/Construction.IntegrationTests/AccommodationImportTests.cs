using Construction.Application.Features.Accommodations.Import;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>The template the panel hands out, filled as it is handed out, goes all the way into the database.</summary>
[Collection(DatabaseCollection.Name)]
public class AccommodationImportTests : IntegrationTestBase
{
    public AccommodationImportTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    private static readonly string[] People = ["Amar Hodžić", "Ivan Marić", "Nikola Ilić", "Petar Kovač", "Dejan Savić", "Emir Begić"];

    private static byte[] Template()
    {
        var folder = new DirectoryInfo(AppContext.BaseDirectory);

        while (!Directory.Exists(Path.Combine(folder.FullName, "src", "construction_admin")))
        {
            folder = folder.Parent!;
        }

        return File.ReadAllBytes(Path.Combine(folder.FullName, "src", "construction_admin", "public", "smjestaj-sablon.xlsx"));
    }

    private Task<AccommodationImportResultDto> ImportAsync() => InScope(scope => scope.Send(new ImportAccommodationsCommand
    {
        FileName = "smjestaj-sablon.xlsx",
        SizeBytes = Template().Length,
        Content = new MemoryStream(Template())
    }));

    [Fact]
    public async Task The_template_creates_flats_companies_sites_and_everybodys_stay_once()
    {
        await InScope(async scope =>
        {
            foreach (var name in People)
            {
                var employee = await TestData.SeedEmployeeAsync(scope);
                (employee.FirstName, employee.LastName) = (name.Split(' ')[0], name.Split(' ')[1]);
            }

            await scope.Db.SaveChangesAsync();
            return true;
        });

        var preview = await InScope(scope => scope.Send(new PreviewAccommodationImportCommand
        {
            FileName = "smjestaj-sablon.xlsx",
            SizeBytes = Template().Length,
            Content = new MemoryStream(Template())
        }));

        Assert.Equal((6, 0, 2, 2, 2), (preview.TotalRows, preview.ProblemCount, preview.NewAccommodationCount,
            preview.NewCustomerCount, preview.NewProjectCount));

        var result = await ImportAsync();

        Assert.Equal((2, 6, 2, 2), (result.CreatedAccommodations, result.CreatedStays, result.CreatedCustomers, result.CreatedProjects));

        await InScope(async scope =>
        {
            var flat = await scope.Db.Accommodations.SingleAsync(a => a.Address == "Gartenstraße 18, 68219 Mannheim");
            Assert.Equal(("Mannheim", 4, "+49 160 1234567"), (flat.City, flat.Beds, flat.LandlordPhone));

            var site = await scope.Db.Projects.Include(p => p.Customer).SingleAsync(p => p.Name == "Škola Lindenweg");
            Assert.Equal(("Lindenweg 12, 68219 Mannheim", "+49 171 1112223"), (site.Address, site.SiteContactPhone));
            Assert.Equal(("SPIE GmbH", "Industriestraße 4, 68169 Mannheim"), (site.Customer!.Name, site.Customer.Address));
            Assert.Equal(4, await scope.Db.AccommodationStays.CountAsync(s => s.ProjectId == site.Id));
            return true;
        });

        var again = await ImportAsync();

        Assert.Equal((0, 0, 0, 0), (again.CreatedAccommodations, again.CreatedStays, again.CreatedCustomers, again.CreatedProjects));
    }
}
