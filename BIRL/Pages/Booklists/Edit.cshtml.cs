using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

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

        //Check the record in the database to make sure it hasn't been updated since this form was loaded
        if (_context.Lists.AsNoTracking().Where(l => l.ListId == booklist.ListId && l.OwnerId == booklist.OwnerId).FirstOrDefault()
            is List currentList && (currentList.Moddate - booklist.Moddate).TotalSeconds > 1)
        {
            ShowError("This record has been updated since this form was loaded. Cancel this form and re-edit.");
            return Page();
        }


        booklist.Moddate = DateTime.Now;

        try
        {
            _context.Attach(booklist).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            ShowError($"Booklist: {booklist.ListName} was deleted by another process.");
            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            return Page();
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
}

