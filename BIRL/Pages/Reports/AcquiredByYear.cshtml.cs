
namespace BIRL.Pages.Reports;

public enum MediaType
{
    Any,
    Physical,
    Digital
}

public class AcquiredByYearModel : BasePageModel
{
    public AcquiredByYearModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<AcquiredByYearModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public const string Year_Asc = "Year_Asc";
    public const string Year_Desc = "Year_Desc";
    public const string Books_Asc = "Books_Asc";
    public const string Books_Desc = "Books_Desc";

    public class AcquiredByYearModelItems
    {
        public int? Year { get; set; }
        public string Ownerid { get; set; }
        public int? Numbooks { get; set; }
    }

    public string YearSort { get; set; } = Year_Asc;
    public string BooksSort { get; set; } = Books_Desc;

    [BindProperty(SupportsGet = true)]
    public MediaType Media { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public AcquiredByYearModelItems[] Items;

    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<Book> qry = from b in _context.Books
                               where b.Acquired != null
                               select b;


        if (Media == MediaType.Physical)
        {
            qry = qry.Where(i => i.Hardcover != null || i.Paperback != null);
        }
        else if (Media == MediaType.Digital)
        {
            qry = qry.Where(i => i.Kindle != null || i.Nook != null);
        }

        if (!DataOwner.Equals("All"))
        {
            qry = qry.Where(o => o.OwnerId.Equals(DataOwner));
        }

        var qryReport = from b in qry
                        group b by new { b.Acquired.Value.Year, b.OwnerId } into grp
                        orderby grp.Key.Year
                        select new AcquiredByYearModelItems
                        {
                            Year = grp.Key.Year,
                            Numbooks = grp.Count(),
                            Ownerid = grp.Key.OwnerId
                        };

        if (!string.IsNullOrEmpty(sortOrder))
        {

            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            YearSort = sortOrder == Year_Asc ? Year_Desc : Year_Asc;
            BooksSort = sortOrder == Books_Desc ? Books_Asc : Books_Desc;

            qryReport = sortOrder switch
            {
                Year_Asc => qryReport.OrderBy(l => l.Year),
                Year_Desc => qryReport.OrderByDescending(l => l.Year),
                Books_Asc => qryReport.OrderBy(l => l.Numbooks),
                Books_Desc => qryReport.OrderByDescending(l => l.Numbooks),
                _ => null //Invalid sortOrder parameter
            };
        }

        if (qryReport is null)
        {
            return NotFound();
        }

        _logger.LogInformation("OnGet AcquiredByYear:\n{sql}", qryReport.ToQueryString());

        Items = await qryReport.ToArrayAsync();

        return Page();
    }
}
