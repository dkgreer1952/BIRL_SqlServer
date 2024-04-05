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
    public async Task<IActionResult> OnPostAsync()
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
}
