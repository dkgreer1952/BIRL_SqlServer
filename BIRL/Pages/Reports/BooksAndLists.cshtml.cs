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
public class BooksAndListsModel : BasePageModel
{
    public BooksAndListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options)
        : base(context, configuration, authorizationService, options) { }

    public BooksAndLists[] books;

    [BindProperty(SupportsGet = true)]
    public DateTime? CreateDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? ModDate { get; set; }

    [BindProperty]
    [Display(Name = "Max Age")]
    public int? maxModAge { get; set; }

    [BindProperty]
    public string Search { get; set; }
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

        if (CreateDate.HasValue)
        {
            qryBooks = qryBooks.Where(b => b.Book_CreateDate.Value.Date == CreateDate.Value.Date);
        }
        else if (ModDate.HasValue)
        {
            qryBooks = qryBooks.Where(b => b.Book_Moddate.Value.Date == ModDate.Value.Date);
        }
        else if (maxModAge.HasValue)
        {
            qryBooks = qryBooks.Where(b => b.Book_Moddate >= DateTime.Now.AddDays(-maxModAge.Value));
        }

        if (DataOwner != "All")
        {
            qryBooks = qryBooks.Where(b => b.OwnerId == DataOwner);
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
        IQueryable<BooksAndLists> qryBooks = from books in _context.Books.AsSplitQuery()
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


        if (DataOwner != "All")
        {
            qryBooks = qryBooks.Where(b => b.OwnerId == DataOwner);
        }

        if (string.IsNullOrEmpty(SearchIn))
        {
            string[] searchParams;

            if (string.IsNullOrEmpty(Search))
            {
                return await OnGetAsync();
            }

            if (Search.Contains('-'))
            {
                searchParams = Search.Split('-', StringSplitOptions.TrimEntries);

                if (searchParams.Length == 2)
                {

                    if (int.TryParse(searchParams[0], out int id1) && int.TryParse(searchParams[1], out int id2))
                    {
                        if(id1 > id2)
                        {
                            ModelState.AddModelError("Search", "id1 must be <= id2");
                            return Page();
                        }

                        qryBooks = qryBooks.Where(b => b.BookId >= id1 && b.BookId <= id2).OrderBy(b => b.BookId);
                    }
                    else if (DateTime.TryParse(searchParams[0], out DateTime FromDate) && DateTime.TryParse(searchParams[1], out DateTime ToDate))
                    {
                        if(FromDate > ToDate)
                        {
                            ModelState.AddModelError("Search", "FromDate must be <= ToDate");
                            return Page();
                        }

                        qryBooks = qryBooks.Where(b => b.Book_Moddate >= FromDate && b.Book_Moddate <= ToDate).OrderBy(b => b.Book_Moddate);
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
                    qryBooks = qryBooks.Where(b => b.BookId == id).OrderBy(b => b.BookId);
                }
                else if (DateTime.TryParse(Search, out DateTime modDate))
                {
                    qryBooks = qryBooks.Where(b => b.Book_Moddate == modDate).OrderBy(b => b.BookId);
                }
                else
                {
                    qryBooks = qryBooks.Where(b => b.Title.Contains(Search) ||
                    b.Authors.Select(a => a.AuthorName).Any(c => c.Contains(Search))
                    ).OrderBy(b => b.BookId);
                }
            }
        }
        else
        {
            if (SearchIn == "Title")
            {
                qryBooks = qryBooks.Where(b => b.Title.Contains(Search) ||
                b.Authors.Select(a => a.AuthorName).Any(c => c.Contains(Search))
                ).OrderBy(b => b.BookId);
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

                            qryBooks = qryBooks.Where(b => b.BookId >= id1 && b.BookId <= id2).OrderBy(b => b.BookId);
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
                        qryBooks = qryBooks.Where(b => b.Book_Moddate == ModDate1).OrderBy(b => b.BookId);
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

                            qryBooks = qryBooks.Where(b => b.Book_Moddate >= FromDate && b.Book_Moddate <= ToDate).OrderBy(b => b.Book_Moddate);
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

        books = await qryBooks.AsNoTracking().ToArrayAsync();

        return Page();
    }

}
