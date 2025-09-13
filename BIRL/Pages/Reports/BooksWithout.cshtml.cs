
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Reports;

public enum RefDataType
{
    Authors,
    Genres,
    Lists,
    Description,
    [Display(Name = "First Published")]
    FirstPublished
}

public class BooksWithoutModel : BasePageModel
{
    public BooksWithoutModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<BooksWithoutModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    [BindProperty(SupportsGet = true)]
    [Display(Name = "Books Without...")]
    public RefDataType refDataType { get; set; }

    public List<Book> Books;

    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<Book> qry = from b in _context.Books.AsNoTracking()
                               where b.OwnerId == DataOwner
                               orderby b.Title
                               select b;

        qry = refDataType switch
        {
            RefDataType.Authors => qry.Where(a => a.BooksAuthorsLinks.Count == 0),
            RefDataType.Genres => qry.Where(g => g.BooksGenreLinks.Count == 0),
            RefDataType.Lists => qry.Where(l => l.BooksListsLinks.Count == 0),
            RefDataType.Description => qry.Where(d => string.IsNullOrEmpty(d.Description)),
            RefDataType.FirstPublished => qry.Where(p => string.IsNullOrEmpty(p.FirstPublished)),
            _ => throw new ArgumentException("Invalid type", nameof(refDataType))
        };

        _logger.LogInformation("OnGet BooksWithOut:\n{sql}", qry.ToQueryString());

        Books = await qry.ToListAsync();

        return Page();

    }
}
