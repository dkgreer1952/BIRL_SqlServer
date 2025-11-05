using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages.Reports
{
    public class BooksByListAndRankModelItem
    {
        public string ListName;
        public int ListId;
        public string ListDescription;
        public int? Rank;
        public int NumBooks;
        public string OwnerId;
    }
    public class BooksByListAndRankModel : BasePageModel
    {
        public BooksByListAndRankModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<AcquiredByYearModel> logger)
            : base(context, configuration, authorizationService, options, logger) { }

        public const string List_Asc_Sort = "List_Asc_Sort";
        public const string List_Desc_Sort = "List_Desc_Sort";
        public const string Rank_Asc_Sort = "Rank_Asc_Sort";
        public const string Rank_Desc_Sort = "Rank_Desc_Sort";
        public const string NumBooks_Asc_Sort = "NumBooks_Asc_Sort";
        public const string NumBooks_Desc_Sort = "NumBooks_Desc_Sort";

        public string ListSort { get; set; } = List_Desc_Sort;
        public string RankSort { get; set; } = Rank_Desc_Sort;
        public string NumBooksSort { get; set; } = NumBooks_Asc_Sort;

        [BindProperty(SupportsGet = true)]
        public string sortOrder { get; set; }

        public SelectList filterList { get; set; }

        [BindProperty(SupportsGet = true)]
        public int selectedList { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool chkNulls { get; set; }

        public BooksByListAndRankModelItem[] items;
        public async Task<IActionResult> OnGetAsync()
        {
            filterList = new SelectList(_context.Lists.Where(l => l.OwnerId.Equals(DataOwner)).OrderBy(l => l.ListName).ToList(), nameof(List.ListId), nameof(List.ListName));

            IQueryable<BooksByListAndRankModelItem> qryReport = from l in _context.BooksListsLinks
                                                                where l.OwnerId.Equals(DataOwner)
                                                                group l by new { l.ListId, l.Rank, l.OwnerId } into grp
                                                                select new
                                                                {
                                                                    grp.Key.ListId,
                                                                    grp.Key.Rank,
                                                                    NumBooks = grp.Count(),
                                                                    grp.Key.OwnerId
                                                                } into grp2
                                                                join lists in _context.Lists on new { grp2.ListId, grp2.OwnerId } equals new { lists.ListId, lists.OwnerId } into grp3
                                                                from theJoin in grp3
                                                                orderby theJoin.ListName, (grp2.Rank == null) descending, grp2.Rank
                                                                select new BooksByListAndRankModelItem
                                                                {
                                                                    ListName = theJoin.ListName,
                                                                    ListId = theJoin.ListId,
                                                                    ListDescription = theJoin.Description,
                                                                    Rank = grp2.Rank,
                                                                    NumBooks = grp2.NumBooks,
                                                                    OwnerId = grp2.OwnerId
                                                                };

            if (selectedList > 0)
            {
                qryReport = qryReport.Where(l => l.ListId == selectedList);
            }

            if (chkNulls)
            {
                qryReport = qryReport.Where(l => !l.Rank.HasValue);
            }

            if (!string.IsNullOrEmpty(sortOrder))
            {
                //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

                ListSort = sortOrder == List_Asc_Sort ? List_Desc_Sort : List_Asc_Sort;
                RankSort = sortOrder == Rank_Asc_Sort ? Rank_Desc_Sort : Rank_Asc_Sort;
                NumBooksSort = sortOrder == NumBooks_Asc_Sort ? NumBooks_Desc_Sort : NumBooks_Asc_Sort;

                qryReport = sortOrder switch
                {
                    List_Asc_Sort => qryReport.OrderBy(l => l.ListName).ThenByDescending(l => l.Rank == null).ThenBy(l => l.Rank),
                    List_Desc_Sort => qryReport.OrderByDescending(l => l.ListName).ThenByDescending(l => l.Rank == null).ThenBy(l => l.Rank),
                    Rank_Asc_Sort => qryReport.OrderBy(l => l.ListName).ThenByDescending(l => l.Rank == null).ThenBy(l => l.Rank),
                    Rank_Desc_Sort => qryReport.OrderBy(l => l.ListName).ThenByDescending(l => l.Rank != null).ThenByDescending(l => l.Rank),
                    NumBooks_Asc_Sort => qryReport.OrderBy(l => l.ListName).ThenBy(l => l.NumBooks),
                    NumBooks_Desc_Sort => qryReport.OrderBy(l => l.ListName).ThenByDescending(l => l.NumBooks),
                    _ => null //Invalid sortOrder parameter
                };

                if (qryReport is null)
                {
                    return NotFound();
                }
            }

            _logger.LogInformation("OnGet BooksByListAndRank:\n{sql}", qryReport.ToQueryString());

            items = await qryReport.AsNoTracking().ToArrayAsync();

            return Page();
        }
    }
}
