using System.Threading.Tasks;

namespace BIRL.Pages.Booklists;

public class EditModel : BasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public List booklist { get; set; }
    public async Task<IActionResult> OnGetAsync(int ListId, string OwnerId)
    {
        booklist = await _context.Lists.FindAsync(ListId, OwnerId);

        if (booklist == null)
        {
            ReportError($"Booklist with ListId {ListId} not found.");
            return Page();
        }

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                        User, booklist,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            _context.Attach(booklist).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!await BooklistExists())
            {
                ReportError($"Booklist: {booklist.ListName} was deleted by another process.", ex.Message);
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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Booklist", Action = "Updated" });

    }

    private async Task<bool> BooklistExists()
    {
        return await _context.Lists.AnyAsync(l => l.ListId.Equals(booklist.ListId) && l.OwnerId.Equals(booklist.OwnerId));
    }


}
