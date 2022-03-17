using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;
public class AuthorsWithoutBookItem
{
    public int Authorid { get; set; }
    public string Authorname { get; set; }
    public DateTime? Moddate { get; set; }
    public string Ownerid { get; set; }
}

public class AuthorsWithoutBooksModel : BasePageModel
{
    public AuthorsWithoutBooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    public List<AuthorsWithoutBookItem> Items;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<AuthorsWithoutBookItem> qryItems = from i in _context.Authors
                                                      .Include(a => a.BooksAuthorsLinks)
                                                      .Where(a => a.BooksAuthorsLinks.Count == 0)
                                                      orderby i.AuthorName
                                                      select new AuthorsWithoutBookItem
                                                      {
                                                          Authorid = i.AuthorId,
                                                          Authorname = i.AuthorName,
                                                          Moddate = i.Moddate,
                                                          Ownerid = i.OwnerId
                                                      };

        if (!DataOwner.Equals("All"))
        {
            qryItems = qryItems.Where(o => o.Ownerid.Equals(DataOwner));
        }

        Items = await qryItems.AsNoTracking().ToListAsync();

        return Page();
    }
}
