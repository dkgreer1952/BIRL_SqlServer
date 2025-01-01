using BIRL.Logger;

namespace BIRL.Pages;

public class EditLogModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
    : BasePageModel(context, configuration, authorizationService)
{
    [BindProperty]
    public ActivityLog TheEntry { get; set; }

    public async Task<IActionResult> OnGetAsync(int Id)
    {
        if (!(User.IsInRole(Constants.AdministratorsRole) || User.IsInRole(Constants.ManagersRole)))
        {
            return Forbid();
        }

        if ((TheEntry = await _context.ActivityLogs.FindAsync(Id)) is null)
        {
            ReportError($"Entry with id: {Id} was not found!");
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
                ReportError($"Entry  with id: {TheEntry.Id} was deleted by another process.", typeof(EditLogModel).ToString(),
                   BIRLEventId.DbUpdateConcurrencyException, ex, ex.Message);
                return Page();
            }
            else
            {
                throw;
            }
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, typeof(EditLogModel).ToString(), BIRLEventId.DbUpdateException,
              ex, ex.StackTrace);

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
                ReportError($"Entry  with id: {TheEntry.Id} was deleted by another process.", ex.Message);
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

        return LocalRedirect("~/");

    }

    private async Task<bool> EntryExists()
    {
        return await _context.ActivityLogs.AnyAsync(l => l.Id.Equals(TheEntry.Id));
    }

}
