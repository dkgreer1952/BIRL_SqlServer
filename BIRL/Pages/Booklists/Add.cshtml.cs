using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages.Booklists;

public class AddModel : BooklistBasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }
    public IActionResult OnGet()
    {
        booklist = new()
        {
            OwnerId = ConfigOwner
        };

        var qryStatus = from l in _context.Lists
                        where l.OwnerId == ConfigOwner
                        && l.Status != null
                        && !l.Status.Equals("yes")
                        && !l.Status.Equals("no")
                        orderby l.Status
                        select l.Status;

        List<string> list = [.. qryStatus];

        if (list.Count > 0)
        {
            statusList = new SelectList(list.Distinct());
        }

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var qryBooklists = from l in _context.Lists
                           where l.ListName.Equals(booklist.ListName) && l.OwnerId.Equals(booklist.OwnerId)
                           select l;

        if (await qryBooklists.AnyAsync())
        {
            ModelState.AddModelError("booklist.Listname", "Booklist name already exists");
            SetDirty();

            return Page();
        }

        try
        {
            booklist.Status = statusPick;

            await _context.Lists.AddAsync(booklist);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Booklist, Action = DataActions.Added });
    }

}

