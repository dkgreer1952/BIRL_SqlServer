using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Json;

namespace BIRL.Pages.Booklists;

public class EditModel : BooklistBasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger)
        : base(context, configuration, authorizationService, logger) { }


    public async Task<IActionResult> OnGetAsync(int Listid, string OwnerId)
    {
        _logger.LogInformation("Edit Booklist id={id}, owner={owner}", Listid, OwnerId);

        if ((booklist = await _context.Lists.FindAsync(Listid, OwnerId)) is null)
        {
            ShowError($"Booklist with Listid {Listid} not found.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, booklist,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        ChangeCheckStr = JsonSerializer.Serialize(booklist.ChangeCheck);

        var qryStatus = from l in _context.Lists
                        where l.OwnerId == ConfigOwner
                        && l.Status != null && !YesOrNo.Contains(l.Status)
                        select l.Status;

        List<string> list = [.. qryStatus.AsNoTracking().Distinct()];

        if (list.Count > 0)
        {
            statusList = new SelectList(list);
        }

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        booklist.Moddate = DateTime.Now;

        booklist.ChangeCheck = JsonSerializer.Deserialize<byte[]>(ChangeCheckStr);

        try
        {
            _context.Attach(booklist).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var entry = ex.Entries.Single();
            var errors = HandleListConcurrency(entry);
            var booklist = entry.Entity as List;

            ChangeCheckStr = JsonSerializer.Serialize(booklist.ChangeCheck);

            if (errors == null)
            {
                ShowError("This record was deleted since this form was loaded");
                return Page();
            }
            else if (errors.Count > 0)
            {
                ShowError("This record was updated since this form was loaded");

                foreach (var error in errors)
                {
                    ModelState.AddModelError($"booklist.{error.property}", error.error);
                }

                return Page();
            }

            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, "Concurrency error while attempting to save List id: {id} ownerid: {owner}", booklist.ListId, booklist.OwnerId);

        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                if (exInner.Number == 2627)
                {
                    ModelState.AddModelError("booklist.Listname", "Booklist name already exists");
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);

            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Booklist, Action = DataActions.Updated, Id = booklist.ListId, Owner = booklist.OwnerId, Message = booklist.ListName });

    }

    public List<ErrorType> HandleListConcurrency(EntityEntry entry)
    {
        List<ErrorType> errors = null;

        var list = entry.Entity as List ?? throw new NotSupportedException("Don't know how to handle concurrency conflicts for " +
            entry.Metadata.Name);

        var whatTheDatabaseHasNow =
             _context.Set<List>().AsNoTracking()
             .Where(p => p.ListId == list.ListId && p.OwnerId == list.OwnerId)
             .SingleOrDefault();
        if (whatTheDatabaseHasNow == null)
        {
            return errors;
        }

        errors = [];

        var otherUserData =
            _context.Entry(whatTheDatabaseHasNow);

        foreach (var property in entry.Metadata.GetProperties())
        {
            var theOriginalValue = entry
                .Property(property.Name).OriginalValue;
            var otherUserValue = otherUserData
                .Property(property.Name).CurrentValue;
            var whatIWantedItToBe = entry
                .Property(property.Name).CurrentValue;

            // Logic to decide which value should be written to database
            if (property.Name == nameof(booklist.ChangeCheck))
            {
                entry.Property(property.Name).CurrentValue = otherUserValue;
                entry.Property(property.Name).OriginalValue = otherUserValue;
            }
            else
            {
                if ((whatIWantedItToBe != null && otherUserValue != null) &&
                    !whatIWantedItToBe.Equals(otherUserValue))
                {
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
                else if ((whatIWantedItToBe == null && otherUserValue != null) ||
                    (whatIWantedItToBe != null && otherUserValue == null))
                {
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
            }
            //entry.Property(property.Name).OriginalValue =
            //    otherUserData.Property(property.Name)
            //        .CurrentValue;
        }

        return errors;
    }

}

