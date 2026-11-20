using Microsoft.Data.SqlClient;

namespace BIRL.Pages.Authors;

public class AddModel : BaseAuthorsPageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<AddModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }
    public void OnGet()
    {
        Author.OwnerId = ConfigOwner;

        _logger.LogInformation("AddAuthor opened");
    }
    public async Task<IActionResult> OnPostSave()
    {

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Author.AuthorName = Author.AuthorName.CleanQuotes();

        var AuthorIds = _context.Authors.AsNoTracking().Where(a => a.OwnerId.Equals(Author.OwnerId)).Select(a => a.AuthorId).ToList();
        Author.AuthorId = AuthorIds.Count != 0 ? AuthorIds.Max() + 1 : 1;

        try
        {
            //See if an author with this name already exists to preclude exception

            var existingAuthor = await _context.Authors.AsNoTracking()
                .Where(a => a.AuthorName == Author.AuthorName && a.OwnerId == Author.OwnerId).FirstOrDefaultAsync();

            if (existingAuthor is not null)
            {
                ModelState.AddModelError("Author.AuthorName", "Author already exists");
                return Page();
            }

            await _context.Authors.AddAsync(Author);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                ShowError(exInner.Message, exInner.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", exInner.InnerException?.Message);
            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Author, DataActions.Added, Author.AuthorId, Author.OwnerId, Author.AuthorName));

    }
}
