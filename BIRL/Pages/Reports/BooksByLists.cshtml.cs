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
    public int Bookid { get; set; }
    public string Title { get; set; }
    public Author[] authors { get; set; }
    public string Firstpublished { get; set; }
    public DateTime? Acquired { get; set; }
    public DateTime? Read { get; set; }
    public string Ownerid { get; set; }
    public int? Numlists { get; set; }

}

public class BooksByListsModel : BasePageModel
{
    public BooksByListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<BooksByListsModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, options, logger)
    {
        _options = options;
    }
    #region Properties

    public const string BookID_Asc_Sort = "BookID_Asc_Sort";
    public const string BookID_Desc_Sort = "BookID_Desc_Sort";
    public const string Title_Asc_Sort = "Title_Asc_Sort";
    public const string Title_Desc_Sort = "Title_Desc_Sort";
    public const string Author_Asc_Sort = "Author_Asc_Sort";
    public const string Author_Desc_Sort = "Author_Desc_Sort";
    public const string Published_Asc_Sort = "Published_Asc_Sort";
    public const string Published_Desc_Sort = "Published_Desc_Sort";
    public const string NumLists_Asc_Sort = "NumLists_Asc_Sort";
    public const string NumLists_Desc_Sort = "NumLists_Desc_Sort";
    public const string Acquired_Asc_Sort = "Acquired_Asc_Sort";
    public const string Acquired_Desc_Sort = "Acquired_Desc_Sort";
    public const string Read_Asc_Sort = "Read_Asc_Sort";
    public const string Read_Desc_Sort = "Read_Desc_Sort";

    [BindProperty(SupportsGet = true), Display(Name = "Have")]
    public HaveReadType HaveType { get; set; }

    [BindProperty(SupportsGet = true), Display(Name = "Read")]
    public HaveReadType ReadType { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    [BindProperty(SupportsGet = true), Display(Name = "Lists")]
    public int? MinLists { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? MaxLists { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool FetchAll { get; set; }

    public string BookIDSort { get; set; } = BookID_Asc_Sort;
    public string TitleSort { get; set; } = Title_Asc_Sort;
    public string AuthorSort { get; set; } = Author_Asc_Sort;
    public string PublishedSort { get; set; } = Published_Asc_Sort;
    public string NumListsSort { get; set; } = NumLists_Desc_Sort;
    public string HaveSort { get; set; } = Acquired_Asc_Sort;
    public string ReadSort { get; set; } = Read_Asc_Sort;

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
                    OwnerId = a.OwnerId
                }).OrderBy(a => a.AuthorName).ToArray(),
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

        if (!string.IsNullOrEmpty(sortOrder))
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to default sort.

            BookIDSort = sortOrder == BookID_Asc_Sort ? BookID_Desc_Sort : BookID_Asc_Sort;
            TitleSort = sortOrder == Title_Asc_Sort ? Title_Desc_Sort : Title_Asc_Sort;
            AuthorSort = sortOrder == Author_Asc_Sort ? Author_Desc_Sort : Author_Asc_Sort;
            PublishedSort = sortOrder == Published_Asc_Sort ? Published_Desc_Sort : Published_Asc_Sort;
            NumListsSort = sortOrder == NumLists_Desc_Sort ? NumLists_Asc_Sort : NumLists_Desc_Sort;
            HaveSort = sortOrder == Acquired_Desc_Sort ? Acquired_Asc_Sort : Acquired_Desc_Sort;
            ReadSort = sortOrder == Read_Desc_Sort ? Read_Asc_Sort : Read_Desc_Sort;

            qryReport = sortOrder switch
            {
                BookID_Asc_Sort => qryReport.OrderBy(i => i.Bookid),
                BookID_Desc_Sort => qryReport.OrderByDescending(i => i.Bookid),
                Title_Asc_Sort => qryReport.OrderBy(i => i.Title),
                Title_Desc_Sort => qryReport.OrderByDescending(i => i.Title),
                Author_Asc_Sort => qryReport.OrderBy(i => i.authors[0].AuthorName).ThenByDescending(i => i.Numlists).ThenBy(i => i.Title),
                Author_Desc_Sort => qryReport.OrderByDescending(i => i.authors[0].AuthorName).ThenByDescending(i => i.Numlists).ThenBy(i => i.Title),
                Published_Asc_Sort => qryReport.OrderBy(i => i.Firstpublished).ThenBy(i => i.authors[0].AuthorName).ThenBy(i => i.Title),
                Published_Desc_Sort => qryReport.OrderByDescending(i => i.Firstpublished).ThenBy(i => i.authors[0].AuthorName).ThenBy(i => i.Title),
                NumLists_Asc_Sort => qryReport.OrderBy(i => i.Numlists).ThenBy(i => i.authors[0].AuthorName).ThenBy(i => i.Title),
                NumLists_Desc_Sort => qryReport.OrderByDescending(i => i.Numlists).ThenBy(i => i.authors[0].AuthorName).ThenBy(i => i.Title),
                Acquired_Asc_Sort => qryReport.OrderBy(i => i.Acquired).ThenByDescending(i => i.Numlists),
                Acquired_Desc_Sort => qryReport.OrderByDescending(i => i.Acquired).ThenByDescending(i => i.Numlists),
                Read_Asc_Sort => qryReport.OrderBy(i => i.Read).ThenByDescending(i => i.Numlists),
                Read_Desc_Sort => qryReport.OrderByDescending(i => i.Read).ThenByDescending(i => i.Numlists),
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

        if (!FetchAll)
        {
            int? MaxBooks = _options.MaxBooks;

            if (MaxBooks.HasValue)
            {
                qryReport = qryReport.Take(MaxBooks.Value);
            }
        }

        _logger.LogInformation("OnGet BooksByLists:\n{sql}", qryReport.ToQueryString());

        Items = await qryReport.ToArrayAsync(); //Fetch the records

        numBooks = Items.Length;

        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        FetchAll = true;

        if (MinLists.HasValue && MaxLists.HasValue && MaxLists < MinLists)
        {
            ModelState.AddModelError("MaxLists", "Max must be >= Min lists");
            return Page();
        }
        return await OnGetAsync();
    }

    public async Task<IActionResult> OnPostExport()
    {
        FetchAll = true;
        await OnGetAsync(); //Get the data

        return File(Export.ExportExcel(Items, _context, "Books by Lists", User.Identity.Name),
            Export.MIMETypes.Spreadsheet,
            "BooksByLists.xlsx");
    }

}
