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
        Book = await _context.Books.FirstOrDefaultAsync(b => b.BookId.Equals(BookID) && b.OwnerId.Equals(OwnerId));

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

        Message = $"Last modified: {Book.Moddate}";

        chkHardcover = !string.IsNullOrEmpty(Book.Hardcover) && Book.Hardcover.Equals("X");
        chkPaperback = !string.IsNullOrEmpty(Book.Paperback) && Book.Paperback.Equals("X");
        chkKindle = !string.IsNullOrEmpty(Book.Kindle) && Book.Kindle.Equals("X");
        chkNook = !string.IsNullOrEmpty(Book.Nook) && Book.Nook.Equals("X");

        GetAssignedAuthors();
        GetAssignedLists();
        GetAssignedGenres();

        LoadDropLists();

        return Page();
    }

    private bool BookExists(int BookID, string ownerId)
    {
        return _context.Books.Any(b => b.BookId.Equals(BookID) && b.OwnerId.Equals(ownerId));
    }
    public async Task<IActionResult> OnPostAsync()
    {
        InitForm(); //This function is called after any list selection, or when a delete button is clicked.

        //Dispatch actions
        #region Actions

        if (Action.Equals("Save"))
        {
            //All form fields except ISBN have been validated by the UI and/or 
            //loading code above at this point.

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
                var qryOrigAuthors = from a in _context.BooksAuthorsLink
                                     where a.BookId.Equals(Book.BookId) && a.OwnerId.Equals(Book.OwnerId)
                                     select a;

                var OriginalAuthors = qryOrigAuthors.AsNoTracking().ToList();

                //Locate any authors not in the original list, and add them

                foreach (var author in AssignedAuthors)
                {
                    var FindAuthor = OriginalAuthors.Find(a => a.AuthorId.Equals(author.AuthorID));

                    if (FindAuthor == null)
                    {
                        _context.BooksAuthorsLink.Add(new BooksAuthorsLink
                        {
                            BookId = Book.BookId,
                            AuthorId = author.AuthorID,
                            OwnerId = Book.OwnerId
                        });
                    }
                }

                //Locate any authors in the original list that are no longer assigned and remove them

                foreach (var origAuthor in OriginalAuthors)
                {
                    var FindAuthor = AssignedAuthors.Find(a => a.AuthorID.Equals(origAuthor.AuthorId));

                    if (FindAuthor == null)
                    {
                        var oldAuthor = _context.BooksAuthorsLink.Where(a => a.AuthorId.Equals(origAuthor.AuthorId)
                                                            && a.BookId.Equals(Book.BookId)
                                                            && a.OwnerId.Equals(Book.OwnerId)).FirstOrDefault();

                        if (oldAuthor != null)
                        {
                            _context.BooksAuthorsLink.Remove(oldAuthor);
                        }
                    }
                }

                //Booklist links...

                var qryOrigLists = from l in _context.BooksListsLink
                                   where l.BookId.Equals(Book.BookId) && l.OwnerId.Equals(Book.OwnerId)
                                   select l;

                var OrigLists = qryOrigLists.ToList();

                //Locate any list links not in the original set and add them...

                foreach (var list in AssignedLists)
                {
                    var FindList = OrigLists.Find(l => l.ListId.Equals(list.ListName));

                    if (FindList == null)
                    {
                        _context.BooksListsLink.Add(new BooksListsLink
                        {
                            BookId = Book.BookId,
                            ListId = list.ListName,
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

                foreach (var origList in OrigLists)
                {
                    var FindList = AssignedLists.Find(l => l.ListName.Equals(origList.ListId));

                    if (FindList == null)
                    {
                        var oldList = _context.BooksListsLink.Where(l => l.ListId.Equals(origList.ListId)
                                                                && l.BookId.Equals(Book.BookId)
                                                                && l.OwnerId.Equals(Book.OwnerId)).FirstOrDefault();

                        if (oldList != null)
                        {
                            _context.BooksListsLink.Remove(oldList);
                        }
                    }
                }

                //Genre links...

                var qryOrigGenres = from g in _context.BooksGenreLink
                                    where g.BookId.Equals(Book.BookId) && g.OwnerId.Equals(Book.OwnerId)
                                    select g;

                var OrigGenres = qryOrigGenres.AsNoTracking().ToList();

                //Locate any genres not in the original set and add them

                foreach (var assignedgenre in AssignedGenres)
                {
                    var FindGenre = OrigGenres.Find(g => g.GenreId.Equals(assignedgenre.Name));

                    if (FindGenre == null)
                    {
                        _context.BooksGenreLink.Add(new BooksGenreLink
                        {
                            BookId = Book.BookId,
                            GenreId = assignedgenre.Name,
                            OwnerId = Book.OwnerId
                        });
                    }
                }

                //Locate any genres in the original set that are no longer in the current set and remove them

                foreach (var origGenre in OrigGenres)
                {
                    var FindGenre = AssignedGenres.Find(g => g.Name.Equals(origGenre.GenreId));

                    if (FindGenre == null)
                    {
                        var oldGenre = _context.BooksGenreLink.Where(g => g.GenreId.Equals(origGenre.GenreId)
                                                                && g.BookId.Equals(Book.BookId)
                                                                && g.OwnerId.Equals(Book.OwnerId)).FirstOrDefault();

                        if (oldGenre != null)
                        {
                            _context.BooksGenreLink.Remove(oldGenre);
                        }
                    }
                }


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

        if (Action.Equals("SearchISBN") && !string.IsNullOrEmpty(Book.Isbn))
        {
            if (ISBN.IsValid(Book.Isbn, out string ISBNError))
            {
                PopulateBookFromCloud(out ISBNError);
            }

            if (!string.IsNullOrEmpty(ISBNError))
            {
                ModelState.AddModelError("Book.Isbn", ISBNError);
            }
        }

        if (Action.Equals("AddNewAuthor"))
        {
            AddNewAuthor();
        }

        if (Action.Equals("AssignAuthor"))
        {
            AssignAuthor();
        }

        if (Action.Equals("UnassignAuthor"))
        {
            UnassignAuthor();
        }

        if (Action.Equals("AssignList"))
        {
            AssignList();
        }

        if (Action.Equals("UnassignList"))
        {
            UnassignList();
        }

        if (Action.Equals("AssignGenre"))
        {
            AssignGenre();
        }

        if (Action.Equals("UnassignGenre"))
        {
            UnassignGenre();
        }
        #endregion

        //Here if a post was made which modified the form content
        SetDirty();

        //These two lines are required to get the html textarea fields to update properly.
        //Comments is also a textarea, but is never updated by server-side code.

        ModelState["Book.Title"].AttemptedValue = Book.Title;
        ModelState["Book.Description"].AttemptedValue = Book.Description;

        return Page();
    }
}

