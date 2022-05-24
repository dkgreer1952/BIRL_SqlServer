using System.Threading.Tasks;

namespace BIRL.Pages.Booklists;

public class AddModel : BooklistBasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        Mode = "Add";
    }

    public void OnGet()
    {
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        booklist.OwnerId = ConfigOwner;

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
            await _context.Lists.AddAsync(booklist);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Booklist", Action = "Added" });
    }

}

