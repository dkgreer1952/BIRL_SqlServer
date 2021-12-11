using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Reports
{

    public class BooksByListsModel : BasePageModel
    {
        [BindProperty(SupportsGet = true)]
        public string sortOrder { get; set; }

        public string BookIDSort { get; set; }
        public string TitleSort { get; set; }
        public string AuthorSort { get; set; }
        public string PublishedSort { get; set; }
        public string NumListsSort { get; set; }
        public string HaveSort { get; set; }
        public string ReadSort { get; set; }

        static public class ColSort
        {
            public const string BookID_Asc_Sort = "BookID_Asc_Sort";
            public const string BookID_Desc_Sort = "BookID_Desc_Sort";
            public const string Title_Asc_Sort = "Title_Asc_Sort";
            public const string Title_Desc_Sort = "Title_Desc_Sort";
            public const string Author_Asc_Sort = "Author_Asc_Sort";
            public const string Author_Desc_Sort = "Author_Desc_Sort";
            public const string Published_Asc_Sort = "Published_Asc_Sort";
            public const string Published_Desc_Sort = "Published_Desc_Sort";
            public const string NumLists_Asc_Sort = "NumLists_Asc_Sort";
            public const string NumLists_Desc_Sort = "NumLists_Desc_Sort";
            public const string Have_Asc_Sort = "Have_Asc_Sort";
            public const string Have_Desc_Sort = "Have_Desc_Sort";
            public const string Read_Asc_Sort = "Read_Asc_Sort";
            public const string Read_Desc_Sort = "Read_Desc_Sort";
        }

        public List<BirlBooksListsReport> Items;

        public int numBooks { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool chkDontHave { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool chkNotRead { get; set; }

        [BindProperty(SupportsGet = true)]
        public bool chkOnList { get; set; }

        public BooksByListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
            BookIDSort = ColSort.BookID_Asc_Sort;
            TitleSort = ColSort.Title_Asc_Sort;
            AuthorSort = ColSort.Author_Asc_Sort;
            PublishedSort = ColSort.Published_Asc_Sort;
            NumListsSort = ColSort.NumLists_Asc_Sort;
            HaveSort = ColSort.Have_Desc_Sort;
            ReadSort = ColSort.Read_Desc_Sort;

            chkOnList = true; //Default filters
        }
        public async Task<IActionResult> OnGetAsync()
        {
            //Default
            IQueryable<BirlBooksListsReport> qryItems = from i in _context.BirlBooksListsReport
                                                        orderby i.NumLists descending, i.Author.ToLower() ascending, i.Title.ToLower() ascending
                                                        select i;

            if (!DataOwner.Equals("All"))
            {
                qryItems = qryItems.Where(o => o.OwnerId.Equals(DataOwner));
            }

            //Filtering
            if (chkDontHave)
            {
                qryItems = qryItems.Where(i => string.IsNullOrEmpty(i.Have));
            }

            if (chkNotRead)
            {
                qryItems = qryItems.Where(i => string.IsNullOrEmpty(i.Read));
            }

            if (chkOnList)
            {
                qryItems = qryItems.Where(i => i.NumLists > 0);
            }

            if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
            {
                //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

                BookIDSort = sortOrder == ColSort.BookID_Asc_Sort ? ColSort.BookID_Desc_Sort : ColSort.BookID_Asc_Sort;
                TitleSort = sortOrder == ColSort.Title_Asc_Sort ? ColSort.Title_Desc_Sort : ColSort.Title_Asc_Sort;
                AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
                PublishedSort = sortOrder == ColSort.Published_Asc_Sort ? ColSort.Published_Desc_Sort : ColSort.Published_Asc_Sort;
                NumListsSort = sortOrder == ColSort.NumLists_Asc_Sort ? ColSort.NumLists_Desc_Sort : ColSort.NumLists_Asc_Sort;
                HaveSort = sortOrder == ColSort.Have_Desc_Sort ? ColSort.Have_Asc_Sort : ColSort.Have_Desc_Sort;
                ReadSort = sortOrder == ColSort.Read_Desc_Sort ? ColSort.Read_Asc_Sort : ColSort.Read_Desc_Sort;

                switch (sortOrder)
                {
                    case ColSort.BookID_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.BookId);
                        break;
                    case ColSort.BookID_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.BookId);
                        break;
                    case ColSort.Title_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.Title.ToLower());
                        break;
                    case ColSort.Title_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.Title.ToLower());
                        break;
                    case ColSort.Author_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.Author.ToLower()).ThenBy(i => i.Title.ToLower());
                        break;
                    case ColSort.Author_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.Author.ToLower()).ThenBy(i => i.Title.ToLower());
                        break;
                    case ColSort.Published_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.FirstPublished).ThenBy(i => i.Author.ToLower()).ThenBy(i => i.Title.ToLower());
                        break;
                    case ColSort.Published_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.FirstPublished).ThenBy(i => i.Author.ToLower()).ThenBy(i => i.Title.ToLower());
                        break;
                    case ColSort.NumLists_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.NumLists).ThenBy(i => i.Author.ToLower()).ThenBy(i => i.Title.ToLower());
                        break;
                    case ColSort.NumLists_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.NumLists).ThenBy(i => i.Author.ToLower()).ThenBy(i => i.Title.ToLower());
                        break;
                    case ColSort.Have_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.Have).ThenByDescending(i => i.NumLists);
                        break;
                    case ColSort.Have_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.Have).ThenByDescending(i => i.NumLists);
                        break;
                    case ColSort.Read_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.Read).ThenByDescending(i => i.NumLists);
                        break;
                    case ColSort.Read_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.Read).ThenByDescending(i => i.NumLists);
                        break;
                    default: break;

                }

            }

            Items = await qryItems.AsNoTracking().ToListAsync();
            numBooks = Items.Count;

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            return await OnGetAsync();
        }

        public async Task<IActionResult> OnPostExport()
        {
            await OnGetAsync(); //Get the data

            return File(Export.ExportExcel(Items, _context, User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                "BooksByLists.xlsx");
        }

    }
}
