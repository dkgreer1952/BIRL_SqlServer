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
    public class BooksByAuthorModel : BasePageModel
    {
        static public class ColSort
        {
            public const string Author_Asc_Sort = "Author_Asc_Sort";
            public const string Author_Desc_Sort = "Author_Desc_Sort";
            public const string Books_Asc_Sort = "Books_Asc_Sort";
            public const string Books_Desc_Sort = "Books_Desc_Sort";
            public const string Have_Asc_Sort = "Have_Asc_Sort";
            public const string Have_Desc_Sort = "Have_Desc_Sort";
            public const string Read_Asc_Sort = "Read_Asc_Sort";
            public const string Read_Desc_Sort = "Read_Desc_Sort";
        }

        public string AuthorSort { get; set; }
        public string BooksSort { get; set; }
        public string HaveSort { get; set; }
        public string ReadSort { get; set; }

        public List<BirlAuthorsNumBooks> Items;

        public int NumAuthors;

        [BindProperty(SupportsGet = true)]
        public string sortOrder { get; set; }

        public BooksByAuthorModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
            AuthorSort = ColSort.Author_Asc_Sort;
            BooksSort = ColSort.Books_Asc_Sort;
            HaveSort = ColSort.Have_Asc_Sort;
            ReadSort = ColSort.Read_Asc_Sort;

        }
        public async Task<IActionResult> OnGetAsync()
        {
            //Default
            IQueryable<BirlAuthorsNumBooks> qryItems = from i in _context.BirlAuthorsNumBooks
                                                       orderby i.NumBooks descending, i.Author.ToLower() ascending
                                                       select i;
            if (!DataOwner.Equals("All"))
            {
                qryItems = qryItems.Where(o => o.OwnerId.Equals(DataOwner));
            }

            if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
            {
                //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

                AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
                BooksSort = sortOrder == ColSort.Books_Asc_Sort ? ColSort.Books_Desc_Sort : ColSort.Books_Asc_Sort;
                HaveSort = sortOrder == ColSort.Have_Asc_Sort ? ColSort.Have_Desc_Sort : ColSort.Have_Asc_Sort;
                ReadSort = sortOrder == ColSort.Read_Asc_Sort ? ColSort.Read_Desc_Sort : ColSort.Read_Asc_Sort;

                switch (sortOrder)
                {
                    case ColSort.Author_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.Author.ToLower());
                        break;
                    case ColSort.Author_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.Author.ToLower());
                        break;
                    case ColSort.Books_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.NumBooks).ThenBy(i => i.Author);
                        break;
                    case ColSort.Books_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.NumBooks).ThenBy(i => i.Author.ToLower());
                        break;
                    case ColSort.Have_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.Have).ThenBy(i => i.Author.ToLower());
                        break;
                    case ColSort.Have_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.Have).ThenBy(i => i.Author.ToLower());
                        break;
                    case ColSort.Read_Asc_Sort:
                        qryItems = qryItems.OrderBy(i => i.Read).ThenBy(i => i.Author.ToLower());
                        break;
                    case ColSort.Read_Desc_Sort:
                        qryItems = qryItems.OrderByDescending(i => i.Read).ThenBy(i => i.Author.ToLower());
                        break;
                    default: break;

                }

            }

            Items = await qryItems.AsNoTracking().ToListAsync();

            NumAuthors = Items.Count;

            return Page();
        }

        public async Task<IActionResult> OnPost()
        {
            return await OnGetAsync();
        }

        public async Task<IActionResult> OnPostExport()
        {
            await OnGetAsync(); //Get the data

            return File(Export.ExportExcel(Items, User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                "BooksByAuthor.xlsx");
        }

    }
}
