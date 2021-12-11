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
    public class DuplicateISBNsModel : BasePageModel
    {
        public List<BirlDuplicateIsbnReport> Items;
        public DuplicateISBNsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }
        public async Task<IActionResult> OnGetAsync()
        {
            IQueryable<BirlDuplicateIsbnReport> qryItems = from i in _context.BirlDuplicateIsbnReport
                           orderby i.Isbn, i.BookId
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
