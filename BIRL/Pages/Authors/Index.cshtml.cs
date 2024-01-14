using BIRL.Pages.Reports;
using System.Data;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Authors;

public class AuthorItem
{
    private readonly int _truncLength = 400;
    private string _description;
    public int AuthorId { get; set; }
    public string AuthorName { get; set; }
    public string Born { get; set; }
    public string Died { get; set; }
    public string Description
    {
        get => _description is null || _description.Length < _truncLength ? _description : _description + '…';

        set => _description = value is null || value.Length <= _truncLength ? value : value[.._truncLength];
    }
    public string Ownerid { get; set; }
    public int NumBooks { get; set; }
}

public partial class AuthorsModel : BasePageModel
{
    public AuthorsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }
    static public class SearchCol
    {
        public const string AuthorID = "AuthorID";
        public const string AuthorName = "AuthorName";
        public const string Born = "Born";
        public const string Died = "Died";
        public const string Description = "Description";
    }

    #region Properties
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
        public const string NumBooks_Asc_Sort = "NumBooks_Asc_Sort";
        public const string NumBooks_Desc_Sort = "NumBooks_Desc_Sort";
    }
    public int NumAuthors { get; set; }
    public string AuthorIDSort { get; set; } = ColSort.AuthorID_Desc_Sort;
    public string AuthorSort { get; set; } = ColSort.Author_Asc_Sort;
    public string BornSort { get; set; } = ColSort.Born_Asc_Sort;
    public string DiedSort { get; set; } = ColSort.Died_Asc_Sort;
    public string NumBooksSort { get; set; } = ColSort.NumBooks_Desc_Sort;


    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SearchIn { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool FetchAll { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkRefs { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkNoDescription { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? MinBooks { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? MaxBooks { get; set; }

    public AuthorItem[] authors;

    [GeneratedRegex(
    @"(\[(\d)+\]|\[[a-z]\]|\[\s*\bcitation\s+\bneeded\b\s*\])         # Find all references
        (?=(?:[^""]*""[^""]*"")*[^""]*\Z)               # that are NOT inside quoted strings
        |                                               # or:
        [`‘’“”]                                         # descriptions containing unicode apostrophes or quotes
        ",
        RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace, "en-US"
    )]
    private static partial Regex RegexReferences();
    #endregion
    public async Task<IActionResult> OnGetAsync()
    {
        char[] separators = [',', '|', ';'];

        //Define default query
        IQueryable<AuthorItem> qryAuthors = from a in _context.Authors.AsNoTracking()
                                            orderby a.Moddate descending
                                            select new AuthorItem
                                            {
                                                AuthorId = a.AuthorId,
                                                AuthorName = a.AuthorName,
                                                Born = a.Born,
                                                Died = a.Died,
                                                Description = a.Description,
                                                Ownerid = a.OwnerId,
                                                NumBooks = a.BooksAuthorsLinks.Count
                                            };

        if (!DataOwner.Equals("All"))
        {
            qryAuthors = qryAuthors.Where(a => a.Ownerid.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(Search))
        {
            if (string.IsNullOrEmpty(SearchIn))
            {
                qryAuthors = qryAuthors.Where(a => a.AuthorName.Contains(Search));
            }
            else if (SearchIn == SearchCol.AuthorID)
            {
                string[] arIds = Search.Split(separators, StringSplitOptions.TrimEntries);

                //Build the list of ids
                List<int> lstIds = [];

                foreach (string id in arIds)
                {
                    if (int.TryParse(id, out int AuthorID))
                    {
                        lstIds.Add(AuthorID);
                    }
                }

                if (lstIds.Count > 0)
                {
                    qryAuthors = qryAuthors.Where(a => lstIds.Contains(a.AuthorId));
                }

            }
            else if (SearchIn == SearchCol.AuthorName)
            {
                qryAuthors = qryAuthors.Where(a => a.AuthorName.Contains(Search));
            }
            else if (SearchIn == SearchCol.Born)
            {
                //See if this is a range
                string[] arDates = Search.Split('-', StringSplitOptions.TrimEntries);
                if (arDates.Length > 1)
                {
                    qryAuthors = qryAuthors.Where(a => a.Born.CompareTo(arDates[0]) >= 0 && a.Born.CompareTo(arDates[1]) <= 0);
                }
                else
                {
                    qryAuthors = qryAuthors.Where(a => a.Born == Search);
                }
            }
            else if (SearchIn == SearchCol.Died)
            {
                //See if this is a range
                string[] arDates = Search.Split('-', StringSplitOptions.TrimEntries);
                if (arDates.Length > 1)
                {
                    qryAuthors = qryAuthors.Where(a => a.Died.CompareTo(arDates[0]) >= 0 && a.Died.CompareTo(arDates[1]) <= 0);
                }
                else
                {
                    qryAuthors = qryAuthors.Where(a => a.Died == Search);
                }
            }
            else if (SearchIn == SearchCol.Description)
            {
                qryAuthors = qryAuthors.Where(a => a.Description.Contains(Search));
            }
        }

        if (MinBooks.HasValue)
        {
            qryAuthors = qryAuthors.Where(a => a.NumBooks >= MinBooks);
        }

        if (MaxBooks.HasValue)
        {
            qryAuthors = qryAuthors.Where(a => a.NumBooks <= MaxBooks);
        }

        if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            AuthorIDSort = sortOrder == ColSort.AuthorID_Desc_Sort ? ColSort.AuthorID_Asc_Sort : ColSort.AuthorID_Desc_Sort;
            AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
            BornSort = sortOrder == ColSort.Born_Asc_Sort ? ColSort.Born_Desc_Sort : ColSort.Born_Asc_Sort;
            DiedSort = sortOrder == ColSort.Died_Asc_Sort ? ColSort.Died_Desc_Sort : ColSort.Died_Asc_Sort;
            NumBooksSort = sortOrder == ColSort.NumBooks_Desc_Sort ? ColSort.NumBooks_Asc_Sort : ColSort.NumBooks_Desc_Sort;

            qryAuthors = sortOrder switch
            {
                ColSort.AuthorID_Asc_Sort => qryAuthors.OrderBy(i => i.AuthorId),
                ColSort.AuthorID_Desc_Sort => qryAuthors.OrderByDescending(i => i.AuthorId),
                ColSort.Author_Asc_Sort => qryAuthors.OrderBy(a => a.AuthorName),
                ColSort.Author_Desc_Sort => qryAuthors.OrderByDescending(a => a.AuthorName),
                ColSort.Born_Asc_Sort => qryAuthors.OrderBy(b => b.Born).ThenBy(a => a.AuthorName),
                ColSort.Born_Desc_Sort => qryAuthors.OrderByDescending(b => b.Born).ThenBy(a => a.AuthorName),
                ColSort.Died_Asc_Sort => qryAuthors.OrderBy(d => d.Died).ThenBy(a => a.AuthorName),
                ColSort.Died_Desc_Sort => qryAuthors.OrderByDescending(d => d.Died).ThenBy(a => a.AuthorName),
                ColSort.NumBooks_Asc_Sort => qryAuthors.OrderBy(d => d.NumBooks).ThenBy(a => a.AuthorName),
                ColSort.NumBooks_Desc_Sort => qryAuthors.OrderByDescending(d => d.NumBooks).ThenBy(a => a.AuthorName),
                _ => null //Invalid sortOrder parameter
            };
        }

        if (qryAuthors is null)
        {
            return NotFound();
        }

        List<AuthorItem> AuthorList;


        if (chkRefs)
        {
            /*
            * Cannot use regular expressions within a server-side LINQ query,
            * so fetch all records having a Description first and convert to a List,
            * then filter the List using a regular expression.
            */

            AuthorList = (await qryAuthors.Where(a => a.Description != null).ToListAsync())
                .FindAll(a => RegexReferences().Matches(a.Description).Count > 0);
        }
        else if (FetchAll)
        {
            if (chkNoDescription)
            {
                qryAuthors = qryAuthors.Where(a => a.Description == null);
            }

            AuthorList = await qryAuthors.ToListAsync();
        }
        else
        {
            var optionsValues = new OptionsValues(_context, DataOwner);

            int? MaxAuthors = optionsValues.MaxAuthors;

            if (MaxAuthors != null)
            {
                AuthorList = await qryAuthors.Take(MaxAuthors.Value).ToListAsync();
            }
            else
            {
                AuthorList = await qryAuthors.ToListAsync();
            }

        }

        authors = [.. AuthorList];

        NumAuthors = authors.Length;

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        FetchAll = true;
        return await OnGetAsync();
    }
    public async Task<IActionResult> OnPostExportAsync()
    {
        //Build and return an Excel spreadsheet

        if (DataOwner.Equals("All"))
        {
            ReportError("Select a specific user before exporting.");
            return Page();
        }
        else
        {
            FetchAll = true;

            await OnGetAsync();

            string header = "Authors";

            return File(Export.ExportExcel(authors, header, User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                $"{header}.xlsx");

        }
    }

}
