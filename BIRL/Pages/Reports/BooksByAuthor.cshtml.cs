using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Reports;

public class BooksByAuthorItems
{
    private int _numbooks;
    private int _have;
    private int _haveread;
    public int AuthorId { get; set; }
    public string OwnerId { get; set; }
    public string AuthorName { get; set; }
    public int NumBooks => _numbooks;
    public int Have => _have;
    public int HaveRead => _haveread;

    public ICollection<BooksAuthorsLink> BooksAuthorsLinks
    {
        set
        {
            _numbooks = value.Count;
            _have = value.Select(b => b.Book.Acquired).Where(a => a != null).Count();
            _haveread = value.Select(b => b.Book.Read).Where(a => a != null).Count();
        }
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

    public BooksByAuthorItems[] Items;

    public int NumAuthors;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public BooksByAuthorModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        AuthorSort = ColSort.Author_Asc_Sort;
        BooksSort = ColSort.Books_Desc_Sort;
        HaveSort = ColSort.Have_Asc_Sort;
        ReadSort = ColSort.Read_Asc_Sort;

    }
    //For reference, the functionally corresponding SQL Server query is:
    //SELECT dbo.Authors.AuthorId, dbo.Authors.AuthorName, COUNT(dbo.Books.BookId) AS NumBooks, COUNT(dbo.Books.Acquired) AS Have, COUNT(dbo.Books.[Read]) AS [HaveRead], dbo.Authors.OwnerId
    //FROM            dbo.Authors INNER JOIN
    //                            dbo.Books ON dbo.Authors.OwnerId = dbo.Books.OwnerId INNER JOIN

    //                            dbo.BooksAuthorsLink ON dbo.Authors.AuthorId = dbo.BooksAuthorsLink.AuthorId AND dbo.Authors.OwnerId = dbo.BooksAuthorsLink.OwnerId AND dbo.Books.BookId = dbo.BooksAuthorsLink.BookId AND
    //                            dbo.Books.OwnerId = dbo.BooksAuthorsLink.OwnerId
    //GROUP BY dbo.Authors.AuthorId, dbo.Authors.AuthorName, dbo.Authors.OwnerId

    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BooksByAuthorItems> qryReport =
            from a in _context.Authors.Include(a => a.BooksAuthorsLinks).ThenInclude(b => b.Book)
            select new BooksByAuthorItems
            {
                AuthorId = a.AuthorId,
                AuthorName = a.AuthorName,
                OwnerId = a.OwnerId,
                BooksAuthorsLinks = a.BooksAuthorsLinks
            };

        if (!DataOwner.Equals("All"))
        {
            qryReport = qryReport.Where(o => o.OwnerId.Equals(DataOwner));
        }

        Items = await qryReport.AsNoTracking().ToArrayAsync();

        Items = Items.OrderByDescending(l => l.NumBooks).ThenBy(l => l.AuthorName).ToArray();

        NumAuthors = Items.Length;

        if (!string.IsNullOrEmpty(sortOrder))
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
            BooksSort = sortOrder == ColSort.Books_Desc_Sort ? ColSort.Books_Asc_Sort : ColSort.Books_Desc_Sort;
            HaveSort = sortOrder == ColSort.Have_Asc_Sort ? ColSort.Have_Desc_Sort : ColSort.Have_Asc_Sort;
            ReadSort = sortOrder == ColSort.Read_Asc_Sort ? ColSort.Read_Desc_Sort : ColSort.Read_Asc_Sort;

            Items = sortOrder switch
            {
                ColSort.Author_Asc_Sort => Items.OrderBy(l => l.AuthorName).ToArray(),
                ColSort.Author_Desc_Sort => Items.OrderByDescending(l => l.AuthorName).ToArray(),
                ColSort.Books_Asc_Sort => Items.OrderBy(l => l.NumBooks).ThenBy(l => l.AuthorName).ToArray(),
                ColSort.Books_Desc_Sort => Items.OrderByDescending(l => l.NumBooks).ThenBy(l => l.AuthorName).ToArray(),
                ColSort.Have_Asc_Sort => Items.OrderBy(l => l.Have).ToArray(),
                ColSort.Have_Desc_Sort => Items.OrderByDescending(l => l.Have).ToArray(),
                ColSort.Read_Asc_Sort => Items.OrderBy(l => l.HaveRead).ToArray(),
                ColSort.Read_Desc_Sort => Items.OrderByDescending(l => l.HaveRead).ToArray(),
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

        return File(Export.ExportExcel(Items, User.Identity.Name, "Books by Author"),
            Export.MIMETypes.Spreadsheet,
            "BooksByAuthor.xlsx");
    }

}
