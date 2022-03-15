using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;

public class BooksByAuthorItems
{
    private string _authorname = String.Empty;
    private List<string> _authorlist;
    public int AuthorId { get; set; }
    public string OwnerId { get; set; }
    public List<string> AuthorList
    {
        get => _authorlist;
        set
        {
            _authorlist = value;
            if (value != null && value.Count > 0)
            {
                _authorname = value[0];
            }
        }
    }
    public string AuthorName
    {
        get => _authorname;
        set
        {
            if (AuthorList.Count > 0)
            {
                _authorname = AuthorList[0];
            }
        }

    }
    public int NumBooks { get; set; }
    public int Have { get; set; }
    public int HaveRead { get; set; }

    public int CompareNumBooks(BooksByAuthorItems x, BooksByAuthorItems y)
    {
        int ret = x.NumBooks.CompareTo(y.NumBooks);
        return ret != 0 ? ret : string.Compare(x.AuthorName.ToLower(), y.AuthorName.ToLower());
    }

    public int CompareNumBooksDescending(BooksByAuthorItems y, BooksByAuthorItems x)
    {
        int ret = x.NumBooks.CompareTo(y.NumBooks);
        return ret != 0 ? ret : string.Compare(y.AuthorName.ToLower(), x.AuthorName.ToLower());
    }

}

public class BooksByAuthorModel : BasePageModel
{
    static public class ColSort
    {
        public const string Author_Asc_Sort = "Author_Asc_Sort";
        public const string Author_Desc_Sort = "Author_Desc_Sort";
        public const string Books_Asc_Sort = "Books_Asc_Sort";
        public const string Books_Desc_Sort = "Books_Desc_Sort";
        public const string Have_Asc_Sort = "Have_Asc_Sort";
        public const string Have_Desc_Sort = "Have_Desc_Sort";
        public const string Read_Asc_Sort = "Read_Asc_Sort";
        public const string Read_Desc_Sort = "Read_Desc_Sort";
    }

    public string AuthorSort { get; set; }
    public string BooksSort { get; set; }
    public string HaveSort { get; set; }
    public string ReadSort { get; set; }

    public List<BooksByAuthorItems> Items;

    public int NumAuthors;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public BooksByAuthorModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        AuthorSort = ColSort.Author_Asc_Sort;
        BooksSort = ColSort.Books_Asc_Sort;
        HaveSort = ColSort.Have_Asc_Sort;
        ReadSort = ColSort.Read_Asc_Sort;

    }
    public async Task<IActionResult> OnGetAsync()
    {
#pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
        IQueryable<BooksByAuthorItems> qryReport = from a in _context.Authors.AsNoTracking()
                                                   join l in _context.BooksAuthorsLinks.AsNoTracking() on new { a.OwnerId, a.AuthorId } equals new { l.OwnerId, l.AuthorId } into l2
                                                   from l3 in l2.DefaultIfEmpty()
                                                   join b in _context.Books.AsNoTracking() on new { l3.OwnerId, l3.BookId } equals new { b.OwnerId, b.BookId } into b2
                                                   from b3 in b2.DefaultIfEmpty()
                                                   select new { a.AuthorId, a.OwnerId, a.AuthorName, b3.BookId, b3.Acquired, b3.Read } into x
                                                   group x by new { x.AuthorId, x.OwnerId } into g
                                                   select new BooksByAuthorItems
                                                   {
                                                       AuthorId = g.Key.AuthorId,
                                                       OwnerId = g.Key.OwnerId,
                                                       AuthorList = (List<string>)g.Select(a => a.AuthorName),
                                                       NumBooks = g.Where(b => b.BookId != null).Count(),
                                                       Have = g.Where(b => b.Acquired != null).Count(),
                                                       HaveRead = g.Where(b => b.Read != null).Count()
                                                   };
#pragma warning restore CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
        if (!DataOwner.Equals("All"))
        {
            qryReport = qryReport.Where(o => o.OwnerId.Equals(DataOwner));
        }

        Items = await qryReport.ToListAsync();

        NumAuthors = Items.Count;

        if (NumAuthors == 0)
        {
            return Page();
        }

        Items.Sort((a, b) => a.CompareNumBooksDescending(a, b));

        if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
            BooksSort = sortOrder == ColSort.Books_Asc_Sort ? ColSort.Books_Desc_Sort : ColSort.Books_Asc_Sort;
            HaveSort = sortOrder == ColSort.Have_Asc_Sort ? ColSort.Have_Desc_Sort : ColSort.Have_Asc_Sort;
            ReadSort = sortOrder == ColSort.Read_Asc_Sort ? ColSort.Read_Desc_Sort : ColSort.Read_Asc_Sort;

            switch (sortOrder)
            {
                case ColSort.Author_Asc_Sort:
                    Items.Sort((a, b) => a.AuthorName.ToLower().CompareTo(b.AuthorName.ToLower()));
                    break;
                case ColSort.Author_Desc_Sort:
                    Items.Sort((a, b) => b.AuthorName.ToLower().CompareTo(a.AuthorName.ToLower()));
                    break;
                case ColSort.Books_Asc_Sort:
                    Items.Sort((a, b) => a.CompareNumBooks(a, b));
                    break;
                case ColSort.Books_Desc_Sort:
                    Items.Sort((a, b) => a.CompareNumBooksDescending(a, b));
                    break;
                case ColSort.Have_Asc_Sort:
                    Items.Sort((a, b) => a.Have.CompareTo(b.Have));
                    break;
                case ColSort.Have_Desc_Sort:
                    Items.Sort((a, b) => b.Have.CompareTo(a.Have));
                    break;
                case ColSort.Read_Asc_Sort:
                    Items.Sort((a, b) => a.HaveRead.CompareTo(b.HaveRead));
                    break;
                case ColSort.Read_Desc_Sort:
                    Items.Sort((a, b) => b.HaveRead.CompareTo(a.HaveRead));
                    break;
                default: break;

            }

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

        return File(Export.ExportExcel(Items, User.Identity.Name),
            Export.MIMETypes.Spreadsheet,
            "BooksByAuthor.xlsx");
    }

}
