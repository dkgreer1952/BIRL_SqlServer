using System.Threading.Tasks;
using BIRL.Authorization;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Booklists
{
    public class DeleteModel : BasePageModel
    {
        public DeleteModel(Models.BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Lists booklist { get; set; }

        public async Task<IActionResult> OnGetAsync(string Name, string OwnerId)
        {
            if (Name == null || OwnerId == null)
            {
                ReportError("No Booklist or OwnerId name passed");
                return Page();
            }

            booklist = await _context.Lists.FindAsync(Name, OwnerId);

            if (booklist == null)
            {
                ReportError($"Booklist: {Name} was deleted by another process.");
                return Page();
            }

            var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                            User, booklist,
                                            BIRLOperations.Delete);
            if (!isAuthorized.Succeeded)
            {
                return Forbid();
            }

            return Page();
        }
        public async Task<IActionResult> OnPostAsync()
        {
            string name = booklist.Name;
            booklist = await _context.Lists.FindAsync(name, booklist.OwnerId);

            if (booklist != null)
            {
                _context.Lists.Remove(booklist);
                await _context.SaveChangesAsync();
            }
            else
            {
                ReportError($"Booklist: {name} was deleted by another process.");
                return Page();
            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Booklist Deleted" });
        }
    }
}
