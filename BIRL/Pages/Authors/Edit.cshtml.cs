using System.Linq;
using System.Threading.Tasks;
using BIRL.Authorization;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Authors
{
    public class EditModel : BasePageModel
    {
        public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Models.Authors Author { get; set; }
        public async Task<IActionResult> OnGetAsync(int AuthorId, string OwnerId)
        {
            Author = await _context.Authors.FindAsync(AuthorId, OwnerId);

            if (Author == null)
            {
                ReportError($"Author with id: {AuthorId} was not found!");
                return Page();
            }

            var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                            User, Author,
                                            BIRLOperations.Update);
            if (!isAuthorized.Succeeded)
            {
                return Forbid();
            }

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                _context.Attach(Author).State = EntityState.Modified;

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!AuthorExists(Author.AuthorId, Author.OwnerId))
                {
                    ReportError($"Author with id: {Author.AuthorId} was deleted by another process.", ex.Message);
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

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Author Updated" });

        }

        private bool AuthorExists(int AuthorId, string OwnerId)
        {
            return _context.Authors.Any(a => a.AuthorId.Equals(AuthorId) && a.OwnerId.Equals(OwnerId));
        }
    }

}

