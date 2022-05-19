using System.Threading.Tasks;

namespace BIRL.Pages.Genres;

public class IndexModel : BasePageModel
{
    static public class ColSort
    {
        public const string GenreId_Asc_Sort = "GenreId_Asc_Sort";
        public const string GenreId_Desc_Sort = "GenreId_Desc_Sort";
        public const string GenreName_Asc_Sort = "GenreName_Asc_Sort";
        public const string GenreName_Desc_Sort = "GenreName_Desc_Sort";
    }

    public int NumGenres;
    public IndexModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }
    public string GenreIdSort { get; set; } = ColSort.GenreId_Asc_Sort;
    public string GenreNameSort { get; set; } = ColSort.GenreName_Asc_Sort;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    public Genre[] genres;
    public async Task<IActionResult> OnGetAsync()
    {
        IQueryable<Genre> qryGenres = from g in _context.Genres
                                              orderby g.GenreName, g.OwnerId
                                              select g;

        if (!DataOwner.Equals("All"))
        {
            qryGenres = qryGenres.Where(g => g.OwnerId.Equals(DataOwner));
        }
        else
        {
            qryGenres = qryGenres.Where(g => !g.OwnerId.Equals("TEMPLATE"));
        }

        if (!string.IsNullOrEmpty(sortOrder))
        {

            //Toggle the column sort direction if the same column was clicked.  Set all others to asc sort.

            GenreIdSort = sortOrder == ColSort.GenreId_Asc_Sort ? ColSort.GenreId_Desc_Sort : ColSort.GenreId_Asc_Sort;
            GenreNameSort = sortOrder == ColSort.GenreName_Asc_Sort ? ColSort.GenreName_Desc_Sort : ColSort.GenreName_Asc_Sort;

            qryGenres = sortOrder switch
            {
                ColSort.GenreId_Asc_Sort => qryGenres.OrderBy(l => l.GenreId),
                ColSort.GenreId_Desc_Sort => qryGenres.OrderByDescending(l => l.GenreId),
                ColSort.GenreName_Asc_Sort => qryGenres.OrderBy(l => l.GenreName),
                ColSort.GenreName_Desc_Sort => qryGenres.OrderByDescending(l => l.GenreName),
                _ => null //sortOrder parameter is invalid
            };
        }

        if (qryGenres is null)
        {
            return NotFound();
        }


        genres = await qryGenres.AsNoTracking().ToArrayAsync();

        NumGenres = genres.Length;

        return Page();
    }
}
