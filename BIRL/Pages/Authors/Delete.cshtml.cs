using System.Threading.Tasks;
using BIRL.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Authors
{
    public class DeleteModel : BasePageModel
    {
        public DeleteModel(Models.BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Models.Authors Author { get; set; }
        public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
        {
            Author = await _context.Authors.FindAsync(AuthorId, OwnerId);

            if(Author == null)
            {
                ReportError($"Author with ID: {AuthorId} was deleted by another process.");
                return Page();
            }

            var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                            User, Author,
                                            BIRLOperations.Delete);
            if (!isAuthorized.Succeeded)
            {
                return Forbid();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            int authorId = Author.AuthorId;

            Author = await _context.Authors.FindAsync(authorId, Author.OwnerId);

            if (Author != null)
            {
                _context.Authors.Remove(Author);
                await _context.SaveChangesAsync();
            }
            else
            {
                ReportError($"Author with ID: {authorId} was deleted by another process.");
                return Page();
            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Author Deleted" });
        }
    }
}
