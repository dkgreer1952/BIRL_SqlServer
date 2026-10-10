using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

public enum NullType
{
    Any,
    [Display(Name = "Is Null")]
    IsNull,
    [Display(Name = "Not Null")]
    NotNull
}

namespace BIRL.Pages.Reports
{
    public class BooksByListAndRankModelItem
    {
        [Display(Name = "Name")] public string listName { get; set; }
        public int listId { get; set; }
        public string listDescription { get; set; }
        [Display(Name = "Rank")] public int? rank { get; set; }
        [Display(Name = "Books")] public int numBooks { get; set; }
        public int? qty { get; set; }
        public string ownerId { get; set; }
    }
    public class BooksByListAndRankModel : BasePageModel
    {
        public BooksByListAndRankModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<BooksByListAndRankModel> logger)
            : base(context, configuration, authorizationService, options, logger) { }

        //Column names
        const string Name = "Name";
        const string Rank = "Rank";
        const string Books = "Books";

        public readonly SortColumn[] Cols =
        [
            new SortColumn(Name, asc),
            new SortColumn(Rank, asc),
            new SortColumn(Books, asc)
        ];

        [BindProperty(SupportsGet = true)]
        public string sortCol { get; set; }

        [BindProperty(SupportsGet = true)]
        public string sortDir { get; set; }

        public SelectList filterList { get; set; }

        [BindProperty(SupportsGet = true), Display(Name = "List")]
        public int selectedList { get; set; }

        [BindProperty(SupportsGet = true), Display(Name = "Rank")]
        public NullType rankList { get; set; }

        [BindProperty(SupportsGet = true), Display(Name = "Qty")]
        public NullType qtyList { get; set; }

        [BindProperty(SupportsGet = true), Display(Name = "Years")]
        public bool chkYearRanks { get; set; }

        public BooksByListAndRankModelItem[] items;

        private IQueryable<BooksByListAndRankModelItem> GetQuery(string ownerId, BIRLContext _context)
        {
            var baseQry = _context.BirlBooksByListAndRank.Where(q => q.OwnerId == ownerId);

            if (chkYearRanks)
            {
                baseQry = baseQry.Where(q => q.YearRanks != null);
            }

            IQueryable<BooksByListAndRankModelItem> qry =  baseQry
                                                          .OrderBy(q => q.ListName)
                                                          .ThenByDescending(q => q.Rank == null).ThenBy(q => q.Rank)
                                                          .Select(q => new BooksByListAndRankModelItem
                                                          {
                                                              listName = q.ListName,
                                                              listId = q.ListId,
                                                              listDescription = q.Description,
                                                              rank = q.Rank,
                                                              numBooks = q.NumBooks,
                                                              qty = q.Qty,
                                                              ownerId = q.OwnerId
                                                          });

            //IQueryable < BooksByListAndRankModelItem > qry = from lists in _context.Lists.Select(l => new { l.ListId, l.OwnerId })
            //                                                 join listLinks in _context.BooksListsLinks
            //                                                 on new { lists.OwnerId, lists.ListId } equals new { listLinks.OwnerId, listLinks.ListId } into linksGrp
            //                                                 from link in linksGrp.DefaultIfEmpty()
            //                                                 select new { lists, link } into listGrp
            //                                                 group listGrp by new { listGrp.lists.ListId, listGrp.link.Rank, listGrp.lists.OwnerId } into grp
            //                                                 select new
            //                                                 {
            //                                                     grp.Key.ListId,
            //                                                     grp.Key.Rank,
            //                                                     NumBooks = grp.Count(g => g.link != null),
            //                                                     grp.Key.OwnerId
            //                                                 } into grp2
            //                                                 join lists in _context.Lists.Include(l => l.ListsQtys) on new { grp2.ListId, grp2.OwnerId } equals new { lists.ListId, lists.OwnerId } into grp3
            //                                                 from theJoin in grp3
            //                                                 where theJoin.OwnerId.Equals(DataOwner)
            //                                                 orderby theJoin.ListName, (grp2.Rank == null) descending, grp2.Rank
            //                                                 select new BooksByListAndRankModelItem
            //                                                 {
            //                                                     listName = theJoin.ListName,
            //                                                     listId = theJoin.ListId,
            //                                                     listDescription = theJoin.Description,
            //                                                     rank = grp2.Rank,
            //                                                     numBooks = grp2.NumBooks,
            //                                                     qty = theJoin.ListsQtys.FirstOrDefault(q => q.Rank == grp2.Rank).Qty,
            //                                                     ownerId = grp2.OwnerId
            //                                                 };

            return qry;
            /*
            Generated SQL:
            SELECT [l0].[ListName], [l0].[ListId], [l0].[Description] AS [ListDescription], [s].[Rank], [s].[NumBooks], (
                SELECT TOP(1) [l1].[Qty]
                FROM [Lists_Qty] AS [l1]
                WHERE [l0].[ListId] = [l1].[ListId] AND [l0].[OwnerId] = [l1].[OwnerId] AND [l1].[Rank] = [s].[Rank]) AS [Qty], [s].[OwnerId]
            FROM (
                SELECT [l].[ListId], [b].[Rank], COUNT(CASE
                    WHEN [b].[BookId] IS NOT NULL AND [b].[ListId] IS NOT NULL AND [b].[OwnerId] IS NOT NULL THEN 1
                END) AS [NumBooks], [l].[OwnerId]
                FROM [Lists] AS [l]
                LEFT JOIN [BooksListsLink] AS [b] ON [l].[OwnerId] = [b].[OwnerId] AND [l].[ListId] = [b].[ListId]
                GROUP BY [l].[ListId], [b].[Rank], [l].[OwnerId]
            ) AS [s]
            INNER JOIN [Lists] AS [l0] ON [s].[ListId] = [l0].[ListId] AND [s].[OwnerId] = [l0].[OwnerId]
            WHERE [l0].[OwnerId] = @DataOwner
            ORDER BY [l0].[ListName], CASE
                WHEN [s].[Rank] IS NULL THEN CAST(1 AS bit)
                ELSE CAST(0 AS bit)
            END DESC, [s].[Rank]
            */

        }
        public async Task<IActionResult> OnGetAsync()
        {
            if (chkYearRanks)
            {
                filterList = new SelectList(_context.Lists.Where(l => l.OwnerId.Equals(DataOwner) && l.YearRanks != null).OrderBy(l => l.ListName).ToList(), nameof(List.ListId), nameof(List.ListName));
            }
            else
            {
                filterList = new SelectList(_context.Lists.Where(l => l.OwnerId.Equals(DataOwner)).OrderBy(l => l.ListName).ToList(), nameof(List.ListId), nameof(List.ListName));
            }

            IQueryable<BooksByListAndRankModelItem> qryReport = GetQuery(DataOwner, _context);

            if (selectedList > 0)
            {
                qryReport = qryReport.Where(l => l.listId == selectedList);
            }

            qryReport = rankList switch
            {
                NullType.IsNull => qryReport.Where(l => l.rank == null),
                NullType.NotNull => qryReport.Where(l => l.rank != null),
                _ => qryReport
            };

            qryReport = qtyList switch
            {
                NullType.IsNull => qryReport.Where(l => l.qty == null),
                NullType.NotNull => qryReport.Where(l => l.qty != null),
                _ => qryReport
            };

            if (!string.IsNullOrEmpty(sortCol))
            {
                qryReport = (sortCol, sortDir) switch
                {
                    (Name, asc) => qryReport.OrderBy(l => l.listName).ThenByDescending(l => l.rank == null).ThenBy(l => l.rank),
                    (Name, desc) => qryReport.OrderByDescending(l => l.listName).ThenByDescending(l => l.rank == null).ThenBy(l => l.rank),
                    (Rank, asc) => qryReport.OrderBy(l => l.listName).ThenByDescending(l => l.rank == null).ThenBy(l => l.rank),
                    (Rank, desc) => qryReport.OrderBy(l => l.listName).ThenByDescending(l => l.rank != null).ThenByDescending(l => l.rank),
                    (Books, asc) => qryReport.OrderBy(l => l.listName).ThenBy(l => l.numBooks),
                    (Books, desc) => qryReport.OrderBy(l => l.listName).ThenByDescending(l => l.numBooks),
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
        public PartialViewResult OnGetBooksByListAndRankUpdate(string ownerId, int listId, NullType rank, NullType qty, [FromServices] BIRLContext context)
        {
            IQueryable<BooksByListAndRankModelItem> qry = GetQuery(ownerId, context);

            if (listId > 0)
            {
                qry = qry.Where(l => l.listId == listId);
            }

            qry = rank switch
            {
                NullType.IsNull => qry.Where(l => l.rank == null),
                NullType.NotNull => qry.Where(l => l.rank != null),
                _ => qry
            };

            qry = qty switch
            {
                NullType.IsNull => qry.Where(l => l.qty == null),
                NullType.NotNull => qry.Where(l => l.qty != null),
                _ => qry
            };

            var items = qry.AsNoTracking().ToArray();

            return Partial("_BooksByListAndRankPartial", items);
        }
    }
}
