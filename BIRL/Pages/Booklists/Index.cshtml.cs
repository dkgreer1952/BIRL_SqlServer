using BIRL.Pages.Reports;

namespace BIRL.Pages.Booklists;

public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }
    static public class ColSort
    {
        public const string ListId_Asc_Sort = "ListId_Asc_Sort";
        public const string ListId_Desc_Sort = "ListId_Desc_Sort";
        public const string ListName_Asc_Sort = "ListName_Asc_Sort";
        public const string ListName_Desc_Sort = "ListName_Desc_Sort";
        public const string Description_Asc_Sort = "Description_Asc_Sort";
        public const string Description_Desc_Sort = "Description_Desc_Sort";
        public const string Completed_Asc_Sort = "Completed_Asc_Sort";
        public const string Completed_Desc_Sort = "Completed_Desc_Sort";
        public const string NumBooks_Asc_Sort = "NumBooks_Asc_Sort";
        public const string NumBooks_Desc_Sort = "NumBooks_Desc_Sort";
    }

    public int NumLists;
    public string ListIdSort { get; set; } = ColSort.ListId_Asc_Sort;
    public string ListNameSort { get; set; } = ColSort.ListName_Asc_Sort;
    public string DescriptionSort { get; set; } = ColSort.Description_Asc_Sort;
    public string CompletedSort { get; set; } = ColSort.Completed_Desc_Sort;
    public string NumBooksSort { get; set; } = ColSort.NumBooks_Asc_Sort;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }


    public List[] booklists;
    public List booklist;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<List> qryListReport = from l in _context.Lists
                                    .Include(l => l.BooksListsLinks)
                                         orderby l.ListName
                                         select l;

        if (!DataOwner.Equals("All"))
        {
            qryListReport = qryListReport.Where(l => l.OwnerId.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(sortOrder))
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            ListIdSort = sortOrder == ColSort.ListId_Asc_Sort ? ColSort.ListId_Desc_Sort : ColSort.ListId_Asc_Sort;
            ListNameSort = sortOrder == ColSort.ListName_Asc_Sort ? ColSort.ListName_Desc_Sort : ColSort.ListName_Asc_Sort;
            DescriptionSort = sortOrder == ColSort.Description_Asc_Sort ? ColSort.Description_Desc_Sort : ColSort.Description_Asc_Sort;
            CompletedSort = sortOrder == ColSort.Completed_Asc_Sort ? ColSort.Completed_Desc_Sort : ColSort.Completed_Asc_Sort;
            NumBooksSort = sortOrder == ColSort.NumBooks_Asc_Sort ? ColSort.NumBooks_Desc_Sort : ColSort.NumBooks_Asc_Sort;

            qryListReport = sortOrder switch
            {
                ColSort.ListId_Asc_Sort => qryListReport.OrderBy(l => l.ListId),
                ColSort.ListId_Desc_Sort => qryListReport.OrderByDescending(l => l.ListId),
                ColSort.ListName_Asc_Sort => qryListReport.OrderBy(l => l.ListName),
                ColSort.ListName_Desc_Sort => qryListReport.OrderByDescending(l => l.ListName),
                ColSort.Description_Asc_Sort => qryListReport.OrderBy(l => l.Description),
                ColSort.Description_Desc_Sort => qryListReport.OrderByDescending(l => l.Description),
                ColSort.Completed_Asc_Sort => qryListReport.OrderBy(l => l.Status == null).ThenBy(l => l.Status).ThenBy(l => l.ListName),
                ColSort.Completed_Desc_Sort => qryListReport.OrderByDescending(l => l.Status != null).ThenByDescending(l => l.Status).ThenBy(l => l.ListName),
                ColSort.NumBooks_Asc_Sort => qryListReport.OrderBy(l => l.BooksListsLinks.Count),
                ColSort.NumBooks_Desc_Sort => qryListReport.OrderByDescending(l => l.BooksListsLinks.Count),
                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryListReport is null)
        {
            return NotFound();
        }

        booklists = await qryListReport.AsNoTracking().ToArrayAsync();
        NumLists = booklists.Length;

        return Page();
    }

    public PartialViewResult OnGetBooklistRowPartial(int id, string owner)
    {
        booklist = _context.Lists.Find(id, owner);
        return Partial("_BooklistRowPartial", booklist);
    }

    public async Task<IActionResult> OnPostExportAsync()
    {
        //Build and return an Excel spreadsheet

        if (DataOwner.Equals("All"))
        {
            ReportError("Select a specific user before exporting.");
            return Page();
        }
        else
        {
            await OnGetAsync();

            string header = "Booklists";

            return File(Export.ExportExcel(booklists, header, User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                $"{header}.xlsx");

        }
    }
}

