using System.Threading.Tasks;
using BIRL.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace BIRL.Pages.Genres
{
    public class DeleteModel : BasePageModel
    {
        public DeleteModel(Models.BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public Models.Genres genre { get; set; }
        public async Task<IActionResult> OnGetAsync(string Genre, string OwnerId)
        {
            if (string.IsNullOrEmpty(Genre) || string.IsNullOrEmpty(OwnerId))
            {
                ReportError("No genre or OwnerId name passed");
                return Page();
            }

            genre = await _context.Genres.FindAsync(Genre, OwnerId);

            if (genre == null)
            {
                ReportError($"Booklist: {Genre} was deleted by another process.");
                return Page();
            }

            var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                            User, genre,
                                            BIRLOperations.Delete);
            if (!isAuthorized.Succeeded)
            {
                return Forbid();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            string genreName = genre.Genre;

            if (string.IsNullOrEmpty(genreName) || string.IsNullOrEmpty(genre.OwnerId))
            {
                ReportError("No genre name or OwnerId passed");
                return Page();
            }

            genre = await _context.Genres.FindAsync(genreName, genre.OwnerId);

            if (genre != null)
            {
                _context.Genres.Remove(genre);
                await _context.SaveChangesAsync();
            }
            else
            {
                ReportError($"Genre: {genreName} was deleted by another process.");
                return Page();
            }

            return RedirectToPage("/ConfirmDatabaseOperation", new { Action = "Genre Deleted" });
        }

    }
}
