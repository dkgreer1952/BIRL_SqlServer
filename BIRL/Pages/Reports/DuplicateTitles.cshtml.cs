using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Reports;

public class DuplicateTitleItem
{
    private string _authorname;
    public int Bookid { get; set; }
    public string Title { get; set; }
    public string Authorname => _authorname;
    public string Edition { get; set; }
    public string Firstpublished { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
    public DateTime? Acquired { get; set; }
    public string Isbn { get; set; }
    public string Ownerid { get; set; }
    public ICollection<BooksAuthorsLink> Authors
    {
        set
        {
            _authorname = string.Join("; ", value.Select(a => a.Author.AuthorName));
        }
    }

}

public class DuplicateTitlesModel : BasePageModel
{
    public List<DuplicateTitleItem> Items;
    public DuplicateTitlesModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<DuplicateTitleItem> qryItems = _context.Books
                                                  .GroupBy(x => new { x.Title, x.OwnerId })
                                                  .Where(x => x.Count() > 1)
                                                  .Select(x => new
                                                  {
                                                      x.Key.Title,
                                                      x.Key.OwnerId
                                                  }).Join(_context.Books
                                                    .Include(a => a.BooksAuthorsLinks)
                                                    .ThenInclude(a => a.Author),
                                                       x => x,
                                                       b => new { b.Title, b.OwnerId },
                                                      (x, b) => new DuplicateTitleItem
                                                      {
                                                          Bookid = b.BookId,
                                                          Title = b.Title,
                                                          Ownerid = b.OwnerId,
                                                          Edition = b.Edition,
                                                          Firstpublished = b.FirstPublished,
                                                          Acquired = b.Acquired,
                                                          Isbn = b.Isbn,
                                                          Authors = b.BooksAuthorsLinks
                                                      }).OrderBy(b => b.Title); ;

        if (!DataOwner.Equals("All"))
        {
            qryItems = qryItems.Where(o => o.Ownerid.Equals(DataOwner));
        }

        Items = await qryItems.AsNoTracking().ToListAsync();

        return Page();
    }
}
