using System.Threading.Tasks;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Booklists
{
    public class AddModel : BasePageModel
    {
        public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Lists booklist { get; set; }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            booklist.OwnerId = ConfigOwner;

            try
            {
                _context.Lists.Add(booklist);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                ReportError(ex.Message, ex.InnerException.Message);

                return Page();
            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Booklist Added" });
        }

    }
}
