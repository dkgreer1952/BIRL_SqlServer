namespace BIRL.Pages.Reports;

public enum HaveReadType
{
    Any,
    Yes,
    No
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

    public BirlBooks[] Items;

    public int numBooks { get; set; }

    #endregion
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BirlBooks> qryReport =
            from b in _context.BirlBooks.AsNoTracking()
            orderby b.NumLists descending, b.AuthorName, b.Title
            select b;


        if (!DataOwner.Equals("All"))
        {
            qryReport = qryReport.Where(o => o.OwnerId.Equals(DataOwner));
        }

        if (!FetchAll)
        {
            var qryMaxBooks = from o in _context.Options
                              where o.ConfigCategory.Equals("OPTION")
                              && o.ConfigKey.Equals("MaxBooks")
                              && o.OwnerId.Equals(DataOwner)
                              select o.ConfigValue;

            if (int.TryParse(await qryMaxBooks.FirstOrDefaultAsync(), out int MaxBooks))
            {
                qryReport = qryReport.Take(MaxBooks);
            }
        }

        //Filtering
        if (MinLists.HasValue)
        {
            qryReport = qryReport.Where(i => i.NumLists >= MinLists);

            if (MaxLists.HasValue && MaxLists >= MinLists)
            {
                qryReport = qryReport.Where(i => i.NumLists <= MaxLists);
            }
        }
        else if (MaxLists.HasValue)
        {
            qryReport = qryReport.Where(i => i.NumLists <= MaxLists);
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
                ColSort.BookID_Asc_Sort => qryReport.OrderBy(i => i.BookId),
                ColSort.BookID_Desc_Sort => qryReport.OrderByDescending(i => i.BookId),
                ColSort.Title_Asc_Sort => qryReport.OrderBy(i => i.Title),
                ColSort.Title_Desc_Sort => qryReport.OrderByDescending(i => i.Title),
                ColSort.Author_Asc_Sort => qryReport.OrderBy(i => i.AuthorName).ThenByDescending(i => i.NumLists).ThenBy(i => i.Title),
                ColSort.Author_Desc_Sort => qryReport.OrderByDescending(i => i.AuthorName).ThenByDescending(i => i.NumLists).ThenBy(i => i.Title),
                ColSort.Published_Asc_Sort => qryReport.OrderBy(i => i.FirstPublished).ThenBy(i => i.AuthorName).ThenBy(i => i.Title),
                ColSort.Published_Desc_Sort => qryReport.OrderByDescending(i => i.FirstPublished).ThenBy(i => i.AuthorName).ThenBy(i => i.Title),
                ColSort.NumLists_Asc_Sort => qryReport.OrderBy(i => i.NumLists).ThenBy(i => i.AuthorName).ThenBy(i => i.Title),
                ColSort.NumLists_Desc_Sort => qryReport.OrderByDescending(i => i.NumLists).ThenBy(i => i.AuthorName).ThenBy(i => i.Title),
                ColSort.Acquired_Asc_Sort => qryReport.OrderBy(i => i.Acquired).ThenByDescending(i => i.NumLists),
                ColSort.Acquired_Desc_Sort => qryReport.OrderByDescending(i => i.Acquired).ThenByDescending(i => i.NumLists),
                ColSort.Read_Asc_Sort => qryReport.OrderBy(i => i.Read).ThenByDescending(i => i.NumLists),
                ColSort.Read_Desc_Sort => qryReport.OrderByDescending(i => i.Read).ThenByDescending(i => i.NumLists),
                _ => null //Invalid sortOrder parameter
            };
        }

        //end sorting

        if (qryReport is null)
        {
            return NotFound();
        }

        Items = await qryReport.ToArrayAsync(); //Fetch the records
        numBooks = Items.Length;

        return Page();
    }

    public async Task<IActionResult> OnPost()
    {
        FetchAll = true;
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
