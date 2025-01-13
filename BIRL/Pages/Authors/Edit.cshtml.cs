using Microsoft.Data.SqlClient;

namespace BIRL.Pages.Authors;

public class EditModel : BaseAuthorsPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger)
        : base(context, configuration, authorizationService, logger) { }
    public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
    {
        _logger.LogInformation("Edit Author id={id}, owner={owner}", AuthorId, OwnerId);

        if ((Author = await _context.Authors.FindAsync(AuthorId, OwnerId)) is null)
        {
            ShowError($"Author with id: {AuthorId} was not found!");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, Author,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        NumBooks = _context.BooksAuthorsLinks.AsNoTracking().Where(l => l.OwnerId == Author.OwnerId && l.AuthorId == Author.AuthorId).Count();

        return Page();
    }
    public async Task<IActionResult> OnPostSave()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        //Check the record in the database to make sure it hasn't been updated since this form was loaded
        if (_context.Authors.AsNoTracking()
            .Where(a => a.AuthorId == Author.AuthorId && a.OwnerId == Author.OwnerId).FirstOrDefault()
            is Author currentAuthor && (currentAuthor.Moddate - Author.Moddate).TotalSeconds > 1)
        {
            ShowError("This record has been updated since this form was loaded. Cancel this form and re-edit.");
            return Page();
        }

        Author.AuthorName = StringOps.Process(Author.AuthorName);
        Author.Moddate = DateTime.Now;

        try
        {
            _context.Attach(Author).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            ShowError($"Author with id: {Author.AuthorId} was deleted by another process.");
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            return Page();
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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Author, Action = DataActions.Updated, Id = Author.AuthorId, Owner = Author.OwnerId, Message = Author.AuthorName });

    }
}

