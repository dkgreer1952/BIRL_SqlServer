using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;

public class DuplicateISBNsModel : BasePageModel
{
    public List<BirlDuplicateIsbnReport> Items;
    public DuplicateISBNsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BirlDuplicateIsbnReport> qryItems = from i in _context.BirlDuplicateIsbnReports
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
