using BIRL_Lib;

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

        var theAuthors = _context.Authors.Where(a => a.OwnerId.Equals(Author.OwnerId));
        Author.AuthorId = theAuthors.Any() ? theAuthors.Max(a => a.AuthorId) + 1 : 1;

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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Added });

    }
}
