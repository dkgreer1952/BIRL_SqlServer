using BIRL_Lib;
using Microsoft.Data.SqlClient;

namespace BIRL.Pages.Authors;

public class AddModel : BaseAuthorsPageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }
    public void OnGet()
    {
        Author.OwnerId = ConfigOwner;
    }
    public async Task<IActionResult> OnPostSave()
    {

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Author.AuthorName = StringOps.Process(Author.AuthorName);

        var theAuthors = _context.Authors.Where(a => a.OwnerId.Equals(Author.OwnerId));
        Author.AuthorId = theAuthors.Any() ? theAuthors.Max(a => a.AuthorId) + 1 : 1;

        try
        {

            await _context.Authors.AddAsync(Author);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                if (exInner.Number == 2627)
                {
                    ModelState.AddModelError("Author.AuthorName", "Author already exists");
                    SetDirty();
                    return Page();
                }
                else
                {
                    ReportError(ex.Message, ex.InnerException.Message);
                }
            }
            else
            {
                ReportError(ex.Message, ex.InnerException.Message);
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Added });

    }
}
