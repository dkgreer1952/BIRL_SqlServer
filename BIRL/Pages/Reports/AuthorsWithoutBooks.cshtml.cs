using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Reports
{
    public class AuthorsWithoutBooksModel : BasePageModel
    {
        public AuthorsWithoutBooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        public List<BirlAuthorsWithoutBooks> Items;
        public async Task<IActionResult> OnGetAsync()
        {
            IQueryable<BirlAuthorsWithoutBooks> qryItems = from i in _context.BirlAuthorsWithoutBooks
                           orderby i.Author
                           select i;

            if (!DataOwner.Equals("All"))
            {
                qryItems = qryItems.Where(o => o.OwnerId.Equals(DataOwner));
            }

            Items = await qryItems.AsNoTracking().ToListAsync();

            return Page();
        }
    }
}
