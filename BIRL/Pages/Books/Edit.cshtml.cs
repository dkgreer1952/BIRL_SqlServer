using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text;
using System.Text.Json;
using AssignmentChange = (BIRL.Pages.Books.AssignType assignType, BIRL.Pages.Books.AssignAction action, int id, string name, int? rank);

namespace BIRL.Pages.Books;

enum AssignType
{
    Author,
    BookList,
    Genre
}

enum AssignAction
{
    Add,
    Delete,
    Change
}

public class EditModel : BaseBooksPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, logger, options) { }

    List<AssignmentChange> AssignmentChanges = [];

    private async Task GetAssignmentsAsync()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        var qryAssignedAuthors = from l in _context.BooksAuthorsLinks.Include(a => a.Author)
                                 where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                                 orderby l.Author.Role != null, l.Author.Role, l.Author.AuthorName
                                 select new Authors(l.Author);

        AssignedAuthors = await qryAssignedAuthors.AsNoTracking().ToListAsync();

        jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors, options);

        var qryAssignedLists = from l in _context.BooksListsLinks.Include(l => l.List)
                               where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                               orderby l.List.ListName
                               select new Booklist(l.List, l.Rank, l.CreateDate.Date, false);

        AssignedLists = await qryAssignedLists.AsNoTracking().ToListAsync();

        jsonAssignedLists = JsonSerializer.Serialize(AssignedLists, options);

        var qryAssignedGenres = from g in _context.BooksGenreLinks.Include(g => g.Genre)
                                where g.BookId.Equals(Book.BookId) && g.OwnerId.Equals(Book.OwnerId)
                                orderby g.Genre.GenreName
                                select g.Genre;

        AssignedGenres = await qryAssignedGenres.AsNoTracking().ToListAsync();

        jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres, options);

    }

    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        _logger.LogInformation("Edit Book id={id}, owner={owner}", BookID, OwnerId);

        Book = _context.Books.AsNoTracking().Where(b => b.OwnerId == OwnerId && b.BookId == BookID).FirstOrDefault();

        if (Book is null)
        {
            ShowError($"Book with id: {BookID} was not found!");
            return Page();
        }

        ChangeCheckStr = JsonSerializer.Serialize(Book.ChangeCheck);

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                            User, Book,
                            BIRLOperations.Update);

        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        chkHardcover = !Book.Hardcover.IsEmpty() && Book.Hardcover.Equals("X");
        chkPaperback = !Book.Paperback.IsEmpty() && Book.Paperback.Equals("X");
        chkKindle = !Book.Kindle.IsEmpty() && Book.Kindle.Equals("X");
        chkNook = !Book.Nook.IsEmpty() && Book.Nook.Equals("X");

        AcquiredStr = Book?.Acquired is null ? string.Empty : ((DateTime)Book.Acquired).ToShortDateString();
        ReadStr = Book?.Read is null ? string.Empty : ((DateTime)Book.Read).ToShortDateString();

        //Must load the assignments first...
        await GetAssignmentsAsync();

        if (Book.BookCover != null)
        {
            BookCover.bookCoverBase64 = Convert.ToBase64String(Book.BookCover);
            BookCover.bookLink = Book.PreviewUrl;
            BookCover.Size = Book.BookCover.Length;
        }

        return Page();
    }
    public async Task<IActionResult> OnPostSaveAsync()
    {

        //Explicitly load the linking (assignment) tables, and their respective reference table
        _context.Entry(Book)
            .Collection(b => b.BooksAuthorsLinks).Load(); //Required in order to save assignments

        foreach (var link in Book.BooksAuthorsLinks)
        {
            _context.Entry(link)
              .Reference(l => l.Author).Load(); //For concurrency exception diagnostics only
        }

        _context.Entry(Book)
            .Collection(b => b.BooksListsLinks).Load(); //Required in order to save assignments

        foreach (var link in Book.BooksListsLinks)
        {
            _context.Entry(link)
                .Reference(l => l.List).Load(); //For concurrency exception diagnostics only
        }

        _context.Entry(Book)
            .Collection(b => b.BooksGenreLinks).Load(); //Required in order to save assignments

        foreach (var link in Book.BooksGenreLinks)
        {
            _context.Entry(link)
                .Reference(l => l.Genre).Load(); //For concurrency exception diagnostics only
        }

        Book.ChangeCheck = JsonSerializer.Deserialize<byte[]>(ChangeCheckStr);

        RebuildAssignments();

        if (BookCover.bookCoverBase64 != null)
        {
            Book.BookCover = Convert.FromBase64String(BookCover.bookCoverBase64);
        }

        //All form fields have been validated by the UI and/or 
        //loading code above at this point.

        if (!ModelState.IsValid)
        {
            //Diagnostic code
            //var errors = ModelState
            //    .Where(x => x.Value.Errors.Count > 0)
            //    .Select(x => new { x.Key, x.Value.Errors })
            //    .ToArray();

            return Page();
        }

        try
        {
            _context.Attach(Book).State = EntityState.Modified;

            Book.Title = Book.Title.CleanQuotes();
            Book.Description = Book.Description?.CleanQuotes();

            Book.Hardcover = chkHardcover ? "X" : null;
            Book.Paperback = chkPaperback ? "X" : null;
            Book.Kindle = chkKindle ? "X" : null;
            Book.Nook = chkNook ? "X" : null;

            if (!string.IsNullOrWhiteSpace(AcquiredStr)) Book.Acquired = DateTime.Parse(AcquiredStr);
            if (!string.IsNullOrWhiteSpace(ReadStr)) Book.Read = DateTime.Parse(ReadStr);

            Book.Isbn = Book.Isbn?.Trim();

            if (!NoUpdateModDate)
            {
                Book.ModDate = DateTime.Now;
            }

            /* NOTE:
              * Entity Framework will fill in the Bookid and Ownerid properties for the linked records below.
              * All save operations are conducted in a database transaction. If anything fails, nothing will change.
              */

            //Process the author links

            var addAuthors = AssignedAuthors.Where(a => !Book.BooksAuthorsLinks.Any(o => o.AuthorId == a.Id)).ToList();
            foreach (var addAuthor in addAuthors)
            {
                Book.BooksAuthorsLinks.Add(new()
                {
                    AuthorId = addAuthor.Id
                });

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.Author,
                    action = AssignAction.Add,
                    id = addAuthor.Id,
                    name = addAuthor.Name
                });
            }

            var removeAuthors = Book.BooksAuthorsLinks.Where(a => !AssignedAuthors.Any(o => o.Id == a.AuthorId)).ToList();

            foreach (var removeAuthor in removeAuthors)
            {
                Book.BooksAuthorsLinks.Remove(removeAuthor);

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.Author,
                    action = AssignAction.Delete,
                    id = removeAuthor.AuthorId,
                    name = removeAuthor.Author.AuthorName
                });
            }

            //Process the Booklists

            if (AssignedLists == null) throw new ArgumentNullException("AssignedLists is null!");
            foreach (var list in AssignedLists)
            {
                if (Book.BooksListsLinks.FirstOrDefault(l => l.ListId == list.Listid) is BooksListsLink listLink)
                {
                    if (listLink.Rank != list.Rank)
                    {
                        listLink.Rank = list.Rank;
                        listLink.Moddate = DateTime.Now;

                        AssignmentChanges.Add(new()
                        {
                            assignType = AssignType.BookList,
                            action = AssignAction.Change,
                            id = list.Listid,
                            name = list.ListName,
                            rank = list.Rank,
                        });
                    }
                }
                else
                {
                    Book.BooksListsLinks.Add(new()
                    {
                        ListId = list.Listid,
                        Rank = list.Rank
                    });

                    AssignmentChanges.Add(new()
                    {
                        assignType = AssignType.BookList,
                        action = AssignAction.Add,
                        id = list.Listid,
                        name = list.ListName,
                        rank = list.Rank
                    });
                }
            }

            var removeLists = Book.BooksListsLinks.Where(l => !AssignedLists.Any(o => o.Listid == l.ListId)).ToList();

            foreach (var removeList in removeLists)
            {
                Book.BooksListsLinks.Remove(removeList);

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.BookList,
                    action = AssignAction.Delete,
                    id = removeList.ListId,
                    name = removeList.List.ListName,
                    rank = removeList.Rank
                });
            }

            //Process Genre links

            var addGenres = AssignedGenres.Where(g => !Book.BooksGenreLinks.Any(o => o.GenreId == g.GenreId)).ToList();
            foreach (var addGenre in addGenres)
            {
                Book.BooksGenreLinks.Add(new()
                {
                    GenreId = addGenre.GenreId
                });

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.Genre,
                    action = AssignAction.Add,
                    id = addGenre.GenreId,
                    name = addGenre.GenreName
                });
            }

            var removeGenres = Book.BooksGenreLinks.Where(g => !AssignedGenres.Any(o => o.GenreId == g.GenreId)).ToList();

            foreach (var removeGenre in removeGenres)
            {
                Book.BooksGenreLinks.Remove(removeGenre);

                AssignmentChanges.Add(new()
                {
                    assignType = AssignType.Genre,
                    action = AssignAction.Delete,
                    id = removeGenre.GenreId,
                    name = removeGenre.Genre.GenreName
                });
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("BookId: {id} saved", Book.BookId);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var entry = ex.Entries.Single();
            var errors = HandleBookConcurrency(entry);
            var book = entry.Entity as Book;
            ChangeCheckStr = JsonSerializer.Serialize(book.ChangeCheck);

            StringBuilder sbErrorMsg = new();

            if (errors == null)
            {
                sbErrorMsg.Append("Book was deleted since this form was loaded\n");
            }
            else if (errors.Count > 0)
            {
                sbErrorMsg.Append("Book was updated since this form was loaded\n");

                foreach (var error in errors)
                {
                    ModelState.AddModelError($"book.{error.property}", error.error);
                }
            }

            if (AssignmentChanges.Count > 0)
            {
                sbErrorMsg.Append("Assignments changed since this form was opened.  Saving will perform the following:\r\n");
                foreach (var (assignType, action, id, name, rank) in AssignmentChanges)
                {
                    if (assignType == AssignType.BookList)
                    {
                        sbErrorMsg.Append($"{assignType} {action} Id: {id} Name: {name} Rank: {rank}\r\n");
                    }
                    else
                    {
                        sbErrorMsg.Append($"{assignType} {action} Id: {id} Name: {name}\r\n");
                    }
                }
            }

            if (sbErrorMsg.Length > 0)
            {
                _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, "Concurrency error while attempting to save book id: {id} ownerid: {owner}", Book.BookId, Book.OwnerId);
                ShowError(sbErrorMsg.ToString());
                return Page();
            }
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                if (exInner.Number == 547)
                {
                    ShowError("Book not saved. One or more Assignments were deleted since this form was opened.", exInner.InnerException?.Message);
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner, exInner.Message);
            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();

        }

        int idx = Book.Title.IndexOf('\n');

        string title = idx == -1 ? Book.Title : Book.Title.Substring(0, idx - 1);

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Book, DataActions.Updated, Book.BookId, Book.OwnerId, title));

    }

    private List<ErrorType> HandleBookConcurrency(EntityEntry entry)
    {
        List<ErrorType> errors = [];

        var book = entry.Entity as Book ?? throw new NotSupportedException("Don't know how to handle concurrency conflicts for " +
            entry.Metadata.Name);

        var whatTheDatabaseHasNow = _context.Books.AsNoTracking().FirstOrDefault(p => p.BookId == book.BookId && p.OwnerId == book.OwnerId);
        if (whatTheDatabaseHasNow == null) //Book was deleted
        {
            return null;
        }

        var otherUserData = _context.Entry(whatTheDatabaseHasNow);

        foreach (var property in entry.Metadata.GetProperties())
        {
            //var theOriginalValue = entry.Property(property.Name).OriginalValue;
            var otherUserValue = otherUserData.Property(property.Name).CurrentValue;
            var whatIWantedItToBe = entry.Property(property.Name).CurrentValue;

            if (property.Name == nameof(book.ChangeCheck))
            {
                //Sync the concurrency property so the exception is not thrown on next Save,
                //which will then overwrite otherUserData with current entry data
                entry.Property(property.Name).CurrentValue = otherUserValue;
            }
            else
            {
                if (whatIWantedItToBe != null && otherUserValue != null && !whatIWantedItToBe.Equals(otherUserValue))
                {
                    Type theType = otherUserValue.GetType();
                    if (theType.Name == "DateTime")
                    {
                        DateTime theDate = (DateTime)otherUserValue;
                        errors.Add(new(property.Name, $"Database: {theDate.ToShortDateString()}"));
                    }
                    else
                    {
                        errors.Add(new(property.Name, $"Database: {otherUserValue}"));
                    }
                }
                else if (whatIWantedItToBe == null ^ otherUserValue == null) //one is null and the other is not
                {
                    otherUserValue ??= "null";
                    Type theType = otherUserValue.GetType();
                    if (theType.Name == "DateTime")
                    {
                        DateTime theDate = (DateTime)otherUserValue;
                        errors.Add(new(property.Name, $"Database: {theDate.ToShortDateString()}"));
                    }
                    else
                    {
                        errors.Add(new(property.Name, $"Database: {otherUserValue}"));
                    }
                }
            }
        }

        return errors;
    }

}


