using System.Collections.Generic;
using System.Data;
using System.Text.RegularExpressions;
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

    [BindProperty(SupportsGet = true)]
    public bool chkRefs { get; set; }

    public Author[] authors;

    public async Task<IActionResult> OnPost()
    {
        return await OnGetAsync();
    }

    public async Task<IActionResult> OnPostSearch()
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

        List<Author> AuthorList;


        if (chkRefs)
        {
            /*
            * Cannot use regular expressions within a server-side LINQ query,
            * so fetch all records having a Description first and convert to a List,
            * then filter the List using a regular expression.
            */
            Regex search = new(@"\[(\d)+\]|\[[a-z]\]|\[citation needed\]");

            AuthorList = (await qryAuthors.AsNoTracking().Where(a => a.Description != null).ToListAsync())
                .FindAll(a => search.Matches(a.Description).Count > 0);

            //AuthorList = AuthorList.FindAll(a => search.Matches(a.Description).Count > 0);

            NumAuthors = AuthorList.Count;
        }
        else if (chkAll)
        {
            AuthorList = await qryAuthors.AsNoTracking().ToListAsync();
        }
        else
        {
            AuthorList = await qryAuthors.AsNoTracking().Take(_settings.AuthorsFetchSize).ToListAsync();
        }

        authors = AuthorList.ToArray();

        return Page();
    }
}
