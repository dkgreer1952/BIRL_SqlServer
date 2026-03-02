namespace BIRL.Pages.Reports;

public class BirlBooksByAuthor
{
    public int AuthorId { get; set; }
    public string AuthorName { get; set; }
    public int? NumBooks { get; set; }
    public int? NumAcquired { get; set; }
    public int? NumRead { get; set; }
    public string OwnerId { get; set; }
}

public class BooksByAuthorModel : BasePageModel
{
    public BooksByAuthorModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<BooksByAuthorModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public const string Author_Asc = "Author_Asc";
    public const string Author_Desc = "Author_Desc";
    public const string Books_Asc = "Books_Asc";
    public const string Books_Desc = "Books_Desc";
    public const string Have_Asc = "Have_Asc";
    public const string Have_Desc = "Have_Desc";
    public const string Read_Asc = "Read_Asc";
    public const string Read_Desc = "Read_Desc";

    public string AuthorSort { get; set; } = Author_Asc;
    public string BooksSort { get; set; } = Books_Desc;
    public string HaveSort { get; set; } = Have_Asc;
    public string ReadSort { get; set; } = Read_Asc;

    public BirlBooksByAuthor[] Items;

    public int NumAuthors;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BirlBooksByAuthor> qryReport = from author in _context.Authors
                                                  join authorLink in _context.BooksAuthorsLinks on new { author.OwnerId, author.AuthorId } equals new { authorLink.OwnerId, authorLink.AuthorId } into theLinks
                                                  from joinLinks in theLinks.DefaultIfEmpty()
                                                  join books in _context.Books on new { joinLinks.OwnerId, joinLinks.BookId } equals new { books.OwnerId, books.BookId } into theBooks
                                                  from joinBooks in theBooks.DefaultIfEmpty()
                                                  select new
                                                  {
                                                      author.AuthorId,
                                                      author.AuthorName,
                                                      author.OwnerId,
                                                      joinBooks
                                                  } into results
                                                  group results by new { results.OwnerId, results.AuthorId, results.AuthorName } into resultsGroup
                                                  select new BirlBooksByAuthor
                                                  {
                                                      AuthorId = resultsGroup.Key.AuthorId,
                                                      OwnerId = resultsGroup.Key.OwnerId,
                                                      AuthorName = resultsGroup.Key.AuthorName,
                                                      NumBooks = resultsGroup.Select(a => a.joinBooks).Count(a => a != null),
                                                      NumAcquired = resultsGroup.Select(a => a.joinBooks).Count(a => a.Acquired != null),
                                                      NumRead = resultsGroup.Select(a => a.joinBooks).Count(a => a.Read != null)
                                                  };


        if (!DataOwner.Equals("All"))
        {
            qryReport = qryReport.Where(o => o.OwnerId.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(sortOrder))
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            AuthorSort = sortOrder == Author_Asc ? Author_Desc : Author_Asc;
            BooksSort = sortOrder == Books_Desc ? Books_Asc : Books_Desc;
            HaveSort = sortOrder == Have_Asc ? Have_Desc : Have_Asc;
            ReadSort = sortOrder == Read_Asc ? Read_Desc : Read_Asc;

            qryReport = sortOrder switch
            {
                Author_Asc => qryReport.OrderBy(l => l.AuthorName),
                Author_Desc => qryReport.OrderByDescending(l => l.AuthorName),
                Books_Asc => qryReport.OrderBy(l => l.NumBooks).ThenBy(l => l.AuthorName),
                Books_Desc => qryReport.OrderByDescending(l => l.NumBooks).ThenBy(l => l.AuthorName),
                Have_Asc => qryReport.OrderBy(l => l.NumAcquired),
                Have_Desc => qryReport.OrderByDescending(l => l.NumAcquired),
                Read_Asc => qryReport.OrderBy(l => l.NumRead),
                Read_Desc => qryReport.OrderByDescending(l => l.NumRead),
                _ => null //Invalid sortOrder parameter
            };
        }
        else
        {
            qryReport = qryReport.OrderByDescending(a => a.NumBooks).ThenBy(a => a.AuthorName);
        }

        if (qryReport is null)
        {
            return NotFound();
        }

        _logger.LogInformation("OnGet BooksByAuthor:\n{sql}", qryReport.ToQueryString());

        Items = await qryReport.AsNoTracking().ToArrayAsync();

        NumAuthors = Items.Length;

        return Page();
    }

    public async Task<IActionResult> OnPostExportAsync()
    {
        await OnGetAsync(); //Get the data

        return File(Export.ExportExcel(Items, "Books by Author", User.Identity.Name),
            Export.MIMETypes.Spreadsheet,
            "BooksByAuthor.xlsx");
    }

}
