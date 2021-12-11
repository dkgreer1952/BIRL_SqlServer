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
    public class DuplicateTitlesModel : BasePageModel
    {
        public List<BirlDuplicateTitles> Items;
        public DuplicateTitlesModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }
        public async Task<IActionResult> OnGetAsync()
        {
            IQueryable<BirlDuplicateTitles> qryItems = from i in _context.BirlDuplicateTitles
                           orderby i.Title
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
