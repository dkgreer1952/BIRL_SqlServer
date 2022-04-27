using System.Data;
using System.Threading.Tasks;

namespace BIRL.Pages.Authors;

public class AuthorsModel : BasePageModel
{
    public AuthorsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        AuthorIDSort = ColSort.AuthorID_Desc_Sort;
        AuthorSort = ColSort.Author_Asc_Sort;
        BornSort = ColSort.Born_Asc_Sort;
        DiedSort = ColSort.Died_Asc_Sort;
    }
    public int NumAuthors { get; set; }

    static public class ColSort
    {
        public const string AuthorID_Asc_Sort = "AuthorID_Asc_Sort";
        public const string AuthorID_Desc_Sort = "AuthorID_Desc_Sort";
        public const string Author_Asc_Sort = "Author_Asc_Sort";
        public const string Author_Desc_Sort = "Author_Desc_Sort";
        public const string Born_Asc_Sort = "Born_Asc_Sort";
        public const string Born_Desc_Sort = "Born_Desc_Sort";
        public const string Died_Asc_Sort = "Died_Asc_Sort";
        public const string Died_Desc_Sort = "Died_Desc_Sort";
    }
    public string AuthorIDSort { get; set; }
    public string AuthorSort { get; set; }
    public string BornSort { get; set; }
    public string DiedSort { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkAll { get; set; }

    public Author[] authors;

    public async Task<IActionResult> OnPost()
    {
        return await OnGetAsync();
    }

    public async Task<IActionResult> OnGetAsync()
    {
        //Define default query
        IQueryable<Author> qryAuthors = from a in _context.Authors
                                                orderby a.Moddate descending
                                                select a;

        if (!DataOwner.Equals("All"))
        {
            qryAuthors = qryAuthors.Where(a => a.OwnerId.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(Search))
        {
            qryAuthors = qryAuthors.Where(s => s.AuthorName.ToLower().Contains(Search.ToLower()));
        }

        NumAuthors = qryAuthors.Count();

        if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            AuthorIDSort = sortOrder == ColSort.AuthorID_Desc_Sort ? ColSort.AuthorID_Asc_Sort : ColSort.AuthorID_Desc_Sort;
            AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
            BornSort = sortOrder == ColSort.Born_Asc_Sort ? ColSort.Born_Desc_Sort : ColSort.Born_Asc_Sort;
            DiedSort = sortOrder == ColSort.Died_Asc_Sort ? ColSort.Died_Desc_Sort : ColSort.Died_Asc_Sort;

            qryAuthors = sortOrder switch
            {
                ColSort.AuthorID_Asc_Sort => qryAuthors.OrderBy(i => i.AuthorId),
                ColSort.AuthorID_Desc_Sort => qryAuthors.OrderByDescending(i => i.AuthorId),
                ColSort.Author_Asc_Sort => qryAuthors.OrderBy(a => a.AuthorName.ToLower()),
                ColSort.Author_Desc_Sort => qryAuthors.OrderByDescending(a => a.AuthorName.ToLower()),
                ColSort.Born_Asc_Sort => qryAuthors.OrderBy(b => b.Born),
                ColSort.Born_Desc_Sort => qryAuthors.OrderByDescending(b => b.Born),
                ColSort.Died_Asc_Sort => qryAuthors.OrderBy(d => d.Died),
                ColSort.Died_Desc_Sort => qryAuthors.OrderByDescending(d => d.Died),
                _ => null //Invalid sortOrder parameter
            };
        }

        if (qryAuthors is null)
        {
            return NotFound();
        }

        if (chkAll)
        {
            authors = await qryAuthors.AsNoTracking().ToArrayAsync();
        }
        else
        {
            authors = await qryAuthors.AsNoTracking().Take(_settings.AuthorsFetchSize).ToArrayAsync();
        }

        return Page();
    }
}
