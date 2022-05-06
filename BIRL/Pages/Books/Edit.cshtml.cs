using System.Threading.Tasks;
using BIRL_Lib;

namespace BIRL.Pages.Books;

public class EditModel : BaseBooksPageModel
{
    public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
        Mode = "Edit";
    }


    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        //Note: We await here because the Book must be loaded before the asynchronous operations below can work
        Book = await _context.Books.FindAsync(BookID, OwnerId);

        if (Book == null)
        {
            ReportError($"Book with id: {BookID} was not found!");
            return Page();
        }

        var isAuthorized = await AuthorizationService.AuthorizeAsync(
                            User, Book,
                            BIRLOperations.Update);

        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        Message = $"Created: {Book.CreateDate?.ToString("g")} Last modified: {Book.ModDate?.ToString("g")}";

        chkHardcover = !string.IsNullOrEmpty(Book.Hardcover) && Book.Hardcover.Equals("X");
        chkPaperback = !string.IsNullOrEmpty(Book.Paperback) && Book.Paperback.Equals("X");
        chkKindle = !string.IsNullOrEmpty(Book.Kindle) && Book.Kindle.Equals("X");
        chkNook = !string.IsNullOrEmpty(Book.Nook) && Book.Nook.Equals("X");

        AcquiredStr = Book?.Acquired == null ? string.Empty : ((DateTime)Book.Acquired).ToString("MM/dd/yyyy");
        ReadStr = Book?.Read == null ? string.Empty : ((DateTime)Book.Read).ToString("MM/dd/yyyy");

        //Must load the assignments first...
        await GetAssignments();
        //Followed by the drop lists
        await LoadDropListsAsync();

        return Page();
    }

    private bool BookExists(int BookID, string ownerId)
    {
        return _context.Books.Any(b => b.BookId.Equals(BookID) && b.OwnerId.Equals(ownerId));
    }


    public async Task<IActionResult> OnPostAsync()
    {
        InitForm(); //This function is called after any list selection, or when a delete button is clicked.
        await LoadDropListsAsync();

        if (Action.Equals(Actions.Save))
        {
            //All form fields except ISBN have been validated by the UI and/or 
            //loading code above at this point.

            //Validate the AcquiredStr and ReadStr values

            if (string.IsNullOrWhiteSpace(AcquiredStr))
            {
                Book.Acquired = null;
            }
            else if (DateTime.TryParse(AcquiredStr, out DateTime Acquired))
            {
                Book.Acquired = Acquired;
            }
            else
            {
                ModelState.AddModelError("AcquiredStr", "Invalid date");
                return Page();
            }

            if (string.IsNullOrWhiteSpace(ReadStr))
            {
                Book.Read = null;
            }
            else if (DateTime.TryParse(ReadStr, out DateTime Read))
            {
                Book.Read = Read;
            }
            else
            {
                ModelState.AddModelError("ReadStr", "Invalid date");
                return Page();
            }

            if (!ISBN.IsValid(Book.Isbn, out string ISBNError))
            {
                ModelState.AddModelError("Book.Isbn", ISBNError);
                return Page();
            }

            if (string.IsNullOrEmpty(Book.Title?.Trim()))
            {
                ReportError("Title must be entered.");
                return Page();
            }

            Book.Title = StringOps.CompactWhitespace(Book.Title);
            Book.Title = Book.Title.Replace("’", "'");
            Book.Title = Book.Title.Replace("‘", "'");

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .Select(x => new { x.Key, x.Value.Errors })
                    .ToArray();

                return Page();
            }

            try
            {
                _context.Attach(Book).State = EntityState.Modified;

                Book.Hardcover = chkHardcover ? "X" : null;
                Book.Paperback = chkPaperback ? "X" : null;
                Book.Kindle = chkKindle ? "X" : null;
                Book.Nook = chkNook ? "X" : null;

                //Save the link fields

                //Author links...

                //First get the existing author links
                var qryOrigAuthors = from a in _context.BooksAuthorsLinks
                                     where a.BookId.Equals(Book.BookId) && a.OwnerId.Equals(Book.OwnerId)
                                     select a;

                var OriginalAuthors = qryOrigAuthors.AsNoTracking().ToList();

                //Locate any authors not in the original list, and add them

                foreach (var author in AssignedAuthors)
                {
                    var FindAuthor = OriginalAuthors.Find(a => a.AuthorId.Equals(author.AuthorId));

                    if (FindAuthor == null)
                    {
                        _context.BooksAuthorsLinks.Add(new BooksAuthorsLink
                        {
                            BookId = Book.BookId,
                            AuthorId = author.AuthorId,
                            OwnerId = Book.OwnerId
                        });
                    }
                }

                //Locate any authors in the original list that are no longer assigned and remove them

                var qryAssignedAuthorIds = from a in AssignedAuthors
                                           select a.AuthorId;

                var AssignedAuthorIds = qryAssignedAuthorIds.ToList();

                var qryAuthorsToDelete = from a in _context.BooksAuthorsLinks
                                         where a.OwnerId == Book.OwnerId && a.BookId == Book.BookId
                                         && !AssignedAuthorIds.Contains(a.AuthorId)
                                         select a;

                _context.BooksAuthorsLinks.RemoveRange(qryAuthorsToDelete);

                //Booklist links...

                var qryOrigLists = from l in _context.BooksListsLinks
                                   where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                                   select l;

                var OrigLists = qryOrigLists.ToList();

                //Locate any list links not in the original set and add them...

                foreach (var list in AssignedLists)
                {
                    var FindList = OrigLists.Find(l => l.ListId.Equals(list.Listid));

                    if (FindList == null)
                    {
                        _context.BooksListsLinks.Add(new BooksListsLink
                        {
                            BookId = Book.BookId,
                            ListId = list.Listid,
                            Rank = list.Rank,
                            OwnerId = Book.OwnerId
                        });
                    }
                    else if (FindList.Rank != list.Rank) //Found an existing list link.  Check the Rank to see if it's changed
                    {
                        FindList.Rank = list.Rank;
                    }
                }

                //Now locate any list links in the original set no longer in the current set and remove them

                var qryAssignedListIds = from l in AssignedLists
                                         select l.Listid;

                var AssignedListIds = qryAssignedListIds.ToList();

                var qryListsToDelete = from l in _context.BooksListsLinks
                                       where l.OwnerId.Equals(Book.OwnerId) && l.BookId.Equals(Book.BookId)
                                       && !AssignedListIds.Contains(l.ListId)
                                       select l;

                _context.BooksListsLinks.RemoveRange(qryListsToDelete);

                //Genre links...

                var qryOrigGenres = from g in _context.BooksGenreLinks
                                    where g.BookId.Equals(Book.BookId) && g.OwnerId.Equals(Book.OwnerId)
                                    select g;

                var OrigGenres = qryOrigGenres.AsNoTracking().ToList();

                //Locate any genres not in the original set and add them

                foreach (var assignedgenre in AssignedGenres)
                {
                    var FindGenre = OrigGenres.Find(g => g.GenreId.Equals(assignedgenre.GenreId));

                    if (FindGenre == null)
                    {
                        _context.BooksGenreLinks.Add(new BooksGenreLink
                        {
                            BookId = Book.BookId,
                            GenreId = assignedgenre.GenreId,
                            OwnerId = Book.OwnerId
                        });
                    }
                }

                //Locate any genres in the original set that are no longer in the current set and remove them

                var qryAssignedGenreIds = from g in AssignedGenres
                                          select g.GenreId;

                var AssignedGenreIds = qryAssignedGenreIds.ToList();

                var qryGenresToDelete = from g in _context.BooksGenreLinks
                                        where g.OwnerId.Equals(Book.OwnerId) && g.BookId.Equals(Book.BookId)
                                        && !AssignedGenreIds.Contains(g.GenreId)
                                        select g;

                _context.BooksGenreLinks.RemoveRange(qryGenresToDelete);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!BookExists(Book.BookId, Book.OwnerId))
                {
                    ReportError($"BookID: {Book.BookId} was deleted by another process.", ex.Message);
                    return Page();
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException ex)
            {

                ReportError(ex.Message, ex.InnerException.Message);

                return Page();

            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Item = "Book", Action = "Updated" });

        }

        //These two lines are required to get the html textarea fields to update properly.
        //Comments is also a textarea, but is never updated by server-side code.

        ModelState["Book.Title"].AttemptedValue = Book.Title;
        ModelState["Book.Description"].AttemptedValue = Book.Description;

        return Page();
    }
}


