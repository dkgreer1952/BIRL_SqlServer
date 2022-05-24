using System.Threading.Tasks;

namespace BIRL.Pages.Authors;

public class EditModel : AddEditBasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        Mode = "Edit";
    }

    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        Author = await _context.Authors.FindAsync(AuthorId, OwnerId);

        if (Author == null)
        {
            ReportError($"Author with id: {AuthorId} was not found!");
            return Page();
        }

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                        User, Author,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        return Page();
    }
    public async Task<IActionResult> OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var qryAuthors = from a in _context.Authors
                         where a.AuthorName.Equals(Author.AuthorName) &&
                         !a.AuthorId.Equals(Author.AuthorId) &&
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
            _context.Attach(Author).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!await AuthorExists(Author.AuthorId, Author.OwnerId))
            {
                ReportError($"Author with id: {Author.AuthorId} was deleted by another process.", ex.Message);
                return Page();
            }
            else
            {
                throw;
            }
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);
            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Author", Action = "Updated" });

    }

    private async Task<bool> AuthorExists(int AuthorId, string OwnerId)
    {
        return await _context.Authors.AnyAsync(a => a.AuthorId.Equals(AuthorId) && a.OwnerId.Equals(OwnerId));
    }
}

