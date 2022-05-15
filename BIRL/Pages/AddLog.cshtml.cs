
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace BIRL.Pages;
public class AddLogModel : BasePageModel
{
    public AddLogModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    { }

    [BindProperty(SupportsGet = true)]
    public ActivityLog TheEntry { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!(User.IsInRole(Constants.AdministratorsRole) || User.IsInRole(Constants.ManagersRole)))
        {
            return Forbid();
        }

        await Task.CompletedTask;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {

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
