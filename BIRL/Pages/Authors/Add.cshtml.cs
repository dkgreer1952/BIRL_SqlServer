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

        Author.AuthorName = StringOps.Process(Author.AuthorName);

        var theAuthors = _context.Authors.Where(a => a.OwnerId.Equals(Author.OwnerId));
        Author.AuthorId = theAuthors.Any() ? theAuthors.Max(a => a.AuthorId) + 1 : 1;

        try
        {

            await _context.Authors.AddAsync(Author);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                if (exInner.Number == 2627)
                {
                    ModelState.AddModelError("Author.AuthorName", "Author already exists");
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

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Author, DataActions.Added, Author.AuthorId, Author.OwnerId, Author.AuthorName));

    }
}
