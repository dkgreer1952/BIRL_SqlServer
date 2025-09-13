namespace BIRL.Pages.Reports;

public class DuplicateIsbnItem
{
    public int Bookid { get; set; }
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public string Isbn { get; set; }
    public string Ownerid { get; set; }
}

public class DuplicateISBNsModel : BasePageModel
{
    public DuplicateISBNsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<DuplicateISBNsModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public List<DuplicateIsbnItem> Items;

    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<DuplicateIsbnItem> qryItems = from books in _context.Books
                                                 where books.Isbn != null
                                                 group books by new { books.Isbn, books.OwnerId } into isbnGrp
                                                 where isbnGrp.Count() > 1
                                                 select new
                                                 {
                                                     isbnGrp.Key.Isbn,
                                                     isbnGrp.Key.OwnerId
                                                 } into grp
                                                 join book in _context.Books on new { grp.Isbn, grp.OwnerId } equals new { book.Isbn, book.OwnerId }
                                                 orderby book.Isbn, book.Title
                                                 select new DuplicateIsbnItem
                                                 {
                                                     Bookid = book.BookId,
                                                     Title = book.Title,
                                                     Ownerid = book.OwnerId,
                                                     Isbn = book.Isbn,
                                                     Authors = book.BooksAuthorsLinks
                                                     .Select(b => b.Author.AuthorName)
                                                     .OrderBy(a => a).ToArray()
                                                 };

        if (!DataOwner.Equals("All"))
        {
            qryItems = qryItems.Where(o => o.Ownerid.Equals(DataOwner));
        }

        _logger.LogInformation("OnGet DuplicateISBNs:\n{sql}", qryItems.ToQueryString());

        Items = await qryItems.AsNoTracking().ToListAsync();

        return Page();
    }
}
