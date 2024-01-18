using BIRL.Pages.Books;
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
    public string Authorname { get; set; }
    public AuthorBooks[] authors { get; set; }
    public string Firstpublished { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
    public DateTime? Acquired { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
    public DateTime? Read { get; set; }
    public string Ownerid { get; set; }
    public decimal? Numlists { get; set; }

}

public class BooksByListsModel : BasePageModel
{
    public BooksByListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService) { }
    #region Properties
    static public class ColSort
    {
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
    }

    [BindProperty(SupportsGet = true)]
    public HaveReadType HaveType { get; set; }

    [BindProperty(SupportsGet = true)]
    public HaveReadType ReadType { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? MinLists { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? MaxLists { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool FetchAll { get; set; }

    public string BookIDSort { get; set; } = ColSort.BookID_Asc_Sort;
    public string TitleSort { get; set; } = ColSort.Title_Asc_Sort;
    public string AuthorSort { get; set; } = ColSort.Author_Asc_Sort;
    public string PublishedSort { get; set; } = ColSort.Published_Asc_Sort;
    public string NumListsSort { get; set; } = ColSort.NumLists_Desc_Sort;
    public string HaveSort { get; set; } = ColSort.Acquired_Desc_Sort;
    public string ReadSort { get; set; } = ColSort.Read_Desc_Sort;

    public BooksAndAuthors[] Items;

    public int numBooks { get; set; }

    #endregion
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BooksAndAuthors> qryReport =
            from b in _context.BirlBooks.AsNoTracking()
            orderby b.NumLists descending, b.AuthorName, b.Title
            select new BooksAndAuthors
            {
                Bookid = b.BookId,
                Title = b.Title,
                Authorname = b.AuthorName,
                Firstpublished = b.FirstPublished,
                Acquired = b.Acquired,
                Read = b.Read,
                Ownerid = b.OwnerId,
                Numlists = b.NumLists
            };

        if (!DataOwner.Equals("All"))
        {
            qryReport = qryReport.Where(o => o.Ownerid.Equals(DataOwner));
        }

        if (!FetchAll)
        {
            var optionsValues = new OptionsValues(_context, DataOwner);

            int? MaxBooks = optionsValues.MaxBooks;

            if (MaxBooks is not null)
            {
                qryReport = qryReport.Take(MaxBooks.Value);
            }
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

            BookIDSort = sortOrder == ColSort.BookID_Asc_Sort ? ColSort.BookID_Desc_Sort : ColSort.BookID_Asc_Sort;
            TitleSort = sortOrder == ColSort.Title_Asc_Sort ? ColSort.Title_Desc_Sort : ColSort.Title_Asc_Sort;
            AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
            PublishedSort = sortOrder == ColSort.Published_Asc_Sort ? ColSort.Published_Desc_Sort : ColSort.Published_Asc_Sort;
            NumListsSort = sortOrder == ColSort.NumLists_Desc_Sort ? ColSort.NumLists_Asc_Sort : ColSort.NumLists_Desc_Sort;
            HaveSort = sortOrder == ColSort.Acquired_Desc_Sort ? ColSort.Acquired_Asc_Sort : ColSort.Acquired_Desc_Sort;
            ReadSort = sortOrder == ColSort.Read_Desc_Sort ? ColSort.Read_Asc_Sort : ColSort.Read_Desc_Sort;

            qryReport = sortOrder switch
            {
                ColSort.BookID_Asc_Sort => qryReport.OrderBy(i => i.Bookid),
                ColSort.BookID_Desc_Sort => qryReport.OrderByDescending(i => i.Bookid),
                ColSort.Title_Asc_Sort => qryReport.OrderBy(i => i.Title),
                ColSort.Title_Desc_Sort => qryReport.OrderByDescending(i => i.Title),
                ColSort.Author_Asc_Sort => qryReport.OrderBy(i => i.Authorname).ThenByDescending(i => i.Numlists).ThenBy(i => i.Title),
                ColSort.Author_Desc_Sort => qryReport.OrderByDescending(i => i.Authorname).ThenByDescending(i => i.Numlists).ThenBy(i => i.Title),
                ColSort.Published_Asc_Sort => qryReport.OrderBy(i => i.Firstpublished).ThenBy(i => i.Authorname).ThenBy(i => i.Title),
                ColSort.Published_Desc_Sort => qryReport.OrderByDescending(i => i.Firstpublished).ThenBy(i => i.Authorname).ThenBy(i => i.Title),
                ColSort.NumLists_Asc_Sort => qryReport.OrderBy(i => i.Numlists).ThenBy(i => i.Authorname).ThenBy(i => i.Title),
                ColSort.NumLists_Desc_Sort => qryReport.OrderByDescending(i => i.Numlists).ThenBy(i => i.Authorname).ThenBy(i => i.Title),
                ColSort.Acquired_Asc_Sort => qryReport.OrderBy(i => i.Acquired).ThenByDescending(i => i.Numlists),
                ColSort.Acquired_Desc_Sort => qryReport.OrderByDescending(i => i.Acquired).ThenByDescending(i => i.Numlists),
                ColSort.Read_Asc_Sort => qryReport.OrderBy(i => i.Read).ThenByDescending(i => i.Numlists),
                ColSort.Read_Desc_Sort => qryReport.OrderByDescending(i => i.Read).ThenByDescending(i => i.Numlists),
                _ => null //Invalid sortOrder parameter
            };
        }

        //end sorting

        if (qryReport is null)
        {
            return NotFound();
        }

        Items = await qryReport.ToArrayAsync(); //Fetch the records

        //Now augment each record with the author(s)

        var qryAuthorsAndBooks = from a in _context.BooksAuthorsLinks
                                 select new AuthorBooks(a.AuthorId, a.Author.AuthorName, a.BookId, a.OwnerId);

        var allAuthors = await qryAuthorsAndBooks.AsNoTracking().ToListAsync();

        foreach (var book in Items)
        {
            book.authors =
            [
                .. allAuthors.Where(b => b.Owner.Equals(book.Ownerid) && b.BookId.Equals(book.Bookid))
                                                        .OrderBy(a => a.AuthorName),
            ];
        }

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
