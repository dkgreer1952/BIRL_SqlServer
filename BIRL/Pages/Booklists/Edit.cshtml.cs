using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages.Booklists;

public class EditModel : BooklistBasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }


    public async Task<IActionResult> OnGetAsync(int Listid, string OwnerId)
    {
        if ((booklist = await _context.Lists.FindAsync(Listid, OwnerId)) is null)
        {
            ReportError($"Booklist with Listid {Listid} not found.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, booklist,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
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
        var qryLists = from l in _context.Lists
                       where l.ListName.Equals(booklist.ListName) &&
                       !l.ListId.Equals(booklist.ListId) &&
                       l.OwnerId.Equals(booklist.OwnerId)
                       select l;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (await qryLists.AnyAsync())
        {
            ModelState.AddModelError("booklist.Listname", "Booklist name already exists");
            SetDirty();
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
            ReportError($"Booklist: {booklist.ListName} was deleted by another process.", ex.Message);
            return Page();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Booklist, Action = DataActions.Updated });

    }
}

