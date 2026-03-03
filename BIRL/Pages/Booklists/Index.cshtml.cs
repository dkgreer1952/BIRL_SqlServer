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

    //Column names
    const string Id = "Id";
    const string Name = "Name";
    const string Description = "Description";
    const string Importance = "Importance";
    const string Completed = "Completed";
    const string Books = "Books";

    public readonly SortColumn[] Cols =
    [
        new SortColumn(Id, desc),
        new SortColumn(Name, asc),
        new SortColumn(Description, asc),
        new SortColumn(Importance, asc),
        new SortColumn(Completed, asc),
        new SortColumn(Books, desc)
    ];

    public int NumLists;

    [BindProperty(SupportsGet = true)]
    public string sortCol { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortDir { get; set; }

    public BooklistItem[] booklists;
    public BooklistItem booklist;
    public async Task<IActionResult> OnGetAsync()
    {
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

        if (!string.IsNullOrEmpty(sortCol))
        {

            qryListReport = (sortCol, sortDir) switch
            {
                (Id, asc) => qryListReport.OrderBy(l => l.Listid),
                (Id, desc) => qryListReport.OrderByDescending(l => l.Listid),
                (Name, asc) => qryListReport.OrderBy(l => l.Listname),
                (Name, desc) => qryListReport.OrderByDescending(l => l.Listname),
                (Description, asc) => qryListReport.OrderBy(l => l.Description),
                (Description, desc) => qryListReport.OrderByDescending(l => l.Description),
                (Importance, asc) => qryListReport.OrderBy(l => l.Importance).ThenBy(l => l.Listname),
                (Importance, desc) => qryListReport.OrderByDescending(l => l.Importance != null)
                .ThenByDescending(l => l.Importance).ThenBy(l => l.Listname),
                (Completed, asc) => qryListReport.OrderBy(l => l.Completed == null).ThenBy(l => l.Completed).ThenBy(l => l.Listname),
                (Completed, desc) => qryListReport.OrderByDescending(l => l.Completed != null).ThenByDescending(l => l.Completed).ThenBy(l => l.Listname),
                (Books, asc) => qryListReport.OrderBy(l => l.NumBooks),
                (Books, desc) => qryListReport.OrderByDescending(l => l.NumBooks),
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

