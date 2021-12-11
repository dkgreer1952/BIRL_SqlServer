using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;
using BIRL.Authorization;

namespace BIRL.Pages.Books
{
    public class DeleteModel : BasePageModel
    {
        public DeleteModel(Models.BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Models.Books book { get; set; }
        public async Task<IActionResult> OnGetAsync(int BookID, string OwnerId)
        {
            book = await _context.Books.FindAsync(BookID, OwnerId);

            if (book == null)
            {
                ReportError($"Book with ID: {BookID} was deleted by another process.");
                return Page();
            }

            var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                    User, book,
                                    BIRLOperations.Delete);

            if (!isAuthorized.Succeeded)
            {
                return Forbid();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
             book = await _context.Books.FindAsync(book.BookId, book.OwnerId);

            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }
            else
            {
                ReportError($"Book with ID: {book.BookId} was deleted by another process.");
                return Page();
            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Book Deleted" });
        }

    }
}
