
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace BIRL.Pages;

public enum AddLogType
{
    Feature,
    Request,
    Bug,
    Fix
}

public class AddLogModel : BasePageModel
{
    public AddLogModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    { }

    [Display(Name = "Log Type:")]
    [BindProperty(SupportsGet = true)]
    public AddLogType LogType { get; set; }

    [BindProperty(SupportsGet = true)]
    public ActivityLog TheEntry { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        TheEntry.Type = LogType.ToString();

        _context.ActivityLogs.Add(TheEntry);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }


        return RedirectToPage("/Index");
    }

    public RedirectToPageResult OnPostCancel()
    {
        return RedirectToPage("/Index");
    }

}
