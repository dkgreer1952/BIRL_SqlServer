using System.Collections.Generic;
using System.Threading.Tasks;

namespace BIRL.Pages.Booklists;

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


    public IList<BirlList> booklists;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<BirlList> qryBookLists = from l in _context.BirlLists
                                             orderby l.ListName, l.OwnerId
                                             select l;

        if (!DataOwner.Equals("All"))
        {
            qryBookLists = qryBookLists.Where(l => l.OwnerId.Equals(DataOwner));
        }
        else
        {
            qryBookLists = qryBookLists.Where(l => !l.OwnerId.Equals("TEMPLATE"));
        }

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
                    qryBookLists = qryBookLists.OrderBy(l => l.ListId);
                    break;
                case ColSort.ListId_Desc_Sort:
                    qryBookLists = qryBookLists.OrderByDescending(l => l.ListId);
                    break;
                case ColSort.ListName_Asc_Sort:
                    qryBookLists = qryBookLists.OrderBy(l => l.ListName);
                    break;
                case ColSort.ListName_Desc_Sort:
                    qryBookLists = qryBookLists.OrderByDescending(l => l.ListName);
                    break;
                case ColSort.Description_Asc_Sort:
                    qryBookLists = qryBookLists.OrderBy(l => l.Description);
                    break;
                case ColSort.Description_Desc_Sort:
                    qryBookLists = qryBookLists.OrderByDescending(l => l.Description);
                    break;
                case ColSort.NumBooks_Asc_Sort:
                    qryBookLists = qryBookLists.OrderBy(l => l.NumBooks);
                    break;
                case ColSort.NumBooks_Desc_Sort:
                    qryBookLists = qryBookLists.OrderByDescending(l => l.NumBooks);
                    break;
                default: break;
            }

        }

        booklists = await qryBookLists.AsNoTracking().ToListAsync();

        NumLists = booklists.Count;

        return Page();
    }
}

