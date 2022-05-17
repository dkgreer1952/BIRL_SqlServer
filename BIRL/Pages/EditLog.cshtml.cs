using System.Threading.Tasks;

namespace BIRL.Pages;

public class EditLogModel : BasePageModel
{
    public EditLogModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    { }

    [BindProperty(SupportsGet = true)]
    public ActivityLog TheEntry { get; set; }

    public async Task<IActionResult> OnGetAsync(int Id)
    {
        if (!(User.IsInRole(Constants.AdministratorsRole) || User.IsInRole(Constants.ManagersRole)))
        {
            return Forbid();
        }

        TheEntry = await _context.ActivityLogs.FindAsync(Id);

        if(TheEntry == null)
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

        try
        {
            _context.Attach(TheEntry).State = EntityState.Modified;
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

        return RedirectToPage("/Index");
    }

    public RedirectToPageResult OnPostCancel()
    {
        return RedirectToPage("/Index");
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

        return RedirectToPage("/Index");

    }

    private async Task<bool> EntryExists()
    {
        return await _context.ActivityLogs.AnyAsync(l => l.Id.Equals(TheEntry.Id));
    }

}
