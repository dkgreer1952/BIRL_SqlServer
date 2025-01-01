using BIRL.Logger;

namespace BIRL.Pages.Authors;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }

    [BindProperty(SupportsGet = true)]
    public Author Author { get; set; }
    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        if ((Author = await _context.Authors.FindAsync(AuthorId, OwnerId)) == null)
        {
            ReportError($"Author with ID: {AuthorId} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, Author,
                                        BIRLOperations.Delete);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            _context.Authors.Remove(Author);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exConcurrency)
        {
            ReportError($"Author with Id: {Author.AuthorId} already deleted", typeof(DeleteModel).ToString(),
                BIRLEventId.DbUpdateConcurrencyException, exConcurrency, exConcurrency.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.StackTrace);

            return Page();

        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Deleted, Id = Author.AuthorId, Owner = Author.OwnerId, Message = Author.AuthorName });
    }
}
