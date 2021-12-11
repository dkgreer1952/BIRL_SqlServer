using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Genres
{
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
}
