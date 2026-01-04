using BIRL.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text;
using System.Text.Json;
namespace BIRL.Pages.Books;

public class EditModel : BaseBooksPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<EditModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, logger, options) { }

    private async Task GetAssignmentsAsync()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);

        var qryAssignedAuthors = from l in _context.BooksAuthorsLinks.Include(a => a.Author)
                                 where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                                 orderby l.Author.AuthorName
                                 select new Authors { Id = l.AuthorId, Name = l.Author.AuthorName, OwnerId = l.OwnerId };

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

        if ((Book = await _context.Books.FindAsync(BookID, OwnerId)) is null)
        {
            ShowError($"Book with id: {BookID} was not found!");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                            User, Book,
                            BIRLOperations.Update);

        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
        }

        ChangeCheckStr = JsonSerializer.Serialize(Book.ChangeCheck);

        chkHardcover = !string.IsNullOrEmpty(Book.Hardcover) && Book.Hardcover.Equals("X");
        chkPaperback = !string.IsNullOrEmpty(Book.Paperback) && Book.Paperback.Equals("X");
        chkKindle = !string.IsNullOrEmpty(Book.Kindle) && Book.Kindle.Equals("X");
        chkNook = !string.IsNullOrEmpty(Book.Nook) && Book.Nook.Equals("X");

        chkBookCover = _options.BookCover;

        AcquiredStr = Book?.Acquired is null ? string.Empty : ((DateTime)Book.Acquired).ToString(StringOps.DateFormat);
        ReadStr = Book?.Read is null ? string.Empty : ((DateTime)Book.Read).ToString(StringOps.DateFormat);

        //Must load the assignments first...
        await GetAssignmentsAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostSaveAsync()
    {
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

        Book.ChangeCheck = JsonSerializer.Deserialize<byte[]>(ChangeCheckStr);

        Book.Title = StringOps.Process(Book.Title);

        if (!string.IsNullOrWhiteSpace(AcquiredStr)) Book.Acquired = DateTime.Parse(AcquiredStr);
        if (!string.IsNullOrWhiteSpace(ReadStr)) Book.Read = DateTime.Parse(ReadStr);

        Book.Isbn = Book.Isbn?.Trim();

        Book.ModDate = DateTime.Now;

        try
        {

            Book.Hardcover = chkHardcover ? "X" : null;
            Book.Paperback = chkPaperback ? "X" : null;
            Book.Kindle = chkKindle ? "X" : null;
            Book.Nook = chkNook ? "X" : null;

            bLinksChanged = CreateOrRemoveLinks();

            _context.Attach(Book).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            _logger.LogInformation("BookId: {id} saved", Book.BookId);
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
                    ModelState.AddModelError($"Book.{error.property}", error.error);
                }
            }

            if (bLinksChanged)
            {
                sbErrorMsg.Append("One or more Assignments changed. Re-edit the record to see the changes.");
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

    private bool CreateOrRemoveLinks()
    {
        bool changed = false;

        //Save the link fields

        //Author links...

        if (AssignedAuthors == null) throw new ArgumentNullException("AssignedAuthors is null!");

        //First get the existing author links
        var qryOrigAuthorLinks = from a in _context.BooksAuthorsLinks
                                 where a.BookId.Equals(Book.BookId) && a.OwnerId.Equals(Book.OwnerId)
                                 select a;

        var deleteAuthorLinks = qryOrigAuthorLinks.Where(o => !AssignedAuthors.Select(a => a.Id).Contains(o.AuthorId));

        changed |= deleteAuthorLinks.Any();

        _context.BooksAuthorsLinks.RemoveRange(deleteAuthorLinks);

        //Locate any authors not in the original list, and add them

        var addAuthorLinks = AssignedAuthors.Where(a => !qryOrigAuthorLinks.Select(o => o.AuthorId).Contains(a.Id));

        changed |= addAuthorLinks.Any();

        foreach (var author in addAuthorLinks)
        {
            _context.BooksAuthorsLinks.Add(new()
            {
                BookId = Book.BookId,
                AuthorId = author.Id,
                OwnerId = Book.OwnerId
            });
        }

        //Booklist links...

        if (AssignedLists == null) throw new ArgumentNullException("AssignedLists is null!");

        var qryOrigLists = from l in _context.BooksListsLinks
                           where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                           select l;

        var deleteBooklistLinks = qryOrigLists.Where(o => !AssignedLists.Select(a => a.Listid).Contains(o.ListId));

        changed |= deleteBooklistLinks.Any();

        _context.BooksListsLinks.RemoveRange(deleteBooklistLinks);

        //Locate any list links not in the original set and add them...

        var addBooklistLinks = AssignedLists.Where(a => !qryOrigLists.Select(o => o.ListId).Contains(a.Listid));

        changed |= addBooklistLinks.Any();

        foreach (var list in addBooklistLinks)
        {
            _context.BooksListsLinks.Add(new()
            {
                BookId = Book.BookId,
                ListId = list.Listid,
                Rank = list.Rank,
                OwnerId = Book.OwnerId
            });
        }

        //Update Ranks if different than database value

        var OrigLists = qryOrigLists.ToList();

        foreach (var list in AssignedLists)
        {
            if (OrigLists.Find(l => l.ListId.Equals(list.Listid)) is BooksListsLink dbList)
            {
                if (dbList.Rank != list.Rank)
                {
                    dbList.Rank = list.Rank;
                    //FindList.Moddate = DateTime.Now;

                    changed |= true;
                }
            }
        }

        //Genre links...

        if (AssignedGenres == null) throw new ArgumentNullException("AssignedGenres is null!");

        var qryOrigGenres = from g in _context.BooksGenreLinks
                            where g.BookId.Equals(Book.BookId) && g.OwnerId.Equals(Book.OwnerId)
                            select g;

        var deleteGenreLinks = qryOrigGenres.Where(o => !AssignedGenres.Select(a => a.GenreId).Contains(o.GenreId));

        changed |= deleteGenreLinks.Any();

        _context.BooksGenreLinks.RemoveRange(deleteGenreLinks);

        //Locate any genres not in the original list, and add them

        var addGenreLinks = AssignedGenres.Where(a => !qryOrigGenres.Select(o => o.GenreId).Contains(a.GenreId));

        changed |= addGenreLinks.Any();

        foreach (var genre in addGenreLinks)
        {
            _context.BooksGenreLinks.Add(new()
            {
                BookId = Book.BookId,
                GenreId = genre.GenreId,
                OwnerId = Book.OwnerId
            });
        }

        return changed;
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


