
using System.Threading.Tasks;

namespace BIRL.Pages;

public class AddLogModel : BasePageModel
{
    public AddLogModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    { }

    [BindProperty(SupportsGet = true)]
    public string EntryType { get; set; }

    [BindProperty(SupportsGet = true)]
    public string EntryText { get; set; }

    [BindProperty(SupportsGet = true)]
    public LogType LogType { get; set; }

    public ActivityLog theEntry { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        theEntry = new()
        {
            Entry = EntryText,
            Type = LogType.ToString()
        };

        _context.ActivityLogs.Add(theEntry);

        await _context.SaveChangesAsync();

        return RedirectToPage("/Index");
    }

    public RedirectToPageResult OnPostCancel()
    {
        return RedirectToPage("/Index");
    }

}
