using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Genres;

public class IndexModel : BasePageModel
{
    public int NumGenres;
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    public IList<Models.Genre> genres;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<Models.Genre> qryGenres = from g in _context.Genres
                                              orderby g.GenreName, g.OwnerId
                                              select g;

        if (!DataOwner.Equals("All"))
        {
            qryGenres = qryGenres.Where(g => g.OwnerId.Equals(DataOwner));
        }
        else
        {
            qryGenres = qryGenres.Where(g => !g.OwnerId.Equals("TEMPLATE"));
        }

        genres = await qryGenres.AsNoTracking().ToListAsync();

        NumGenres = genres.Count;

        return Page();
    }
}
