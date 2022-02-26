using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;

public class AuthorsWithReferencesModel : BasePageModel
{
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

    public List<Models.Author> Authors { get; set; }

    public int NumAuthors;

    public AuthorsWithReferencesModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        AuthorIDSort = ColSort.AuthorID_Desc_Sort;
        AuthorSort = ColSort.Author_Asc_Sort;
        BornSort = ColSort.Born_Asc_Sort;
        DiedSort = ColSort.Died_Asc_Sort;
    }
    public async Task<IActionResult> OnGetAsync()
    {
        /*
         * Cannot use regular expressions within a server-side LINQ query,
         * so fetch all records having a Description first and convert to a List,
         * then filter the List using a regular expression.
         */
        Regex search = new(@"\[(\d)+\]|\[[a-z]\]|\[citation needed\]");

        IQueryable<Models.Author> qryAuthors = from a in _context.Authors
                                                where a.OwnerId.Equals(ConfigOwner) && a.Description != null
                                                orderby a.AuthorName
                                                select a;

        if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            AuthorIDSort = sortOrder == ColSort.AuthorID_Desc_Sort ? ColSort.AuthorID_Asc_Sort : ColSort.AuthorID_Desc_Sort;
            AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
            BornSort = sortOrder == ColSort.Born_Asc_Sort ? ColSort.Born_Desc_Sort : ColSort.Born_Asc_Sort;
            DiedSort = sortOrder == ColSort.Died_Asc_Sort ? ColSort.Died_Desc_Sort : ColSort.Died_Asc_Sort;

            switch (sortOrder)
            {
                case ColSort.AuthorID_Asc_Sort:
                    qryAuthors = qryAuthors.OrderBy(i => i.AuthorId);
                    break;
                case ColSort.AuthorID_Desc_Sort:
                    qryAuthors = qryAuthors.OrderByDescending(i => i.AuthorId);
                    break;
                case ColSort.Author_Asc_Sort:
                    qryAuthors = qryAuthors.OrderBy(a => a.AuthorName.ToLower());
                    break;
                case ColSort.Author_Desc_Sort:
                    qryAuthors = qryAuthors.OrderByDescending(a => a.AuthorName.ToLower());
                    break;
                case ColSort.Born_Asc_Sort:
                    qryAuthors = qryAuthors.OrderBy(b => b.Born);
                    break;
                case ColSort.Born_Desc_Sort:
                    qryAuthors = qryAuthors.OrderByDescending(b => b.Born);
                    break;
                case ColSort.Died_Asc_Sort:
                    qryAuthors = qryAuthors.OrderBy(d => d.Died);
                    break;
                case ColSort.Died_Desc_Sort:
                    qryAuthors = qryAuthors.OrderByDescending(d => d.Died);
                    break;
                default: break;

            }

        }

        var AuthorList = await qryAuthors.AsNoTracking().ToListAsync();

        Authors = AuthorList.FindAll(a => search.Matches(a.Description).Count > 0);

        NumAuthors = Authors.Count;

        return Page();

    }
}
