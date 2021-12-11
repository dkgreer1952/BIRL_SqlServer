using System.Threading.Tasks;
using BIRL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Genres
{
    public class AddModel : BasePageModel
    {
        public AddModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Models.Genres genre { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            genre.OwnerId = ConfigOwner;

            try
            {
                _context.Genres.Add(genre);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                ReportError(ex.Message, ex.InnerException.Message);

                return Page();
            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Genre Added" });
        }

    }
}
