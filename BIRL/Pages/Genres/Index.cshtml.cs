using BIRL.Pages.Reports;

namespace BIRL.Pages.Genres;

public class GenreItem
{
    public int GenreId { get; set; }
    public string GenreName { get; set; }
    public int NumBooks { get; set; }
    public string OwnerId { get; set; }
}
public class IndexModel : BasePageModel
{
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<IndexModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    //Column names
    const string Id = "Id";
    const string Name = "Name";
    const string Books = "Books";

    public readonly SortColumn[] Cols =
    [
        //new SortColumn(Id, desc, SortType.Numeric),
        new SortColumn(Id, desc),
        new SortColumn(Name, asc),
        new SortColumn(Books, desc)
    ];

    public int NumGenres;

    [BindProperty(SupportsGet = true)]
    public string sortCol { get; set; }

    [BindProperty(SupportsGet = true)]
    public string sortDir { get; set; }

    public GenreItem[] genres;
    public GenreItem genre;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<GenreItem> qryGenre =
            from genres in _context.Genres.Select(g => new { g.GenreId, g.OwnerId })
            join genreLinks in _context.BooksGenreLinks
            on new { genres.OwnerId, genres.GenreId } equals new { genreLinks.OwnerId, genreLinks.GenreId } into linksGrp
            from link in linksGrp.DefaultIfEmpty()
            select new { genres, link } into genreGrp
            group genreGrp by new { genreGrp.genres.GenreId, genreGrp.genres.OwnerId } into grp1
            select new
            {
                grp1.Key.GenreId,
                grp1.Key.OwnerId,
                numbooks = grp1.Count(g => g.link != null)
            } into grp2
            join genre in _context.Genres on new { grp2.GenreId, grp2.OwnerId } equals new { genre.GenreId, genre.OwnerId }
            orderby genre.GenreName
            select new GenreItem
            {
                GenreId = genre.GenreId,
                GenreName = genre.GenreName,
                OwnerId = genre.OwnerId,
                NumBooks = grp2.numbooks
            };


        if (!DataOwner.Equals("All"))
        {
            qryGenre = qryGenre.Where(g => g.OwnerId.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(sortCol))
        {
            qryGenre = (sortCol, sortDir) switch
            {
                (Id, asc) => qryGenre.OrderBy(l => l.GenreId),
                (Id, desc) => qryGenre.OrderByDescending(l => l.GenreId),
                (Name, asc) => qryGenre.OrderBy(l => l.GenreName),
                (Name, desc) => qryGenre.OrderByDescending(l => l.GenreName),
                (Books, asc) => qryGenre.OrderBy(l => l.NumBooks),
                (Books, desc) => qryGenre.OrderByDescending(l => l.NumBooks),
                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryGenre is null)
        {
            return NotFound();
        }

        _logger.LogInformation("OnGet Genres:\n{sql}", qryGenre.ToQueryString());

        genres = await qryGenre.AsNoTracking().ToArrayAsync();

        NumGenres = genres.Length;

        return Page();
    }
    public PartialViewResult OnGetGenreRowPartial(int id, string owner)
    {
        IQueryable<GenreItem> qryGenre = from g in _context.Genres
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

        genre = qryGenre.AsNoTracking().FirstOrDefault();

        return Partial("_GenreRowPartial", genre);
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
