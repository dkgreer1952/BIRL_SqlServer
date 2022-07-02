
namespace BIRL.Pages.Reports
{
    public class AcquiredByYearModel : BasePageModel
    {
        static public class ColSort
        {
            public const string Year_Asc_Sort = "Year_Asc_Sort";
            public const string Year_Desc_Sort = "Year_Desc_Sort";
            public const string Books_Asc_Sort = "Books_Asc_Sort";
            public const string Books_Desc_Sort = "Books_Desc_Sort";
        }

        public class AcquiredByYearModelItems
        {
            public int? Year { get; set; }
            public string Ownerid { get; set; }
            public int? Numbooks { get; set; }
        }

        public string YearSort { get; set; } = ColSort.Year_Asc_Sort;
        public string BooksSort { get; set; } = ColSort.Books_Desc_Sort;

        [BindProperty(SupportsGet = true)]
        public bool chkPhysical { get; set; } = true;

        [BindProperty(SupportsGet = true)]
        public string sortOrder { get; set; }

        public AcquiredByYearModelItems[] Items;
        public AcquiredByYearModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }
        public async Task<IActionResult> OnGetAsync()
        {
            IQueryable<Book> qry = from b in _context.Books
                                   where b.Acquired != null
                                   select b;


            if (chkPhysical)
            {
                qry = qry.Where(i => i.Hardcover != null || i.Paperback != null);
            }

            if (!DataOwner.Equals("All"))
            {
                qry = qry.Where(o => o.OwnerId.Equals(DataOwner));
            }

            IQueryable<AcquiredByYearModelItems> qryReport = qry
                                                            .GroupBy(x => new { ((DateTime)x.Acquired).Year, x.OwnerId })
                                                            .OrderBy(x => x.Key.Year)
                                                            .Select(x => new AcquiredByYearModelItems
                                                            {
                                                                Year = x.Key.Year,
                                                                Numbooks = x.Count(),
                                                                Ownerid = x.Key.OwnerId
                                                            });

            if (!string.IsNullOrEmpty(sortOrder))
            {

                //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

                YearSort = sortOrder == ColSort.Year_Asc_Sort ? ColSort.Year_Desc_Sort : ColSort.Year_Asc_Sort;
                BooksSort = sortOrder == ColSort.Books_Desc_Sort ? ColSort.Books_Asc_Sort : ColSort.Books_Desc_Sort;

                qryReport = sortOrder switch
                {
                    ColSort.Year_Asc_Sort => qryReport.OrderBy(l => l.Year),
                    ColSort.Year_Desc_Sort => qryReport.OrderByDescending(l => l.Year),
                    ColSort.Books_Asc_Sort => qryReport.OrderBy(l => l.Numbooks),
                    ColSort.Books_Desc_Sort => qryReport.OrderByDescending(l => l.Numbooks),
                    _ => null //Invalid sortOrder parameter
                };
            }

            if (qryReport is null)
            {
                return NotFound();
            }

            Items = await qryReport.ToArrayAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            return await OnGetAsync();
        }

    }
}
