using BIRL.Pages.Reports;
using System.ComponentModel.DataAnnotations;

namespace BIRL.Pages.Genres;

public record GenreNumBooks(int genreId, int numBooks);
public class GenreItem : Genre
{
    [Display(Name = "Books")]
    public int NumBooks { get; set; }
}
public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<IndexModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    //Column names
    const string Id = "Id";
    const string Name = "Name";
    const string Books = "Books";
    const string ModDate = "ModDate";

    public readonly SortColumn[] Cols =
    [
        //new SortColumn(Id, desc, SortType.Numeric),
        new SortColumn(Id, desc),
        new SortColumn(Name, asc),
        new SortColumn(Books, desc),
        new SortColumn(ModDate, desc)
    ];

    public int NumGenres;

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortCol { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortDir { get; set; }

    public GenreItem[] genres;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<GenreItem> qryGenres = _context.Genres
            .LeftJoin(_context.BooksGenreLinks,
            genre => new { genre.OwnerId, genre.GenreId },
            genreLink => new { genreLink.OwnerId, genreLink.GenreId },
            (genre, genreLink) => new { genre, genreLink })
            .GroupBy(x => new { x.genre.GenreId, x.genre.OwnerId })
            .Select(g => new
            {
                g.Key.GenreId,
                g.Key.OwnerId,
                numBooks = g.Count(x => x.genreLink != null)
            })
            .Join(_context.Genres,
            grp => new { grp.OwnerId, grp.GenreId },
            genre => new { genre.OwnerId, genre.GenreId },
            (grp, genre) => new GenreItem
            {
                GenreId = grp.GenreId,
                GenreName = genre.GenreName,
                OwnerId = grp.OwnerId,
                NumBooks = grp.numBooks,
                Moddate = genre.Moddate
            }).OrderBy(g => g.GenreName);


        if (DataOwner != null && !DataOwner.Equals("All"))
        {
            qryGenres = qryGenres.Where(g => g.OwnerId.Equals(DataOwner));
        }

        if (!sortCol.IsEmpty())
        {
            qryGenres = (sortCol, sortDir) switch
            {
                (Id, asc) => qryGenres.OrderBy(l => l.GenreId),
                (Id, desc) => qryGenres.OrderByDescending(l => l.GenreId),
                (Name, asc) => qryGenres.OrderBy(l => l.GenreName),
                (Name, desc) => qryGenres.OrderByDescending(l => l.GenreName),
                (Books, asc) => qryGenres.OrderBy(l => l.NumBooks),
                (Books, desc) => qryGenres.OrderByDescending(l => l.NumBooks),
                (ModDate, asc) => qryGenres.OrderBy(l => l.Moddate),
                (ModDate, desc) => qryGenres.OrderByDescending(l => l.Moddate),
                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryGenres is null)
        {
            return NotFound();
        }

        if (!Search.IsEmpty())
        {
            qryGenres = qryGenres.Where(g => g.GenreName.StartsWith(Search));
        }

        _logger.LogInformation("OnGet Genres:\n{sql}", qryGenres.ToQueryString());

        try
        {
            genres = await qryGenres.AsNoTracking().ToArrayAsync();

            NumGenres = genres.Length;
            return Page();
        }
        catch
        {
            return RedirectToPage("/DatabaseDown");
        }

    }
    public PartialViewResult OnGetGenreRowPartial(int id, string owner)
    {
        IQueryable<GenreItem> qryGenres = from g in _context.Genres
                                                 .Where(g => g.GenreId == id && g.OwnerId == owner)
                                                 .Include(g => g.BooksGenreLinks)
                                          orderby g.GenreName, g.OwnerId
                                          select new GenreItem
                                          {
                                              GenreId = g.GenreId,
                                              GenreName = g.GenreName,
                                              OwnerId = g.OwnerId,
                                              NumBooks = g.BooksGenreLinks.Count
                                          };

        if (qryGenres.AsNoTracking().FirstOrDefault() is GenreItem genre)
        {
            return Partial("_GenreRowPartial", genre);
        }

        return null;
    }
    public async Task<IActionResult> OnPostExportAsync()
    {
        //Build and return an Excel spreadsheet

        if (DataOwner.Equals("All"))
        {
            ShowError("Select a specific user before exporting.");
            return Page();
        }
        else
        {
            await OnGetAsync();

            string header = "Genres";

            return File(Export.ExportExcel(genres, header, User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                $"{header}.xlsx");

        }
    }

}
