using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace BIRL.Pages.Booklists;

public class EditModel : BooklistBasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<EditModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }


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

        qtys = await _context.ListsQtys.Where(q => q.ListId == Listid && q.OwnerId == OwnerId)
            .Select(q => new QtyElement
            {
                Listid = q.ListId,
                Rank = q.Rank,
                Qty = q.Qty,
                Ownerid = q.OwnerId
            }).OrderBy(q => q.Rank).ToListAsync();

        jsonQtys = JsonSerializer.Serialize(qtys);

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

            var jsonOptions = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = false,
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };

            qtys = JsonSerializer.Deserialize<List<QtyElement>>(jsonQtys, jsonOptions);

            var dbQtys = _context.ListsQtys.Where(q => q.OwnerId == booklist.OwnerId && q.ListId == booklist.ListId).ToArray();

            _context.ListsQtys.RemoveRange(dbQtys);

            foreach (var qty in qtys)
            {
                _context.ListsQtys.Add(new()
                {
                    ListId = qty.Listid,
                    Rank = qty.Rank,
                    Qty = qty.Qty,
                    OwnerId = qty.Ownerid
                });
            }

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

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Booklist, DataActions.Updated, booklist.ListId, booklist.OwnerId, booklist.ListName));

    }

    private List<ErrorType> HandleListConcurrency(EntityEntry entry)
    {
        List<ErrorType> errors = [];

        var list = entry.Entity as List ?? throw new NotSupportedException("Don't know how to handle concurrency conflicts for " +
            entry.Metadata.Name);

        var whatTheDatabaseHasNow = _context.Lists.AsNoTracking().FirstOrDefault(p => p.ListId == list.ListId && p.OwnerId == list.OwnerId);
        if (whatTheDatabaseHasNow == null) //List was deleted
        {
            return null;
        }

        var otherUserData = _context.Entry(whatTheDatabaseHasNow);

        foreach (var property in entry.Metadata.GetProperties())
        {
            //var theOriginalValue = entry.Property(property.Name).OriginalValue;
            var otherUserValue = otherUserData.Property(property.Name).CurrentValue;
            var whatIWantedItToBe = entry.Property(property.Name).CurrentValue;

            if (property.Name == nameof(booklist.ChangeCheck))
            {
                //Sync the concurrency property so the exception is not thrown on next Save,
                //which will then overwrite otherUserData with current entry data
                entry.Property(property.Name).CurrentValue = otherUserValue;
            }
            else
            {
                if (whatIWantedItToBe != null && otherUserValue != null && !whatIWantedItToBe.Equals(otherUserValue))
                {
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
                else if (whatIWantedItToBe == null ^ otherUserValue == null) //one is null and the other is not
                {
                    otherUserValue ??= "null";
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
            }
        }

        return errors;
    }

}

