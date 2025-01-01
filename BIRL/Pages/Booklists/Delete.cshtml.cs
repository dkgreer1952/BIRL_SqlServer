using BIRL.Logger;

namespace BIRL.Pages.Booklists;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }

    [BindProperty(SupportsGet = true)]
    public List booklist { get; set; }

    public async Task<IActionResult> OnGetAsync(string OwnerId, int ListId)
    {
        if (ListId == 0 || OwnerId == null)
        {
            ReportError("No Booklist or OwnerId name passed");
            return Page();
        }

        if ((booklist = await _context.Lists.FindAsync(ListId, OwnerId)) is null)
        {
            ReportError($"Booklist with Listid: {ListId} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, booklist,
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
            _context.Lists.Remove(booklist);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exConcurrency)
        {
            ReportError($"Booklist with Id: {booklist.ListId} already deleted", typeof(DeleteModel).ToString(),
                BIRLEventId.DbUpdateConcurrencyException, exConcurrency, exConcurrency.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, typeof(DeleteModel).ToString(), BIRLEventId.None, ex, ex.StackTrace);
            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Booklist, Action = DataActions.Deleted, Id = booklist.ListId, Owner = booklist.OwnerId, Message = booklist.ListName });
    }
}
