namespace BIRL.Pages;

public class EditLogModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditLogModel> logger)
    : BasePageModel(context, configuration, authorizationService, logger)
{
    [BindProperty]
    public ActivityLog TheEntry { get; set; }

    public async Task<IActionResult> OnGetAsync(int Id)
    {
        if (!(User.IsInRole(Constants.AdministratorsRole) || User.IsInRole(Constants.ManagersRole)))
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        if ((TheEntry = await _context.ActivityLogs.FindAsync(Id)) is null)
        {
            ShowError($"Entry with id: {Id} was not found!");
            return Page();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        TheEntry.Moddate = DateTime.Now;

        try
        {
            _context.Attach(TheEntry).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!await EntryExists())
            {
                ShowError($"Entry  with id: {TheEntry.Id} was deleted by another process.", ex.Message);
                return Page();
            }
            else
            {
                throw;
            }
        }
        catch (DbUpdateException ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);

            return Page();
        }

        return LocalRedirect("~/");
    }

    public LocalRedirectResult OnPostCancel()
    {
        return LocalRedirect("~/");
    }

    public async Task<IActionResult> OnPostDeleteAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            _context.Remove(TheEntry);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            if (!await EntryExists())
            {
                ShowError($"Entry  with id: {TheEntry.Id} was deleted by another process.", ex.Message);
                return Page();
            }
            else
            {
                throw;
            }
        }
        catch (DbUpdateException ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);

            return Page();
        }

        return LocalRedirect("~/");

    }

    private async Task<bool> EntryExists()
    {
        return await _context.ActivityLogs.AnyAsync(l => l.Id.Equals(TheEntry.Id));
    }

}
