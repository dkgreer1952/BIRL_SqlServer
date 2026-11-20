using Microsoft.Data.SqlClient;

namespace BIRL.Pages.Books;

public class AddModel : BaseBooksPageModel
{
    public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<AddModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, logger, options) { }

    public IActionResult OnGet()
    {
        _logger.LogInformation("AddBook opened");

        Book.OwnerId = ConfigOwner;

        AssignedAuthors = [];
        AssignedLists = [];
        AssignedGenres = [];

        jsonAssignedAuthors = "[]";
        jsonAssignedLists = "[]";
        jsonAssignedGenres = "[]";

        return Page();
    }
    public async Task<IActionResult> OnPostSaveAsync()
    {
        Book.OwnerId = ConfigOwner;
        var BookIds = _context.Books.AsNoTracking().Where(o => o.OwnerId.Equals(Book.OwnerId)).Select(o => o.BookId).ToList();
        Book.BookId = BookIds.Count != 0 ? BookIds.Max() + 1 : 1;  //Next sequential id for owner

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

        Book.Title = Book.Title.CleanQuotes();
        Book.Description = Book.Description?.CleanQuotes();

        if (!string.IsNullOrWhiteSpace(AcquiredStr)) Book.Acquired = DateTime.Parse(AcquiredStr);
        if (!string.IsNullOrWhiteSpace(ReadStr)) Book.Read = DateTime.Parse(ReadStr);

        Book.Isbn = Book.Isbn?.Trim();

        try
        {

            Book.Hardcover = chkHardcover ? "X" : null;
            Book.Paperback = chkPaperback ? "X" : null;
            Book.Kindle = chkKindle ? "X" : null;
            Book.Nook = chkNook ? "X" : null;

            /* NOTE:
             * Entity Framework will fill in the Bookid and Ownerid properties for the linked records below.
             * All save operations are conducted in a database transaction. If anything fails, nothing will change.
             */

            //Add the author links

            Book.BooksAuthorsLinks ??= [];

            if (AssignedAuthors == null) throw new ArgumentNullException("AssignedAuthors is null!");
            foreach (var author in AssignedAuthors)
            {
                Book.BooksAuthorsLinks.Add(new()
                {
                    AuthorId = author.Id,
                });
            }

            //Add the Booklists

            Book.BooksListsLinks ??= [];

            if (AssignedLists == null) throw new ArgumentNullException("AssignedLists is null!");
            foreach (var list in AssignedLists)
            {
                Book.BooksListsLinks.Add(new()
                {
                    ListId = list.Listid,
                    Rank = list.Rank,
                });
            }

            //Add Genre links

            Book.BooksGenreLinks ??= [];

            if (AssignedGenres == null) throw new ArgumentNullException("AssignedGenres is null!");
            foreach (var genre in AssignedGenres)
            {
                Book.BooksGenreLinks.Add(new()
                {
                    GenreId = genre.GenreId,
                });
            }

            _context.Books.Add(Book);

            await _context.SaveChangesAsync();

            _logger.LogInformation("BookId: {id} saved", Book.BookId);
        }
        catch (DbUpdateException ex)
        {
            if (ex.GetBaseException() is SqlException exInner)
            {
                if (exInner.Number == 547)
                {
                    ShowError("Book not saved.  Integrity constraint violated.", exInner.InnerException?.Message);
                }
                else
                {
                    ShowError(exInner.Message, exInner.InnerException?.Message);
                }

                _logger.LogError(BIRLEventId.DbUpdateException, exInner.Message + " Details: {details}", exInner.InnerException?.Message);

            }
            else
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(BIRLEventId.DbUpdateException, ex.Message + " Details: {details}", ex.InnerException?.Message);
            }

            return Page();

        }

        int idx = Book.Title.IndexOf('\n');

        string title = idx == -1 ? Book.Title : Book.Title[..(idx - 1)];

        return RedirectToPage(ConfirmPage, new BCMessage(DataItems.Book, DataActions.Added, Book.BookId, Book.OwnerId, title));
    }
}


