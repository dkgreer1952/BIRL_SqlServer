namespace BIRL.Pages.Booklists;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<DeleteModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    [BindProperty(SupportsGet = true)]
    public List booklist { get; set; }

    public async Task<IActionResult> OnGetAsync(string OwnerId, int ListId)
    {
        if (ListId == 0 || OwnerId == null)
        {
            ShowError("No Booklist or OwnerId name passed");
            return Page();
        }

        if ((booklist = await _context.Lists.FindAsync(ListId, OwnerId)) is null)
        {
            ShowError($"Booklist with Listid: {ListId} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, booklist,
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
            booklist = await _context.Lists.FindAsync(booklist.ListId, booklist.OwnerId);

            _context.Lists.Remove(booklist);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exConcurrency)
        {
            ShowError($"Booklist with Id: {booklist.ListId} already deleted");
            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, exConcurrency, exConcurrency.Message + " Details: {details}", exConcurrency.InnerException?.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new  BCMessage { Item = DataItems.Booklist, Action = DataActions.Deleted, Id = booklist.ListId, Owner = booklist.OwnerId, Message = booklist.ListName });
    }
}
