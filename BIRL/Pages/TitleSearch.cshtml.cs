using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace BIRL.Pages;

public class SearchResult
{
    public string Title { get; set; }
    public string[] Authors { get; set; }
    public IsbnType[] ISBN { get; set; }
    public string Description { get; set; }
    public string Thumbnail_URL { get; set; }
    public string Preview_URL { get; set; }
}

[AllowAnonymous]
[BindProperties]
public class TitleSearchModel : BasePageModel
{
    public TitleSearchModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService,
        IOptionsValues options, ILogger<TitleSearchModel> logger)
        : base(context, configuration, authorizationService, options, logger)
    {
    }

    public const string Title_Asc = "Title_Asc";
    public const string Title_Desc = "Title_Desc";
    public const string ISBN_Asc = "ISBN_Asc";
    public const string ISBN_Desc = "ISBN_Desc";
    public const string Author_Asc = "Author_Asc";
    public const string Author_Desc = "Author_Desc";

    [BindNever]
    public string TitleSort { get; set; } = Title_Asc;

    [BindNever]
    public string ISBNSort { get; set; } = ISBN_Asc;

    [BindNever]
    public string AuthorSort { get; set; } = Author_Asc;

    public string sortOrder { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public List<SearchResult> Items { get; set; }
    public void OnPost()
    {
        //Here if sort column header clicked.

        if (Items is not null)
        {

            //default query
            var qryResults = from r in Items
                             orderby r.Title
                             select r;


            if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
            {
                //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

                TitleSort = sortOrder == Title_Asc ? Title_Desc : Title_Asc;
                ISBNSort = sortOrder == ISBN_Asc ? ISBN_Desc : ISBN_Asc;
                AuthorSort = sortOrder == Author_Asc ? Author_Desc : Author_Asc;

                qryResults = sortOrder switch
                {
                    Title_Asc => qryResults.OrderBy(i => i.Title, StringComparer.OrdinalIgnoreCase),
                    Title_Desc => qryResults.OrderByDescending(i => i.Title, StringComparer.OrdinalIgnoreCase),
                    Author_Asc => qryResults.OrderBy(i => i.Authors?[0], StringComparer.OrdinalIgnoreCase),
                    Author_Desc => qryResults.OrderByDescending(i => i.Authors?[0], StringComparer.OrdinalIgnoreCase),
                    ISBN_Asc => qryResults.OrderBy(i => i.ISBN?[0].Isbn),
                    ISBN_Desc => qryResults.OrderByDescending(i => i.ISBN?[0].Isbn),
                    _ => qryResults
                };
            }

            Items = [.. qryResults];
        }
    }


    public void OnPostTitle([FromServices] IBookService bookService)
    {
        Items.Clear();

        if (!(string.IsNullOrEmpty(Title) && string.IsNullOrEmpty(Author)))
        {
            BookInfo[] Books = bookService.SearchTitles(Title, Author, out string Error);

            if (string.IsNullOrEmpty(Error))
            {
                foreach (BookInfo book in Books)
                {
                    Items.Add(new SearchResult
                    {
                        Title = book.Title,
                        ISBN = book.Isbns,
                        Authors = book.Authors,
                        Description = book.Description,
                        Thumbnail_URL = book.Thumbnail,
                        Preview_URL = book.PreviewLink
                    });
                }

                Items.Sort((a, b) => string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                ModelState.AddModelError("Title", Error);
            }
        }
    }

    public void OnPostISBN([FromServices] IBookService bookService)
    {
        Items.Clear();

        if (!string.IsNullOrEmpty(ISBN))
        {
            BookInfo[] Books = bookService.SearchISBN(ISBN, out string Error);

            if (string.IsNullOrEmpty(Error))
            {
                foreach (BookInfo book in Books)
                {
                    Items.Add(new SearchResult
                    {
                        Title = book.Title,
                        ISBN = book.Isbns,
                        Authors = book.Authors,
                        Description = book.Description,
                        Thumbnail_URL = book.Thumbnail,
                        Preview_URL = book.PreviewLink
                    });
                }

                Items.Sort((a, b) => string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase));
            }
            else
            {
                ModelState.AddModelError("ISBN", Error);
            }
        }
    }
}
