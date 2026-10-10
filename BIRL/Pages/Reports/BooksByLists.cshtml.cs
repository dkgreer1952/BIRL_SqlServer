using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Reports;

public enum HaveReadType
{
    Any,
    Yes,
    No
}

public class BooksAndAuthors
{
    [Display(Name = "Id")] public int Bookid { get; set; }
    public string Title { get; set; }
    [Display(Name = "Author")] public Author[] authors { get; set; }
    [Display(Name = "Published")] public string Firstpublished { get; set; }
    public DateTime? Acquired { get; set; }
    public DateTime? Read { get; set; }
    public string Ownerid { get; set; }
    [Display(Name = "Lists")] public decimal? Numlists { get; set; }
}

public class BooksByListsModel : BasePageModel
{
    public BooksByListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<BooksByListsModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, options, logger)
    {
    }
    #region Properties

    //Column names
    const string Id = "Id";
    const string Title = "Title";
    const string Author = "Author";
    const string Published = "Published";
    const string Lists = "Lists";
    const string Acquired = "Acquired";
    const string Read = "Read";

    public readonly SortColumn[] Cols =
    [
        //new SortColumn(Id, desc, SortType.Numeric),
        new SortColumn(Id, desc),
        new SortColumn(Title, asc),
        new SortColumn(Author, asc),
        new SortColumn(Published, asc),
        new SortColumn(Lists, asc),
        new SortColumn(Acquired, asc),
        new SortColumn(Read, asc)
    ];

    [BindProperty(SupportsGet = true), Display(Name = "Have")]
    public HaveReadType HaveType { get; set; }

    [BindProperty(SupportsGet = true), Display(Name = "Read")]
    public HaveReadType ReadType { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortCol { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortDir { get; set; }

    [BindProperty(SupportsGet = true), Display(Name = "Lists")]
    public int? MinLists { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? MaxLists { get; set; }

    public BooksAndAuthors[] Items;

    public int numBooks { get; set; }

    #endregion
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BooksAndAuthors> qryReport =
            from b in _context.Books.AsNoTracking()
            select new BooksAndAuthors
            {
                Bookid = b.BookId,
                Title = b.Title,
                authors = b.BooksAuthorsLinks.Select(a => new Author
                {
                    AuthorId = a.AuthorId,
                    AuthorName = a.Author.AuthorName,
                    Role = a.Author.Role,
                    OwnerId = a.OwnerId
                }).OrderBy(a => a.Role != null).ThenBy(a => a.Role).ThenBy(a => a.AuthorName).ToArray(),
                Firstpublished = b.FirstPublished,
                Acquired = b.Acquired,
                Read = b.Read,
                Ownerid = b.OwnerId,
                Numlists = b.BooksListsLinks.Count
            };

        if (!DataOwner.Equals("All"))
        {
            qryReport = qryReport.Where(o => o.Ownerid.Equals(DataOwner));
        }

        //Filtering
        if (MinLists.HasValue)
        {
            qryReport = qryReport.Where(i => i.Numlists >= MinLists);
        }

        if (MaxLists.HasValue)
        {
            qryReport = qryReport.Where(i => i.Numlists <= MaxLists);
        }

        if (HaveType == HaveReadType.No)
        {
            qryReport = qryReport.Where(i => i.Acquired == null);
        }
        else if (HaveType == HaveReadType.Yes)
        {
            qryReport = qryReport.Where(i => i.Acquired != null);
        }

        if (ReadType == HaveReadType.No)
        {
            qryReport = qryReport.Where(i => i.Read == null);
        }
        else if (ReadType == HaveReadType.Yes)
        {
            qryReport = qryReport.Where(i => i.Read != null);
        }

        //end filtering

        //Sorting

        if (!string.IsNullOrEmpty(sortCol))
        {
            qryReport = (sortCol, sortDir) switch
            {
                (Id, asc) => qryReport.OrderBy(i => i.Bookid),
                (Id, desc) => qryReport.OrderByDescending(i => i.Bookid),
                (Title, asc) => qryReport.OrderBy(i => i.Title),
                (Title, desc) => qryReport.OrderByDescending(i => i.Title),
                (Author, asc) => qryReport.OrderBy(i => i.authors[0].AuthorName).ThenByDescending(i => i.Numlists).ThenBy(i => i.Title),
                (Author, desc) => qryReport.OrderByDescending(i => i.authors[0].AuthorName).ThenByDescending(i => i.Numlists).ThenBy(i => i.Title),
                (Published, asc) => qryReport.OrderBy(i => i.Firstpublished).ThenBy(i => i.authors[0].AuthorName).ThenBy(i => i.Title),
                (Published, desc) => qryReport.OrderByDescending(i => i.Firstpublished).ThenBy(i => i.authors[0].AuthorName).ThenBy(i => i.Title),
                (Lists, asc) => qryReport.OrderBy(i => i.Numlists).ThenBy(i => i.authors[0].AuthorName).ThenBy(i => i.Title),
                (Lists, desc) => qryReport.OrderByDescending(i => i.Numlists).ThenBy(i => i.authors[0].AuthorName).ThenBy(i => i.Title),
                (Acquired, asc) => qryReport.OrderBy(i => i.Acquired).ThenByDescending(i => i.Numlists),
                (Acquired, desc) => qryReport.OrderByDescending(i => i.Acquired).ThenByDescending(i => i.Numlists),
                (Read, asc) => qryReport.OrderBy(i => i.Read).ThenByDescending(i => i.Numlists),
                (Read, desc) => qryReport.OrderByDescending(i => i.Read).ThenByDescending(i => i.Numlists),
                _ => null //Invalid sortOrder parameter
            };
        }
        else //default sort
        {
            qryReport = qryReport.OrderByDescending(b => b.Numlists).ThenBy(b => b.authors[0].AuthorName).ThenBy(b => b.Title);
        }

        //end sorting

        if (qryReport is null)
        {
            return NotFound();
        }

        bool isFiltered = HaveType != HaveReadType.Any || ReadType != HaveReadType.Any ||
            MinLists.HasValue || MaxLists.HasValue;

        if (!isFiltered && _options.MaxBooks.HasValue)
        {
            qryReport = qryReport.Take(_options.MaxBooks.Value);
        }

        _logger.LogInformation("OnGet BooksByLists:\n{sql}", qryReport.ToQueryString());

        Items = await qryReport.ToArrayAsync(); //Fetch the records

        numBooks = Items.Length;

        return Page();
    }
    public async Task<IActionResult> OnPostExport()
    {
        await OnGetAsync(); //Get the data

        return File(Export.ExportExcel(Items, _context, "Books by Lists", User.Identity.Name),
            Export.MIMETypes.Spreadsheet,
            "BooksByLists.xlsx");
    }

}
