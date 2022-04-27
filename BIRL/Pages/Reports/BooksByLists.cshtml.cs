using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;

public class BooksByListsItem
{
    private int _numlists = 0;
    private string _authorname;
    public int Bookid { get; set; }
    public string Title { get; set; }
    public string Authorname => _authorname;
    public string Firstpublished { get; set; }
    public int Numlists => _numlists;
    public string Have { get; set; }
    public string Read { get; set; }
    public string Ownerid { get; set; }
    public ICollection<BooksAuthorsLink> Authors
    {
        set
        {
            _authorname = string.Join("; ", value.OrderBy(a => a.Author.AuthorName).Select(a => a.Author.AuthorName));
        }
    }
    public ICollection<BooksListsLink> Lists
    {
        set
        {
            _numlists = value.Count;
        }
    }
}

public class BooksByListsModel : BasePageModel
{
    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public string BookIDSort { get; set; }
    public string TitleSort { get; set; }
    public string AuthorSort { get; set; }
    public string PublishedSort { get; set; }
    public string NumListsSort { get; set; }
    public string HaveSort { get; set; }
    public string ReadSort { get; set; }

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
        public const string Have_Asc_Sort = "Have_Asc_Sort";
        public const string Have_Desc_Sort = "Have_Desc_Sort";
        public const string Read_Asc_Sort = "Read_Asc_Sort";
        public const string Read_Desc_Sort = "Read_Desc_Sort";
    }

    public BooksByListsItem[] Items;

    public int numBooks { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkDontHave { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkNotRead { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkOnList { get; set; }

    public BooksByListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        BookIDSort = ColSort.BookID_Asc_Sort;
        TitleSort = ColSort.Title_Asc_Sort;
        AuthorSort = ColSort.Author_Asc_Sort;
        PublishedSort = ColSort.Published_Asc_Sort;
        NumListsSort = ColSort.NumLists_Desc_Sort;
        HaveSort = ColSort.Have_Desc_Sort;
        ReadSort = ColSort.Read_Desc_Sort;

        chkOnList = true; //Default filters
    }
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BooksByListsItem> qryReport =
            from b in _context.Books
            .Include(l => l.BooksAuthorsLinks).ThenInclude(a => a.Author)
            .Include(l => l.BooksListsLinks)
            select new BooksByListsItem
            {
                Bookid = b.BookId,
                Ownerid = b.OwnerId,
                Title = b.Title,
                Firstpublished = b.FirstPublished,
                Have = b.Acquired != null ? "X" : string.Empty,
                Read = b.Read != null ? "X" : string.Empty,
                Authors = b.BooksAuthorsLinks,
                Lists = b.BooksListsLinks
            };


        if (!DataOwner.Equals("All"))
        {
            qryReport = qryReport.Where(o => o.Ownerid.Equals(DataOwner));
        }

        Items = await qryReport.AsNoTracking().ToArrayAsync();

        //Filtering
        if (chkDontHave)
        {
            Items = Items.Where(i => string.IsNullOrEmpty(i.Have)).ToArray();
        }

        if (chkNotRead)
        {
            Items = Items.Where(i => string.IsNullOrEmpty(i.Read)).ToArray();
        }

        if (chkOnList)
        {
            Items = Items.Where(i => i.Numlists > 0).ToArray();
        }

        Items = Items
            .OrderByDescending(i => i.Numlists)
            .ThenBy(i => i.Authorname.ToLower())
            .ThenBy(i => i.Title.ToLower())
            .ToArray();

        numBooks = Items.Length;

        if (!string.IsNullOrEmpty(sortOrder))
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to default sort.

            BookIDSort = sortOrder == ColSort.BookID_Asc_Sort ? ColSort.BookID_Desc_Sort : ColSort.BookID_Asc_Sort;
            TitleSort = sortOrder == ColSort.Title_Asc_Sort ? ColSort.Title_Desc_Sort : ColSort.Title_Asc_Sort;
            AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
            PublishedSort = sortOrder == ColSort.Published_Asc_Sort ? ColSort.Published_Desc_Sort : ColSort.Published_Asc_Sort;
            NumListsSort = sortOrder == ColSort.NumLists_Desc_Sort ? ColSort.NumLists_Asc_Sort : ColSort.NumLists_Desc_Sort;
            HaveSort = sortOrder == ColSort.Have_Desc_Sort ? ColSort.Have_Asc_Sort : ColSort.Have_Desc_Sort;
            ReadSort = sortOrder == ColSort.Read_Desc_Sort ? ColSort.Read_Asc_Sort : ColSort.Read_Desc_Sort;

            Items = sortOrder switch
            {
                ColSort.BookID_Asc_Sort => Items.OrderBy(i => i.Bookid).ToArray(),
                ColSort.BookID_Desc_Sort => Items.OrderByDescending(i => i.Bookid).ToArray(),
                ColSort.Title_Asc_Sort => Items.OrderBy(i => i.Title.ToLower()).ToArray(),
                ColSort.Title_Desc_Sort => Items.OrderByDescending(i => i.Title.ToLower()).ToArray(),
                ColSort.Author_Asc_Sort => Items.OrderBy(i => i.Authorname.ToLower()).ThenByDescending(i => i.Numlists).ThenBy(i => i.Title.ToLower()).ToArray(),
                ColSort.Author_Desc_Sort => Items.OrderByDescending(i => i.Authorname.ToLower()).ThenByDescending(i => i.Numlists).ThenBy(i => i.Title.ToLower()).ToArray(),
                ColSort.Published_Asc_Sort => Items.OrderBy(i => i.Firstpublished).ThenBy(i => i.Authorname.ToLower()).ThenBy(i => i.Title.ToLower()).ToArray(),
                ColSort.Published_Desc_Sort => Items.OrderByDescending(i => i.Firstpublished).ThenBy(i => i.Authorname.ToLower()).ThenBy(i => i.Title.ToLower()).ToArray(),
                ColSort.NumLists_Asc_Sort => Items.OrderBy(i => i.Numlists).ThenBy(i => i.Authorname.ToLower()).ThenBy(i => i.Title.ToLower()).ToArray(),
                ColSort.NumLists_Desc_Sort => Items.OrderByDescending(i => i.Numlists).ThenBy(i => i.Authorname.ToLower()).ThenBy(i => i.Title.ToLower()).ToArray(),
                ColSort.Have_Asc_Sort => Items.OrderBy(i => i.Have).ThenByDescending(i => i.Numlists).ToArray(),
                ColSort.Have_Desc_Sort => Items.OrderByDescending(i => i.Have).ThenByDescending(i => i.Numlists).ToArray(),
                ColSort.Read_Asc_Sort => Items.OrderBy(i => i.Read).ThenByDescending(i => i.Numlists).ToArray(),
                ColSort.Read_Desc_Sort => Items.OrderByDescending(i => i.Read).ThenByDescending(i => i.Numlists).ToArray(),
                _ => null //Invalid sortOrder parameter
            };
        }

        if (Items is null)
        {
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        return await OnGetAsync();
    }

    public async Task<IActionResult> OnPostExport()
    {
        await OnGetAsync(); //Get the data

        return File(Export.ExportExcel(Items, _context, User.Identity.Name),
            Export.MIMETypes.Spreadsheet,
            "BooksByLists.xlsx");
    }

}
