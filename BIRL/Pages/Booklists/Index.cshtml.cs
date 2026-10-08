using BIRL.Pages.Reports;

namespace BIRL.Pages.Booklists;

public record ListNumBooks(int listId, int numBooks);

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
    public DateTime ModDate { get; set; }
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
    const string ModDate = "ModDate";

    public readonly SortColumn[] Cols =
    [
        new SortColumn(Id, desc),
        new SortColumn(Name, asc),
        new SortColumn(Description, asc),
        new SortColumn(Importance, asc),
        new SortColumn(Completed, asc),
        new SortColumn(Books, desc),
        new SortColumn(ModDate, desc)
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
        IQueryable<BooklistItem> qryLists = _context.Lists
            .LeftJoin(_context.BooksListsLinks,
            list => new { list.OwnerId, list.ListId },
            listLink => new { listLink.OwnerId, listLink.ListId },
            (list, listLink) => new { list, listLink })
            .GroupBy(x => new { x.list.ListId, x.list.OwnerId })
            .Select(l => new
            {
                l.Key.ListId,
                l.Key.OwnerId,
                numBooks = l.Count(x => x.listLink != null)
            })
            .Join(_context.Lists,
            grp => new { grp.OwnerId, grp.ListId },
            list => new { list.OwnerId, list.ListId },
            (grp, list) => new BooklistItem
            {
                Listid = grp.ListId,
                Listname = list.ListName,
                Importance = list.Importance,
                Description = list.Description,
                Listurl = list.ListUrl,
                Completed = list.Status,
                Ownerid = grp.OwnerId,
                NumBooks = grp.numBooks,
                ModDate = list.Moddate
            }).OrderBy(a => a.Listname);

        if (!DataOwner.Equals("All"))
        {
            qryLists = qryLists.Where(l => l.Ownerid.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(sortCol))
        {

            qryLists = (sortCol, sortDir) switch
            {
                (Id, asc) => qryLists.OrderBy(l => l.Listid),
                (Id, desc) => qryLists.OrderByDescending(l => l.Listid),
                (Name, asc) => qryLists.OrderBy(l => l.Listname),
                (Name, desc) => qryLists.OrderByDescending(l => l.Listname),
                (Description, asc) => qryLists.OrderBy(l => l.Description),
                (Description, desc) => qryLists.OrderByDescending(l => l.Description),
                (Importance, asc) => qryLists.OrderBy(l => l.Importance).ThenBy(l => l.Listname),
                (Importance, desc) => qryLists.OrderByDescending(l => l.Importance != null)
                .ThenByDescending(l => l.Importance).ThenBy(l => l.Listname),
                (Completed, asc) => qryLists.OrderBy(l => l.Completed == null).ThenBy(l => l.Completed).ThenBy(l => l.Listname),
                (Completed, desc) => qryLists.OrderByDescending(l => l.Completed != null).ThenByDescending(l => l.Completed).ThenBy(l => l.Listname),
                (Books, asc) => qryLists.OrderBy(l => l.NumBooks),
                (Books, desc) => qryLists.OrderByDescending(l => l.NumBooks),
                (ModDate, asc) => qryLists.OrderBy(l => l.ModDate),
                (ModDate, desc) => qryLists.OrderByDescending(l => l.ModDate),
                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryLists is null)
        {
            return NotFound();
        }

        _logger.LogInformation("OnGet Booklists:\n{sql}", qryLists.ToQueryString());

        booklists = await qryLists.AsNoTracking().ToArrayAsync();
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

        if (qryListRow.AsNoTracking().FirstOrDefault() is BooklistItem bookList)
        {
            return Partial("_BooklistRowPartial", bookList);
        }

        return null;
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

