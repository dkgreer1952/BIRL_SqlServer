using System.Linq;
using System.Threading.Tasks;
using BIRL.Authorization;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Booklists
{
    public class EditModel : BasePageModel
    {
        public EditModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Models.Lists booklist { get; set; }
        public async Task<IActionResult> OnGetAsync(string Name, string OwnerId)
        {
            booklist = await _context.Lists.FindAsync(Name, OwnerId);

            if (booklist == null)
            {
                ReportError($"Booklist {Name} not found.");
                return Page();
            }

            var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                            User, booklist,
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
                _context.Attach(booklist).State = EntityState.Modified;

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!BooklistExists(booklist.Name))
                {
                    ReportError($"Booklist: {booklist.Name} was deleted by another process.", ex.Message);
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

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Booklist Updated" });

        }

        private bool BooklistExists(string name)
        {
            return _context.Lists.Any(l => l.Name.Equals(name) && l.OwnerId.Equals(booklist.OwnerId));
        }


    }
}
