using Microsoft.Data.SqlClient;

namespace BIRL.Pages.Genres;

public class EditModel : BasePageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    [BindProperty(SupportsGet = true)]
    public Genre genre { get; set; }
    public async Task<IActionResult> OnGetAsync(int Genreid, string OwnerId)
    {
        _logger.LogInformation("Edit Genre id={id}, owner={owner}", Genreid, OwnerId);

        if (Genreid == 0 || string.IsNullOrEmpty(OwnerId))
        {
            ShowError("No genreid or OwnerId name passed");
            return Page();
        }

        if ((genre = await _context.Genres.FindAsync(Genreid, OwnerId)) is null)
        {
            ShowError($"Genre with id: {Genreid} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                                        User, genre,
                                        BIRLOperations.Update);
        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        //Check the record in the database to make sure it hasn't been updated since this form was loaded
        if (_context.Genres.AsNoTracking().Where(g => g.GenreId == genre.GenreId && g.OwnerId == genre.OwnerId).FirstOrDefault()
            is Genre currentGenre && (currentGenre.Moddate - genre.Moddate).TotalSeconds > 1)
        {
            ShowError("This record has been updated since this form was loaded. Cancel this form and re-edit.");
            return Page();
        }

        genre.Moddate = DateTime.Now;

        try
        {
            _context.Attach(genre).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException ex)
        {
            ShowError($"Genre with id: {genre.GenreId} was deleted by another process.", ex.InnerException?.Message);
            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                if (exInner.Number == 2627)
                {
                    ModelState.AddModelError("genre.GenreName", "Genre already exists");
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

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Genre, Action = DataActions.Updated, Id = genre.GenreId, Owner = genre.OwnerId, Message = genre.GenreName });
    }
}
