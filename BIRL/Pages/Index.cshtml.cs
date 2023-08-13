using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages;

[AllowAnonymous]
public class IndexModel : BasePageModel
{

    public int NumBooks;
    public int NumAuthors;
    public int NumLists;
    public int NumGenres;

    public string ReadPercentage;

    public DateTime dtRecentActivity;

    public string Environment { get; set; }
    public string Version { get; set; }
    public SelectList DataOwners { get; set; }
    public IList<ActivityLog> TheLog { get; set; }

    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    public void OnGet()
    {
        Environment = _settings.Environment;
        Version = _settings.Version;

        if (!string.IsNullOrEmpty(ErrorMsg))
            return;

        if (DataOwner is not null)
        {
            if (!DataOwner.Equals("All"))
            {
                NumBooks = _context.Books.Count(o => o.OwnerId.Equals(DataOwner));
                NumAuthors = _context.Authors.Count(o => o.OwnerId.Equals(DataOwner));
                NumLists = _context.Lists.Count(o => o.OwnerId.Equals(DataOwner));
                NumGenres = _context.Genres.Count(o => o.OwnerId.Equals(DataOwner));

                var qryOwnedBooks = _context.Books.Where(o => o.OwnerId.Equals(DataOwner) && o.Acquired.HasValue);
                double ownedBooks = qryOwnedBooks.Count();
                double percent = 0;

                if (ownedBooks > 0)
                {
                    double readBooks = qryOwnedBooks.Count(r => r.Read.HasValue);
                    percent = readBooks / ownedBooks * 100.0;
                }
                ReadPercentage = $"{percent:F1}%";

                if (_context.Books.Where(b => b.OwnerId.Equals(DataOwner))
                    .OrderByDescending(b => b.ModDate)
                    .FirstOrDefault() is Book book)
                {
                    dtRecentActivity = book.ModDate.Value;
                }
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
                           where o.ConfigCategory.Equals("FILTER") && o.ConfigKey.Equals("BOOKS")
                           orderby o.OwnerId
                           select o.OwnerId;

        DataOwners = new SelectList(qryDataOwner.ToList());

        TheLog = _context.ActivityLogs.OrderByDescending(l => l.Id).ToList();

    }

    public void OnPost()
    {
        OnGet();
    }

}
