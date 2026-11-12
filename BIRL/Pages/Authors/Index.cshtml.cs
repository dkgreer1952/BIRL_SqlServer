using BIRL.Pages.Reports;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.Text.RegularExpressions;
using static BIRL_Lib.StringOps;

namespace BIRL.Pages.Authors;

public record AuthorNumBooks(int authorId, int numBooks);
public enum AuthorFilterType
{
    All,
    References,
    [Display(Name = "No Description")]
    NoDescription,
    [Display(Name = "No Born")]
    NoBorn
}

public class AuthorItem : Author
{
    [Display(Name = "Books")]
    public int NumBooks { get; set; }
}
static public class SearchIn
{
    public const string AuthorID = "ID";
    public const string AuthorName = "Name";
    public const string Born = "Born";
    public const string Died = "Died";
    public const string Description = "Description";
    public const string ModDate = "ModDate";
}

public partial class AuthorsModel : BasePageModel
{
    public AuthorsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AuthorsModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, options, logger)
    {
    }

    #region Properties
    //Column names
    const string Id = "Id";
    const string Name = "Name";
    const string Born = "Born";
    const string Died = "Died";
    const string Description = "Description";
    const string Books = "Books";
    const string ModDate = "ModDate";

    public readonly SortColumn[] Cols =
    [
        //new SortColumn(Id, desc, SortType.Numeric),
        new SortColumn(Id, desc),
        new SortColumn(Name, asc),
        new SortColumn(Born, asc),
        new SortColumn(Died, asc),
        new SortColumn(Description, asc),
        new SortColumn(Books, desc),
        new SortColumn(ModDate, desc)
];

    public int NumAuthors { get; set; }


    [BindProperty(SupportsGet = true)]
    public string sortCol { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortDir { get; set; }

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

    #endregion

    IQueryable<AuthorItem> GetQuery(BIRLContext context, string DataOwner, int? MinBooks, int? MaxBooks, string Search, string SearchIn)
    {
        IQueryable<AuthorItem> qryAuthors = context.Authors
            .LeftJoin(context.BooksAuthorsLinks,
            author => new { author.OwnerId, author.AuthorId },
            authorLink => new { authorLink.OwnerId, authorLink.AuthorId },
            (author, authorLink) => new { author, authorLink })
            .GroupBy(x => new { x.author.AuthorId, x.author.OwnerId })
            .Select(a => new
            {
                a.Key.AuthorId,
                a.Key.OwnerId,
                numBooks = a.Count(x => x.authorLink != null)
            })
            .Join(context.Authors,
            grp => new { grp.OwnerId, grp.AuthorId },
            author => new { author.OwnerId, author.AuthorId },
            (grp, author) => new AuthorItem
            {
                AuthorId = grp.AuthorId,
                OwnerId = grp.OwnerId,
                AuthorName = author.AuthorName,
                Born = author.Born,
                Died = author.Died,
                Description = author.Description,
                Aka = author.Aka,
                Role = author.Role,
                NumBooks = grp.numBooks,
                Moddate = author.Moddate
            }).OrderByDescending(a => a.Moddate);

        //Filtering

        if (DataOwner != null && !DataOwner.Equals("All"))
        {
            qryAuthors = qryAuthors.Where(a => a.OwnerId.Equals(DataOwner));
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

            try
            {
                if (RegexId().Match(Search) is Match idMatch && idMatch.Success) //Id search
                {
                    var grpIds = idMatch.Groups["ids"];
                    var grpSpan1 = idMatch.Groups["span1"];
                    var grpSpan2 = idMatch.Groups["span2"];

                    if (grpSpan1.Success && grpSpan2.Success) // Id range search
                    {
                        int id1 = int.Parse(grpSpan1.Value); int id2 = int.Parse(grpSpan2.Value);

                        if (id1 > id2)
                        {
                            ModelState.AddModelError("Search", "id1 must be <= id2");
                            return result;
                        }

                        result = qryAuthors.Where(a => a.AuthorId >= id1 && a.AuthorId <= id2).OrderBy(a => a.AuthorId);
                    }
                    else if (grpIds.Success) //Collection of discreet ids
                    {
                        if (grpIds.Captures.Count > 1)
                        {
                            List<int> ids = [];

                            foreach (Capture capture in grpIds.Captures)
                            {
                                ids.Add(int.Parse(capture.Value));
                            }

                            result = qryAuthors.Where(a => ids.Contains(a.AuthorId)).OrderBy(a => a.AuthorId);
                        }
                        else
                        {
                            result = qryAuthors.Where(a => a.AuthorId == int.Parse(grpIds.Captures[0].Value));
                        }
                    }
                }
            }
            catch { }

            return result;
        }

        IQueryable<AuthorItem> qryBorn()
        {
            IQueryable<AuthorItem> result = null;

            if (Search.IsEmpty())
            {
                result = qryAuthors.Where(a => string.IsNullOrEmpty(a.Born));
            }
            else if (TrySplitStr(Search, out SplitStrType span))
            {
                result = qryAuthors.Where(a => a.Born.CompareTo(span.Span1) >= 0 &&
                a.Born.Substring(0, span.Span2.Length)
                .CompareTo(span.Span2) <= 0).OrderBy(a => a.Born);
            }
            else
            {
                result = qryAuthors.Where(a => a.Born == Search.Trim());
            }

            return result;
        }

        IQueryable<AuthorItem> qryDied()
        {
            IQueryable<AuthorItem> result = null;

            if (Search.IsEmpty())
            {
                result = qryAuthors.Where(a => string.IsNullOrEmpty(a.Died));
            }
            else if (TrySplitStr(Search, out SplitStrType span))
            {
                result = qryAuthors.Where(a => a.Died.CompareTo(span.Span1) >= 0 &&
                a.Died.Substring(0, span.Span2.Length)
                .CompareTo(span.Span2) <= 0).OrderBy(a => a.Died);
            }
            else
            {
                result = qryAuthors.Where(a => a.Died == Search.Trim());
            }

            return result;
        }

        IQueryable<AuthorItem> qryName()
        {
            IQueryable<AuthorItem> result = null;

            if (TrySplitStr(Search, out SplitStrType span))
            {
                result = qryAuthors.Where(a => a.AuthorName.CompareTo(span.Span1) >= 0 &&
                a.AuthorName.Substring(0, span.Span2.Length)
                .CompareTo(span.Span2) <= 0).OrderBy(a => a.AuthorName);
            }
            else
            {
                string nameSearch = Search.Trim();
                result = qryAuthors.Where(a => a.AuthorName.Contains(nameSearch) || a.Aka.Contains(nameSearch) || a.Role.Contains(nameSearch));
            }

            return result;
        }

        IQueryable<AuthorItem> qryDescription()
        {
            return Search.IsEmpty() ?
                qryAuthors.Where(a => string.IsNullOrEmpty(a.Description))
                :
                qryAuthors.Where(a => a.Description.Contains(Search));
        }

        IQueryable<AuthorItem> qryModDate()
        {
            IQueryable<AuthorItem> result = null;

            if (!Search.IsEmpty())
            {
                if (TrySplitStr(Search, out SplitStrType span))
                {
                    //Now see if they're dates
                    if (DateTime.TryParse(span.Span1, out DateTime dt1) && DateTime.TryParse(span.Span2, out DateTime dt2))
                    {
                        result = dt1 <= dt2 ?
                           qryAuthors.Where(a => a.Moddate.Date >= dt1 && a.Moddate.Date <= dt2) :
                           qryAuthors.Where(a => a.Moddate.Date >= dt2 && a.Moddate.Date <= dt1);
                    }
                }
                else
                {
                    if (DateTime.TryParse(Search, out DateTime dt))
                    {
                        result = qryAuthors.Where(a => a.Moddate.Date == dt.Date);
                    }
                }
            }

            if (SearchIn == Authors.SearchIn.ModDate && result == null)
            {
                throw new ArgumentNullException(nameof(Search));
            }

            return result;
        }

        IQueryable<AuthorItem> qryDefault()
        {
            IQueryable<AuthorItem> result = null;

            if (Search.IsEmpty())
            {
                result = qryAuthors;
            }
            else //Infer type of search
            {
                result = qryIds();
                result ??= qryModDate();
                result ??= qryName();
            }

            this.SearchIn = null;

            return result;
        }

        return SearchIn switch
        {
            Authors.SearchIn.AuthorID => qryIds(),
            Authors.SearchIn.AuthorName => qryName(),
            Authors.SearchIn.Born => qryBorn(),
            Authors.SearchIn.Died => qryDied(),
            Authors.SearchIn.Description => qryDescription(),
            Authors.SearchIn.ModDate => qryModDate(),
            _ => qryDefault()
        };
    }

    public async Task<IActionResult> OnGetAsync()
    {
        try
        {
            var qryAuthors = GetQuery(_context, DataOwner, MinBooks, MaxBooks, Search, SearchIn);

            //End filtering

            //Sorting
            if (!sortCol.IsEmpty()) //Column header clicked
            {
                qryAuthors = (sortCol, sortDir) switch
                {
                    (Id, asc) => qryAuthors.OrderBy(i => i.AuthorId),
                    (Id, desc) => qryAuthors.OrderByDescending(i => i.AuthorId),
                    (Name, asc) => qryAuthors.OrderBy(a => a.AuthorName),
                    (Name, desc) => qryAuthors.OrderByDescending(a => a.AuthorName),
                    (Born, asc) => qryAuthors.OrderBy(b => b.Born).ThenBy(a => a.AuthorName),
                    (Born, desc) => qryAuthors.OrderByDescending(b => b.Born).ThenBy(a => a.AuthorName),
                    (Died, asc) => qryAuthors.OrderBy(d => d.Died).ThenBy(a => a.AuthorName),
                    (Died, desc) => qryAuthors.OrderByDescending(d => d.Died).ThenBy(a => a.AuthorName),
                    (Books, asc) => qryAuthors.OrderBy(d => d.NumBooks).ThenBy(a => a.AuthorName),
                    (Books, desc) => qryAuthors.OrderByDescending(d => d.NumBooks).ThenBy(a => a.AuthorName),
                    (ModDate, asc) => qryAuthors.OrderBy(d => d.Moddate),
                    (ModDate, desc) => qryAuthors.OrderByDescending(d => d.Moddate),
                    _ => null //Invalid sortOrder parameter
                };
            }

            if (qryAuthors is null)
            {
                return NotFound();
            }

            //End sorting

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

                bool IsFiltered =
                    authorFilter != AuthorFilterType.All
                    || MaxBooks.HasValue || MinBooks.HasValue ||
                    !Search.IsEmpty() || !SearchIn.IsEmpty();

                if (!IsFiltered && _options.MaxAuthors.HasValue)
                {
                    qryAuthors = qryAuthors.Take(_options.MaxAuthors.Value);
                }

                authors = await qryAuthors.AsNoTracking().ToArrayAsync();
            }

            NumAuthors = authors.Length;

            _logger.LogInformation("OnGet Authors:\n{sql}", qryAuthors.ToQueryString());
        }
        catch (DbException)
        {
            return RedirectToPage("/DatabaseDown");
        }
        catch (Exception ex)
        {
            if (ex is ArgumentNullException x)
            {
                if (x.ParamName == nameof(Search))
                {
                    ModelState.AddModelError(x.ParamName, "Invalid date");
                }
            }
        }

        return Page();
    }

    public IActionResult OnGetIsVisible(int AuthorId, string OwnerId, AuthorFilterType AuthorFilter, int? MinBooks, int? MaxBooks, string Search, string SearchIn)
    {
        bool isVisible = false;

        IQueryable<AuthorItem> qry = GetQuery(_context, OwnerId, MinBooks, MaxBooks, Search, SearchIn);

        AuthorItem author = qry.AsNoTracking().FirstOrDefault(a => a.AuthorId == AuthorId);
        if (author != null)
        {
            isVisible = AuthorFilter switch
            {
                AuthorFilterType.References => !author.Description.IsEmpty() && Refs.RegexReferences().IsMatch(author.Description),
                AuthorFilterType.NoDescription => author.Description.IsEmpty(),
                AuthorFilterType.NoBorn => author.Born.IsEmpty(),
                _ => true
            };
        }

        return new JsonResult(isVisible);
    }

    public IActionResult OnGetAllVisibleIds(string OwnerId, AuthorFilterType AuthorFilter, int? MinBooks, int? MaxBooks, string Search, string SearchIn)
    {
        int[] AuthorIds = [];
        List<AuthorItem> AuthorList = [];

        IQueryable<AuthorItem> qry = GetQuery(_context, OwnerId, MinBooks, MaxBooks, Search, SearchIn);
        AuthorList = [.. qry.AsNoTracking()];

        AuthorList = AuthorFilter switch
        {
            AuthorFilterType.NoDescription => [.. AuthorList.Where(a => a.Description.IsEmpty())],
            AuthorFilterType.NoBorn => [.. AuthorList.Where(a => a.Born.IsEmpty())],
            AuthorFilterType.References => [.. AuthorList.Where(a => !a.Description.IsEmpty() && Refs.RegexReferences().IsMatch(a.Description))],
            _ => AuthorList
        };

        AuthorIds = [.. AuthorList.Select(a => a.AuthorId)];

        return new JsonResult(AuthorIds);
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
                                               Role = a.Role,
                                               Born = a.Born,
                                               Died = a.Died,
                                               Description = a.Description,
                                               OwnerId = a.OwnerId,
                                               NumBooks = a.BooksAuthorsLinks.Count,
                                               Moddate = a.Moddate
                                           };


        if (qryAuthor.AsNoTracking().FirstOrDefault() is AuthorItem author)
        {
            return Partial("_AuthorRowPartial", author);
        }

        return null;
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
