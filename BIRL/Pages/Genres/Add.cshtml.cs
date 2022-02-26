using System.Threading.Tasks;

namespace BIRL.Pages.Genres;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public Models.Genre genre { get; set; }
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        genre.OwnerId = ConfigOwner;

        var qryGenres = from g in _context.Genres
                        where g.GenreName.Equals(genre.GenreName) && g.OwnerId.Equals(genre.OwnerId)
                        select g;

        if (qryGenres.Any())
        {
            ModelState.AddModelError("genre.GenreName", "Genre already exists");
            SetDirty();

            return Page();
        }

        try
        {
            _context.Genres.Add(genre);

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Genre", Action = "Added" });
    }

}

