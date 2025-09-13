using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Reports;

public class BookList
{
    public int ListId { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime ModDate { get; set; }
    public int? Rank { get; set; }
    public string OwnerId { get; set; }
}

public class BooksAndLists
{
    public BooksAndLists()
    {
    }

    public int BookId { get; set; }
    public string OwnerId { get; set; }
    public string Title { get; set; }
    public Author[] Authors { get; set; }
    public DateTime Book_CreateDate { get; set; }
    public DateTime Book_Moddate { get; set; }
    public BookList[] Book_List { get; set; }
    public string FirstAuthorName
    {
        get => Authors != null && Authors.Length > 0 ? Authors[0].AuthorName : null;
    }

}

public class BookRow
{
    public int OldListAge { get; set; }
    public BooksAndLists RowModel { get; set; }
}

public partial class BooksAndListsModel : BasePageModel
{
    //Sort columns
    public const string BookID_Asc_Sort = "BookID_Asc_Sort";
    public const string BookID_Desc_Sort = "BookID_Desc_Sort";
    public const string Title_Asc_Sort = "Title_Asc_Sort";
    public const string Title_Desc_Sort = "Title_Desc_Sort";
    public const string Author_Asc_Sort = "Author_Asc_Sort";
    public const string Author_Desc_Sort = "Author_Desc_Sort";
    public const string Book_CreateDate_Asc_Sort = "Book_CreateDate_Asc_Sort";
    public const string Book_CreateDate_Desc_Sort = "Book_CreateDate_Desc_Sort";
    public const string Book_ModDate_Asc_Sort = "Book_ModDate_Asc_Sort";
    public const string Book_ModDate_Desc_Sort = "Book_ModDate_Desc_Sort";

    public string PageTitle { get; set; }
    public string BookIDSort { get; set; } = BookID_Asc_Sort;
    public string TitleSort { get; set; } = Title_Asc_Sort;
    public string AuthorSort { get; set; } = Author_Asc_Sort;
    public string BookCreateDateSort { get; set; } = Book_CreateDate_Asc_Sort;
    public string BookModDateSort { get; set; } = Book_ModDate_Asc_Sort;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public BooksAndListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<BooksAndListsModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, options, logger)
    {
        _options = options;
    }

    public BooksAndLists[] books = [];

    [BindProperty]
    [Display(Name = "Book Age")]
    public int? maxModAge { get; set; }

    [BindProperty]
    [Display(Name = "Recent list age")]
    public int OldListAge { get; set; } //Book Moddate - List assigned date in days

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SearchIn { get; set; }
    public bool chkAllLists { get; set; }

    public async Task<IActionResult> OnGetAsync(int BookID)
    {
        maxModAge = _options.MaxModAge;
        OldListAge = _options.OldListAge;

        IQueryable<BooksAndLists> qryBooks = from books in _context.Books.OrderByDescending(b => b.ModDate).AsSplitQuery()
                                             select new BooksAndLists
                                             {
                                                 BookId = books.BookId,
                                                 OwnerId = books.OwnerId,
                                                 Title = books.Title,
                                                 Authors = books.BooksAuthorsLinks.Select(l =>
                                                 new Author
                                                 {
                                                     AuthorId = l.AuthorId,
                                                     AuthorName = l.Author.AuthorName,
                                                     OwnerId = l.OwnerId
                                                 }).OrderBy(a => a.AuthorName).ToArray(),
                                                 Book_CreateDate = books.CreateDate.Date,
                                                 Book_Moddate = books.ModDate.Date,
                                                 Book_List = books.BooksListsLinks
                                                 .OrderByDescending(l => l.CreateDate.Date).ThenBy(l => l.List.ListName).Select(l =>
                                                 new BookList
                                                 {
                                                     ListId = l.ListId,
                                                     ListName = l.List.ListName,
                                                     Description = l.List.Description,
                                                     CreateDate = l.CreateDate.Date,
                                                     ModDate = l.Moddate.Date,
                                                     Rank = l.Rank,
                                                     OwnerId = l.OwnerId
                                                 }).ToArray()
                                             };

        if (DataOwner != "All")
        {
            qryBooks = qryBooks.Where(b => b.OwnerId == DataOwner);
        }

        if (BookID != 0)
        {
            Search = BookID.ToString();
        }

        if (!string.IsNullOrEmpty(Search))
        {
            if (!string.IsNullOrEmpty(SearchIn)) //Specific column search takes priority
            {
                if (SearchIn == "Title")
                {
                    qryBooks = qryBooks.Where(b => b.Title.Contains(Search));

                    PageTitle = $" Title: {Search}";
                }
                else if (SearchIn == "Author")
                {
                    qryBooks = qryBooks.Where(b => b.Authors.Select(a => a.AuthorName).Any(c => c.Contains(Search)));

                    PageTitle = $" Author: {Search}";
                }
                else if (SearchIn == "ModDate")
                {
                    if (!Search.Contains('-'))
                    {
                        if (DateTime.TryParse(Search, out DateTime ModDate1))
                        {
                            qryBooks = qryBooks.Where(b => b.Book_Moddate.Date == ModDate1);

                            PageTitle = $" ModDate: {Search}";
                        }
                        else
                        {
                            ModelState.AddModelError("Search", "Invalid Date");
                            return Page();
                        }
                    }
                    else
                    {
                        string[] arModDates = Search.Split('-', StringSplitOptions.TrimEntries);

                        if (arModDates.Length == 2)
                        {
                            if (DateTime.TryParse(arModDates[0], out DateTime FromDate) && DateTime.TryParse(arModDates[1], out DateTime ToDate))
                            {
                                if (FromDate > ToDate)
                                {
                                    ModelState.AddModelError("Search", "FromDate must be <= ToDate");
                                    return Page();
                                }

                                qryBooks = qryBooks.Where(b => b.Book_Moddate.Date >= FromDate && b.Book_Moddate.Date <= ToDate);

                                PageTitle = $" ModDate: {Search}";
                            }
                            else
                            {
                                ModelState.AddModelError("Search", "FromDate and ToDate must be valid dates");
                                return Page();
                            }
                        }
                    }
                }
                else if (SearchIn == "CreateDate")
                {
                    if (!Search.Contains('-'))
                    {
                        if (DateTime.TryParse(Search, out DateTime CreateDateDate1))
                        {
                            qryBooks = qryBooks.Where(b => b.Book_CreateDate.Date == CreateDateDate1);

                            PageTitle = $" CreateDate: {Search}";
                        }
                        else
                        {
                            ModelState.AddModelError("Search", "Invalid Date");
                            return Page();
                        }
                    }
                    else
                    {
                        string[] arCreateDates = Search.Split('-', StringSplitOptions.TrimEntries);

                        if (arCreateDates.Length == 2)
                        {
                            if (DateTime.TryParse(arCreateDates[0], out DateTime FromDate) && DateTime.TryParse(arCreateDates[1], out DateTime ToDate))
                            {
                                if (FromDate > ToDate)
                                {
                                    ModelState.AddModelError("Search", "FromDate must be <= ToDate");
                                    return Page();
                                }

                                qryBooks = qryBooks.Where(b => b.Book_CreateDate.Date >= FromDate && b.Book_CreateDate.Date <= ToDate);

                                PageTitle = $" CreateDate: {Search}";
                            }
                            else
                            {
                                ModelState.AddModelError("Search", "FromDate and ToDate must be valid dates");
                                return Page();
                            }
                        }
                    }
                }
            }
            else
            {
                if (Books.BooksModel.RegexBookId().Match(Search) is Match theMatch && theMatch.Success)
                {
                    if (theMatch.Groups["span1"].Captures.Count != 0) // BookId range search
                    {
                        int id1 = int.Parse(theMatch.Groups["span1"].Value); int id2 = int.Parse(theMatch.Groups["span2"].Value);

                        if (id1 > id2)
                        {
                            ModelState.AddModelError("Search", "id1 must be <= id2");
                            return Page();
                        }

                        qryBooks = qryBooks.Where(b => b.BookId >= id1 && b.BookId <= id2).OrderBy(b => b.BookId);
                    }
                    else if (theMatch.Groups["bookids"].Captures.Count != 0) //id[<non-digit except dash> id2 ...]
                    {
                        List<int> BookIDs = [];

                        foreach (Capture capture in theMatch.Groups["bookids"].Captures)
                        {
                            BookIDs.Add(int.Parse(capture.Value));
                        }

                        qryBooks = qryBooks.Where(b => BookIDs.Contains(b.BookId)).OrderBy(b => b.BookId);

                    }

                    PageTitle = $" ID: {Search}";

                }
                else //Not a BookId search
                {
                    string[] searchParams;

                    if (Search.Contains('-'))
                    {
                        searchParams = Search.Split('-', StringSplitOptions.TrimEntries);

                        if (searchParams.Length == 2)
                        {
                            if (DateTime.TryParse(searchParams[0], out DateTime FromDate) && DateTime.TryParse(searchParams[1], out DateTime ToDate))
                            {
                                if (FromDate > ToDate)
                                {
                                    ModelState.AddModelError("Search", "FromDate must be <= ToDate");
                                    return Page();
                                }

                                qryBooks = qryBooks.Where(b => b.Book_Moddate.Date >= FromDate && b.Book_Moddate.Date <= ToDate);

                                PageTitle = $" ModDate: {Search}";
                            }
                            else
                            {
                                ModelState.AddModelError("Search", "Search range must be dates");
                                return Page();
                            }

                        }
                        else
                        {
                            ModelState.AddModelError("Search", "Search range must be in the form of From - To");
                            return Page();
                        }
                    }
                    else
                    {
                        if (DateTime.TryParse(Search, out DateTime modDate))
                        {
                            qryBooks = qryBooks.Where(b => b.Book_Moddate.Date == modDate);

                            PageTitle = $" ModDate: {Search}";
                        }
                        else
                        {
                            qryBooks = qryBooks.Where(b => b.Title.Contains(Search) ||
                            b.Authors.Select(a => a.AuthorName).Any(c => c.Contains(Search))
                            );

                            PageTitle = $" Search: {Search}";
                        }
                    }
                }
            }
        }
        else if (maxModAge.HasValue) //only apply age filter if not searching
        {
            qryBooks = qryBooks.Where(b => b.Book_Moddate >= DateTime.Now.AddDays(-maxModAge.Value));
        }

        //Sorting
        if (!string.IsNullOrEmpty(sortOrder))  //Column header clicked
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            BookIDSort = sortOrder == BookID_Asc_Sort ? BookID_Desc_Sort : BookID_Asc_Sort;
            TitleSort = sortOrder == Title_Asc_Sort ? Title_Desc_Sort : Title_Asc_Sort;
            AuthorSort = sortOrder == Author_Asc_Sort ? Author_Desc_Sort : Author_Asc_Sort;
            BookCreateDateSort = sortOrder == Book_CreateDate_Desc_Sort ? Book_CreateDate_Asc_Sort : Book_CreateDate_Desc_Sort;
            BookModDateSort = sortOrder == Book_ModDate_Desc_Sort ? Book_ModDate_Asc_Sort : Book_ModDate_Desc_Sort;

            qryBooks = sortOrder switch
            {
                BookID_Asc_Sort => qryBooks.OrderBy(b => b.BookId),
                BookID_Desc_Sort => qryBooks.OrderByDescending(b => b.BookId),
                Title_Asc_Sort => qryBooks.OrderBy(b => b.Title),
                Title_Desc_Sort => qryBooks.OrderByDescending(b => b.Title),
                Author_Asc_Sort => qryBooks.OrderBy(b => b.Authors[0].AuthorName),
                Author_Desc_Sort => qryBooks.OrderByDescending(b => b.Authors[0].AuthorName),
                Book_CreateDate_Asc_Sort => qryBooks.OrderBy(b => b.Book_CreateDate),
                Book_CreateDate_Desc_Sort => qryBooks.OrderByDescending(b => b.Book_CreateDate),
                Book_ModDate_Asc_Sort => qryBooks.OrderBy(b => b.Book_Moddate),
                Book_ModDate_Desc_Sort => qryBooks.OrderByDescending(b => b.Book_Moddate),
                _ => null
            };
        }

        _logger.LogInformation("OnGet BooksAndLists:\n{sql}", qryBooks.ToQueryString());

        books = await qryBooks.AsNoTracking().ToArrayAsync();

        return Page();
    }

    public IActionResult OnPostSaveAge()
    {
        try
        {
            _options.MaxModAge = maxModAge;
            _options.OldListAge = OldListAge;

        }
        catch (DbUpdateException ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);

            return Page();
        }
        return LocalRedirect($"~/Reports/BooksAndLists");
    }

    public IActionResult OnPostSearch()
    {
        return LocalRedirect($"~/Reports/BooksAndLists?Search={Search}&SearchIn={SearchIn}");
    }
    public PartialViewResult OnGetBookRowPartial(int id, string owner, int oldListAge)
    {
        IQueryable<BooksAndLists> qryBook = from books in _context.Books.AsSplitQuery()
                                            where books.BookId == id && books.OwnerId == owner
                                            select new BooksAndLists
                                            {
                                                BookId = books.BookId,
                                                OwnerId = books.OwnerId,
                                                Title = books.Title,
                                                Authors = books.BooksAuthorsLinks.Select(l =>
                                                new Author
                                                {
                                                    AuthorId = l.AuthorId,
                                                    AuthorName = l.Author.AuthorName,
                                                    OwnerId = l.OwnerId
                                                }).OrderBy(a => a.AuthorName).ToArray(),
                                                Book_CreateDate = books.CreateDate.Date,
                                                Book_Moddate = books.ModDate.Date,
                                                Book_List = books.BooksListsLinks
                                               .OrderByDescending(l => l.CreateDate.Date).ThenBy(l => l.List.ListName).Select(l =>
                                               new BookList
                                               {
                                                   ListId = l.ListId,
                                                   ListName = l.List.ListName,
                                                   Description = l.List.Description,
                                                   CreateDate = l.CreateDate.Date,
                                                   ModDate = l.Moddate.Date,
                                                   Rank = l.Rank,
                                                   OwnerId = l.OwnerId
                                               }).ToArray()
                                            };

        var book = qryBook.AsNoTracking().FirstOrDefault();

        BookRow model = new()
        {
            OldListAge = oldListAge,
            RowModel = book
        };

        return Partial("_BooksAndListsRowPartial", model);
    }
}
