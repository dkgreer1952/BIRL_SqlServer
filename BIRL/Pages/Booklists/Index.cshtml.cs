using BIRL.Pages.Reports;
using System.Data.Common;

namespace BIRL.Pages.Booklists;

public record ListNumBooks(int listId, int numBooks);

public class BooklistItem : List
{
    public int NumBooks { get; set; }
}

static public class SearchIn
{
    public const string Name = "Name";
    public const string Description = "Description";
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

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SearchIn { get; set; }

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
                ListId = grp.ListId,
                ListName = list.ListName,
                Importance = list.Importance,
                Description = list.Description,
                ListUrl = list.ListUrl,
                Status = list.Status,
                OwnerId = grp.OwnerId,
                NumBooks = grp.numBooks,
                Moddate = list.Moddate
            }).OrderBy(a => a.ListName);

        if (DataOwner != null && !DataOwner.Equals("All"))
        {
            qryLists = qryLists.Where(l => l.OwnerId.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(Search))
        {
            qryLists = SearchIn switch
            {
                Booklists.SearchIn.Name => qryLists.Where(l => l.ListName.StartsWith(Search)),
                Booklists.SearchIn.Description => qryLists.Where(l => l.Description.Contains(Search)),
                _ => qryLists.Where(l => l.ListName.StartsWith(Search) || l.Description.Contains(Search))
            };
        }
        else
        {
            SearchIn = null;
        }

        if (!string.IsNullOrEmpty(sortCol))
        {

            qryLists = (sortCol, sortDir) switch
            {
                (Id, asc) => qryLists.OrderBy(l => l.ListId),
                (Id, desc) => qryLists.OrderByDescending(l => l.ListId),
                (Name, asc) => qryLists.OrderBy(l => l.ListName),
                (Name, desc) => qryLists.OrderByDescending(l => l.ListName),
                (Description, asc) => qryLists.OrderBy(l => l.Description),
                (Description, desc) => qryLists.OrderByDescending(l => l.Description),
                (Importance, asc) => qryLists.OrderBy(l => l.Importance).ThenBy(l => l.ListName),
                (Importance, desc) => qryLists.OrderByDescending(l => l.Importance != null)
                .ThenByDescending(l => l.Importance).ThenBy(l => l.ListName),
                (Completed, asc) => qryLists.OrderBy(l => l.Status == null).ThenBy(l => l.Status).ThenBy(l => l.ListName),
                (Completed, desc) => qryLists.OrderByDescending(l => l.Status != null).ThenByDescending(l => l.Status).ThenBy(l => l.ListName),
                (Books, asc) => qryLists.OrderBy(l => l.NumBooks),
                (Books, desc) => qryLists.OrderByDescending(l => l.NumBooks),
                (ModDate, asc) => qryLists.OrderBy(l => l.Moddate),
                (ModDate, desc) => qryLists.OrderByDescending(l => l.Moddate),
                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryLists is null)
        {
            return NotFound();
        }

        _logger.LogInformation("OnGet Booklists:\n{sql}", qryLists.ToQueryString());

        try
        {
            booklists = await qryLists.AsNoTracking().ToArrayAsync();
            NumLists = booklists.Length;
            return Page();
        }
        catch
        {
            return RedirectToPage("/DatabaseDown");
        }

    }

    public PartialViewResult OnGetBooklistRowPartial(int id, string owner)
    {
        IQueryable<BooklistItem> qryListRow = from l in _context.Lists
                                              .Where(l => l.ListId == id && l.OwnerId == owner)
                                              select new BooklistItem
                                              {
                                                  ListId = l.ListId,
                                                  ListName = l.ListName,
                                                  Description = l.Description,
                                                  ListUrl = l.ListUrl,
                                                  Importance = l.Importance,
                                                  Status = l.Status,
                                                  OwnerId = l.OwnerId,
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

