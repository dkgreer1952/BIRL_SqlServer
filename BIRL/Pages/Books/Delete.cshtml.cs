namespace BIRL.Pages.Books;

public class DeleteModel : BasePageModel
{
    public DeleteModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<DeleteModel> logger)
        : base(context, configuration, authorizationService, logger) { }

    [BindProperty(SupportsGet = true)]
    public Book book { get; set; }
    public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
    {
        if ((book = await _context.Books.FindAsync(BookID, OwnerId)) is null)
        {
            ShowError($"Book with ID: {BookID} was not found.");
            return Page();
        }

        var isAuthorized = await _authorizationService.AuthorizeAsync(
                            User, book,
                            BIRLOperations.Delete);

        if (!isAuthorized.Succeeded)
        {
            return StatusCode(StatusCodes.Status403Forbidden);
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
            ShowError($"Book with ID: {book.BookId} was not found.");
            return Page();
        }

        int idx = book.Title.IndexOf('\n');

        string title = idx == -1 ? book.Title : book.Title[..(idx - 1)];

        return RedirectToPage("/ConfirmDatabaseOperation", new  BCMessage { Item = DataItems.Book, Action = DataActions.Deleted, Id = book.BookId, Owner = book.OwnerId, Message = title });
    }

}

