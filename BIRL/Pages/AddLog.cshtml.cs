namespace BIRL.Pages;
public class AddLogModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AddLogModel> logger)
    : BasePageModel(context, configuration, authorizationService, logger)
{
    [BindProperty(SupportsGet = true)]
    public ActivityLog TheEntry { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!(User.IsInRole(Constants.AdministratorsRole) || User.IsInRole(Constants.ManagersRole)))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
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
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();
        }


        return LocalRedirect("~/");
    }

    public LocalRedirectResult OnPostCancel()
    {
        return LocalRedirect("~/");
    }

}
