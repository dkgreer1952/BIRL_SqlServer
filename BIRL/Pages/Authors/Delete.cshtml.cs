namespace BIRL.Pages.Authors;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<DeleteModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    [BindProperty(SupportsGet = true)]
    public Author Author { get; set; }
    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        if ((Author = await _context.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.OwnerId == OwnerId && a.AuthorId == AuthorId)) is not null)
        {
            var isAuthorized = await _authorizationService.AuthorizeAsync(
                                                        User, Author,
                                                        BIRLOperations.Delete);

            return isAuthorized.Succeeded ? Page() : Forbid();
        }
        else
        {
            ShowError($"Author with ID: {AuthorId} was deleted by another process.");
            return Page();
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var authorId = Author.AuthorId; var ownerId = Author.OwnerId;

        try
        {
            if ((Author = await _context.Authors.FindAsync(authorId, ownerId)) is not null)
            {
                _context.Authors.Remove(Author);
                await _context.SaveChangesAsync();
            }
            else
            {
                ShowError($"Author with ID: {authorId} was deleted by another process.");
                return Page();
            }
        }
        catch (DbUpdateConcurrencyException exConcurrency)
        {
            ShowError(exConcurrency.Message, exConcurrency.InnerException?.Message);
            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, exConcurrency, exConcurrency.Message + " Details: {details}", exConcurrency.InnerException?.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();

        }

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Author, DataActions.Deleted, Author.AuthorId, Author.OwnerId, Author.AuthorName));
    }
}
