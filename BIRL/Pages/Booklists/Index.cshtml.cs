using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Booklists;

public class ListReport
{
    protected int _numbooks = 0;
    public int ListId { get; set; }
    public string ListName { get; set; }
    public string ListUrl { get; set; }
    public string Description { get; set; }
    public int NumBooks { get; set; }
    public string OwnerId { get; set; }
}

public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        ListIdSort = ColSort.ListId_Asc_Sort;
        ListNameSort = ColSort.ListName_Asc_Sort;
        DescriptionSort = ColSort.Description_Asc_Sort;
        NumBooksSort = ColSort.NumBooks_Asc_Sort;
    }

    public int NumLists;
    public string ListIdSort { get; set; }
    public string ListNameSort { get; set; }
    public string DescriptionSort { get; set; }
    public string NumBooksSort { get; set; }

    static public class ColSort
    {
        public const string ListId_Asc_Sort = "ListId_Asc_Sort";
        public const string ListId_Desc_Sort = "ListId_Desc_Sort";
        public const string ListName_Asc_Sort = "ListName_Asc_Sort";
        public const string ListName_Desc_Sort = "ListName_Desc_Sort";
        public const string Description_Asc_Sort = "Description_Asc_Sort";
        public const string Description_Desc_Sort = "Description_Desc_Sort";
        public const string NumBooks_Asc_Sort = "NumBooks_Asc_Sort";
        public const string NumBooks_Desc_Sort = "NumBooks_Desc_Sort";
    }

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }


    public List<ListReport> booklists;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BooksListsLink> qryLinks = from l in _context.BooksListsLinks.AsNoTracking()
                                              .Include(l => l.List).AsNoTracking()
                                              where !l.OwnerId.Equals("TEMPLATE")
                                              select l;

        IQueryable<List> qryLists = from l in _context.Lists.AsNoTracking()
                                    where !l.OwnerId.Equals("TEMPLATE")
                                    orderby l.ListName
                                    select l;

        if (!DataOwner.Equals("All"))
        {
            qryLinks = qryLinks.Where(l => l.OwnerId.Equals(DataOwner));
            qryLists = qryLists.Where(l => l.OwnerId.Equals(DataOwner));
        }


        var qryInnerSelect = qryLinks
            .GroupBy(x => new { x.ListId, x.OwnerId })
            .Select(x => new { x.Key.ListId, x.Key.OwnerId, NumBooks = x.Count() });

#pragma warning disable CS0472 // The result of the expression is always the same since a value of this type is never equal to 'null'
        IQueryable<ListReport> qryListReport =
                              from l in qryLists
                              from i in qryInnerSelect.Where(i => i.ListId.Equals(l.ListId) && i.OwnerId.Equals(l.OwnerId)).DefaultIfEmpty()
                              select new ListReport
                              {
                                  ListId = l.ListId,
                                  ListName = l.ListName,
                                  Description = l.Description,
                                  ListUrl = l.ListUrl,
                                  NumBooks = i.NumBooks == null ? 0 : i.NumBooks,
                                  OwnerId = l.OwnerId
                              };
#pragma warning restore CS0472

        booklists = await qryListReport.ToListAsync();
        NumLists = booklists.Count;

        if (!string.IsNullOrEmpty(sortOrder))
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            ListIdSort = sortOrder == ColSort.ListId_Asc_Sort ? ColSort.ListId_Desc_Sort : ColSort.ListId_Asc_Sort;
            ListNameSort = sortOrder == ColSort.ListName_Asc_Sort ? ColSort.ListName_Desc_Sort : ColSort.ListName_Asc_Sort;
            DescriptionSort = sortOrder == ColSort.Description_Asc_Sort ? ColSort.Description_Desc_Sort : ColSort.Description_Asc_Sort;
            NumBooksSort = sortOrder == ColSort.NumBooks_Asc_Sort ? ColSort.NumBooks_Desc_Sort : ColSort.NumBooks_Asc_Sort;

            switch (sortOrder)
            {
                case ColSort.ListId_Asc_Sort:
                    booklists.Sort((a, b) => a.ListId.CompareTo(b.ListId));
                    break;
                case ColSort.ListId_Desc_Sort:
                    booklists.Sort((a, b) => b.ListId.CompareTo(a.ListId));
                    break;
                case ColSort.ListName_Asc_Sort:
                    booklists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
                    break;
                case ColSort.ListName_Desc_Sort:
                    booklists.Sort((a, b) => b.ListName.CompareTo(a.ListName));
                    break;
                case ColSort.Description_Asc_Sort:
                    booklists.Sort((a, b) => a.Description.CompareTo(b.Description));
                    break;
                case ColSort.Description_Desc_Sort:
                    booklists.Sort((a, b) => b.Description.CompareTo(a.Description));
                    break;
                case ColSort.NumBooks_Asc_Sort:
                    booklists.Sort((a, b) => a.NumBooks.CompareTo(b.NumBooks));
                    break;
                case ColSort.NumBooks_Desc_Sort:
                    booklists.Sort((a, b) => b.NumBooks.CompareTo(a.NumBooks));
                    break;
                default: break;
            }

        }

        return Page();
    }
}

