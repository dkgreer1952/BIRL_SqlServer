using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BIRL.Pages.Reports
{
    public class BooksWithoutAuthorsModel : BasePageModel
    {
        public List<Book> Books;
        public BooksWithoutAuthorsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }
        public void OnGet()
        {
            var qryBooksWithoutAuthors = from a in _context.Books
                                         .Where(b => b.OwnerId == DataOwner).OrderBy(b => b.Title)
                                         .Include(l => l.BooksAuthorsLinks)
                                         .Where(l => l.BooksAuthorsLinks.Count == 0)
                                         select a;

            Books = qryBooksWithoutAuthors.ToList();

        }
    }
}
