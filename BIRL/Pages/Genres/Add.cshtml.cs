namespace BIRL.Pages.Genres;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }

    [BindProperty(SupportsGet = true)]
    public Genre genre { get; set; }
    public void OnGet()
    {
        genre.OwnerId = ConfigOwner;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var qryGenres = from g in _context.Genres
                        where g.GenreName.Equals(genre.GenreName) && g.OwnerId.Equals(genre.OwnerId)
                        select g;

        if (await qryGenres.AnyAsync())
        {
            ModelState.AddModelError("genre.GenreName", "Genre already exists");
            SetDirty();

            return Page();
        }

        var theGenres = _context.Genres.Where(g => g.OwnerId.Equals(genre.OwnerId));

        genre.GenreId = theGenres.Any() ? theGenres.Max(g => g.GenreId) + 1 : 1;

        try
        {
            await _context.Genres.AddAsync(genre);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Genre, Action = DataActions.Added });
    }

}

