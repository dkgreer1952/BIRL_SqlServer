using System.Threading.Tasks;

namespace BIRL.Pages.Authors;

public class AddModel : AddEditBasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        Mode = "Add";
    }

    public void OnGet()
    {
    }
    public async Task<IActionResult> OnPostSave()
    {
        Author.OwnerId = ConfigOwner;

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var qryAuthors = from a in _context.Authors
                         where a.AuthorName.Equals(Author.AuthorName) && 
                         a.OwnerId.Equals(Author.OwnerId)
                         select a;

        if (await qryAuthors.AnyAsync())
        {
            ModelState.AddModelError("Author.AuthorName", "Author already exists");
            SetDirty();
            return Page();
        }

        try
        {
            await _context.Authors.AddAsync(Author);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Author", Action = "Added" });

    }
}
