using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using BIRL_Lib;
using System.Threading.Tasks;

namespace BIRL.Pages.Books;

static public class Actions
{
    public const string Save = "Save";
    public const string SearchISBN = "SearchISBN";
    public const string AssignAuthor = "AssignAuthor";
    public const string UnassignAuthor = "UnassignAuthor";
    public const string AssignList = "AssignList";
    public const string UnassignList = "UnassignList";
    public const string AssignGenre = "AssignGenre";
    public const string UnassignGenre = "UnassignGenre";
    public const string AddNewAuthor = "AddNewAuthor";
}
public class AuthorList : List<Author>
{
}

public class Booklist
{
    public Booklist() { }

    public Booklist(List inList)
    {
        Listid = inList.ListId;
        ListName = inList.ListName;
        Description = inList.Description;
        Rank = null;
        Ownerid = inList.OwnerId;
        Added = true;
    }
    public int Listid { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public int? Rank { get; set; }
    public string Ownerid { get; set; }
    public bool Added { get; set; }
}

public class BookListList : List<Booklist>
{

}

public class GenreList : List<Genre>
{

}


public class BaseBooksPageModel : BasePageModel
{
    public BaseBooksPageModel(BIRLContext context,
        IConfiguration configuration,
        IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {

    }

    #region Properties
    [BindProperty(SupportsGet = true)]
    public string msgInfo { get; set; }

    [BindProperty(SupportsGet = true)]
    public Book Book { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkHardcover { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkPaperback { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkKindle { get; set; }

    [BindProperty(SupportsGet = true)]
    public bool chkNook { get; set; }

    [BindProperty(SupportsGet = true)]
    public int SelectedAuthorId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int SelectedListId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int SelectedGenreId { get; set; }


    [BindProperty(SupportsGet = true)]
    public GenreList AssignedGenres { get; set; }

    [BindProperty(SupportsGet = true)]
    public AuthorList AssignedAuthors { get; set; }

    [BindProperty(SupportsGet = true)]
    public BookListList AssignedLists { get; set; }

    [BindProperty(SupportsGet = true)]
    public string NewAuthors { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Mode { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Message { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Action { get; set; }

    [BindProperty(SupportsGet = true)]
    public int DeleteAuthorID { get; set; }

    [BindProperty(SupportsGet = true)]
    public int DeleteListID { get; set; }

    [BindProperty(SupportsGet = true)]
    public int DeleteGenreID { get; set; }
    #endregion

    public SelectList UnassignedAuthors { get; set; }
    public SelectList UnassignedLists { get; set; }
    public SelectList UnassignedGenres { get; set; }

    private async Task LoadUnassignedAuthors()
    {
        // Refresh authors dropist
        IQueryable<Author> qryUnassignedAuthors = from a in _context.Authors.AsNoTracking()
                                                  where a.OwnerId.Equals(Book.OwnerId)
                                                  orderby a.AuthorName.ToLower()
                                                  select a;

        if (AssignedAuthors != null)
        {
            var AssignedAuthorIds = from a in AssignedAuthors
                                    select a.AuthorId;

            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !AssignedAuthorIds.ToList().Contains(a.AuthorId));
        }

        UnassignedAuthors = new SelectList(await qryUnassignedAuthors.ToListAsync(), nameof(Author.AuthorId), nameof(Author.AuthorName));

    }
    private async Task LoadUnassignedLists()
    {
        //Refresh booklists droplist

        IQueryable<List> qryUnassignedLists = from l in _context.Lists.AsNoTracking()
                                              where l.OwnerId.Equals(Book.OwnerId)
                                              orderby l.ListName
                                              select l;


        if (AssignedLists != null)
        {
            var AssignedListIds = from l in AssignedLists
                                  select l.Listid;

            qryUnassignedLists = qryUnassignedLists.Where(l => !AssignedListIds.ToList().Contains(l.ListId));
        }

        UnassignedLists = new SelectList(await qryUnassignedLists.ToListAsync(), nameof(List.ListId), nameof(List.ListName));

    }
    private async Task LoadUnassignedGenres()
    {
        //Refresh Genres droplist

        IQueryable<Genre> qryUnassignedGenres = from g in _context.Genres.AsNoTracking()
                                                where g.OwnerId.Equals(Book.OwnerId)
                                                orderby g.GenreName
                                                select g;

        if (AssignedGenres != null)
        {
            var AssignedGenreIds = from g in AssignedGenres
                                   select g.GenreId;

            qryUnassignedGenres = qryUnassignedGenres.Where(g => !AssignedGenreIds.ToList().Contains(g.GenreId));
        }

        UnassignedGenres = new SelectList(await qryUnassignedGenres.ToListAsync(), nameof(Genre.GenreId), nameof(Genre.GenreName));

    }
    protected async Task LoadDropLists()
    {
        await LoadUnassignedAuthors();
        await LoadUnassignedLists();
        await LoadUnassignedGenres();
    }
    protected void GetAssignedAuthors()
    {

        var qryAssignedAuthorIDs = from a in _context.BooksAuthorsLinks
                                   where a.BookId.Equals(Book.BookId) && a.OwnerId.Equals(Book.OwnerId)
                                   select a.AuthorId;

        var qryAssignedAuthors = from a in _context.Authors
                                 where a.OwnerId.Equals(Book.OwnerId)
                                 select a;

        var authorids = qryAssignedAuthorIDs.ToList();

        if (authorids.Count > 0)
        {
            AuthorList authors = new();

            foreach (int id in authorids)
            {
                Author author = qryAssignedAuthors.Where(a => a.AuthorId.Equals(id)).FirstOrDefault();

                if (author != null)
                {
                    authors.Add(new Author
                    {
                        AuthorId = author.AuthorId,
                        AuthorName = author.AuthorName,
                        OwnerId = author.OwnerId
                    });
                }
            }

            var qrySortedAuthors = from a in authors
                                   orderby a.AuthorName
                                   select a;

            AssignedAuthors = new AuthorList();

            foreach (var author in qrySortedAuthors)
            {
                AssignedAuthors.Add(new Author
                {
                    AuthorName = author.AuthorName,
                    AuthorId = author.AuthorId,
                    OwnerId = author.OwnerId
                });
            }
        }
    }
    protected void GetAssignedLists()
    {
        var qryAssignedLists = from l in _context.BooksListsLinks
                               where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                               select l;

        var theLists = qryAssignedLists.ToList();

        if (theLists != null && theLists.Count > 0)
        {
            AssignedLists = new BookListList();

            BookListList bookLists = new();

            foreach (var list in theLists)
            {
                var qryList = from l in _context.Lists
                              where l.ListId.Equals(list.ListId) && l.OwnerId.Equals(Book.OwnerId)
                              select l;

                bookLists.Add(new Booklist
                {
                    Listid = list.ListId,
                    ListName = qryList.First().ListName,
                    Description = qryList.First().Description,
                    Rank = list.Rank
                });
            }

            var qrySortedLists = from l in bookLists
                                 orderby l.ListName
                                 select l;

            foreach (var list in qrySortedLists)
            {
                AssignedLists.Add(new Booklist
                {
                    Listid = list.Listid,
                    ListName = list.ListName,
                    Description = list.Description,
                    Rank = list.Rank
                });
            }
        }
    }
    protected void GetAssignedGenres()
    {
        var qryAssignedGenreIds = from g in _context.BooksGenreLinks
                                  where g.BookId.Equals(Book.BookId) && g.OwnerId.Equals(Book.OwnerId)
                                  select g.GenreId;

        var qryGenre = from g in _context.Genres
                       where g.OwnerId.Equals(Book.OwnerId)
                       select g;

        AssignedGenres = new GenreList();

        var theGenres = qryAssignedGenreIds.ToList();

        if (theGenres != null && theGenres.Count > 0)
        {
            foreach (var genre in theGenres)
            {
                var theGenre = qryGenre.Where(g => g.GenreId.Equals(genre)).First();
                AssignedGenres.Add(theGenre);
            }
        }
    }

    //This function is responsible for responding to drop list selections for Authors, Book Lists, and Genres
    //and also to Delete buttons for these.
    protected async Task InitForm()
    {
        //Fetch form values for the dynamic fields (i.e. read the screen) from the POST
        //and put them into the model variables for the screen to redraw

        foreach (var key in Request.Form.Keys)
        {
            if (key.StartsWith("list.id"))
            {
                _ = int.TryParse(Request.Form[key], out int listid);

                //Another page or process could have deleted this list out from under us since the last form load
                //Verify it still exists before adding it to the AssignedLists

                var theList = _context.Lists.Find(listid, Book.OwnerId);

                if (theList != null)
                {
                    var rank = Request.Form[$"list.rank.{listid}"];

                    int? nrank = null;

                    if (!string.IsNullOrEmpty(rank))
                    {
                        //This parse should always succeed because the input is type number
                        if (int.TryParse(rank, out int irank))
                        {
                            nrank = irank;
                        }
                        else
                        {
                            ReportError($"Rank for list id {listid} must be numeric");
                        }
                    }

                    var IsAdded = Request.Form[$"list.added.{listid}"];

                    AssignedLists.Add(new Booklist
                    {
                        Listid = theList.ListId,
                        ListName = theList.ListName,
                        Rank = nrank,
                        Description = theList.Description,
                        Ownerid = theList.OwnerId,
                        Added = !string.IsNullOrEmpty(IsAdded)
                    });
                }
            }
            else if (key.StartsWith("author.id"))
            {
                _ = int.TryParse(Request.Form[key], out int authorid);

                //Another page or process could have deleted this author out from under us since the last form load
                //Verify it still exists before adding it to the AssignedAuthors

                var theAuthor = _context.Authors.Find(authorid, Book.OwnerId);

                if (theAuthor != null)
                {
                    AssignedAuthors.Add(new Author
                    {
                        AuthorName = theAuthor.AuthorName, //Author name may have been edited
                        AuthorId = authorid,
                        OwnerId = Book.OwnerId
                    });
                }
            }
            else if (key.StartsWith("genre.id"))
            {
                _ = int.TryParse(Request.Form[key], out int genreid);

                //Another page or process could have deleted this genre out from under us since the last form load
                //Verify it still exists before adding it to the AssignedGenres

                var theGenre = _context.Genres.Find(genreid, Book.OwnerId);

                if (theGenre != null)
                {
                    AssignedGenres.Add(theGenre);
                }
            }
        }
        //Reload the lists after the above selected assignments.
        await LoadDropLists();

        //Dispatch actions

        switch (Action)
        {
            case Actions.SearchISBN:
                if (ISBN.IsValid(Book.Isbn, out string ISBNError))
                {
                    PopulateBookFromCloud(out ISBNError);
                }

                if (!string.IsNullOrEmpty(ISBNError))
                {
                    ModelState.AddModelError("Book.Isbn", ISBNError);
                }
                break;
            case Actions.AddNewAuthor: await AddNewAuthor(); break;
            case Actions.AssignAuthor: await AssignAuthor(); break;
            case Actions.UnassignAuthor: await UnassignAuthor(); break;
            case Actions.AssignList: await AssignList(); break;
            case Actions.UnassignList: await UnassignList(); break;
            case Actions.AssignGenre: await AssignGenre(); break;
            case Actions.UnassignGenre: await UnassignGenre(); break;
            default:
                break;
        }

        //Here if a post was made which modified the form content
        SetDirty();

    }
    protected void PopulateBookFromCloud(out string ISBNError)
    {
        BookInfo theBook = BookService.SearchISBN(_settings.Google.ApplicationName, _settings.Google.APIKey, ISBN.StripISBN(Book.Isbn), out ISBNError);
        if (theBook != null)
        {
            if (string.IsNullOrEmpty(Book.Title.Trim()) || Book.Title.Equals("Searching for Title"))
            {
                Book.Title = theBook.Title;
            }

            if (string.IsNullOrEmpty(Book.Description))
            {
                Book.Description = theBook.Description;
            }
            else
            {
                Book.Description = $"{Book.Description}\r\n\r\n{theBook.Description}";
            }

            if (DateTime.TryParse(theBook.Published, out DateTime dtPublished))
            {
                Book.Published = dtPublished.ToString("MM/dd/yyyy");
            }
            else
            {
                Book.Published = theBook.Published;
            }

            if (!string.IsNullOrEmpty(theBook.PreviewLink))
            {
                Book.PreviewUrl = theBook.PreviewLink;
                Book.ThumbnailUrl = theBook.Thumbnail;
            }

            string Authors = string.Empty;

            if (theBook.Authors != null)
            {
                int a = 0;

                foreach (string author in theBook.Authors)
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

                    //Try to locate this author in lstUnassignedAuthors, and assign it

                    string authorLast = string.Empty;
                    string authorMI = string.Empty;
                    string authorFirst = string.Empty;

                    //Put the author name in the form "last, first [MI]"
                    string[] splitted = author.Split(' ');
                    if (splitted != null)
                    {
                        authorLast = splitted[^1];
                        authorFirst = splitted[0];

                        if (splitted.Length > 2) //There's a MI
                        {
                            authorMI = splitted[1];
                        }

                        string authorName = $"{authorLast}, {authorFirst} {authorMI}".Trim();

                        string authorSearch = authorName;

                        //See if this author is already assigned to this book

                        if (!AssignedAuthors.Any(a => a.AuthorName.Equals(authorSearch, StringComparison.OrdinalIgnoreCase) && a.OwnerId.Equals(Book.OwnerId)))
                        {
                            //See if we have an author by this name in the database

                            var qryExistingAuthor = from x in _context.Authors
                                                    where x.OwnerId.Equals(Book.OwnerId)
                                                    select x;

                            var ExistingAuthor = qryExistingAuthor.Where(x => x.AuthorName.Equals(authorSearch)).FirstOrDefault();

                            if (ExistingAuthor == null)
                            {
                                //The search failed.  
                                //If there's a MI, we may not have it in the database.  Try omitting it, and search again.

                                authorName = $"{authorLast}, {authorFirst}".Trim();

                                ExistingAuthor = qryExistingAuthor.Where(x => x.AuthorName.Equals(authorName)).FirstOrDefault();

                                if (ExistingAuthor == null)
                                {
                                    //Still no match.  As a last attempt, consider that the last name may
                                    //be in two parts.

                                    authorName = $"{authorMI} {authorLast}, {authorFirst}".Trim();
                                    ExistingAuthor = qryExistingAuthor.Where(x => x.AuthorName.Equals(authorName)).FirstOrDefault();
                                }
                            }

                            if (ExistingAuthor != null) //Found a matching author in the database.
                            {
                                //Verify that the author just found is not already in AssignedAuthors
                                //before we add them.

                                if (!AssignedAuthors.Any(a => a.AuthorId.Equals(ExistingAuthor.AuthorId)
                                                                            && a.OwnerId.Equals(ExistingAuthor.OwnerId)))
                                {
                                    AssignedAuthors.Add(new Author
                                    {
                                        AuthorId = ExistingAuthor.AuthorId,
                                        AuthorName = ExistingAuthor.AuthorName,
                                        OwnerId = ExistingAuthor.OwnerId
                                    });
                                };
                            }
                            else
                            {
                                if (a > 1)
                                {
                                    NewAuthors += $";{authorName}";
                                }
                                else
                                {
                                    NewAuthors += authorName;
                                }

                            }
                        }
                    }
                }
            }

            string Genres = string.Empty;

            if (theBook.Genres != null)
            {
                int g = 0;

                foreach (string genre in theBook.Genres)
                {
                    if (g == 0)
                    {
                        Genres = genre;
                    }
                    else
                    {
                        Genres += ", " + genre;
                    }

                    g++;

                    //If this genre is not already assigned, see if we have it in the database
                    if (!AssignedGenres.Any(g => g.GenreName.Equals(genre, StringComparison.OrdinalIgnoreCase)))
                    {
                        var qryGenre = from x in _context.Genres
                                       where x.GenreName.Equals(genre) && x.OwnerId.Equals(Book.OwnerId)
                                       select x;

                        var ExistingGenre = qryGenre.FirstOrDefault();

                        if (ExistingGenre != null) //Found it.  Assign it
                        {
                            AssignedGenres.Add(ExistingGenre);
                        }
                        //If not found, do nothing
                    }
                }
            }

            //Display a toast message.

            string isEBook = string.Empty;

            if (theBook.IsEBook != null)
            {
                isEBook = theBook.IsEBook.ToString();
            }

            msgInfo = $"Title: {theBook.Title}\r\nAuthor(s): {Authors}\r\nGenre(s): {Genres}\r\nEBook: {isEBook}";

        }

    }
    protected async Task AddNewAuthor()
    {
        //Add this author to the database and assign them to the book
        string NewAuthor = Request.Form["newauthor"];

        _context.Authors.Add(new Author
        {
            AuthorName = NewAuthor,
            OwnerId = Book.OwnerId
        });

        _context.SaveChanges();

        var qryNewAuthor = from a in _context.Authors
                           where a.AuthorName.Equals(NewAuthor) && a.OwnerId.Equals(Book.OwnerId)
                           select a;

        var theAuthor = await qryNewAuthor.FirstOrDefaultAsync();

        if (theAuthor != null)
        {
            AssignedAuthors.Add(theAuthor);

            AssignedAuthors.Sort((a, b) => a.AuthorName.CompareTo(b.AuthorName));
        }

        //Rebuild NewAuthors

        string[] theAuthors = NewAuthors.Split(';');
        NewAuthors = string.Empty;

        int i = 0;
        foreach (string author in theAuthors)
        {
            if (author != NewAuthor)
            {
                if (i > 0)
                {
                    NewAuthors += $";{author}";
                }
                else
                {
                    NewAuthors = author;
                }
                i++;
            }
        }
    }
    protected async Task AssignAuthor()
    {
        if (SelectedAuthorId != 0)
        {
            var theAuthor = _context.Authors.Find(SelectedAuthorId, Book.OwnerId);

            if (theAuthor != null)
            {
                AssignedAuthors.Add(theAuthor);

                AssignedAuthors.Sort((a, b) => a.AuthorName.CompareTo(b.AuthorName));
            }
            else
            {
                ReportError($"Author with id: {SelectedAuthorId} not found");
            }
        }
        else
        {
            ReportError($"Author id: {SelectedAuthorId} is invalid");
        }
        await LoadUnassignedAuthors();
    }
    protected async Task UnassignAuthor()
    {
        if (DeleteAuthorID != 0)
        {
            AssignedAuthors.Remove(AssignedAuthors.Find(a => a.AuthorId.Equals(DeleteAuthorID) && a.OwnerId.Equals(Book.OwnerId)));
        }

        AssignedAuthors.Sort((a, b) => a.AuthorName.CompareTo(b.AuthorName));

        await LoadUnassignedAuthors();

    }
    protected async Task AssignList()
    {
        if (SelectedListId != 0)
        {
            var theList = _context.Lists.Find(SelectedListId, Book.OwnerId);

            if (theList != null)
            {
                AssignedLists.Add(new(theList));

                AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
            }
            else
            {
                ReportError($"List with id: {SelectedListId} was not found");
            }
        }
        else
        {
            ReportError($"Selected List id: {SelectedListId} was invalid");
        }

        await LoadUnassignedLists();
    }
    protected async Task UnassignList()
    {
        if (DeleteListID != 0)
        {
            AssignedLists.Remove(AssignedLists.Find(a => a.Listid.Equals(DeleteListID) && a.Ownerid.Equals(Book.OwnerId)));
            AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
        }

        await LoadUnassignedLists();
    }
    protected async Task AssignGenre()
    {
        if (SelectedGenreId != 0)
        {
            var theGenre = _context.Genres.Find(SelectedGenreId, Book.OwnerId);

            if (theGenre != null)
            {
                AssignedGenres.Add(theGenre);

                AssignedGenres.Sort((a, b) => a.GenreName.CompareTo(b.GenreName));
            }
            else
            {
                ReportError($"Genre with id {SelectedGenreId} not found");
            }
        }
        else
        {
            ReportError($"Genre id {SelectedGenreId} is invalid");
        }

        await LoadUnassignedGenres();
    }
    protected async Task UnassignGenre()
    {
        if (DeleteGenreID != 0)
        {
            AssignedGenres.Remove(AssignedGenres.Find(g => g.GenreId.Equals(DeleteGenreID) && g.OwnerId.Equals(Book.OwnerId)));
            AssignedGenres.Sort((a, b) => a.GenreName.CompareTo(b.GenreName));
        }
        await LoadUnassignedGenres();
    }

}

