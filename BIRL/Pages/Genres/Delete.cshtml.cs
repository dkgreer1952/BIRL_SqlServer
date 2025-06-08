namespace BIRL.Pages.Genres;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<DeleteModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    [BindProperty(SupportsGet = true)]
    public Genre genre { get; set; }
    public async Task<IActionResult> OnGetAsync(int Genreid, string OwnerId)
    {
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
                                        BIRLOperations.Delete);
        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {

        try
        {
            genre = await _context.Genres.FindAsync(genre.GenreId, genre.OwnerId);

            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException exConcurrency)
        {
            ShowError($"Genre with Id: {genre.GenreId} already deleted", exConcurrency.Message);
            _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, exConcurrency, exConcurrency.Message + " Details: {details}", exConcurrency.InnerException?.Message);
            return Page();
        }
        catch (DbUpdateException ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new  BCMessage { Item = DataItems.Genre, Action = DataActions.Deleted, Id = genre.GenreId, Owner = genre.OwnerId, Message = genre.GenreName });
    }

}

