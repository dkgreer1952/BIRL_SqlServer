using BIRL.Logger;
using Microsoft.Data.SqlClient;

namespace BIRL.Pages.Genres;

public class AddModel : BasePageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService) { }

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

        var theGenres = _context.Genres.Where(g => g.OwnerId.Equals(genre.OwnerId));

        genre.GenreId = theGenres.Any() ? theGenres.Max(g => g.GenreId) + 1 : 1;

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
                    ReportError(exInner.Message, typeof(AddModel).ToString(), BIRLEventId.DbUpdateException,
                       exInner, exInner.StackTrace);
                }
            }
            else
            {
                ReportError(ex.Message, typeof(AddModel).ToString(), BIRLEventId.DbUpdateException,
                   ex, ex.StackTrace);
            }

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Genre, Action = DataActions.Added, Id = genre.GenreId, Owner = genre.OwnerId, Message = genre.GenreName });
    }

}

