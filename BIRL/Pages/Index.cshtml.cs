using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages;

[AllowAnonymous]
public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<IndexModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public int NumBooks;
    public int NumAuthors;
    public int NumLists;
    public int NumGenres;

    public string ReadPercentage;

    public DateTime? dtRecentActivity;

    public string Environment { get; set; }
    public string Version { get; set; }
    public SelectList DataOwners { get; set; }
    public IList<ActivityLog> TheLog { get; set; }
    public string CookieName { get; private set; }
    public int CookieExp { get; private set; }

    public async Task<IActionResult> OnGetAsync()
    {
        Environment = _settings.Environment;
        Version = _settings.Version;
        CookieName = _cookieDataOwner;
        CookieExp = _settings.DataOwnerExpiration;

        if (!string.IsNullOrEmpty(ErrorMsg))
            return Page();

        try
        {
            if (!_context.Database.CanConnect())
            {
                return RedirectToPage("/DatabaseDown");
            }

            if (DataOwner is not null)
            {
                if (!DataOwner.Equals("All"))
                {
                    IQueryable<Book> books = _context.Books.Where(b => b.OwnerId.Equals(DataOwner));

                    NumBooks = books.Count();
                    NumAuthors = _context.Authors.Count(o => o.OwnerId.Equals(DataOwner));
                    NumLists = _context.Lists.Count(o => o.OwnerId.Equals(DataOwner));
                    NumGenres = _context.Genres.Count(o => o.OwnerId.Equals(DataOwner));

                    double ownedBooks = books.Count(b => b.Acquired.HasValue);
                    double percent = 0;

                    if (ownedBooks > 0)
                    {
                        double readBooks = books.Count(r => r.Read.HasValue);
                        percent = readBooks / ownedBooks * 100.0;
                    }
                    ReadPercentage = $"{percent:F1}%";

                    dtRecentActivity = books.Max(b => (DateTime?)b.ModDate);
                }
                else
                {
                    NumBooks = _context.Books.Count();
                    NumAuthors = _context.Authors.Count();
                    NumLists = _context.Lists.Count();
                    NumGenres = _context.Genres.Count();
                }
            }
            else
            {
                NumBooks = NumAuthors = NumLists = NumGenres = 0;
            }

            var qryDataOwner = from o in _context.Options
                               where o.ConfigCategory.Equals(OptionsConfig.UserOptionsCategory) && o.ConfigKey.Equals(OptionsConfig.UserOptionsKey)
                               orderby o.OwnerId
                               select o.OwnerId;

            DataOwners = new SelectList(qryDataOwner.ToList());

            TheLog = [.. _context.ActivityLogs.OrderByDescending(l => l.LogDate)];

            return Page();
        }
        catch 
        {
            return RedirectToPage("/DatabaseDown");
        }

    }
}
