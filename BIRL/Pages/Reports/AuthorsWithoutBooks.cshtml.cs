using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;

public class AuthorsWithoutBooksModel : BasePageModel
{
    public AuthorsWithoutBooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    public List<BirlAuthorsWithoutBook> Items;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BirlAuthorsWithoutBook> qryItems = from i in _context.BirlAuthorsWithoutBooks
                                                       orderby i.AuthorName
                                                       select i;

        if (!DataOwner.Equals("All"))
        {
            qryItems = qryItems.Where(o => o.OwnerId.Equals(DataOwner));
        }

        Items = await qryItems.AsNoTracking().ToListAsync();

        return Page();
    }
}
