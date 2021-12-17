using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Genres;

public class IndexModel : BasePageModel
{
    public int NumGenres;
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    public IList<Models.Genres> genres;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<Models.Genres> qryGenres = from g in _context.Genres
                                              orderby g.Genre, g.OwnerId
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
