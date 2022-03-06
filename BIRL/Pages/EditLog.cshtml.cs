using System.Threading.Tasks;

namespace BIRL.Pages;

public class EditLogModel : BasePageModel
{
    public EditLogModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    { }

    [BindProperty(SupportsGet = true)]
    public int EntryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public string EntryType { get; set; }

    [BindProperty(SupportsGet = true)]
    public string EntryText { get; set; }

    public ActivityLog theEntry { get; set; }
    public async Task<IActionResult> OnGetAsync(int Id, string Type)
    {
        EntryId = Id;
        EntryType = Type;

        theEntry = await _context.ActivityLogs.FindAsync(Id, Type);

        if(theEntry == null)
        {
            ReportError($"Entry with id/Type: {Id}/{Type} was not found!");
            return Page();
        }

        EntryText = theEntry.Entry;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        theEntry = await _context.ActivityLogs.FindAsync(EntryId, EntryType);

        theEntry.Entry = EntryText;

        await _context.SaveChangesAsync();

        return RedirectToPage("/Index");
    }

    public RedirectToPageResult OnPostCancel()
    {
        return RedirectToPage("/Index");
    }
}
