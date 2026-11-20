using Microsoft.Data.SqlClient;

namespace BIRL.Pages.Genres;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<AddModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    [BindProperty(SupportsGet = true)]
    public Genre genre { get; set; }
    public void OnGet()
    {
        _logger.LogInformation("AddGenre opened");

        genre.OwnerId = ConfigOwner;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var GenreIds = _context.Genres.AsNoTracking().Where(g => g.OwnerId.Equals(genre.OwnerId)).Select(g => g.GenreId).ToList();

        genre.GenreId = GenreIds.Count != 0 ? GenreIds.Max() + 1 : 1;

        try
        {
            await _context.Genres.AddAsync(genre);

            await _context.SaveChangesAsync();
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

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message + " Details: {details}", ex.InnerException?.Message);

            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();
        }

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Genre, DataActions.Added, genre.GenreId, genre.OwnerId, genre.GenreName));
    }

}

