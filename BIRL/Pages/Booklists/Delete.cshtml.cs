using System.Threading.Tasks;

namespace BIRL.Pages.Booklists;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public List booklist { get; set; }

    public async Task<IActionResult> OnGetAsync(string OwnerId, int ListId)
    {
        if (ListId == 0 || OwnerId == null)
        {
            ReportError("No Booklist or OwnerId name passed");
            return Page();
        }

        booklist = await _context.Lists.FindAsync(ListId, OwnerId);

        if (booklist == null)
        {
            ReportError($"Booklist with Listid: {ListId} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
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
        if (await _context.Lists.AnyAsync(l => l.OwnerId.Equals(booklist.OwnerId) && l.ListId == booklist.ListId))
        {
            _context.Lists.Remove(booklist);
            await _context.SaveChangesAsync();
        }
        else
        {
            ReportError($"Booklist: {booklist.ListName} was deleted by another process.");
            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Booklist", Action = "Deleted" });
    }
}
