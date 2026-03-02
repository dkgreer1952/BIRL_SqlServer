using BIRL.Pages.Reports;

namespace BIRL.Pages.Booklists;

public class BooklistItem
{
    public int Listid { get; set; }
    public string Listname { get; set; }
    public string Description { get; set; }
    public string Listurl { get; set; }
    public string Ownerid { get; set; }
    public int? Importance { get; set; }
    public string Completed { get; set; }
    public int NumBooks { get; set; }
}
public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<IndexModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public const string ListId_Asc = "ListId_Asc";
    public const string ListId_Desc = "ListId_Desc";
    public const string ListName_Asc = "ListName_Asc";
    public const string ListName_Desc = "ListName_Desc";
    public const string Description_Asc = "Description_Asc";
    public const string Description_Desc = "Description_Desc";
    public const string Importance_Asc = "Importance_Asc";
    public const string Importance_Desc = "Importance_Desc";
    public const string Completed_Asc = "Completed_Asc";
    public const string Completed_Desc = "Completed_Desc";
    public const string NumBooks_Asc = "NumBooks_Asc";
    public const string NumBooks_Desc = "NumBooks_Desc";

    public int NumLists;
    public string ListIdSort { get; set; } = ListId_Desc;
    public string ListNameSort { get; set; } = ListName_Asc;
    public string DescriptionSort { get; set; } = Description_Asc;
    public string ImportanceSort { get; set; } = Importance_Asc;
    public string CompletedSort { get; set; } = Completed_Asc;
    public string NumBooksSort { get; set; } = NumBooks_Desc;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }


    public BooklistItem[] booklists;
    public BooklistItem booklist;
    public async Task<IActionResult> OnGetAsync()
    {
        //IQueryable<BooklistItem> qryListReport = from l in _context.Lists
        //                                         orderby l.ListName
        //                                         select new BooklistItem
        //                                         {
        //                                             Listid = l.ListId,
        //                                             Listname = l.ListName,
        //                                             Description = l.Description,
        //                                             Listurl = l.ListUrl,
        //                                             Completed = l.Status,
        //                                             Ownerid = l.OwnerId,
        //                                             NumBooks = l.BooksListsLinks.Count
        //                                         };

        IQueryable<BooklistItem> qryListReport =
            from booklists in _context.Lists.Select(l => new { l.ListId, l.OwnerId })
            join listLinks in _context.BooksListsLinks
            on new { booklists.OwnerId, booklists.ListId } equals new { listLinks.OwnerId, listLinks.ListId } into linksGrp
            from link in linksGrp.DefaultIfEmpty()
            select new { booklists, link } into listGrp
            group listGrp by new { listGrp.booklists.ListId, listGrp.booklists.OwnerId } into grp1
            select new
            {
                grp1.Key.ListId,
                grp1.Key.OwnerId,
                numbooks = grp1.Count(g => g.link != null)
            } into grp2
            join list in _context.Lists on new { grp2.ListId, grp2.OwnerId } equals new { list.ListId, list.OwnerId }
            orderby list.ListName
            select new BooklistItem
            {
                Listid = list.ListId,
                Listname = list.ListName,
                Importance = list.Importance,
                Description = list.Description,
                Listurl = list.ListUrl,
                Completed = list.Status,
                Ownerid = list.OwnerId,
                NumBooks = grp2.numbooks
            };

        if (!DataOwner.Equals("All"))
        {
            qryListReport = qryListReport.Where(l => l.Ownerid.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(sortOrder))
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            ListIdSort = sortOrder == ListId_Desc ? ListId_Asc : ListId_Desc;
            ListNameSort = sortOrder == ListName_Asc ? ListName_Desc : ListName_Asc;
            DescriptionSort = sortOrder == Description_Asc ? Description_Desc : Description_Asc;
            ImportanceSort = sortOrder == Importance_Asc ? Importance_Desc : Importance_Asc;
            CompletedSort = sortOrder == Completed_Asc ? Completed_Desc : Completed_Asc;
            NumBooksSort = sortOrder == NumBooks_Desc ? NumBooks_Asc : NumBooks_Desc;

            qryListReport = sortOrder switch
            {
                ListId_Asc => qryListReport.OrderBy(l => l.Listid),
                ListId_Desc => qryListReport.OrderByDescending(l => l.Listid),
                ListName_Asc => qryListReport.OrderBy(l => l.Listname),
                ListName_Desc => qryListReport.OrderByDescending(l => l.Listname),
                Description_Asc => qryListReport.OrderBy(l => l.Description),
                Description_Desc => qryListReport.OrderByDescending(l => l.Description),
                Importance_Asc => qryListReport.OrderBy(l => l.Importance == null ? 1 : 0)
                .ThenBy(l => l.Importance).ThenBy(l => l.Listname),
                Importance_Desc => qryListReport.OrderByDescending(l => l.Importance != null)
                .ThenByDescending(l => l.Importance).ThenBy(l => l.Listname),
                Completed_Asc => qryListReport.OrderBy(l => l.Completed == null).ThenBy(l => l.Completed).ThenBy(l => l.Listname),
                Completed_Desc => qryListReport.OrderByDescending(l => l.Completed != null).ThenByDescending(l => l.Completed).ThenBy(l => l.Listname),
                NumBooks_Asc => qryListReport.OrderBy(l => l.NumBooks),
                NumBooks_Desc => qryListReport.OrderByDescending(l => l.NumBooks),
                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryListReport is null)
        {
            return NotFound();
        }

        _logger.LogInformation("OnGet Booklists:\n{sql}", qryListReport.ToQueryString());

        booklists = await qryListReport.AsNoTracking().ToArrayAsync();
        NumLists = booklists.Length;

        return Page();
    }

    public PartialViewResult OnGetBooklistRowPartial(int id, string owner)
    {
        IQueryable<BooklistItem> qryListRow = from l in _context.Lists
                                              .Where(l => l.ListId == id && l.OwnerId == owner)
                                              select new BooklistItem
                                              {
                                                  Listid = l.ListId,
                                                  Listname = l.ListName,
                                                  Description = l.Description,
                                                  Listurl = l.ListUrl,
                                                  Importance = l.Importance,
                                                  Completed = l.Status,
                                                  Ownerid = l.OwnerId,
                                                  NumBooks = l.BooksListsLinks.Count
                                              };

        booklist = qryListRow.AsNoTracking().FirstOrDefault();

        return Partial("_BooklistRowPartial", booklist);
    }

    public async Task<IActionResult> OnPostExportAsync()
    {
        //Build and return an Excel spreadsheet

        if (DataOwner.Equals("All"))
        {
            ShowError("Select a specific user before exporting.");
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

