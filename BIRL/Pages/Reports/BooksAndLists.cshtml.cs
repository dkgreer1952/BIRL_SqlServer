using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Reports;

public class BookList
{
    public int ListId { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public DateTime? CreateDate { get; set; }
    public DateTime? ModDate { get; set; }
    public int? Rank { get; set; }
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
    public DateTime? Book_CreateDate { get; set; }
    public DateTime? Book_Moddate { get; set; }
    public BookList[] Book_List { get; set; }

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

    public BooksAndListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options)
        : base(context, configuration, authorizationService, options) { }

    public BooksAndLists[] books;

    [BindProperty(SupportsGet = true)]
    public DateTime? CreateDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? ModDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? BookID { get; set; }

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Max Age")]
    public int? maxModAge { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SearchIn { get; set; }
    public bool chkAllLists { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        maxModAge = _options.MaxModAge;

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
                                                 Book_CreateDate = books.CreateDate,
                                                 Book_Moddate = books.ModDate,
                                                 Book_List = books.BooksListsLinks
                                                 .OrderByDescending(l => l.Moddate).Select(l =>
                                                 new BookList
                                                 {
                                                     ListId = l.ListId,
                                                     ListName = l.List.ListName,
                                                     Description = l.List.Description,
                                                     CreateDate = l.CreateDate,
                                                     ModDate = l.Moddate,
                                                     Rank = l.Rank
                                                 }).ToArray()
                                             };

        if (BookID.HasValue)
        {
            SearchIn = "BookId";
            Search = BookID.ToString();
            PageTitle = $" ID: {BookID}";
        }
        else if (CreateDate.HasValue)
        {
            SearchIn = "CreateDate";
            Search = CreateDate.Value.Date.ToString(StringOps.DateFormat);
            PageTitle = $" Create Date: {Search}";
        }
        else if (ModDate.HasValue)
        {
            SearchIn = "ModDate";
            Search = ModDate.Value.Date.ToString(StringOps.DateFormat);
            PageTitle = $" Mod Date: {Search}";
        }

        if (DataOwner != "All")
        {
            qryBooks = qryBooks.Where(b => b.OwnerId == DataOwner);
        }

        if (!string.IsNullOrEmpty(Search))
        {
            if (string.IsNullOrEmpty(SearchIn))
            {
                string[] searchParams;

                if (Search.Contains('-'))
                {
                    searchParams = Search.Split('-', StringSplitOptions.TrimEntries);

                    if (searchParams.Length == 2)
                    {

                        if (int.TryParse(searchParams[0], out int id1) && int.TryParse(searchParams[1], out int id2))
                        {
                            if (id1 > id2)
                            {
                                ModelState.AddModelError("Search", "id1 must be <= id2");
                                return Page();
                            }

                            qryBooks = qryBooks.Where(b => b.BookId >= id1 && b.BookId <= id2).OrderBy(b => b.BookId);
                        }
                        else if (DateTime.TryParse(searchParams[0], out DateTime FromDate) && DateTime.TryParse(searchParams[1], out DateTime ToDate))
                        {
                            if (FromDate > ToDate)
                            {
                                ModelState.AddModelError("Search", "FromDate must be <= ToDate");
                                return Page();
                            }

                            qryBooks = qryBooks.Where(b => b.Book_Moddate.Value.Date >= FromDate && b.Book_Moddate.Value.Date <= ToDate);
                        }
                        else
                        {
                            ModelState.AddModelError("Search", "Search range must be either ids or dates");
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
                    if (int.TryParse(Search, out int id))
                    {
                        qryBooks = qryBooks.Where(b => b.BookId == id);
                    }
                    else if (DateTime.TryParse(Search, out DateTime modDate))
                    {
                        qryBooks = qryBooks.Where(b => b.Book_Moddate.Value.Date == modDate);
                    }
                    else
                    {
                        qryBooks = qryBooks.Where(b => b.Title.Contains(Search) ||
                        b.Authors.Select(a => a.AuthorName).Any(c => c.Contains(Search))
                        );
                    }
                }
            }
            else
            {
                if (SearchIn == "Title")
                {
                    qryBooks = qryBooks.Where(b => b.Title.Contains(Search));
                }
                else if (SearchIn == "Author")
                {
                    qryBooks = qryBooks.Where(b => b.Authors.Select(a => a.AuthorName).Any(c => c.Contains(Search)));
                }
                else if (SearchIn == "BookId")
                {
                    if (!Search.Contains('-'))
                    {
                        if (int.TryParse(Search, out int id))
                        {
                            qryBooks = qryBooks.Where(b => b.BookId == id);
                        }
                        else
                        {
                            ModelState.AddModelError("Search", "Search must be numeric");
                            return Page();
                        }
                    }
                    else
                    {
                        string[] arIds = Search.Split('-', StringSplitOptions.TrimEntries);

                        if (arIds.Length == 2)
                        {

                            if (int.TryParse(arIds[0], out int id1) && int.TryParse(arIds[1], out int id2))
                            {
                                if (id1 > id2)
                                {
                                    ModelState.AddModelError("Search", "id1 must be <= id2");
                                    return Page();
                                }

                                qryBooks = qryBooks.Where(b => b.BookId >= id1 && b.BookId <= id2);
                            }
                            else
                            {
                                ModelState.AddModelError("Search", "Range ids must be numeric");
                                return Page();
                            }
                        }
                        else
                        {
                            ModelState.AddModelError("Search", "Search range must be in the form of From - To");
                            return Page();
                        }

                    }
                }
                else if (SearchIn == "ModDate")
                {
                    if (!Search.Contains('-'))
                    {
                        if (DateTime.TryParse(Search, out DateTime ModDate1))
                        {
                            qryBooks = qryBooks.Where(b => b.Book_Moddate.Value.Date == ModDate1);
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

                                qryBooks = qryBooks.Where(b => b.Book_Moddate.Value.Date >= FromDate && b.Book_Moddate.Value.Date <= ToDate);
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
                            qryBooks = qryBooks.Where(b => b.Book_CreateDate.Value.Date == CreateDateDate1);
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

                                qryBooks = qryBooks.Where(b => b.Book_CreateDate.Value.Date >= FromDate && b.Book_CreateDate.Value.Date <= ToDate);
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

        books = await qryBooks.AsNoTracking().ToArrayAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostSaveAge()
    {
        try
        {
            _options.MaxModAge = maxModAge;

        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }
        return await OnGetAsync();
    }

    public async Task<IActionResult> OnPostSearch(string SearchIn)
    {
        return await OnGetAsync();
    }

}
