using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Pages.Reports
{
    public class AuthorsWithoutBooksModel : BasePageModel
    {
        public AuthorsWithoutBooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        public List<Author> Authors;

        public void OnGet()
        {
            var qryAuthorsWithoutBooks = from a in _context.Authors
                                         .Where(a => a.OwnerId == DataOwner).OrderByDescending(a => a.AuthorId)
                                         .Include(l => l.BooksAuthorsLinks)
                                         .Where(l => l.BooksAuthorsLinks.Count == 0)
                                         select a;

            Authors = qryAuthorsWithoutBooks.ToList();
        }
    }
}
