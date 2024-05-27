using BIRL_Lib;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Books;

public class Booklist
{
    public Booklist() { }

    public Booklist(List inList, int? inRank, bool bAdded = false)
    {
        Listid = inList.ListId;
        ListName = inList.ListName;
        Description = inList.Description;
        Rank = inRank;
        Ownerid = inList.OwnerId;
        Added = bAdded;
    }
    public int Listid { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public int? Rank { get; set; }
    public string Ownerid { get; set; }
    public bool Added { get; set; }
}

[BindProperties]
public partial class BaseBooksPageModel : BasePageModel
{
    public BaseBooksPageModel(BIRLContext context,
        IConfiguration configuration,
        IAuthorizationService authorizationService,
        IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }

    public class DateValidator : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (!string.IsNullOrEmpty(value?.ToString()))
            {
                if (DateTime.TryParse(value.ToString(), out DateTime theDate))
                {
                    if (theDate > DateTime.Now)
                    {
                        return new ValidationResult("No future date");
                    }
                }
                else
                {
                    return new ValidationResult("Invalid date");
                }
            }

            return ValidationResult.Success;
        }
    }

    #region Properties
    public string msgInfo { get; set; }

    [BindProperty(SupportsGet = true)]
    public Book Book { get; set; }

    public bool chkHardcover { get; set; }
    public bool chkPaperback { get; set; }
    public bool chkKindle { get; set; }
    public bool chkNook { get; set; }

    [BindProperty]
    public bool chkBookCover { get; set; }
    public int SelectedAuthorId { get; set; }
    public int SelectedListId { get; set; }
    public int SelectedGenreId { get; set; }
    public List<Genre> AssignedGenres { get; set; }
    public List<Author> AssignedAuthors { get; set; }
    public List<Booklist> AssignedLists { get; set; }
    public List<string> NewAuthors { get; set; }

    [BindProperty(SupportsGet = true)]
    [DateValidator]
    [Display(Name = "Acquired")]
    public string AcquiredStr { get; set; }

    [BindProperty(SupportsGet = true)]
    [DateValidator]
    [Display(Name = "Read")]
    public string ReadStr { get; set; }

    public BookInfo[] Volumes { get; set; }
    public int? SelectedVolume { get; set; } = null;

    [BindNever]
    public SelectList UnassignedAuthors { get; set; }

    [BindNever]
    public SelectList UnassignedLists { get; set; }

    [BindNever]
    public SelectList UnassignedGenres { get; set; }

    [BindProperty(SupportsGet = true)]
    public string AssignedAuthorIds { get; set; }

    #endregion

    #region Methods
    private class UnassignedAuthorsList { }
    private class UnassignedListsList { }
    private class UnassignedGenresList { }
    private class AssignedAuthorsList { }
    private class AssignedListsList { }
    private class AssignedGenresList { }
    private async Task<UnassignedListsList> LoadUnassignedListsAsync()
    {
        //Refresh booklists droplist

        IQueryable<List> qryUnassignedLists = from l in _context.Lists.AsNoTracking()
                                              where l.OwnerId.Equals(Book.OwnerId)
                                              orderby l.ListName
                                              select l;


        if (AssignedLists is not null)
        {
            var AssignedListIds = from l in AssignedLists
                                  select l.Listid;

            qryUnassignedLists = qryUnassignedLists.Where(l => !AssignedListIds.ToList().Contains(l.ListId));
        }

        UnassignedLists = new SelectList(await qryUnassignedLists.ToListAsync(), nameof(List.ListId), nameof(List.ListName));

        return new UnassignedListsList();

    }
    private async Task<UnassignedGenresList> LoadUnassignedGenresAsync()
    {
        //Refresh Genres droplist

        IQueryable<Genre> qryUnassignedGenres = from g in _context.Genres.AsNoTracking()
                                                where g.OwnerId.Equals(Book.OwnerId)
                                                orderby g.GenreName
                                                select g;

        if (AssignedGenres is not null)
        {
            var AssignedGenreIds = from g in AssignedGenres
                                   select g.GenreId;

            qryUnassignedGenres = qryUnassignedGenres.Where(g => !AssignedGenreIds.ToList().Contains(g.GenreId));
        }

        UnassignedGenres = new SelectList(await qryUnassignedGenres.ToListAsync(), nameof(Genre.GenreId), nameof(Genre.GenreName));

        return new UnassignedGenresList();

    }
    protected async Task LoadDropListsAsync()
    {
        await LoadUnassignedListsAsync();
        await LoadUnassignedGenresAsync();

        //The parallel, asynchronous code below isn't supported on SQL Server.
        //It will throw an InvalidOperation fault.  It does however seem to
        //work on Oracle. 😊
        //See: https://docs.microsoft.com/en-us/ef/core/miscellaneous/async

        //Task<UnassignedAuthorsList> UnassignedAuthorsTask = LoadUnassignedAuthorsAsync();
        //Task<UnassignedListsList> UnassignedListsTask = LoadUnassignedListsAsync();
        //Task<UnassignedGenresList> UnassignedGenresTask = LoadUnassignedGenresAsync();

        //await Task.WhenAll(UnassignedAuthorsTask, UnassignedListsTask, UnassignedGenresTask);
    }
    private async Task<AssignedAuthorsList> GetAssignedAuthorsAsync()
    {
        var qryAssignedAuthors = from l in _context.BooksAuthorsLinks
                                 .Include(l => l.Author).AsNoTracking()
                                 where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                                 orderby l.Author.AuthorName
                                 select l.Author;

        AssignedAuthors = await qryAssignedAuthors.ToListAsync();

        AssignedAuthorIds = string.Join(",", AssignedAuthors.Select(a => a.AuthorId.ToString()));

        return new AssignedAuthorsList();
    }
    private async Task<AssignedListsList> GetAssignedListsAsync()
    {
        var qryAssignedLists = from l in _context.BooksListsLinks
                               .Include(l => l.List).AsNoTracking()
                               where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                               orderby l.List.ListName
                               select new Booklist(l.List, l.Rank, false);

        AssignedLists = await qryAssignedLists.ToListAsync();

        return new AssignedListsList();
    }
    private async Task<AssignedGenresList> GetAssignedGenresAsync()
    {
        var qryAssignedGenres = from g in _context.BooksGenreLinks
                                .Include(g => g.Genre).AsNoTracking()
                                where g.BookId.Equals(Book.BookId) && g.OwnerId.Equals(Book.OwnerId)
                                orderby g.Genre.GenreName
                                select g.Genre;

        AssignedGenres = await qryAssignedGenres.ToListAsync();

        return new AssignedGenresList();
    }
    protected async Task GetAssignmentsAsync()
    {
        await GetAssignedAuthorsAsync();
        await GetAssignedListsAsync();
        await GetAssignedGenresAsync();

        //The parallel, asynchronous code below isn't supported on SQL Server.
        //It will throw an InvalidOperation fault.  It does however seem to
        //work on Oracle. 😊
        //See: https://docs.microsoft.com/en-us/ef/core/miscellaneous/async

        //Task<AssignedAuthorsList> AssignedAuthorsTask = GetAssignedAuthorsAsync();
        //Task<AssignedListsList> AssignedListsTask = GetAssignedListsAsync();
        //Task<AssignedGenresList> AssignedGenresTask = GetAssignedGenresAsync();

        //await Task.WhenAll(AssignedAuthorsTask, AssignedListsTask, AssignedGenresTask);
    }
    private async Task RefreshAssignmentsAsync()
    {
        for (int i = 0; i < AssignedAuthors.Count; i++)
        {
            if (await _context.Authors.FindAsync(AssignedAuthors[i].AuthorId, AssignedAuthors[i].OwnerId) is Author refAuthor)
            {
                AssignedAuthors[i].AuthorName = refAuthor.AuthorName;
            }
            else
            {
                AssignedAuthors.RemoveAt(i);
            }
        }


        for (int i = 0; i < AssignedLists.Count; i++)
        {
            if (await _context.Lists.FindAsync(AssignedLists[i].Listid, AssignedLists[i].Ownerid) is List refList)
            {
                AssignedLists[i].ListName = refList.ListName;
                AssignedLists[i].Description = refList.Description;
            }
            else
            {
                AssignedLists.RemoveAt(i);
            }
        }

        for (int i = 0; i < AssignedGenres.Count; i++)
        {
            if (await _context.Genres.FindAsync(AssignedGenres[i].GenreId, AssignedGenres[i].OwnerId) is Genre refGenre)
            {
                AssignedGenres[i].GenreName = refGenre.GenreName;
            }
            else
            {
                AssignedGenres.RemoveAt(i);
            }
        }

    }
    #endregion

    //Handlers for UI element interactions
    #region Handlers
    public PartialViewResult OnGetAuthorsPartial(string authorPattern)
    {
        List<int> assignedAuthorIds = [];

        if (!string.IsNullOrEmpty(AssignedAuthorIds))
        {
            string[] arIds = AssignedAuthorIds.Split(',', StringSplitOptions.TrimEntries);

            foreach (string arId in arIds)
            {
                assignedAuthorIds.Add(int.Parse(arId));
            }
        }

        // Refresh authors dropist
        var qryUnassignedAuthors = from a in _context.Authors.AsNoTracking()
                                   where a.OwnerId.Equals(Book.OwnerId)
                                   orderby a.AuthorName
                                   select new { a.AuthorId, a.AuthorName };

        if (authorPattern != "*")
        {
            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => a.AuthorName.Contains(authorPattern));
        }

        if (assignedAuthorIds.Count > 0)
        {
            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !assignedAuthorIds.ToList().Contains(a.AuthorId));
        }

        UnassignedAuthors = new SelectList(qryUnassignedAuthors.ToList(), nameof(Author.AuthorId), nameof(Author.AuthorName));

        return Partial("_AuthorsPartial", this);
    }

    public async Task<IActionResult> OnPostAssignAuthorAsync()
    {
        if (SelectedAuthorId != 0)
        {
            if (await _context.Authors.FindAsync(SelectedAuthorId, Book.OwnerId) is Author theAuthor)
            {
                AssignedAuthors.Add(theAuthor);

                AssignedAuthors.Sort((a, b) => a.AuthorName.CompareTo(b.AuthorName));

                AssignedAuthorIds = string.Join(",", AssignedAuthors.Select(a => a.AuthorId.ToString()));

                SetDirty();
            }
            else
            {
                ReportError($"Author with id: {SelectedAuthorId} not found");
            }
        }

        await LoadDropListsAsync();

        return Page();

    }
    public async Task<IActionResult> OnPostUnassignAuthorAsync(int id)
    {
        AssignedAuthors.Remove(AssignedAuthors.Find(a => a.AuthorId.Equals(id)));

        AssignedAuthorIds = string.Join(",", AssignedAuthors.Select(a => a.AuthorId.ToString()));

        SetDirty();

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostAssignListAsync()
    {
        if (SelectedListId != 0)
        {
            if (await _context.Lists.FindAsync(SelectedListId, Book.OwnerId) is List theList)
            {
                AssignedLists.Add(new(theList, null, true));

                SetDirty();

                AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));
            }
            else
            {
                ReportError($"List with id: {SelectedListId} was not found");
            }
        }

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostUnassignListAsync(int id)
    {
        AssignedLists.Remove(AssignedLists.Find(a => a.Listid.Equals(id)));

        SetDirty();

        await LoadDropListsAsync();

        return Page();

    }
    public async Task<IActionResult> OnPostAssignGenreAsync()
    {
        if (SelectedGenreId != 0)
        {
            if (await _context.Genres.FindAsync(SelectedGenreId, Book.OwnerId) is Genre theGenre)
            {
                AssignedGenres.Add(theGenre);

                SetDirty();

                AssignedGenres.Sort((a, b) => a.GenreName.CompareTo(b.GenreName));
            }
            else
            {
                ReportError($"Genre with id {SelectedGenreId} not found");
            }
        }

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostUnassignGenreAsync(int id)
    {
        AssignedGenres.Remove(AssignedGenres.Find(g => g.GenreId.Equals(id)));

        SetDirty();

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostNewAuthorAsync(string author)
    {
        _context.Authors.Add(new Author
        {
            AuthorName = author,
            OwnerId = Book.OwnerId
        });

        _context.SaveChanges();

        var qryNewAuthor = from a in _context.Authors.AsNoTracking()
                           where a.AuthorName.Equals(author) && a.OwnerId.Equals(Book.OwnerId)
                           select a;

        if (await qryNewAuthor.FirstOrDefaultAsync() is Author theAuthor)
        {
            AssignedAuthors.Add(theAuthor);

            NewAuthors.Remove(author);

            SetDirty();

            AssignedAuthors.Sort((a, b) => a.AuthorName.CompareTo(b.AuthorName));
        }

        await LoadDropListsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostSearchISBNAsync([FromServices] IBookService bookService)
    {
        if (!string.IsNullOrWhiteSpace(Book.Isbn))
        {
            Volumes = bookService.SearchISBN(Book.Isbn, out string ISBNError);

            if (!string.IsNullOrEmpty(ISBNError))
            {
                ModelState.AddModelError("Book.Isbn", ISBNError);
            }
            else if (Volumes is not null)
            {
                if (Volumes.Length == 1)
                {
                    SelectedVolume = 0;
                    await OnPostAssignVolumeAsync();
                }
            }
        }

        return Page();

    }
    public async Task<IActionResult> OnPostAssignVolumeAsync()
    {
        await LoadDropListsAsync();

        BookInfo volume = null;

        if (Volumes is not null && SelectedVolume is not null && SelectedVolume < Volumes.Length)
        {
            volume = Volumes[(int)SelectedVolume];

            if (string.IsNullOrEmpty(Book.Title.Trim()) || Book.Title.Equals("Searching for Title"))
            {
                Book.Title = volume.Title;
            }

            if (string.IsNullOrEmpty(Book.Description))
            {
                Book.Description = volume.Description;
            }
            else if (Book.Description != volume.Description)
            {
                Book.Description = $"{Book.Description}\r\n\r\n{volume.Description}";
            }

            if (DateTime.TryParse(volume.Published, out DateTime dtPublished))
            {
                Book.Published = dtPublished.ToString("MM/dd/yyyy");
            }
            else
            {
                Book.Published = volume.Published;
            }

            if (!string.IsNullOrEmpty(volume.PreviewLink))
            {
                Book.PreviewUrl = volume.PreviewLink;
                Book.ThumbnailUrl = volume.Thumbnail;
            }

            if (volume.Authors is not null)
            {
                foreach (string author in volume.Authors)
                {
                    //Try to locate this author in lstUnassignedAuthors, and assign it

                    string authorLast = string.Empty;
                    string authorMI = string.Empty;
                    string authorFirst = string.Empty;

                    //Put the author name in the form "last, first [MI]"
                    string[] splitted = author.Split(' ', StringSplitOptions.TrimEntries);
                    if (splitted is not null)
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

                            var qryExistingAuthor = from x in _context.Authors.AsNoTracking()
                                                    where x.OwnerId.Equals(Book.OwnerId)
                                                    select x;

                            var ExistingAuthor = await qryExistingAuthor.Where(x => x.AuthorName.Equals(authorSearch)).FirstOrDefaultAsync();

                            if (ExistingAuthor == null)
                            {
                                //The search failed.  
                                //If there's a MI, we may not have it in the database.  Try omitting it, and search again.

                                authorName = $"{authorLast}, {authorFirst}".Trim();

                                ExistingAuthor = await qryExistingAuthor.Where(x => x.AuthorName.Equals(authorName)).FirstOrDefaultAsync();

                                if (ExistingAuthor == null)
                                {
                                    //Still no match.  As a last attempt, consider that the last name may
                                    //be in two parts.

                                    authorName = $"{authorMI} {authorLast}, {authorFirst}".Trim();
                                    ExistingAuthor = await qryExistingAuthor.Where(x => x.AuthorName.Equals(authorName)).FirstOrDefaultAsync();
                                }
                            }

                            if (ExistingAuthor is not null) //Found a matching author in the database.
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
                                NewAuthors.Add(authorName);
                            }
                        }
                    }
                }
            }

            if (volume.Genres is not null)
            {

                foreach (string genre in volume.Genres)
                {
                    //If this genre is not already assigned, see if we have it in the database
                    if (!AssignedGenres.Any(g => g.GenreName.Equals(genre, StringComparison.OrdinalIgnoreCase)))
                    {
                        var qryGenre = from x in _context.Genres
                                       where x.GenreName.Equals(genre) && x.OwnerId.Equals(Book.OwnerId)
                                       select x;

                        var ExistingGenre = await qryGenre.FirstOrDefaultAsync();

                        if (ExistingGenre is not null) //Found it.  Assign it
                        {
                            AssignedGenres.Add(ExistingGenre);
                        }
                        //If not found, do nothing
                    }
                }
            }

            //Display a toast message.

            string isEBook = volume.IsEBook?.ToString();

            string Authors = volume.Authors is not null ? string.Join(", ", volume.Authors) : string.Empty;
            string Genres = volume.Genres is not null ? string.Join(", ", volume.Genres) : string.Empty;

            msgInfo = $"Title: {volume.Title}\r\nAuthor(s): {Authors}\r\nGenre(s): {Genres}\r\nEBook: {isEBook}";

            Volumes = null;

            SetDirty();
        }
        else
        {
            ModelState.AddModelError("Book.Isbn", "No record selected");
        }


        //These two lines are required to get the html textarea fields to update properly.
        //Comments is also a textarea, but is never updated by server-side code.

        ModelState["Book.Title"].AttemptedValue = Book.Title;
        ModelState["Book.Description"].AttemptedValue = Book.Description;

        return Page();
    }
    public async Task<IActionResult> OnPostRefresh()
    {
        await RefreshAssignmentsAsync();
        await LoadDropListsAsync();
        return Page();
    }


    #endregion

}

