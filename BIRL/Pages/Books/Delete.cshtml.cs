namespace BIRL.Pages.Books;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }

    [BindProperty(SupportsGet = true)]
    public Book book { get; set; }
    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        if ((book = await _context.Books.FindAsync(BookID, OwnerId)) is null)
        {
            ReportError($"Book with ID: {BookID} was not found.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                            User, book,
                            BIRLOperations.Delete);

        if (!isAuthorized.Succeeded)
        {
            return RedirectToPage("/Errors/Forbid");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if ((book = await _context.Books.FindAsync(book.BookId, book.OwnerId)) is not null)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
        else
        {
            ReportError($"Book with ID: {book.BookId} was deleted by another process.");
            return Page();
        }

        int idx = book.Title.IndexOf('\n');

        string title = idx == -1 ? book.Title : book.Title.Substring(0, idx - 1);

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Book, Action = DataActions.Deleted, Id =book.BookId, Owner = book.OwnerId, Message = title });
    }

}

