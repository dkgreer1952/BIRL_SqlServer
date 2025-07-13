using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;

namespace BIRL.Pages.Booklists;

public class AddModel : BooklistBasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AddModel> logger)
        : base(context, configuration, authorizationService, logger) { }
    public IActionResult OnGet()
    {
        _logger.LogInformation("AddBooklist opened");

        booklist.OwnerId = ConfigOwner;

        var qryStatus = from l in _context.Lists
                        where l.OwnerId == ConfigOwner
                        && l.Status != null
                        && !YesOrNo.Contains(l.Status)
                        select l.Status;

        List<string> list = [.. qryStatus.AsNoTracking().Distinct()];

        if (list.Count > 0)
        {
            statusList = new SelectList(list);
        }

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var theLists = _context.Lists.Where(l => l.OwnerId.Equals(booklist.OwnerId));

        booklist.ListId = theLists.Any() ? theLists.Max(l => l.ListId) + 1 : 1;

        try
        {
            await _context.Lists.AddAsync(booklist);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                if (exInner.Number == 2627)
                {
                    ModelState.AddModelError("booklist.Listname", "Booklist name already exists");
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);

            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new BCMessage { Item = DataItems.Booklist, Action = DataActions.Added, Id = booklist.ListId, Owner = booklist.OwnerId, Message = booklist.ListName });
    }

}

