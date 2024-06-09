using BIRL_Lib;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace BIRL.Pages.Books;

public class Booklist
{
    public Booklist() { }

    public Booklist(List inList, int? inRank, bool bAdded = false, bool focusme = false)
    {
        Listid = inList.ListId;
        ListName = inList.ListName;
        Description = inList.Description;
        Rank = inRank;
        Ownerid = inList.OwnerId;
        Added = bAdded;
        FocusMe = focusme;
    }
    public int Listid { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }
    public int? Rank { get; set; }
    public string Ownerid { get; set; }
    public bool Added { get; set; }
    public bool FocusMe { get; set; }
}

public class Authors
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string OwnerId { get; set; }
}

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
    [BindProperty]
    public string msgInfo { get; set; }

    [BindProperty(SupportsGet = true)]
    public Book Book { get; set; }

    [BindProperty]
    public bool chkHardcover { get; set; }
    [BindProperty]
    public bool chkPaperback { get; set; }
    [BindProperty]
    public bool chkKindle { get; set; }
    [BindProperty]
    public bool chkNook { get; set; }
    [BindProperty]
    public bool chkBookCover { get; set; }

    public int SelectedAuthorId { get; set; }
    public int SelectedListId { get; set; }
    public int SelectedGenreId { get; set; }

    public List<Authors> AssignedAuthors { get; set; }
    public List<Genre> AssignedGenres { get; set; }
    public List<Booklist> AssignedLists { get; set; }

    [BindProperty]
    public List<string> NewAuthors { get; set; }

    [BindProperty]
    [DateValidator]
    [Display(Name = "Acquired")]
    public string AcquiredStr { get; set; }

    [BindProperty]
    [DateValidator]
    [Display(Name = "Read")]
    public string ReadStr { get; set; }

    [BindProperty]
    public BookInfo[] Volumes { get; set; }
    
    [BindProperty]
    public int? SelectedVolume { get; set; } = null;

    public SelectList UnassignedAuthors { get; set; }
    public SelectList UnassignedLists { get; set; }
    public SelectList UnassignedGenres { get; set; }

    [BindProperty(SupportsGet = true)]
    public string jsonAssignedAuthors { get; set; }

    [BindProperty(SupportsGet = true)]
    public string jsonAssignedLists { get; set; }

    [BindProperty(SupportsGet = true)]
    public string jsonAssignedGenres { get; set; }

    #endregion

    #region Methods

    protected void RebuildAssignments()
    {
        AssignedAuthors = string.IsNullOrEmpty(jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(Uri.UnescapeDataString(jsonAssignedAuthors));

        AssignedLists = string.IsNullOrEmpty(jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(Uri.UnescapeDataString(jsonAssignedLists));

        AssignedGenres = string.IsNullOrEmpty(jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(Uri.UnescapeDataString(jsonAssignedGenres));

    }
    protected async Task GetAssignmentsAsync()
    {
        var qryAssignedAuthors = from l in _context.BooksAuthorsLinks
                                   .Include(l => l.Author).AsNoTracking()
                                 where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                                 orderby l.Author.AuthorName
                                 select new Authors { Id = l.AuthorId, Name = l.Author.AuthorName, OwnerId = l.OwnerId };

        AssignedAuthors = await qryAssignedAuthors.ToListAsync();

        jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));

        var qryAssignedLists = from l in _context.BooksListsLinks
                               .Include(l => l.List).AsNoTracking()
                               where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                               orderby l.List.ListName
                               select new Booklist(l.List, l.Rank, false, false);

        AssignedLists = await qryAssignedLists.ToListAsync();

        jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));

        var qryAssignedGenres = from g in _context.BooksGenreLinks
                                  .Include(g => g.Genre).AsNoTracking()
                                where g.BookId.Equals(Book.BookId) && g.OwnerId.Equals(Book.OwnerId)
                                orderby g.Genre.GenreName
                                select g.Genre;

        AssignedGenres = await qryAssignedGenres.ToListAsync();

        jsonAssignedGenres = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedGenres));

    }

    #endregion

    //Handlers for UI element interactions
    #region Handlers

    #region Authors
    public PartialViewResult OnGetAssignedAuthorsPartial()
    {
        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);
        }

        return Partial("_AssignedAuthorsPartial", this);
    }
    public PartialViewResult OnGetAuthorsPartial(string authorPattern)
    {
        List<int> assignedAuthorIds = [];

        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);
            assignedAuthorIds = AssignedAuthors.Select(a => a.Id).ToList();
        }

        // Refresh authors dropist
        var qryUnassignedAuthors = from a in _context.Authors.AsNoTracking()
                                   where a.OwnerId.Equals(Book.OwnerId)
                                   orderby a.AuthorName
                                   select new Authors { Id = a.AuthorId, Name = a.AuthorName, OwnerId = a.OwnerId };

        if (!string.IsNullOrEmpty(authorPattern))
        {
            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => a.Name.Contains(authorPattern));
        }

        if (assignedAuthorIds.Count > 0)
        {
            qryUnassignedAuthors = qryUnassignedAuthors.Where(a => !assignedAuthorIds.Contains(a.Id));
        }


        UnassignedAuthors = new SelectList(qryUnassignedAuthors.ToList(), nameof(Authors.Id), nameof(Authors.Name));

        return Partial("_AuthorsPartial", this);
    }

    public IActionResult OnGetAssignAuthor(int id)
    {
        AssignedAuthors = string.IsNullOrEmpty(jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);

        if (_context.Authors.Find(id, Book.OwnerId) is Author theAuthor)
        {
            AssignedAuthors.Add(new() { Id = theAuthor.AuthorId, Name = theAuthor.AuthorName, OwnerId = theAuthor.OwnerId });

            AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));

            jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));
        }
        else
        {
            ReportError($"Author with id: {SelectedAuthorId} not found");
        }

        return new JsonResult(jsonAssignedAuthors);

    }
    public IActionResult OnGetUnassignAuthor(int id)
    {
        AssignedAuthors = string.IsNullOrEmpty(jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);

        AssignedAuthors.Remove(AssignedAuthors.Find(a => a.Id.Equals(id)));

        jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));

        return new JsonResult(jsonAssignedAuthors);

    }
    public IActionResult OnGetRefreshAssignedAuthors()
    {
        AssignedAuthors = AssignedAuthors = string.IsNullOrEmpty(jsonAssignedAuthors) ? [] : JsonSerializer.Deserialize<List<Authors>>(jsonAssignedAuthors);

        for (int i = 0; i < AssignedAuthors.Count; i++)
        {
            if (_context.Authors.Find(AssignedAuthors[i].Id, AssignedAuthors[i].OwnerId) is Author refAuthor)
            {
                AssignedAuthors[i].Name = refAuthor.AuthorName;
            }
            else
            {
                AssignedAuthors.RemoveAt(i);
            }
        }

        jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));

        return new JsonResult(jsonAssignedAuthors);

    }
    #endregion

    #region Lists
    public PartialViewResult OnGetListsPartial()
    {
        //Refresh booklists droplist
        List<int> assignedListIds = [];

        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
            assignedListIds = AssignedLists.Select(l => l.Listid).ToList();
        }

        IQueryable<List> qryUnassignedLists = from l in _context.Lists.AsNoTracking()
                                              where l.OwnerId.Equals(Book.OwnerId)
                                              orderby l.ListName
                                              select l;


        if (assignedListIds.Count > 0)
        {
            qryUnassignedLists = qryUnassignedLists.Where(l => !assignedListIds.Contains(l.ListId));
        }

        UnassignedLists = new SelectList(qryUnassignedLists.ToList(), nameof(List.ListId), nameof(List.ListName));


        return Partial("_ListsPartial", this);
    }
    public PartialViewResult OnGetAssignedListsPartial()
    {
        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
        }

        return Partial("_AssignedListsPartial", this);
    }

    public IActionResult OnGetAssignList(int id)
    {
        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
        }
        else
        {
            AssignedLists = [];
        }

        if (_context.Lists.Find(id, Book.OwnerId) is List theList)
        {
            AssignedLists.Add(new(theList, null, true, true));

            AssignedLists.Sort((a, b) => a.ListName.CompareTo(b.ListName));

            jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));
        }
        else
        {
            ReportError($"List with id: {SelectedListId} was not found");
        }

        return new JsonResult(jsonAssignedLists);

    }
    public IActionResult OnGetUnassignList(int id)
    {
        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
        }
        else
        {
            AssignedLists = [];
        }

        AssignedLists.Remove(AssignedLists.Find(l => l.Listid.Equals(id)));

        jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));

        return new JsonResult(jsonAssignedLists);
    }
    public IActionResult OnGetRankChanged(int id, int rank)
    {
        if (!string.IsNullOrEmpty(jsonAssignedLists))
        {
            AssignedLists = JsonSerializer.Deserialize<List<Booklist>>(jsonAssignedLists);
        }
        else
        {
            AssignedLists = [];
        }

        if (AssignedLists.Find(l => l.Listid == id) is Booklist theList)
        {
            theList.Rank = rank == 0 ? null : rank;
            theList.FocusMe = false;
            jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));
        }

        return new JsonResult(jsonAssignedLists);
    }
    public IActionResult OnGetRefreshAssignedLists()
    {
        AssignedLists = string.IsNullOrEmpty(jsonAssignedLists) ? [] : JsonSerializer.Deserialize<List<Booklist>>(Uri.UnescapeDataString(jsonAssignedLists));

        for (int i = 0; i < AssignedLists.Count; i++)
        {
            if (_context.Lists.Find(AssignedLists[i].Listid, AssignedLists[i].Ownerid) is List refList)
            {
                AssignedLists[i].ListName = refList.ListName;
                AssignedLists[i].Description = refList.Description;
            }
            else
            {
                AssignedLists.RemoveAt(i);
            }
        }

        jsonAssignedLists = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedLists));

        return new JsonResult(jsonAssignedLists);
    }
    #endregion

    #region Genres
    public PartialViewResult OnGetAssignedGenresPartial()
    {
        if (!string.IsNullOrEmpty(jsonAssignedGenres))
        {
            AssignedGenres = JsonSerializer.Deserialize<List<Genre>>(jsonAssignedGenres);
        }

        return Partial("_AssignedGenresPartial", this);

    }
    public PartialViewResult OnGetGenresPartial()
    {
        List<int> assignedGenreIds = [];

        if (!string.IsNullOrEmpty(jsonAssignedGenres))
        {
            AssignedGenres = JsonSerializer.Deserialize<List<Genre>>(jsonAssignedGenres);
            assignedGenreIds = AssignedGenres.Select(g => g.GenreId).ToList();
        }

        //Refresh Genres droplist

        IQueryable<Genre> qryUnassignedGenres = from g in _context.Genres.AsNoTracking()
                                                where g.OwnerId.Equals(Book.OwnerId)
                                                orderby g.GenreName
                                                select g;

        if (AssignedGenres is not null)
        {
            qryUnassignedGenres = qryUnassignedGenres.Where(g => !assignedGenreIds.ToList().Contains(g.GenreId));
        }

        UnassignedGenres = new SelectList(qryUnassignedGenres.ToList(), nameof(Genre.GenreId), nameof(Genre.GenreName));


        return Partial("_GenresPartial", this);
    }

    public IActionResult OnGetAssignGenre(int id)
    {

        AssignedGenres = string.IsNullOrEmpty(jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(jsonAssignedGenres);

        if (_context.Genres.Find(id, Book.OwnerId) is Genre theGenre)
        {
            AssignedGenres.Add(theGenre);

            AssignedGenres.Sort((a, b) => a.GenreName.CompareTo(b.GenreName));

            jsonAssignedGenres = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedGenres));
        }
        else
        {
            ReportError($"Genre with id {SelectedGenreId} not found");
        }

        return new JsonResult(jsonAssignedGenres);
    }
    public IActionResult OnGetUnassignGenre(int id)
    {
        AssignedGenres = string.IsNullOrEmpty(jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(jsonAssignedGenres);

        AssignedGenres.Remove(AssignedGenres.Find(g => g.GenreId.Equals(id)));

        jsonAssignedGenres = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedGenres));

        return new JsonResult(jsonAssignedGenres);
    }
    public IActionResult OnGetRefreshAssignedGenres()
    {
        AssignedGenres = string.IsNullOrEmpty(jsonAssignedGenres) ? [] : JsonSerializer.Deserialize<List<Genre>>(jsonAssignedGenres);

        for (int i = 0; i < AssignedGenres.Count; i++)
        {
            if (_context.Genres.Find(AssignedGenres[i].GenreId, AssignedGenres[i].OwnerId) is Genre refGenre)
            {
                AssignedGenres[i].GenreName = refGenre.GenreName;
            }
            else
            {
                AssignedGenres.RemoveAt(i);
            }
        }

        jsonAssignedGenres = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedGenres));

        return new JsonResult(jsonAssignedGenres);
    }
    #endregion

    public async Task<IActionResult> OnPostNewAuthorAsync(string author)
    {
        _context.Authors.Add(new Author
        {
            AuthorName = author,
            OwnerId = Book.OwnerId
        });

        _context.SaveChanges();

        if (!string.IsNullOrEmpty(jsonAssignedAuthors))
        {
            AssignedAuthors = JsonSerializer.Deserialize<List<Authors>>(Uri.UnescapeDataString(jsonAssignedAuthors));
        }
        else
        {
            AssignedAuthors = [];
        }

        var qryNewAuthor = from a in _context.Authors.AsNoTracking()
                           where a.AuthorName.Equals(author) && a.OwnerId.Equals(Book.OwnerId)
                           select a;

        if (await qryNewAuthor.FirstOrDefaultAsync() is Author theAuthor)
        {
            AssignedAuthors.Add(new() { Id = theAuthor.AuthorId, Name = theAuthor.AuthorName, OwnerId = theAuthor.OwnerId });

            jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));

            NewAuthors.Remove(author);

            SetDirty();

            AssignedAuthors.Sort((a, b) => a.Name.CompareTo(b.Name));
        }

        RebuildAssignments();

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
        RebuildAssignments();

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

                        if (!AssignedAuthors.Any(a => a.Name.Equals(authorSearch, StringComparison.OrdinalIgnoreCase) && a.OwnerId.Equals(Book.OwnerId)))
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

                                if (!AssignedAuthors.Any(a => a.Id.Equals(ExistingAuthor.AuthorId)
                                                                            && a.OwnerId.Equals(ExistingAuthor.OwnerId)))
                                {
                                    AssignedAuthors.Add(new()
                                    {
                                        Id = ExistingAuthor.AuthorId,
                                        Name = ExistingAuthor.AuthorName,
                                        OwnerId = ExistingAuthor.OwnerId
                                    }
                                    );

                                    jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors)); jsonAssignedAuthors = Uri.EscapeDataString(JsonSerializer.Serialize(AssignedAuthors));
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
    #endregion
}
