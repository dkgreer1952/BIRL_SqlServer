using BIRL.Logger;

namespace BIRL.Pages;
public class AddLogModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
    : BasePageModel(context, configuration, authorizationService)
{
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
        var theEntries = _context.ActivityLogs;

        TheEntry.Id = theEntries.Any() ? theEntries.Max(e => e.Id) + 1 : 1;

        _context.ActivityLogs.Add(TheEntry);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, typeof(AddLogModel).ToString(), BIRLEventId.DbUpdateException, ex, ex.StackTrace);

            return Page();
        }


        return LocalRedirect("~/");
    }

    public LocalRedirectResult OnPostCancel()
    {
        return LocalRedirect("~/");
    }

}
