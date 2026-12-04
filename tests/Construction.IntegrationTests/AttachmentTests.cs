using System.Text;
using Construction.Application.Common.Exceptions;
using Construction.Application.Features.Attachments;
using Construction.Application.Features.Attachments.Commands.DeleteAttachment;
using Construction.Application.Features.Attachments.Commands.SendExpiryReminders;
using Construction.Application.Features.Attachments.Commands.SetAttachmentSharing;
using Construction.Application.Features.Attachments.Commands.UploadAttachment;
using Construction.Application.Features.Attachments.Models;
using Construction.Application.Features.Attachments.Queries.GetAttachmentContent;
using Construction.Application.Features.Attachments.Queries.GetAttachments;
using Construction.Application.Features.Attachments.Queries.GetExpiringDocuments;
using Construction.Domain.Entities;
using Construction.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Construction.IntegrationTests;

/// <summary>
/// Attachments run against PostgreSQL and the real filesystem storage: the
/// "exactly one owner" rule is a check constraint, the expiry sweep is a
/// conditional UPDATE that has to be atomic, and an upload that never touches
/// a disk is not an upload.
/// </summary>
[Collection(DatabaseCollection.Name)]
public class AttachmentTests : IntegrationTestBase
{
    public AttachmentTests(DatabaseFixture fixture) : base(fixture)
    {
    }

    private static Stream Bytes(string fileName, string content = "hello") =>
        new MemoryStream(TestFiles.WithSignature(fileName, content));

    private static void ActAs(TestScope scope, User user, Guid? employeeId = null) =>
        scope.CurrentUser.SignInAs(user.Id, user.Role, employeeId ?? user.EmployeeId, user.Email);

    private static Task<AttachmentDto> UploadAsync(
        TestScope scope,
        AttachmentOwnerType ownerType,
        Guid ownerId,
        string fileName = "ugovor.pdf",
        AttachmentCategory category = AttachmentCategory.Contract,
        DateOnly? expiresAt = null,
        string content = "hello")
    {
        var bytes = Bytes(fileName, content);

        return scope.Send(new UploadAttachmentCommand
        {
            OwnerType = ownerType,
            OwnerId = ownerId,
            Category = category,
            FileName = fileName,
            SizeBytes = bytes.Length,
            Content = bytes,
            ExpiresAt = expiresAt
        });
    }

    // ---- storing and reading back ---------------------------------------

    [Fact]
    public async Task An_uploaded_file_comes_back_with_the_bytes_that_went_in()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope, AttachmentOwnerType.Employee, employee.Id, content: "ugovor 2026");
        });

        var read = await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new GetAttachmentContentQuery(uploaded.Id));
        });

        using var reader = new StreamReader(read.Content);

        Assert.EndsWith("ugovor 2026", await reader.ReadToEndAsync());
        Assert.Equal("application/pdf", read.ContentType);
    }

    [Fact]
    public async Task The_content_type_comes_from_the_extension_not_the_upload()
    {
        // A client can claim any Content-Type it likes, and that value later
        // decides whether a browser renders the file.
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Project,
                project.Id,
                fileName: "slika.png",
                category: AttachmentCategory.Photo);
        });

        Assert.Equal("image/png", uploaded.ContentType);
    }

    [Fact]
    public async Task An_unacceptable_file_type_is_refused()
    {
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        await Assert.ThrowsAsync<Construction.Application.Common.Exceptions.ValidationException>(
            () => InScope(scope =>
            {
                ActAs(scope, admin);
                return UploadAsync(
                    scope,
                    AttachmentOwnerType.Project,
                    project.Id,
                    fileName: "payload.exe",
                    category: AttachmentCategory.Other);
            }));
    }

    [Fact]
    public async Task Uploading_against_a_record_that_does_not_exist_is_refused()
    {
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        await Assert.ThrowsAnyAsync<NotFoundException>(() => InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(scope, AttachmentOwnerType.Employee, Guid.NewGuid());
        }));
    }

    [Fact]
    public async Task A_failed_upload_leaves_nothing_behind_in_storage()
    {
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        var before = Directory.Exists(Fixture.StorageRoot)
            ? Directory.GetFiles(Fixture.StorageRoot, "*", SearchOption.AllDirectories).Length
            : 0;

        await Assert.ThrowsAnyAsync<NotFoundException>(() => InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(scope, AttachmentOwnerType.Tool, Guid.NewGuid());
        }));

        var after = Directory.Exists(Fixture.StorageRoot)
            ? Directory.GetFiles(Fixture.StorageRoot, "*", SearchOption.AllDirectories).Length
            : 0;

        Assert.Equal(before, after);
    }

    // ---- ownership -------------------------------------------------------

    [Fact]
    public async Task An_attachment_is_listed_only_against_its_own_record()
    {
        var first = await InScope(scope => TestData.SeedProjectAsync(scope));
        var second = await InScope(scope => TestData.SeedProjectAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Project,
                first.Id,
                fileName: "nacrt.pdf",
                category: AttachmentCategory.SiteDocument);
        });

        var onSecond = await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.Project,
                OwnerId = second.Id
            });
        });

        Assert.Empty(onSecond);
    }

    [Fact]
    public async Task Deleting_the_record_takes_its_files_with_it()
    {
        // What a data-erasure request needs, and what a discriminator column
        // could not give us.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(scope, AttachmentOwnerType.Employee, employee.Id);
        });

        await InScope(async scope =>
        {
            // A hard delete, which is what an erasure request produces.
            await scope.Db.Database.ExecuteSqlRawAsync(
                "DELETE FROM employees WHERE \"Id\" = {0}", employee.Id);
        });

        var remaining = await InScope(scope => scope.Db.Attachments
            .IgnoreQueryFilters()
            .CountAsync(a => a.EmployeeId == employee.Id));

        Assert.Equal(0, remaining);
    }

    // ---- who may see what ------------------------------------------------

    [Fact]
    public async Task A_foreman_cannot_read_an_employees_documents()
    {
        // Contracts and medicals stop at Admin.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var foreman = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Foreman));

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => InScope(scope =>
        {
            ActAs(scope, foreman);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.Employee,
                OwnerId = employee.Id
            });
        }));
    }

    [Fact]
    public async Task An_employee_can_read_their_own_documents()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Employee,
                employee.Id,
                category: AttachmentCategory.MedicalCheck);
        });

        // Filed on their own card is not enough; the office has to share it.
        await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new SetAttachmentSharingCommand { Ids = [uploaded.Id], Shared = true });
        });

        var mine = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.Employee,
                OwnerId = employee.Id
            });
        });

        Assert.Single(mine);
    }

    [Fact]
    public async Task An_employee_cannot_read_somebody_elses_documents()
    {
        var mine = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var theirs = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, mine.Id));

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => InScope(scope =>
        {
            ActAs(scope, worker, mine.Id);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.Employee,
                OwnerId = theirs.Id
            });
        }));
    }

    [Fact]
    public async Task Reading_someone_elses_document_by_id_reports_not_found()
    {
        // Not 403 — that would confirm the guessed id landed on a real file.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));
        var otherEmployee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, otherEmployee.Id));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(scope, AttachmentOwnerType.Employee, employee.Id);
        });

        await Assert.ThrowsAnyAsync<NotFoundException>(() => InScope(scope =>
        {
            ActAs(scope, worker, otherEmployee.Id);
            return scope.Send(new GetAttachmentContentQuery(uploaded.Id));
        }));
    }

    [Fact]
    public async Task A_worker_may_add_a_site_photo_but_not_a_contract()
    {
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        var photo = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Project,
                project.Id,
                fileName: "gradiliste.jpg",
                category: AttachmentCategory.Photo);
        });

        Assert.Equal(AttachmentCategory.Photo, photo.Category);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Project,
                project.Id,
                fileName: "ugovor.pdf",
                category: AttachmentCategory.Contract);
        }));
    }

    [Fact]
    public async Task Only_an_administrator_can_delete()
    {
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));
        var manager = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.ProjectManager));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Project,
                project.Id,
                fileName: "nacrt.pdf",
                category: AttachmentCategory.SiteDocument);
        });

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => InScope(scope =>
        {
            ActAs(scope, manager);
            return scope.Send(new DeleteAttachmentCommand(uploaded.Id));
        }));
    }

    [Fact]
    public async Task Deleting_removes_the_bytes_as_well_as_the_row()
    {
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Project,
                project.Id,
                fileName: "nacrt.pdf",
                category: AttachmentCategory.SiteDocument);
        });

        var storageKey = await InScope(scope => scope.Db.Attachments
            .Where(a => a.Id == uploaded.Id)
            .Select(a => a.StorageKey)
            .SingleAsync());

        var path = Path.Combine(Fixture.StorageRoot, storageKey);
        Assert.True(File.Exists(path));

        await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new DeleteAttachmentCommand(uploaded.Id));
        });

        // Hiding a medical record from a list does not satisfy a deletion
        // request; the file itself has to go.
        Assert.False(File.Exists(path));
    }

    // ---- expiry ----------------------------------------------------------

    [Fact]
    public async Task A_lapsed_document_shows_up_in_the_expiring_list()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        var lapsed = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Employee,
                employee.Id,
                fileName: "lekarski.pdf",
                category: AttachmentCategory.MedicalCheck,
                expiresAt: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-10));
        });

        var expiring = await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new GetExpiringDocumentsQuery { WithinDays = 30 });
        });

        Assert.Contains(expiring, a => a.Id == lapsed.Id);
    }

    [Fact]
    public async Task A_document_expiring_beyond_the_window_is_left_out()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        var distant = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Employee,
                employee.Id,
                fileName: "sertifikat.pdf",
                category: AttachmentCategory.Certificate,
                expiresAt: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(200));
        });

        var expiring = await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new GetExpiringDocumentsQuery { WithinDays = 30 });
        });

        Assert.DoesNotContain(expiring, a => a.Id == distant.Id);
    }

    [Fact]
    public async Task A_reminder_goes_out_once_and_not_again()
    {
        // The guard against telling the office the same thing every morning
        // until somebody renews the certificate.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Employee,
                employee.Id,
                fileName: "lekarski.pdf",
                category: AttachmentCategory.MedicalCheck,
                expiresAt: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(5));
        });

        var first = await InScope(scope => scope.Send(new SendExpiryRemindersCommand()));
        var second = await InScope(scope => scope.Send(new SendExpiryRemindersCommand()));

        Assert.True(first >= 1);
        Assert.Equal(0, second);
    }

    [Fact]
    public async Task A_photograph_is_never_given_an_expiry()
    {
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));

        await Assert.ThrowsAsync<Construction.Application.Common.Exceptions.ValidationException>(
            () => InScope(scope =>
            {
                ActAs(scope, admin);
                return UploadAsync(
                    scope,
                    AttachmentOwnerType.Project,
                    project.Id,
                    fileName: "gradiliste.jpg",
                    category: AttachmentCategory.Photo,
                    expiresAt: DateOnly.FromDateTime(DateTime.UtcNow).AddDays(30));
            }));
    }

    // ---- work items -------------------------------------------------------
    //
    // The whole owner type was unreachable: the entity, the foreign key, the
    // check constraint and both clients had it, but AttachmentOwnerType stopped
    // at four values, so nothing could be filed against a task or a defect at
    // all. These tests exist so it cannot silently go missing again.

    [Fact]
    public async Task A_photograph_can_be_filed_against_a_defect()
    {
        var (workItem, foreman) = await SeedDefectAsync();

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, foreman);
            return UploadAsync(
                scope,
                AttachmentOwnerType.WorkItem,
                workItem.Id,
                fileName: "pukotina.jpg",
                category: AttachmentCategory.Photo);
        });

        Assert.Equal(workItem.Id, uploaded.OwnerId);

        // And it is stored on the right column, not on some other owner's.
        var stored = await InScope(scope => scope.Db.Attachments
            .Where(a => a.Id == uploaded.Id)
            .Select(a => new { a.WorkItemId, a.ToolId, a.ProjectId })
            .SingleAsync());

        Assert.Equal(workItem.Id, stored.WorkItemId);
        Assert.Null(stored.ToolId);
        Assert.Null(stored.ProjectId);
    }

    [Fact]
    public async Task Listing_a_work_items_files_does_not_return_a_tools()
    {
        // The owner switch used to end in a catch-all pointing at ToolId, so
        // asking about a work item returned whatever hung off a tool with the
        // same id — a wrong answer rather than an error.
        var (workItem, foreman) = await SeedDefectAsync();
        var tool = await InScope(scope => TestData.SeedToolAsync(scope));

        await InScope(scope =>
        {
            ActAs(scope, foreman);
            return UploadAsync(scope, AttachmentOwnerType.Tool, tool.Id);
        });

        var files = await InScope(scope =>
        {
            ActAs(scope, foreman);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.WorkItem,
                OwnerId = workItem.Id
            });
        });

        Assert.Empty(files);
    }

    [Fact]
    public async Task A_worker_photographs_the_defect_they_reported_and_can_see_it()
    {
        // The point of the whole module on a phone: the person standing in
        // front of the crack is the one who can photograph it.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));

        var defect = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new Application.Features.WorkItems.Commands.CreateWorkItem
                .CreateWorkItemCommand
            {
                Kind = WorkItemKind.Defect,
                Title = "Pukotina na zidu",
                ProjectId = project.Id,
                Priority = WorkItemPriority.Normal
            });
        });

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return UploadAsync(
                scope,
                AttachmentOwnerType.WorkItem,
                defect.Id,
                fileName: "pukotina.jpg",
                category: AttachmentCategory.Photo);
        });

        // Write-only would be no use: they have to be able to open it again.
        var files = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.WorkItem,
                OwnerId = defect.Id
            });
        });

        Assert.Equal(uploaded.Id, Assert.Single(files).Id);

        var content = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return scope.Send(new GetAttachmentContentQuery(uploaded.Id));
        });

        Assert.Equal("pukotina.jpg", content.FileName);
    }

    [Fact]
    public async Task A_worker_cannot_photograph_somebody_elses_work()
    {
        // Scoped, unlike the project case: a work item records who raised it
        // and who it is assigned to, so "their own" is a fact the row carries.
        var (workItem, _) = await SeedDefectAsync();
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return UploadAsync(
                scope,
                AttachmentOwnerType.WorkItem,
                workItem.Id,
                fileName: "tudje.jpg",
                category: AttachmentCategory.Photo);
        }));
    }

    [Fact]
    public async Task A_worker_may_photograph_work_assigned_to_them()
    {
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));
        var (workItem, _) = await SeedDefectAsync(assignedTo: employee.Id);

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return UploadAsync(
                scope,
                AttachmentOwnerType.WorkItem,
                workItem.Id,
                fileName: "napredak.jpg",
                category: AttachmentCategory.Photo);
        });

        Assert.Equal(workItem.Id, uploaded.OwnerId);
    }

    [Fact]
    public async Task A_worker_may_not_file_a_contract_against_their_own_defect()
    {
        // The carve-out is for photographs. A document is paperwork, and
        // paperwork is the office's.
        var employee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var worker = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Worker, employee.Id));
        var (workItem, _) = await SeedDefectAsync(assignedTo: employee.Id);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => InScope(scope =>
        {
            ActAs(scope, worker, employee.Id);
            return UploadAsync(
                scope,
                AttachmentOwnerType.WorkItem,
                workItem.Id,
                category: AttachmentCategory.Contract);
        }));
    }

    [Fact]
    public async Task Attaching_to_a_work_item_that_does_not_exist_is_a_404()
    {
        var foreman = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Foreman));

        await Assert.ThrowsAnyAsync<NotFoundException>(() => InScope(scope =>
        {
            ActAs(scope, foreman);
            return UploadAsync(scope, AttachmentOwnerType.WorkItem, Guid.NewGuid());
        }));
    }

    // ---- newer cost-record owner types -------------------------------------
    //
    // VehicleRentalRate, GeneralExpense, Accommodation and AccommodationRate
    // were added to the check-constraint, the FK columns and AttachmentOwner's
    // own switch, but three other places that also switch on
    // AttachmentOwnerType (the list query, the upload existence check, and the
    // DTO's owner-name projection) were never taught the new values — each
    // fell through to a `null`-typed default that then failed with "Nullable
    // object must have a value" once a real row reached it, or refused to
    // find a record that existed. These tests exist so a fifteenth owner type
    // cannot go the same way unnoticed.

    [Fact]
    public async Task A_receipt_can_be_filed_against_a_vehicle_rental_rate()
    {
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));
        var rate = await InScope(scope => TestData.SeedVehicleRentalRateAsync(scope));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope, AttachmentOwnerType.VehicleRentalRate, rate.Id, fileName: "ugovor.pdf");
        });

        Assert.Equal(rate.Id, uploaded.OwnerId);
        Assert.NotNull(uploaded.OwnerName);

        var files = await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.VehicleRentalRate,
                OwnerId = rate.Id
            });
        });

        Assert.Equal(uploaded.Id, Assert.Single(files).Id);
    }

    [Fact]
    public async Task A_receipt_can_be_filed_against_a_general_expense()
    {
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));
        var expense = await InScope(scope => TestData.SeedGeneralExpenseAsync(scope));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.GeneralExpense,
                expense.Id,
                fileName: "racun.pdf",
                category: AttachmentCategory.Other);
        });

        Assert.Equal(expense.Id, uploaded.OwnerId);

        var files = await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.GeneralExpense,
                OwnerId = expense.Id
            });
        });

        Assert.Equal(uploaded.Id, Assert.Single(files).Id);
    }

    [Fact]
    public async Task A_photo_can_be_filed_against_an_accommodation()
    {
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));
        var accommodation = await InScope(scope => TestData.SeedAccommodationAsync(scope));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope,
                AttachmentOwnerType.Accommodation,
                accommodation.Id,
                fileName: "stan.jpg",
                category: AttachmentCategory.Photo);
        });

        Assert.Equal(accommodation.Id, uploaded.OwnerId);
        Assert.Equal(accommodation.Address, uploaded.OwnerName);

        var files = await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.Accommodation,
                OwnerId = accommodation.Id
            });
        });

        Assert.Equal(uploaded.Id, Assert.Single(files).Id);
    }

    [Fact]
    public async Task A_contract_can_be_filed_against_an_accommodation_rate()
    {
        var admin = await InScope(scope => TestData.SeedUserAsync(scope, UserRole.Admin));
        var rate = await InScope(scope => TestData.SeedAccommodationRateAsync(scope));

        var uploaded = await InScope(scope =>
        {
            ActAs(scope, admin);
            return UploadAsync(
                scope, AttachmentOwnerType.AccommodationRate, rate.Id, fileName: "ugovor.pdf");
        });

        Assert.Equal(rate.Id, uploaded.OwnerId);

        var files = await InScope(scope =>
        {
            ActAs(scope, admin);
            return scope.Send(new GetAttachmentsQuery
            {
                OwnerType = AttachmentOwnerType.AccommodationRate,
                OwnerId = rate.Id
            });
        });

        Assert.Equal(uploaded.Id, Assert.Single(files).Id);
    }

    /// <summary>A defect raised by a foreman, optionally assigned to somebody.</summary>
    private async Task<(WorkItem Item, User Foreman)> SeedDefectAsync(Guid? assignedTo = null)
    {
        var project = await InScope(scope => TestData.SeedProjectAsync(scope));
        var foremanEmployee = await InScope(scope => TestData.SeedEmployeeAsync(scope));
        var foreman = await InScope(scope =>
            TestData.SeedUserAsync(scope, UserRole.Foreman, foremanEmployee.Id));
        await InScope(async scope =>
        {
            scope.Db.EmployeeProjects.Add(new EmployeeProject
            {
                EmployeeId = foremanEmployee.Id,
                ProjectId = project.Id,
                StartDate = new DateOnly(2030, 1, 1),
            });
            await scope.Db.SaveChangesAsync();
        });

        var item = await InScope(async scope =>
        {
            var entity = new WorkItem
            {
                Kind = WorkItemKind.Defect,
                Title = "Pukotina",
                ProjectId = project.Id,
                AssignedEmployeeId = assignedTo,
                Priority = WorkItemPriority.Normal,
                Status = WorkItemStatus.Open,
                CreatedByUserId = foreman.Id
            };

            scope.Db.WorkItems.Add(entity);
            await scope.Db.SaveChangesAsync();

            return entity;
        });

        return (item, foreman);
    }
}
