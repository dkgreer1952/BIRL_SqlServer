using System.Threading.Tasks;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Authors
{
    public class AddModel : BasePageModel
    {
        public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Models.Authors Author { get; set; }
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            Author.OwnerId = ConfigOwner;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                _context.Authors.Add(Author);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                ReportError(ex.Message, ex.InnerException.Message);

                return Page();
            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Author Added" });

        }
    }
}
