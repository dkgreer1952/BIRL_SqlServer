using System.Threading.Tasks;

namespace BIRL.Pages.Genres;

public class DeleteModel : BasePageModel
{
    public DeleteModel(Models.BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    [BindProperty(SupportsGet = true)]
    public Models.Genre genre { get; set; }
    public async Task<IActionResult> OnGetAsync(int Genreid, string OwnerId)
    {
        if (Genreid == 0 || string.IsNullOrEmpty(OwnerId))
        {
            ReportError("No genreid or OwnerId name passed");
            return Page();
        }

        genre = await _context.Genres.FindAsync(Genreid, OwnerId);

        if (genre == null)
        {
            ReportError($"Genre with id: {Genreid} was deleted by another process.");
            return Page();
        }

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                        User, genre,
                                        BIRLOperations.Delete);
        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        string genreName = genre.GenreName;

        if (string.IsNullOrEmpty(genreName) || string.IsNullOrEmpty(genre.OwnerId))
        {
            ReportError("No genre name or OwnerId passed");
            return Page();
        }

        genre = await _context.Genres.FindAsync(genre.GenreId, genre.OwnerId);

        if (genre != null)
        {
            _context.Genres.Remove(genre);
            await _context.SaveChangesAsync();
        }
        else
        {
            ReportError($"Genre: {genreName} was deleted by another process.");
            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Genre", Action = "Deleted" });
    }

}

