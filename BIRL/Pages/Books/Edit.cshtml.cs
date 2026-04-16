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
                                 where l.BookId.Equals(book.BookId) && l.OwnerId.Equals(book.OwnerId)
                                 orderby l.Author.Role != null, l.Author.Role, l.Author.AuthorName
                                 select new Authors(l.Author);

        AssignedAuthors = await qryAssignedAuthors.AsNoTracking().ToListAsync();

        jsonAssignedAuthors = JsonSerializer.Serialize(AssignedAuthors, options);

        var qryAssignedLists = from l in _context.BooksListsLinks.Include(l => l.List)
                               where l.BookId.Equals(book.BookId) && l.OwnerId.Equals(book.OwnerId)
                               orderby l.List.ListName
                               select new Booklist(l.List, l.Rank, l.CreateDate.Date, false);

        AssignedLists = await qryAssignedLists.AsNoTracking().ToListAsync();

        jsonAssignedLists = JsonSerializer.Serialize(AssignedLists, options);

        var qryAssignedGenres = from g in _context.BooksGenreLinks.Include(g => g.Genre)
                                where g.BookId.Equals(book.BookId) && g.OwnerId.Equals(book.OwnerId)
                                orderby g.Genre.GenreName
                                select g.Genre;

        AssignedGenres = await qryAssignedGenres.AsNoTracking().ToListAsync();

        jsonAssignedGenres = JsonSerializer.Serialize(AssignedGenres, options);

    }

    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        _logger.LogInformation("Edit Book id={id}, owner={owner}", BookID, OwnerId);

        if ((book = await _context.Books.FindAsync(BookID, OwnerId)) is null)
        {
            ShowError($"Book with id: {BookID} was not found!");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                            User, book,
                            BIRLOperations.Update);

        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        ChangeCheckStr = JsonSerializer.Serialize(book.ChangeCheck);

        chkHardcover = !string.IsNullOrEmpty(book.Hardcover) && book.Hardcover.Equals("X");
        chkPaperback = !string.IsNullOrEmpty(book.Paperback) && book.Paperback.Equals("X");
        chkKindle = !string.IsNullOrEmpty(book.Kindle) && book.Kindle.Equals("X");
        chkNook = !string.IsNullOrEmpty(book.Nook) && book.Nook.Equals("X");

        chkBookCover = _options.BookCover;

        AcquiredStr = book?.Acquired is null ? string.Empty : ((DateTime)book.Acquired).ToShortDateString();
        ReadStr = book?.Read is null ? string.Empty : ((DateTime)book.Read).ToShortDateString();

        //Must load the assignments first...
        await GetAssignmentsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostSaveAsync()
    {
        //Ensure the linked tables are tracked
        var dbBook = _context.Books.Where(b => b.OwnerId == ConfigOwner && b.BookId == book.BookId)
            .Include(b => b.BooksAuthorsLinks)
            .Include(b => b.BooksListsLinks)
            .Include(b => b.BooksGenreLinks)
            .FirstOrDefault();

        RebuildAssignments();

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

        dbBook.ChangeCheck = JsonSerializer.Deserialize<byte[]>(ChangeCheckStr);

        dbBook.Title = StringOps.Process(book.Title);

        if (!string.IsNullOrWhiteSpace(AcquiredStr)) dbBook.Acquired = DateTime.Parse(AcquiredStr);
        if (!string.IsNullOrWhiteSpace(ReadStr)) dbBook.Read = DateTime.Parse(ReadStr);

        dbBook.Isbn = book.Isbn?.Trim();


        try
        {

            dbBook.Title = book.Title;
            dbBook.FirstPublished = book.FirstPublished;
            dbBook.Published = book.Published;
            dbBook.Edition = book.Edition;

            dbBook.Hardcover = chkHardcover ? "X" : null;
            dbBook.Paperback = chkPaperback ? "X" : null;
            dbBook.Kindle = chkKindle ? "X" : null;
            dbBook.Nook = chkNook ? "X" : null;

            dbBook.Isbn = book.Isbn;
            if (!string.IsNullOrEmpty(book.Isbn))
            {
                dbBook.ThumbnailUrl = book.ThumbnailUrl;
                dbBook.PreviewUrl = book.PreviewUrl;
            }
            else
            {
                dbBook.ThumbnailUrl = null;
                dbBook.PreviewUrl = null;
            }

            dbBook.Description = book.Description;
            dbBook.Comments = book.Comments;

            dbBook.ModDate = DateTime.Now;

            /* NOTE:
              * Entity Framework will fill in the Bookid and Ownerid properties for the linked records below.
              * All save operations are conducted in a database transaction. If anything fails, nothing will change.
              */

            //Add the author links

            var addAuthors = AssignedAuthors.Where(a => !dbBook.BooksAuthorsLinks.Any(o => o.AuthorId == a.Id)).ToList();
            foreach (var addAuthor in addAuthors)
            {
                dbBook.BooksAuthorsLinks.Add(new()
                {
                    AuthorId = addAuthor.Id
                });
            }

            var removeAuthors = dbBook.BooksAuthorsLinks.Where(a => !AssignedAuthors.Any(o => o.Id == a.AuthorId)).ToList();

            foreach (var removeAuthor in removeAuthors)
            {
                dbBook.BooksAuthorsLinks.Remove(removeAuthor);
            }

            //Add the Booklists

            if (AssignedLists == null) throw new ArgumentNullException("AssignedLists is null!");
            foreach (var list in AssignedLists)
            {
                if (dbBook.BooksListsLinks.FirstOrDefault(l => l.ListId == list.Listid) is BooksListsLink listLink)
                {
                    if (listLink.Rank != list.Rank)
                    {
                        listLink.Rank = list.Rank;
                        listLink.Moddate = DateTime.Now;
                    }
                }
                else
                {
                    dbBook.BooksListsLinks.Add(new()
                    {
                        ListId = list.Listid,
                        Rank = list.Rank
                    });
                }
            }

            var removeLists = dbBook.BooksListsLinks.Where(l => !AssignedLists.Any(o => o.Listid == l.ListId)).ToList();

            foreach (var removeList in removeLists)
            {
                dbBook.BooksListsLinks.Remove(removeList);
            }

            //Add Genre links

            var addGenres = AssignedGenres.Where(g => !dbBook.BooksGenreLinks.Any(o => o.GenreId == g.GenreId)).ToList();
            foreach (var addGenre in addGenres)
            {
                dbBook.BooksGenreLinks.Add(new()
                {
                    GenreId = addGenre.GenreId
                });
            }

            var removeGenres = dbBook.BooksGenreLinks.Where(g => !AssignedGenres.Any(o => o.GenreId == g.GenreId)).ToList();

            foreach (var removeGenre in removeGenres)
            {
                dbBook.BooksGenreLinks.Remove(removeGenre);
            }

            //_context.Attach(dbBook).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            _logger.LogInformation("BookId: {id} saved", book.BookId);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var entry = ex.Entries.Single();
            var errors = HandleBookConcurrency(entry);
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

            if (AssignmentChanges.Any())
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
                _logger.LogError(BIRLEventId.DbUpdateConcurrencyException, "Concurrency error while attempting to save book id: {id} ownerid: {owner}", book.BookId, book.OwnerId);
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

        int idx = book.Title.IndexOf('\n');

        string title = idx == -1 ? book.Title : book.Title.Substring(0, idx - 1);

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Book, DataActions.Updated, book.BookId, book.OwnerId, title));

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
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
                else if (whatIWantedItToBe == null ^ otherUserValue == null) //one is null and the other is not
                {
                    otherUserValue ??= "null";
                    errors.Add(new(property.Name, $"updated to: {otherUserValue}"));
                }
            }
        }

        return errors;
    }

}


