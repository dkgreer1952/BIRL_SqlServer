using BIRL.Pages.Books;
using BIRL.Pages.Reports;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Authors;

public enum AuthorFilterType
{
    All,
    References,
    [Display(Name = "No Description")]
    NoDescription,
    [Display(Name = "No Born")]
    NoBorn
}

public class AuthorItem
{
    public int AuthorId { get; set; }
    public string AuthorName { get; set; }
    public string Aka { get; set; }
    public string Born { get; set; }
    public string Died { get; set; }
    public string Description { get; set; }
    public string Ownerid { get; set; }
    public int NumBooks { get; set; }
}
public partial class AuthorsModel : BasePageModel
{
    public AuthorsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AuthorsModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, options, logger)
    {
        _options = options;
    }
    static public class SearchCol
    {
        public const string AuthorID = "ID";
        public const string AuthorName = "Name";
        public const string Born = "Born";
        public const string Died = "Died";
        public const string Description = "Description";
    }

    #region Properties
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

    public int NumAuthors { get; set; }
    public string AuthorIDSort { get; set; } = AuthorID_Desc_Sort;
    public string AuthorSort { get; set; } = Author_Asc_Sort;
    public string BornSort { get; set; } = Born_Asc_Sort;
    public string DiedSort { get; set; } = Died_Asc_Sort;
    public string NumBooksSort { get; set; } = NumBooks_Desc_Sort;


    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SearchIn { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public AuthorFilterType authorFilter { get; set; }

    [BindProperty(SupportsGet = true), Display(Name = "Books")]
    public int? MinBooks { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? MaxBooks { get; set; }

    public AuthorItem[] authors = [];

    [GeneratedRegex(
        @"
            ^\s*                    #Consume leading whitespace
            (?<str>[^>]+)           #Capture a string minus any '>' into group str
            $                       #to end of line (fails match if there's more after '>')
            |                       #or...
            ^\s*                    #Consume leading whitespace
            (?<span1>[^>]+)         #Capture a string minus any '>' into group span1
            \s*\>\s*                #Consume whitepace, followed by > and more whitespace
            (?<span2>[^>]+)         #Capture a string minus any '>' into group span2
            .*$                     #Toss everything to the end of string"
            , RegexOptions.IgnoreCase | RegexOptions.IgnorePatternWhitespace, "en-US"
        )]
    public static partial Regex RegexStr();

    #endregion

    IQueryable<AuthorItem> GetQuery(string DataOwner, int? MinBooks, int? MaxBooks, string Search, string SearchIn)
    {
        char[] separators = [',', '|', ';'];

        //IQueryable<AuthorItem> qryAuthors = from a in context.Authors.AsNoTracking()
        //                                    orderby a.Moddate descending
        //                                    select new AuthorItem
        //                                    {
        //                                        AuthorId = a.AuthorId,
        //                                        AuthorName = a.AuthorName,
        //                                        Born = a.Born,
        //                                        Died = a.Died,
        //                                        Description = a.Description,
        //                                        Ownerid = a.OwnerId,
        //                                        NumBooks = a.BooksAuthorsLinks.Count
        //                                    };

        IQueryable<AuthorItem> qryAuthors =
            from authors in _context.Authors.Select(a => new { a.AuthorId, a.OwnerId })
            join authorLinks in _context.BooksAuthorsLinks
            on new { authors.OwnerId, authors.AuthorId } equals new { authorLinks.OwnerId, authorLinks.AuthorId } into linksGrp
            from link in linksGrp.DefaultIfEmpty()
            select new { authors, link } into authorGrp
            group authorGrp by new { authorGrp.authors.AuthorId, authorGrp.authors.OwnerId } into grp1
            select new
            {
                grp1.Key.AuthorId,
                grp1.Key.OwnerId,
                numbooks = grp1.Count(g => g.link != null)
            } into grp2
            join author in _context.Authors on new { grp2.AuthorId, grp2.OwnerId } equals new { author.AuthorId, author.OwnerId }
            orderby author.Moddate descending
            select new AuthorItem
            {
                AuthorId = author.AuthorId,
                AuthorName = author.AuthorName,
                Aka = author.Aka,
                Born = author.Born,
                Died = author.Died,
                Description = author.Description,
                Ownerid = author.OwnerId,
                NumBooks = grp2.numbooks
            };

        //Filtering

        if (!DataOwner.Equals("All"))
        {
            qryAuthors = qryAuthors.Where(a => a.Ownerid.Equals(DataOwner));
        }

        if (MinBooks.HasValue)
        {
            qryAuthors = qryAuthors.Where(a => a.NumBooks >= MinBooks);
        }

        if (MaxBooks.HasValue)
        {
            qryAuthors = qryAuthors.Where(a => a.NumBooks <= MaxBooks);
        }

        IQueryable<AuthorItem> qryIds()
        {
            IQueryable<AuthorItem> result = null;

            if (!string.IsNullOrEmpty(Search) && BooksModel.RegexId().Match(Search) is Match idMatch && idMatch.Success) //Id search
            {
                List<int> ids = [];

                if (idMatch.Groups["span1"].Success) // Id range search
                {
                    int id1 = int.Parse(idMatch.Groups["span1"].Value); int id2 = int.Parse(idMatch.Groups["span2"].Value);

                    if (id1 > id2)
                    {
                        ModelState.AddModelError("Search", "id1 must be <= id2");
                        return result;
                    }

                    result = qryAuthors.Where(a => a.AuthorId >= id1 && a.AuthorId <= id2).OrderBy(a => a.AuthorId);
                }
                else //id[<non-digit except ">"> id2 ...]
                {
                    foreach (Capture capture in idMatch.Groups["ids"].Captures)
                    {
                        ids.Add(int.Parse(capture.Value));
                    }

                    result = qryAuthors.Where(a => ids.Contains(a.AuthorId)).OrderBy(a => a.AuthorId);
                }
            }

            return result;
        }

        IQueryable<AuthorItem> qryBorn()
        {
            IQueryable<AuthorItem> result = null;

            if (string.IsNullOrEmpty(Search))
            {
                result = qryAuthors.Where(a => string.IsNullOrEmpty(a.Born));
            }
            else if (RegexStr().Match(Search) is Match strMatch && strMatch.Success)
            {
                if (strMatch.Groups["span1"].Success) // Range search
                {
                    string str1 = strMatch.Groups["span1"].Value.Trim(); string str2 = strMatch.Groups["span2"].Value;

                    result = qryAuthors.Where(a => a.Born.CompareTo(str1) >= 0 &&
                    a.Born.Substring(0, str2.Length)
                    .CompareTo(str2) <= 0);
                }
                else
                {
                    result = qryAuthors.Where(a => a.Born == strMatch.Groups["str"].Captures[0].Value);
                }
            }

            return result;
        }

        IQueryable<AuthorItem> qryDied()
        {
            IQueryable<AuthorItem> result = null;

            if (string.IsNullOrEmpty(Search))
            {
                result = qryAuthors.Where(a => string.IsNullOrEmpty(a.Died));
            }
            else if (RegexStr().Match(Search) is Match strMatch && strMatch.Success)
            {
                if (strMatch.Groups["span1"].Success) // Range search
                {
                    string str1 = strMatch.Groups["span1"].Value.Trim(); string str2 = strMatch.Groups["span2"].Value;

                    result = qryAuthors.Where(a => a.Died.CompareTo(str1) >= 0 &&
                    a.Died.Substring(0, str2.Length)
                    .CompareTo(str2) <= 0);
                }
                else
                {
                    result = qryAuthors.Where(a => a.Died == strMatch.Groups["str"].Captures[0].Value);
                }
            }

            return result;
        }

        IQueryable<AuthorItem> qryName()
        {
            IQueryable<AuthorItem> result = null;

            if (!string.IsNullOrEmpty(Search) && RegexStr().Match(Search) is Match strMatch && strMatch.Success) //Name search
            {
                if (strMatch.Groups["span1"].Success) // Name range search
                {
                    string str1 = strMatch.Groups["span1"].Value.Trim(); string str2 = strMatch.Groups["span2"].Value;

                    result = qryAuthors.Where(a => a.AuthorName.CompareTo(str1) >= 0 &&
                    a.AuthorName.Substring(0, str2.Length)
                    .CompareTo(str2) <= 0).OrderBy(a => a.AuthorName);
                }
                else
                {
                    string nameSearch = strMatch.Groups["str"].Captures[0].Value;

                    result = qryAuthors.Where(a => a.AuthorName.Contains(nameSearch) || a.Aka.Contains(nameSearch));
                }
            }

            return result;
        }

        IQueryable<AuthorItem> qryDescription()
        {
            return string.IsNullOrEmpty(Search) ?
                qryAuthors.Where(a => string.IsNullOrEmpty(a.Description))
                :
                qryAuthors.Where(a => a.Description.Contains(Search));
        }

        IQueryable<AuthorItem> qryDefault()
        {
            IQueryable<AuthorItem> result = null;

            if (string.IsNullOrEmpty(Search))
            {
                result = qryAuthors;
            }
            else //Infer type of search
            {
                result = qryIds();
                result ??= qryName();
                result ??= qryAuthors.Where(a => a.AuthorName.Contains(Search) || a.Aka.Contains(Search)); //Default search
            }

            this.SearchIn = null;

            return result;
        }

        IQueryable<AuthorItem> qrySearch = SearchIn switch
        {
            SearchCol.AuthorID => qryIds(),
            SearchCol.AuthorName => qryName(),
            SearchCol.Born => qryBorn(),
            SearchCol.Died => qryDied(),
            SearchCol.Description => qryDescription(),
            _ => qryDefault()
        };

        return qrySearch == null ? qryDefault() : qrySearch;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var qryAuthors = GetQuery(DataOwner, MinBooks, MaxBooks, Search, SearchIn);


        //End filtering

        //Sorting
        if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            AuthorIDSort = sortOrder == AuthorID_Desc_Sort ? AuthorID_Asc_Sort : AuthorID_Desc_Sort;
            AuthorSort = sortOrder == Author_Asc_Sort ? Author_Desc_Sort : Author_Asc_Sort;
            BornSort = sortOrder == Born_Asc_Sort ? Born_Desc_Sort : Born_Asc_Sort;
            DiedSort = sortOrder == Died_Asc_Sort ? Died_Desc_Sort : Died_Asc_Sort;
            NumBooksSort = sortOrder == NumBooks_Desc_Sort ? NumBooks_Asc_Sort : NumBooks_Desc_Sort;

            qryAuthors = sortOrder switch
            {
                AuthorID_Asc_Sort => qryAuthors.OrderBy(i => i.AuthorId),
                AuthorID_Desc_Sort => qryAuthors.OrderByDescending(i => i.AuthorId),
                Author_Asc_Sort => qryAuthors.OrderBy(a => a.AuthorName),
                Author_Desc_Sort => qryAuthors.OrderByDescending(a => a.AuthorName),
                Born_Asc_Sort => qryAuthors.OrderBy(b => b.Born).ThenBy(a => a.AuthorName),
                Born_Desc_Sort => qryAuthors.OrderByDescending(b => b.Born).ThenBy(a => a.AuthorName),
                Died_Asc_Sort => qryAuthors.OrderBy(d => d.Died).ThenBy(a => a.AuthorName),
                Died_Desc_Sort => qryAuthors.OrderByDescending(d => d.Died).ThenBy(a => a.AuthorName),
                NumBooks_Asc_Sort => qryAuthors.OrderBy(d => d.NumBooks).ThenBy(a => a.AuthorName),
                NumBooks_Desc_Sort => qryAuthors.OrderByDescending(d => d.NumBooks).ThenBy(a => a.AuthorName),
                _ => null //Invalid sortOrder parameter
            };
        }

        if (qryAuthors is null)
        {
            return NotFound();
        }

        //End sorting

        bool IsFiltered =
            authorFilter != AuthorFilterType.All
            || MaxBooks.HasValue || MinBooks.HasValue ||
            !string.IsNullOrEmpty(Search) || !string.IsNullOrEmpty(SearchIn);

        if (authorFilter == AuthorFilterType.References)
        {
            /*
            * Cannot use regular expressions within a server-side LINQ query,
            * so fetch all records having a Description first and convert to a List,
            * then filter the List using a regular expression.
            */

            var AuthorList = (await qryAuthors.AsNoTracking().Where(a => !string.IsNullOrEmpty(a.Description)).ToListAsync())
            .FindAll(a => Refs.RegexReferences().Count(a.Description) > 0);
            authors = [.. AuthorList];
        }
        else
        {
            qryAuthors = authorFilter switch
            {
                AuthorFilterType.NoDescription => qryAuthors.Where(a => string.IsNullOrEmpty(a.Description)),
                AuthorFilterType.NoBorn => qryAuthors.Where(a => string.IsNullOrEmpty(a.Born)),
                _ => qryAuthors
            };

            int? MaxAuthors = _options.MaxAuthors;

            if (IsFiltered || !MaxAuthors.HasValue)
            {
                authors = await qryAuthors.AsNoTracking().ToArrayAsync();
            }
            else //Not filtered, and max records fetch specified
            {
                authors = await qryAuthors.AsNoTracking().Take(MaxAuthors.Value).ToArrayAsync();
            }
        }

        NumAuthors = authors.Length;

        return Page();
    }

    public IActionResult OnGetIsVisible(int AuthorId, string OwnerId, string Search, string SearchIn)
    {
        bool isVisible = false;

        IQueryable<AuthorItem> qry = GetQuery(OwnerId, MinBooks, MaxBooks, Search, SearchIn);

        if (qry.AsNoTracking().FirstOrDefault(a => a.AuthorId == AuthorId) is AuthorItem author)
        {
            isVisible = AuthorFilterType.References switch
            {
                AuthorFilterType.References => !string.IsNullOrEmpty(author?.Description) && Refs.RegexReferences().IsMatch(author.Description),
                AuthorFilterType.NoDescription => string.IsNullOrEmpty(author.Description),
                AuthorFilterType.NoBorn => string.IsNullOrEmpty(author.Born),
                _ => true
            };
        }

        return new JsonResult(isVisible);
    }

    public PartialViewResult OnGetAuthorRowPartial(int id, string owner)
    {
        IQueryable<AuthorItem> qryAuthor = from a in _context.Authors
                                           .Where(a => a.OwnerId == owner && a.AuthorId == id)
                                           select new AuthorItem
                                           {
                                               AuthorId = a.AuthorId,
                                               AuthorName = a.AuthorName,
                                               Aka = a.Aka,
                                               Born = a.Born,
                                               Died = a.Died,
                                               Description = a.Description,
                                               Ownerid = a.OwnerId,
                                               NumBooks = a.BooksAuthorsLinks.Count
                                           };

        return Partial("_AuthorRowPartial", qryAuthor.AsNoTracking().FirstOrDefault());
    }
    public IActionResult OnPost()
    {
        if (MinBooks.HasValue && MaxBooks.HasValue && MaxBooks < MinBooks)
        {
            ModelState.AddModelError("MaxBooks", "Max must be >= Min books");
            return Page();
        }

        return RedirectToPage($"/Authors/Index", new
        {
            authorFilter,
            MinBooks,
            MaxBooks,
            Search,
            SearchIn
        });
    }
    public async Task<IActionResult> OnPostExportAsync()
    {
        //Build and return an Excel spreadsheet

        if (DataOwner.Equals("All"))
        {
            ShowError("Select a specific user before exporting.");
            return Page();
        }
        else
        {
            await OnGetAsync();
        }

        string header = "Authors";

        if (authors.Length > 0)
        {
            return File(Export.ExportExcel(authors, header, User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                $"{header}.xlsx");
        }
        else
        {
            ShowError("No records to export");
            return Page();
        }

    }
}
