using System.Collections.Generic;
using System.Linq;
using System.Text;
using BIRL_Lib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Pages.Reports
{
    public class SearchResult
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }
        public string Description { get; set; }
        public string Thumbnail_URL { get; set; }
    }
    public class TitleSearchModel : PageModel
    {
        static public class ColSort
        {
            public const string Title_Asc_Sort = "Title_Asc_Sort";
            public const string Title_Desc_Sort = "Title_Desc_Sort";
            public const string ISBN_Asc_Sort = "ISBN_Asc_Sort";
            public const string ISBN_Desc_Sort = "ISBN_Desc_Sort";
            public const string Author_Asc_Sort = "Author_Asc_Sort";
            public const string Author_Desc_Sort = "Author_Desc_Sort";
        }

        public string TitleSort { get; set; }
        public string ISBNSort { get; set; }
        public string AuthorSort { get; set; }

        [BindProperty(SupportsGet = true)]
        public string sortOrder { get; set; }

        public TitleSearchModel()
        {
            TitleSort = ColSort.Title_Asc_Sort;
            ISBNSort = ColSort.ISBN_Asc_Sort;
            AuthorSort = ColSort.Author_Asc_Sort;
        }

        [BindProperty(SupportsGet = true)]
        public string Title { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Author { get; set; }

        public List<SearchResult> Items;

        //intitle: Returns results where the text following this keyword is found in the title.
        //inauthor: Returns results where the text following this keyword is found in the author.
        //inpublisher: Returns results where the text following this keyword is found in the publisher.
        //subject: Returns results where the text following this keyword is listed in the category list of the volume.
        //isbn: Returns results where the text following this keyword is the ISBN number.
        //lccn: Returns results where the text following this keyword is the Library of Congress Control Number.
        //oclc: Returns results where the text following this keyword is the Online Computer Library Center number.

        public void OnGet()
        {
            if (!string.IsNullOrEmpty(Title) || !string.IsNullOrEmpty(Author))
            {
                StringBuilder sbSearch = new();

                if(!string.IsNullOrEmpty(Title))
                    sbSearch.Append($"intitle:{Title.Trim()}");

                if (!string.IsNullOrEmpty(Author))
                {
                    if (sbSearch.Length > 0)
                        sbSearch.Append('+');

                    sbSearch.Append($"inauthor:{Author.Trim()}");
                }

                BookInfo[] Books = BookService.SearchTitles(sbSearch.ToString(), out string Error);

                if (Error == string.Empty)
                {
                    var results = new List<SearchResult>();

                    foreach (BookInfo book in Books)
                    {
                        string Authors = string.Empty;

                        if (book.Authors != null)
                        {
                            int a = 0;

                            foreach (string author in book.Authors)
                            {
                                if (a == 0)
                                {
                                    Authors = author;
                                }
                                else
                                {
                                    Authors += ", " + author;
                                }

                                a++;
                            }
                        }

                        results.Add(new SearchResult
                        {
                            Title = book.Title,
                            ISBN = book.ISBN,
                            Author = Authors,
                            Description = book.Description,
                            Thumbnail_URL = book.Thumbnail
                        });
                    }

                    //default query
                    var qryResults = from r in results
                                     orderby r.Title
                                     select r;


                    if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
                    {
                        //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

                        TitleSort = sortOrder == ColSort.Title_Asc_Sort ? ColSort.Title_Desc_Sort : ColSort.Title_Asc_Sort;
                        ISBNSort = sortOrder == ColSort.ISBN_Asc_Sort ? ColSort.ISBN_Desc_Sort : ColSort.ISBN_Asc_Sort;
                        AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;

                        switch (sortOrder)
                        {
                            case ColSort.Title_Asc_Sort:
                                qryResults = qryResults.OrderBy(i => i.Title);
                                break;
                            case ColSort.Title_Desc_Sort:
                                qryResults = qryResults.OrderByDescending(i => i.Title);
                                break;
                            case ColSort.Author_Asc_Sort:
                                qryResults = qryResults.OrderBy(i => i.Author.ToLower());
                                break;
                            case ColSort.Author_Desc_Sort:
                                qryResults = qryResults.OrderByDescending(i => i.Author.ToLower());
                                break;
                            case ColSort.ISBN_Asc_Sort:
                                qryResults = qryResults.OrderBy(i => i.ISBN);
                                break;
                            case ColSort.ISBN_Desc_Sort:
                                qryResults = qryResults.OrderByDescending(i => i.ISBN);
                                break;
                            default: break;

                        }
                    }

                    Items = qryResults.ToList();
                }
            }
        }
    }
}
