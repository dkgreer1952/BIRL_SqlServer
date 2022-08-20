using System.Text;
using BIRL_Lib;
using Newtonsoft.Json;

namespace BIRL.Pages;

public class SearchResult
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public string Description { get; set; }
    public string Thumbnail_URL { get; set; }
    public string Preview_URL { get; set; }
}

[AllowAnonymous]
public class TitleSearchModel : BasePageModel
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

    public TitleSearchModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        TitleSort = ColSort.Title_Asc_Sort;
        ISBNSort = ColSort.ISBN_Asc_Sort;
        AuthorSort = ColSort.Author_Asc_Sort;
    }

    [BindProperty(SupportsGet = true)]
    public string Title { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Author { get; set; }

    [BindProperty(SupportsGet = true)]
    public string ISBN { get; set; }

    public List<SearchResult> Items { get; set; }

    //intitle: Returns results where the text following this keyword is found in the title.
    //inauthor: Returns results where the text following this keyword is found in the author.
    //inpublisher: Returns results where the text following this keyword is found in the publisher.
    //subject: Returns results where the text following this keyword is listed in the category list of the volume.
    //isbn: Returns results where the text following this keyword is the ISBN number.
    //lccn: Returns results where the text following this keyword is the Library of Congress Control Number.
    //oclc: Returns results where the text following this keyword is the Online Computer Library Center number.

    public async Task<IActionResult> OnGetAsync()
    {
        string TheItems = (string)TempData.Peek("TheItems");

        if (string.IsNullOrEmpty(TheItems))
        {
            return Page();
        }

        Items = JsonConvert.DeserializeObject<List<SearchResult>>(TheItems);

        //default query
        var qryResults = from r in Items
                         orderby r.Title
                         select r;


        if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
        {
            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            TitleSort = sortOrder == ColSort.Title_Asc_Sort ? ColSort.Title_Desc_Sort : ColSort.Title_Asc_Sort;
            ISBNSort = sortOrder == ColSort.ISBN_Asc_Sort ? ColSort.ISBN_Desc_Sort : ColSort.ISBN_Asc_Sort;
            AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;

            qryResults = sortOrder switch
            {
                ColSort.Title_Asc_Sort => qryResults = qryResults.OrderBy(i => i.Title),
                ColSort.Title_Desc_Sort => qryResults = qryResults.OrderByDescending(i => i.Title),
                ColSort.Author_Asc_Sort => qryResults = qryResults.OrderBy(i => i.Author.ToLower()),
                ColSort.Author_Desc_Sort => qryResults = qryResults.OrderByDescending(i => i.Author.ToLower()),
                ColSort.ISBN_Asc_Sort => qryResults = qryResults.OrderBy(i => i.ISBN),
                ColSort.ISBN_Desc_Sort => qryResults = qryResults.OrderByDescending(i => i.ISBN),
                _ => null //Invalid sortOrder parameter
            };
        }

        if (qryResults is null)
        {
            return NotFound();
        }

        Items = await Task.FromResult(qryResults.ToList());

        return Page();

    }

    public async Task<IActionResult> OnPostTitleSearchAsync()
    {
        if (!string.IsNullOrEmpty(Title) || !string.IsNullOrEmpty(Author))
        {
            List<SearchResult> items = new();

            StringBuilder sbSearch = new();

            if (!string.IsNullOrEmpty(Title))
                sbSearch.Append($"intitle:{Title.Trim()}");

            if (!string.IsNullOrEmpty(Author))
            {
                if (sbSearch.Length > 0)
                    sbSearch.Append('+');

                sbSearch.Append($"inauthor:{Author.Trim()}");
            }

            BookInfo[] Books = BookService.SearchTitles(_settings.Google.ApplicationName, _settings.Google.APIKey, sbSearch.ToString(), out string Error);

            if (Error == string.Empty)
            {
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

                    items.Add(new SearchResult
                    {
                        Title = book.Title,
                        ISBN = book.Isbns != null ? string.Join("; ", book.Isbns) : string.Empty,
                        Author = Authors,
                        Description = book.Description,
                        Thumbnail_URL = book.Thumbnail,
                        Preview_URL = book.PreviewLink
                    });
                }

                TempData["TheItems"] = JsonConvert.SerializeObject(items);

            }
        }

        return await OnGetAsync();

    }

    public async Task<IActionResult> OnPostISBNSearchAsync()
    {
        if (!string.IsNullOrEmpty(ISBN))
        {
            List<SearchResult> items = new();

            StringBuilder sbSearch = new();

            sbSearch.Append($"isbn:{ISBN}");

            BookInfo[] Books = BookService.SearchTitles(_settings.Google.ApplicationName, _settings.Google.APIKey, sbSearch.ToString(), out string Error);

            if (Error == string.Empty)
            {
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

                    items.Add(new SearchResult
                    {
                        Title = book.Title,
                        ISBN = book.Isbns != null ? string.Join("; ", book.Isbns) : string.Empty,
                        Author = Authors,
                        Description = book.Description,
                        Thumbnail_URL = book.Thumbnail,
                        Preview_URL = book.PreviewLink
                    });
                }

                TempData["TheItems"] = JsonConvert.SerializeObject(items);

            }
        }

        return await OnGetAsync();
    }


}
