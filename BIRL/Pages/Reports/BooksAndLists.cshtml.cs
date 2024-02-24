using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Reports;

public class BookList
{
    public int ListId { get; set; }
    public string ListName { get; set; }
    public string Description { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? CreateDate { get; set; }
}

public class BooksAndLists
{
    public BooksAndLists()
    {
    }

    public int BookId { get; set; }
    public string OwnerId { get; set; }
    public string Title { get; set; }
    public Author[] Authors { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? Book_CreateDate { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? Book_Moddate { get; set; }
    public BookList[] Book_List { get; set; }

}
public class BooksAndListsModel : BasePageModel
{
    public BooksAndListsModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) 
        : base(context, configuration, authorizationService) { }

    public BooksAndLists[] books;

    [BindProperty(SupportsGet = true)]
    public DateTime? CreateDate { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateTime? ModDate { get; set; }

    [BindProperty]
    [Display(Name = " Max Age")]
    public int maxModAge { get; set; }
    private int dbModAge
    {
        get
        {
            var qryMaxModAge = from o in _context.Options
                               where o.ConfigCategory.Equals("OPTION")
                               && o.ConfigKey.Equals("MaxModAge")
                               && o.OwnerId == ConfigOwner
                               select o;

            if (qryMaxModAge.FirstOrDefault() is Options opt && int.TryParse(opt.ConfigValue, out int age))
            {
                return age;
            }

            return 30;
        }
        set
        {
            var qryMaxModAge = from o in _context.Options
                               where o.ConfigCategory.Equals("OPTION")
                               && o.ConfigKey.Equals("MaxModAge")
                               && o.OwnerId == ConfigOwner
                               select o;

            if (qryMaxModAge.FirstOrDefault() is Options opt)
            {
                opt.ConfigValue = value.ToString();
            }
            else
            {
                _context.Options.Add(new()
                {
                    ConfigCategory = "OPTION",
                    ConfigKey = "MaxModAge",
                    OwnerId = ConfigOwner,
                    ConfigValue = value.ToString(),
                }
                );
            }

            _context.SaveChanges();

        }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        maxModAge = dbModAge;

        IQueryable<BooksAndLists> qryBooks = from books in _context.Books.OrderByDescending(b => b.ModDate)
                      .Include(l => l.BooksListsLinks).ThenInclude(l => l.List)
                      .Include(a => a.BooksAuthorsLinks).ThenInclude(a => a.Author)
                                             select new BooksAndLists
                                             {
                                                 BookId = books.BookId,
                                                 OwnerId = books.OwnerId,
                                                 Title = books.Title,
                                                 Authors = books.BooksAuthorsLinks.Select(l => l.Author).OrderBy(a => a.AuthorName).ToArray(),
                                                 Book_CreateDate = books.CreateDate,
                                                 Book_Moddate = books.ModDate,
                                                 Book_List = books.BooksListsLinks
                                                 .OrderByDescending(l => l.CreateDate)
                                                 .Select(l => new BookList
                                                 {
                                                     ListId = l.ListId,
                                                     ListName = l.List.ListName,
                                                     Description = l.List.Description,
                                                     CreateDate = l.CreateDate
                                                 }).ToArray()
                                             };

        if (CreateDate.HasValue)
        {
            qryBooks = qryBooks.Where(b => b.Book_CreateDate.Value.Date == CreateDate.Value.Date);
        }
        else if (ModDate.HasValue)
        {
            qryBooks = qryBooks.Where(b => b.Book_Moddate.Value.Date == ModDate.Value.Date);
        }
        else
        {
            qryBooks = qryBooks.Where(b => b.Book_Moddate >= DateTime.Now.AddDays(-maxModAge));
        }

        if (DataOwner != "All")
        {
            qryBooks = qryBooks.Where(b => b.OwnerId == DataOwner);
        }

        books = await qryBooks.AsNoTracking().ToArrayAsync();

        return Page();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        try
        {
            dbModAge = maxModAge;
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return await OnGetAsync();
    }
}
