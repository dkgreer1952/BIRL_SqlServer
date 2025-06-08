namespace BIRL.Pages.Authors;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<DeleteModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    [BindProperty(SupportsGet = true)]
    public Author Author { get; set; }
    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        if ((Author = await _context.Authors.FindAsync(AuthorId, OwnerId)) == null)
        {
            ShowError($"Author with ID: {AuthorId} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, Author,
                                        BIRLOperations.Delete);
        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            Author = await _context.Authors.FindAsync(Author.AuthorId, Author.OwnerId);

            _context.Authors.Remove(Author);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exConcurrency)
        {
            ShowError($"Author with Id: {Author.AuthorId} already deleted");
            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, exConcurrency, exConcurrency.Message + " Details: {details}", exConcurrency.InnerException?.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();

        }

        return RedirectToPage("/ConfirmDatabaseOperation", new BCMessage { Item = DataItems.Author, Action = DataActions.Deleted, Id = Author.AuthorId, Owner = Author.OwnerId, Message = Author.AuthorName });
    }
}
