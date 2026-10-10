using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Reports;

public class BirlBooksByAuthor
{
    public int AuthorId { get; set; }
    [Display(Name = "Author")] public string AuthorName { get; set; }
    [Display(Name = "Books")] public int? NumBooks { get; set; }
    [Display(Name = "Have")] public int? NumAcquired { get; set; }
    [Display(Name = "Read")] public int? NumRead { get; set; }
    public string OwnerId { get; set; }
}

public class BooksByAuthorModel : BasePageModel
{
    public BooksByAuthorModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<BooksByAuthorModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    //Sort Column names
    const string Author = "Author";
    const string Books = "Books";
    const string Have = "Have";
    const string Read = "Read";

    public readonly SortColumn[] Cols =
    [
        //new SortColumn(Id, desc, SortType.Numeric),
        new SortColumn(Author, asc),
        new SortColumn(Books, desc),
        new SortColumn(Have, asc),
        new SortColumn(Read, asc)
    ];

    public BirlBooksByAuthor[] Items;

    public int NumAuthors;

    [BindProperty(SupportsGet = true)]
    public string sortCol { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortDir { get; set; }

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

        if (!string.IsNullOrEmpty(sortCol))
        {
            qryReport = (sortCol, sortDir) switch
            {
                (Author, asc) => qryReport.OrderBy(l => l.AuthorName),
                (Author, desc) => qryReport.OrderByDescending(l => l.AuthorName),
                (Books, asc) => qryReport.OrderBy(l => l.NumBooks).ThenBy(l => l.AuthorName),
                (Books, desc) => qryReport.OrderByDescending(l => l.NumBooks).ThenBy(l => l.AuthorName),
                (Have, asc) => qryReport.OrderBy(l => l.NumAcquired),
                (Have, desc) => qryReport.OrderByDescending(l => l.NumAcquired),
                (Read, asc) => qryReport.OrderBy(l => l.NumRead),
                (Read, desc) => qryReport.OrderByDescending(l => l.NumRead),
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
