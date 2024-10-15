using BIRL.Pages.Reports;
using System.Data;
using System.Text.Json;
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
    public AuthorsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }
    static public class SearchCol
    {
        public const string AuthorID = "ID";
        public const string AuthorName = "Name";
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
    public AuthorItem author { get; set; }


    [GeneratedRegex(
    @"(\[(\d)+\]|\[[a-z]\]|\[\s*\bcitation\s+\bneeded\b\s*\]|\[\s*\bcircular\s+\breference\b\s*\])         # Find all references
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

        //Filtering

        if (!DataOwner.Equals("All"))
        {
            qryAuthors = qryAuthors.Where(a => a.Ownerid.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(Search))
        {
            IQueryable<AuthorItem> qryIds()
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

                return lstIds.Count > 0 ? qryAuthors.Where(a => lstIds.Contains(a.AuthorId)) : qryAuthors;
            }

            IQueryable<AuthorItem> qryBorn()
            {
                //See if this is a range
                string[] arDates = Search.Split('-', StringSplitOptions.TrimEntries);

                return arDates.Length > 1 ?
                    qryAuthors.Where(a => a.Born.CompareTo(arDates[0]) >= 0 && a.Born.CompareTo(arDates[1]) <= 0) :
                    qryAuthors.Where(a => a.Born == Search);
            }

            IQueryable<AuthorItem> qryDied()
            {
                //See if this is a range
                string[] arDates = Search.Split('-', StringSplitOptions.TrimEntries);

                return arDates.Length > 1 ?
                    qryAuthors.Where(a => a.Died.CompareTo(arDates[0]) >= 0 && a.Died.CompareTo(arDates[1]) <= 0) :
                    qryAuthors.Where(a => a.Died == Search);
            }

            qryAuthors = SearchIn switch
            {
                SearchCol.AuthorID => qryIds(),
                SearchCol.AuthorName => qryAuthors.Where(a => a.AuthorName.Contains(Search)),
                SearchCol.Born => qryBorn(),
                SearchCol.Died => qryDied(),
                SearchCol.Description => qryAuthors.Where(a => a.Description.Contains(Search)),
                _ => qryAuthors.Where(a => a.AuthorName.Contains(Search))
            };
        }

        if (MinBooks.HasValue)
        {
            qryAuthors = qryAuthors.Where(a => a.NumBooks >= MinBooks);
        }

        if (MaxBooks.HasValue)
        {
            qryAuthors = qryAuthors.Where(a => a.NumBooks <= MaxBooks);
        }

        //End filtering

        //Sorting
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

        //End sorting

        if (chkRefs)
        {
            /*
            * Cannot use regular expressions within a server-side LINQ query,
            * so fetch all records having a Description first and convert to a List,
            * then filter the List using a regular expression.
            */

            var AuthorList = (await qryAuthors.Where(a => a.Description != null).ToListAsync())
                .FindAll(a => RegexReferences().Matches(a.Description).Count > 0);

            authors = [.. AuthorList];
        }
        else if (FetchAll) //Search requested
        {
            if (chkNoDescription)
            {
                qryAuthors = qryAuthors.Where(a => a.Description == null);
            }

            authors = await qryAuthors.ToArrayAsync();
        }
        else //Initial get
        {
            int? MaxAuthors = _options.MaxAuthors;

            authors = MaxAuthors.HasValue ? await qryAuthors.Take(MaxAuthors.Value).ToArrayAsync() : await qryAuthors.ToArrayAsync();
        }

        NumAuthors = authors.Length;

        return Page();
    }

    public PartialViewResult OnGetAuthorRowPartial(int id, string owner)
    {
        IQueryable<AuthorItem> qryAuthor = from a in _context.Authors
                                           .Where(a => a.OwnerId == owner && a.AuthorId == id)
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

        author = qryAuthor.AsNoTracking().FirstOrDefault();

        return Partial("_AuthorRowPartial", author);
    }

    public class JsonAuthorBooks
    {
        public int AuthorId { get; set; }
        public string Ownerid { get; set; }
        public int NumBooks { get; set; }
    }
    public IActionResult OnPostUpdateBooks([FromBody] JsonAuthorBooks theData)
    {
        JsonAuthorBooks jsonAuthorsBooks = null;

        if (theData is not null)
        {
            jsonAuthorsBooks = new()
            {
                AuthorId = theData.AuthorId,
                Ownerid = DataOwner,
                NumBooks = _context.BooksAuthorsLinks.Where(a => a.OwnerId == DataOwner && a.AuthorId == theData.AuthorId).Count()
            };

        }

        return new JsonResult(JsonSerializer.Serialize(jsonAuthorsBooks));
    }

    public async Task<IActionResult> OnPostAsync()
    {
        FetchAll = true;
        if (MinBooks.HasValue && MaxBooks.HasValue && MaxBooks < MinBooks)
        {
            ModelState.AddModelError("MaxBooks", "Max must be >= Min books");
            return Page();
        }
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
