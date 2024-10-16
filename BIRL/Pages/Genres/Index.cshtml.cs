using BIRL.Pages.Reports;
using System.Text.Json;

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
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options) 
        : base(context, configuration, authorizationService, options) { }
    static public class ColSort
    {
        public const string GenreId_Asc_Sort = "GenreId_Asc_Sort";
        public const string GenreId_Desc_Sort = "GenreId_Desc_Sort";
        public const string GenreName_Asc_Sort = "GenreName_Asc_Sort";
        public const string GenreName_Desc_Sort = "GenreName_Desc_Sort";
        public const string NumBooks_Asc_Sort = "NumBooks_Asc_Sort";
        public const string NumBooks_Desc_Sort = "NumBooks_Desc_Sort";
    }

    public int NumGenres;

    public string GenreIdSort { get; set; } = ColSort.GenreId_Asc_Sort;
    public string GenreNameSort { get; set; } = ColSort.GenreName_Asc_Sort;
    public string NumBooksSort { get; set; } = ColSort.NumBooks_Asc_Sort;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public GenreItem[] genres;
    public GenreItem genre;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<GenreItem> qryGenre = from g in _context.Genres
                                                 .Include(g => g.BooksGenreLinks)
                                                 orderby g.GenreName, g.OwnerId
                                                 select new GenreItem
                                                 {
                                                     GenreId = g.GenreId,
                                                     GenreName = g.GenreName,
                                                     OwnerId = g.OwnerId,
                                                     NumBooks = g.BooksGenreLinks.Count
                                                 };

        if (!DataOwner.Equals("All"))
        {
            qryGenre = qryGenre.Where(g => g.OwnerId.Equals(DataOwner));
        }

        if (!string.IsNullOrEmpty(sortOrder))
        {

            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            GenreIdSort = sortOrder == ColSort.GenreId_Asc_Sort ? ColSort.GenreId_Desc_Sort : ColSort.GenreId_Asc_Sort;
            GenreNameSort = sortOrder == ColSort.GenreName_Asc_Sort ? ColSort.GenreName_Desc_Sort : ColSort.GenreName_Asc_Sort;
            NumBooksSort = sortOrder == ColSort.NumBooks_Asc_Sort ? ColSort.NumBooks_Desc_Sort : ColSort.NumBooks_Asc_Sort;

            qryGenre = sortOrder switch
            {
                ColSort.GenreId_Asc_Sort => qryGenre.OrderBy(l => l.GenreId),
                ColSort.GenreId_Desc_Sort => qryGenre.OrderByDescending(l => l.GenreId),
                ColSort.GenreName_Asc_Sort => qryGenre.OrderBy(l => l.GenreName),
                ColSort.GenreName_Desc_Sort => qryGenre.OrderByDescending(l => l.GenreName),
                ColSort.NumBooks_Asc_Sort => qryGenre.OrderBy(l => l.NumBooks),
                ColSort.NumBooks_Desc_Sort => qryGenre.OrderByDescending(l => l.NumBooks),
                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryGenre is null)
        {
            return NotFound();
        }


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

    public class JsonGenreBooks
    {
        public int GenreId { get; set; }
        public string Ownerid { get; set; }
        public int NumBooks { get; set; }
    }
    public IActionResult OnPostUpdateBooks([FromBody] JsonGenreBooks theData)
    {
        JsonGenreBooks jsonGenresBooks = null;

        if (theData != null)
        {
            jsonGenresBooks = new()
            {
                GenreId = theData.GenreId,
                Ownerid = DataOwner,
                NumBooks = _context.BooksGenreLinks.Where(g => g.OwnerId == DataOwner && g.GenreId == theData.GenreId).Count()
            };
        }

        return new JsonResult(JsonSerializer.Serialize(jsonGenresBooks));
    }

    public async Task<IActionResult> OnPostExportAsync()
    {
        //Build and return an Excel spreadsheet

        if (DataOwner.Equals("All"))
        {
            ReportError("Select a specific user before exporting.");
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
