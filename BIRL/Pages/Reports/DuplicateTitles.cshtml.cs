using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;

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
