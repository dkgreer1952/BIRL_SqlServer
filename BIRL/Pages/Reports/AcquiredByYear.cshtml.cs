
using System.ComponentModel.DataAnnotations;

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

    public class AcquiredByYearModelItems
    {
        public int? Year { get; set; }
        public string Ownerid { get; set; }

        [Display(Name = "Books")]
        public int? Numbooks { get; set; }
    }

    //Column names
    const string Year = "Year";
    const string Books = "Books";

    public readonly SortColumn[] Cols =
    [
        //new SortColumn(Id, desc, SortType.Numeric),
        new SortColumn(Year, asc),
        new SortColumn(Books, desc)
    ];

    [BindProperty(SupportsGet = true)]
    public string sortCol { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortDir { get; set; }

    [BindProperty(SupportsGet = true)]
    public MediaType Media { get; set; }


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

        if (!string.IsNullOrEmpty(sortCol))
        {
            qryReport = (sortCol, sortDir) switch
            {
                (Year, asc) => qryReport.OrderBy(l => l.Year),
                (Year, desc) => qryReport.OrderByDescending(l => l.Year),
                (Books, asc) => qryReport.OrderBy(l => l.Numbooks),
                (Books, desc) => qryReport.OrderByDescending(l => l.Numbooks),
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
