using BIRL.Pages.Reports;
using BIRL_Lib;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace BIRL.Pages.Books;

public class AuthorBooks
{
    public AuthorBooks() { }

    public AuthorBooks(int inAuthorId, string inAuthorName, int inBookId, string inOwner)
    {
        AuthorID = inAuthorId;
        AuthorName = inAuthorName;
        BookId = inBookId;
        Owner = inOwner;
    }
    public int BookId { get; set; }
    public int AuthorID { get; set; }
    public string AuthorName { get; set; }
    public string Owner { get; set; }
}

public class ListBooks
{
    public int BookId { get; set; }
    public int ListId { get; set; }
    public int Rank { get; set; }
    public string ListName { get; set; }
    public string Owner { get; set; }
    public ListBooks() { }

    public ListBooks(int inBookId, int inListId, int? inRank, string inListName, string inOwner)
    {
        BookId = inBookId;
        ListId = inListId;
        Rank = inRank is null ? 0 : (int)inRank;
        ListName = inListName;
        Owner = inOwner;
    }
}


public class GenreBooks
{
    public GenreBooks() { }

    public GenreBooks(int inGenreId, string inGenreName, int inBookId, string inOwner)
    {
        BookId = inBookId;
        GenreID = inGenreId;
        GenreName = inGenreName;
        Owner = inOwner;
    }
    public int BookId { get; set; }
    public int GenreID { get; set; }
    public string GenreName { get; set; }
    public string Owner { get; set; }

}

public class BookEx
{
    public BookEx() { }

    public BookEx(BirlTitlesAndAuthor inBook)
    {
        Bookid = inBook.BookId;
        Title = inBook.Title;
        AuthorsConcat = inBook.AuthorName;
        GenresConcat = inBook.Genre;
        Read = inBook.Read;
        Edition = inBook.Edition;
        Hardcover = inBook.Hardcover;
        Paperback = inBook.Paperback;
        Kindle = inBook.Kindle;
        Nook = inBook.Nook;
        Acquired = inBook.Acquired;
        Firstpublished = inBook.FirstPublished;
        Published = inBook.Published;
        Isbn = inBook.Isbn;
        Description = inBook.Description;
        Moddate = inBook.Moddate;
        Numlists = inBook.NumLists;
        Ownerid = inBook.OwnerId;
    }

    private string _description;
    private readonly int _truncLength = 400;

    [Display(Name = "ID")]
    public int Bookid { get; set; }
    [Display(Name = "Title")]
    public string Title { get; set; }
    [Display(Name = "Authors")]
    public string AuthorsConcat { get; set; }
    [Display(Name = "Genres")]
    public string GenresConcat { get; set; }
    [Display(Name = "Author")]
    public IList<AuthorBooks> Authors { get; set; }
    [Display(Name = "Genre")]
    public IList<GenreBooks> Genres { get; set; }
    public IList<ListBooks> Lists { get; set; }
    public ListBooks List { get; set; }
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    [Display(Name = "Read")]
    public DateTime? Read { get; set; }
    [Display(Name = "Edition")]
    public string Edition { get; set; }
    [Display(Name = "H")]
    public string Hardcover { get; set; }
    [Display(Name = "P")]
    public string Paperback { get; set; }
    [Display(Name = "K")]
    public string Kindle { get; set; }
    [Display(Name = "N")]
    public string Nook { get; set; }
    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    [Display(Name = "Acquired")]
    public DateTime? Acquired { get; set; }
    [Display(Name = "Published")]
    public string Firstpublished { get; set; }
    public string Published { get; set; }
    [Display(Name = "ISBN")]
    public string Isbn { get; set; }
    [Display(Name = "Description")]
    public string Description
    {
        get => _description is null || _description.Length < _truncLength ? _description : _description + '…';

        set => _description = value is null || value.Length <= _truncLength ? value : value[.._truncLength];
    }
    [Display(Name = "ModDate")]
    public DateTime? Moddate { get; set; }
    [Display(Name = "Lists")]
    public decimal? Numlists { get; set; }
    public string Ownerid { get; set; }
}
public static class BIRLBooksView
{
    public static string GetSql(string Filter, string Sort)
    {
        string sql;

        if (!string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Sort))
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS where {Filter}\r\norder by {Sort} offset 0 rows";
        }
        else if (!string.IsNullOrEmpty(Filter) && string.IsNullOrEmpty(Sort))
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS where {Filter}";
        }
        else if (string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Sort))
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS\r\norder by {Sort} offset 0 rows";
        }
        else
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS";
        }

        return sql;
    }
    public static async Task<BookEx[]> GetBooks(string Sql, BIRLContext context, SqlParameter[] p, int Listid = 0)
    {
        BookEx[] books = null;
        int? MaxBooksFetch = null;

        if (p.First(o => o.ParameterName == "@OwnerId") is SqlParameter owner)
        {
            var qryMaxBooks = from o in context.Options
                              where o.ConfigCategory.Equals("OPTION")
                              && o.ConfigKey.Equals("MaxBooks")
                              && o.OwnerId.Equals(owner.Value.ToString())
                              select o.ConfigValue;

            if (int.TryParse(await qryMaxBooks.FirstOrDefaultAsync(), out int MaxBooks))
            {
                MaxBooksFetch = MaxBooks;
            }
        }

        try
        {
            if (MaxBooksFetch is null)
            {
                books = await context.BirlTitlesAndAuthors.FromSqlRaw(Sql, p).AsNoTracking().Select(b => new BookEx(b)).ToArrayAsync();
            }
            else
            {
                books = await context.BirlTitlesAndAuthors.FromSqlRaw(Sql, p).Take(MaxBooksFetch.Value).AsNoTracking().Select(b => new BookEx(b)).ToArrayAsync();
            }

            //We're going to hit the database once for the links,
            //then query the resulting in-memory lists within the loop

            if (books.Length > 0)
            {
                var qryAuthorsAndBooks = from a in context.BooksAuthorsLinks
                                         .Include(authors => authors.Author)
                                         select new AuthorBooks(a.AuthorId, a.Author.AuthorName, a.BookId, a.OwnerId);

                var qryGenresAndBooks = from g in context.BooksGenreLinks
                                        .Include(genres => genres.Genre)
                                        select new GenreBooks(g.GenreId, g.Genre.GenreName, g.BookId, g.OwnerId);

                var AuthorsAndBooksList = await qryAuthorsAndBooks.AsNoTracking().ToListAsync();

                var GenresAndBooksList = await qryGenresAndBooks.AsNoTracking().ToListAsync();

                //We only need to load the Lists member if Listid is other than 0, indicating this is
                //a books-on-list view.

                List<ListBooks> ListsAndBooksList;

                if (Listid == 0)
                {
                    //Not a books-on-list view.  Just initialize the Lists member, but don't load it.
                    ListsAndBooksList = [];
                }
                else
                {
                    //We have a list specified.  Load the Lists member.

                    var qryListsAndBooks = from l in context.BooksListsLinks
                                            .Include(lists => lists.List)
                                            .Where(l => l.OwnerId.Equals(books[0].Ownerid) && l.ListId.Equals(Listid))
                                           select new ListBooks(l.BookId, l.ListId, l.Rank, l.List.ListName, l.OwnerId);

                    ListsAndBooksList = await qryListsAndBooks.AsNoTracking().ToListAsync();
                }

                for (int i = 0; i < books.Length; i++)
                {
                    books[i].Authors = AuthorsAndBooksList.Where(b => b.Owner.Equals(books[i].Ownerid) && b.BookId.Equals(books[i].Bookid))
                                        .OrderBy(a => a.AuthorName).ToList();

                    books[i].Genres = GenresAndBooksList.Where(b => b.Owner.Equals(books[i].Ownerid) && b.BookId.Equals(books[i].Bookid))
                                     .OrderBy(g => g.GenreName).ToList();

                    books[i].List = ListsAndBooksList.Where(l => l.BookId.Equals(books[i].Bookid)).FirstOrDefault();
                }
            }
        }
        catch (DbException ex)
        {
            throw new InvalidOperationException($"Error while executing: {Sql}", ex);
        }

        return books;

    }
}

internal static class SortCol
{
    public static readonly string Default = "DEFAULT";
    public static readonly string BookId = "BOOKID";
    public static readonly string Author = "AUTHOR";
    public static readonly string Genre = "GENRE";
    public static readonly string Title = "TITLE";
    public static readonly string Published = "PUBLISHED";
    public static readonly string Lists = "LISTS";
    public static readonly string Hardcover = "HARDCOVER";
    public static readonly string Paperback = "PAPERBACK";
    public static readonly string Kindle = "KINDLE";
    public static readonly string Nook = "NOOK";
    public static readonly string Acquired = "ACQUIRED";
    public static readonly string Read = "READ";
}

internal static class SortDir
{
    public static readonly string Asc = "ASC";
    public static readonly string Desc = "DESC";
}

public class OptionBookFilter
{
    public int GroupId { get; set; }
    public int FilterId { get; set; }
}
public partial class BooksModel : BasePageModel
{
    static public class ColSort
    {
        public const string BookID_Asc_Sort = "BookID_Asc_Sort";
        public const string BookID_Desc_Sort = "BookID_Desc_Sort";
        public const string Title_Asc_Sort = "Title_Asc_Sort";
        public const string Title_Desc_Sort = "Title_Desc_Sort";
        public const string Author_Asc_Sort = "Author_Asc_Sort";
        public const string Author_Desc_Sort = "Author_Desc_Sort";
        public const string Genre_Asc_Sort = "Genre_Asc_Sort";
        public const string Genre_Desc_Sort = "Genre_Desc_Sort";
        public const string Published_Asc_Sort = "Published_Asc_Sort";
        public const string Published_Desc_Sort = "Published_Desc_Sort";
        public const string Lists_Asc_Sort = "Lists_Asc_Sort";
        public const string Lists_Desc_Sort = "Lists_Desc_Sort";
        public const string Hardcover_Asc_Sort = "Hardcover_Asc_Sort";
        public const string Hardcover_Desc_Sort = "Hardcover_Desc_Sort";
        public const string Paperback_Asc_Sort = "Paperback_Asc_Sort";
        public const string Paperback_Desc_Sort = "Paperback_Desc_Sort";
        public const string Kindle_Asc_Sort = "Kindle_Asc_Sort";
        public const string Kindle_Desc_Sort = "Kindle_Desc_Sort";
        public const string Nook_Asc_Sort = "Nook_Asc_Sort";
        public const string Nook_Desc_Sort = "Nook_Desc_Sort";
        public const string Acquired_Asc_Sort = "Acquired_Asc_Sort";
        public const string Acquired_Desc_Sort = "Acquired_Desc_Sort";
        public const string Read_Asc_Sort = "Read_Asc_Sort";
        public const string Read_Desc_Sort = "Read_Desc_Sort";
        public const string Rank_Asc_Sort = "Rank_Asc_Sort";
        public const string Rank_Desc_Sort = "Rank_Desc_Sort";
    }
    static public class SearchCol
    {
        public const string BookID = "BookID";
        public const string Title = "Title";
        public const string Author = "Author";
        public const string Genre = "Genre";
        public const string FirstPublished = "FirstPublished";
        public const string Acquired = "Acquired";
    }

    #region Properties
    private string Sort;
    private (string cmd, List<SqlParameter> cmdParams) Query;
    public string PageTitle = "Books";
    public string Sql;

    [GeneratedRegex(@"^\s*booklist\s+intersect\s*\((\s*['\-/&\s\d\w]+,?)+\).*$", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexBooklistIntersect();

    [GeneratedRegex(@"^\s*booklist\s+in\s*\((\s*['\-/&\s\d\w]+,?)+\).*$", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexBooklistIn();

    [GeneratedRegex(@"^\s*booklist\s+not\s+in\s*\((\s*['\-/&\s\d\w]+,?)+\).*$", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexBooklistNotIn();

    [GeneratedRegex(@"^\s*genre\s+intersect\s*\((\s*['\-/&\s\d\w]+,?)+\).*$", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexGenreIntersect();

    [GeneratedRegex(@"^\s*genre\s+in\s*\((\s*['\-/&\s\d\w]+,?)+\).*$", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexGenreIn();

    [GeneratedRegex(@"^\s*genre\s+not\s+in\s*\((\s*['\-/&\s\d\w]+,?)+\).*$", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexGenreNotIn();

    public string BookIDSort { get; set; } = ColSort.BookID_Desc_Sort;
    public string TitleSort { get; set; } = ColSort.Title_Asc_Sort;
    public string AuthorSort { get; set; } = ColSort.Author_Asc_Sort;
    public string GenreSort { get; set; } = ColSort.Genre_Asc_Sort;
    public string PublishedSort { get; set; } = ColSort.Published_Asc_Sort;
    public string ListsSort { get; set; } = ColSort.Lists_Desc_Sort;
    public string HardcoverSort { get; set; } = ColSort.Hardcover_Asc_Sort;
    public string PaperbackSort { get; set; } = ColSort.Paperback_Asc_Sort;
    public string KindleSort { get; set; } = ColSort.Kindle_Asc_Sort;
    public string NookSort { get; set; } = ColSort.Nook_Asc_Sort;
    public string AcquiredSort { get; set; } = ColSort.Acquired_Desc_Sort;
    public string ReadSort { get; set; } = ColSort.Read_Desc_Sort;
    public string RankSort { get; set; } = ColSort.Rank_Desc_Sort;
    public int NumBooks { get; set; }

    [BindProperty(SupportsGet = true)]
    public string FilterDescription { get; set; }

    public BookEx[] books;

    [BindProperty(SupportsGet = true)]
    public string sortOrder { get; set; }

    [BindProperty(SupportsGet = true)]
    public string OwnerId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? AuthorID { get; set; }

    [BindProperty(SupportsGet = true)]
    public int Genreid { get; set; }

    [BindProperty(SupportsGet = true)]
    public int Listid { get; set; }

    [BindProperty(SupportsGet = true)]
    public int YearAcquired { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Media { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SearchIn { get; set; }
    private bool ShowDescriptions
    {

        get
        {
            IQueryable<Options> qryOption = from o in _context.Options
                                            where o.OwnerId.Equals(ConfigOwner)
                                            && o.ConfigCategory.Equals("OPTION")
                                            && o.ConfigKey.Equals("DESCPOPUP")
                                            select o;

            var DescOption = qryOption.FirstOrDefault();

            return DescOption?.ConfigValue is not null && DescOption.ConfigValue.Equals("X");
        }
    }
    public bool chkDescriptions { get; set; }
    private bool ShowQueries
    {

        get
        {
            IQueryable<Options> qryOption = from o in _context.Options
                                            where o.OwnerId.Equals(ConfigOwner)
                                            && o.ConfigCategory.Equals("OPTION")
                                            && o.ConfigKey.Equals("QUERYPOPUP")
                                            select o;

            var QueryOption = qryOption.FirstOrDefault();

            return QueryOption?.ConfigValue is not null && QueryOption.ConfigValue.Equals("X");
        }
    }
    public bool chkQueries { get; set; }
    public List<FilterGroups> groupsFilters { get; set; }
    private string OptionFilter
    {
        get
        {
            return _context.Options.AsNoTracking().Where(c => c.OwnerId == ConfigOwner && c.ConfigCategory == "FILTER" && c.ConfigKey == "BOOKS").FirstOrDefault()?.ConfigValue;
        }

        set
        {
            if (_context.Options.Where(c => c.OwnerId == ConfigOwner && c.ConfigCategory == "FILTER" && c.ConfigKey == "BOOKS").FirstOrDefault() is Options f)
            {
                f.ConfigValue = value;
            }
            else
            {
                _context.Options.Add(new Options
                {
                    ConfigCategory = "FILTER",
                    ConfigKey = "BOOKS",
                    OwnerId = ConfigOwner,
                    ConfigValue = value
                });
            }

            _context.SaveChanges();
        }
    }
    private (string GroupName, string FilterName, string Query) GetCurrentFilter
    {
        get
        {
            string groupName = string.Empty;
            string filterName = "None";
            string filterQuery = string.Empty;

            if (OptionFilter is string optionFilter)
            {
                try
                {
                    if (JsonSerializer.Deserialize<OptionBookFilter>(optionFilter) is OptionBookFilter bookFilter)
                    {
                        if (_context.FilterGroups.AsNoTracking().Where(g => g.GroupId == bookFilter.GroupId && g.OwnerId == OwnerId).FirstOrDefault() is FilterGroups group)
                        {
                            groupName = group.GroupName + "/";
                        }
                        if (_context.Filters.AsNoTracking().Where(f => f.FilterId == bookFilter.FilterId && f.GroupId == bookFilter.GroupId && f.OwnerId == OwnerId).FirstOrDefault() is Filters filter)
                        {
                            filterName = filter.Description;
                            filterQuery = filter.Query;
                        }
                    }
                }
                catch (Exception)
                {
                    ReportError("Improperly formatted book filter", optionFilter);
                }
            }
            return (groupName, filterName, filterQuery);
        }
    }
    public (string GroupName, string FilterName, string Query) CurrentFilter { get; set; }

    #endregion
    public BooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        Query.cmdParams = [];
    }

    private string GetSort(string Column, string Dir)
    {
        //Look up the sort query for this column from the SORT table
        var qrySort = from c in _context.Sort
                      where c.OwnerId.Equals(ConfigOwner)
                      && c.SortCol.Equals(Column)
                      select c;

        var sort = qrySort.FirstOrDefault() ?? throw new ArgumentException("No Sort record found for column", Column);

        return Dir switch
        {
            "ASC" => qrySort.FirstOrDefault().AscOrder,
            "DESC" => qrySort.FirstOrDefault().DescOrder,
            _ => throw new ArgumentException("Invalid sort direction", Dir)
        };
    }

    private string BuildFilter(string filter)
    {
        StringBuilder result = new(filter);

        //See if filter is a "special case", defined as requiring an algorithm to produce a viable SQL query,
        //as opposed to filter being a SQL query itself.
        //Six special cases are handled:
        //  1. BOOKLIST INTERSECT
        //  2. BOOKLIST IN
        //  3. BOOKLIST NOT IN
        //  4. GENRE INTERSECT
        //  5. GENRE IN
        //  6. GENRE NOT IN
        //In each of these cases, an algorithm is applied to finally produce a BOOKID IN (id1, id2,...)
        //style SQL query that is passed to the dataset for display in the view.

        if (RegexBooklistIntersect().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, _) = StringOps.ParseFilter(filter);

            result.Clear();

            result.Append("bookid in\n(\n");

            int i = 0;
            foreach (var booklist in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@booklist_{i}", booklist));

                result.Append("\tselect bookid from BOOKSLISTSLINK\n" +
                    "\twhere listid=(select listid from lists where " +
                    $"listname=@booklist_{i} and ownerid=BIRL_TITLESANDAUTHORS.OwnerId)\n" +
                    "\tand ownerid=BIRL_TITLESANDAUTHORS.OwnerId\n");
                i++;
                if (i < DelimitedItems.Length)
                    result.Append("\tintersect\n");
            }

            result.Append(')');

            if (!string.IsNullOrEmpty(Suffix))
                result.Append($" {Suffix}");
        }
        else if (RegexBooklistIn().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, RankQuery) = StringOps.ParseFilter(filter);

            result.Clear();

            result.Append("bookid in\n(\n\tselect distinct (bookid) from BOOKSLISTSLINK\n" +
                "\twhere ownerid = BIRL_TITLESANDAUTHORS.OwnerId\n" +
                "\tand listid in\n\t(\n\t\tselect listid from lists\n" +
                "\t\twhere listname in\n\t\t(");

            int i = 0;
            foreach (var bookList in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@booklist_{i}", bookList));

                if (i > 0)
                    result.Append(',');
                result.Append($"@booklist_{i}");
                i++;
            }

            result.Append(")\n\t\tand ownerid = BIRL_TITLESANDAUTHORS.OwnerId\n\t)");

            if (!string.IsNullOrEmpty(RankQuery))
            {
                result.Append($" {RankQuery}\n");
            }

            result.Append($"\n) {Suffix}");
        }
        else if (RegexBooklistNotIn().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, _) = StringOps.ParseFilter(filter);

            result.Clear();

            result.Append("bookid in\n(\n" +
                "\tselect bookid from BOOKS where ownerid=BIRL_TITLESANDAUTHORS.OwnerId\n" +
                "\texcept\n" +
                "\tselect distinct(bookid) from bookslistslink\n" +
                "\twhere ownerid=BIRL_TITLESANDAUTHORS.OwnerId and listid in\n" +
                "\t(\n" +
                "\t\tselect listid from lists\n" +
                "\t\twhere ownerid=BIRL_TITLESANDAUTHORS.OwnerId\n" +
                "\t\tand listname in (");

            int i = 0;
            foreach (var bookList in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@booklist_{i}", bookList));

                if (i > 0)
                    result.Append(',');
                result.Append($"@booklist_{i}");
                i++;
            }

            result.Append($")\n\t)\n){Suffix}");
        }
        else if (RegexGenreIntersect().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, _) = StringOps.ParseFilter(filter);

            result.Clear();

            result.Append("bookid in \n(\n");

            int i = 0;
            foreach (var genre in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@genreName_{i}", genre));

                result.Append("\tselect bookid from BOOKSGENRELINK\n" +
                    $"\twhere genreid=(select genreid from genres " +
                    $"where genrename=@genreName_{i} and ownerid=BIRL_TITLESANDAUTHORS.OwnerId)\n" +
                    "\tand ownerid=BIRL_TITLESANDAUTHORS.OwnerId"
                    );
                i++;
                if (i < DelimitedItems.Length)
                    result.Append("\n\tintersect\n");
            }

            result.Append("\n)");

            if (!string.IsNullOrEmpty(Suffix))
                result.Append($" {Suffix}");

        }
        else if (RegexGenreIn().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, _) = StringOps.ParseFilter(filter);

            result.Clear();

            result.Append("bookid in\n" +
                "(\n" +
                "\tselect distinct(bookid) from booksgenrelink\n\twhere genreid in\n" +
                "\t(\n" +
                "\t\tselect genreid from genres where genrename in (");

            int i = 0;
            foreach (var genre in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@genreName_{i}", genre));

                if (i > 0)
                    result.Append(',');
                result.Append($"@genreName_{i}");
                i++;
            }

            result.Append(") and OwnerId = BIRL_TITLESANDAUTHORS.OwnerId\n" +
                $"\t) and Ownerid=BIRL_TITLESANDAUTHORS.OwnerId\n){Suffix}");

        }
        else if (RegexGenreNotIn().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, _) = StringOps.ParseFilter(filter);

            result.Clear();

            result.Append(
                "bookid in\n(\n" +
                "\tselect bookid from books where ownerid=BIRL_TITLESANDAUTHORS.OwnerId\n" +
                "\texcept\n" +
                "\tselect distinct(bookid) from booksgenrelink\n" +
                "\twhere ownerid=BIRL_TITLESANDAUTHORS.OwnerId and genreid in\n" +
                "\t(select genreid from genres where ownerid=BIRL_TITLESANDAUTHORS.OwnerId " +
                "and genrename in (");

            int i = 0;
            foreach (var genre in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@genreName_{i}", genre));

                if (i > 0)
                    result.Append(',');
                result.Append($"@genreName_{i}");
                i++;
            }
            result.Append("))\n)");

            if (!string.IsNullOrEmpty(Suffix))
                result.Append($" {Suffix}");
        }

        return result.ToString();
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

            await OnGetAsync(); //Get the data

            //Now augment each book with all its lists and ranks

            if (books.Length > 0)
            {
                IQueryable<ListBooks> qryLists;

                if (Listid == 0)
                {
                    qryLists = from l in _context.BooksListsLinks
                            .Include(lists => lists.List)
                            .Where(l => l.OwnerId.Equals(books[0].Ownerid))
                               select new ListBooks(l.BookId, l.ListId, l.Rank, l.List.ListName, l.OwnerId);
                }
                else
                {
                    qryLists = from l in _context.BooksListsLinks
                                .Include(lists => lists.List)
                                .Where(l => l.OwnerId.Equals(books[0].Ownerid) && l.ListId.Equals(Listid))
                               select new ListBooks(l.BookId, l.ListId, l.Rank, l.List.ListName, l.OwnerId);
                }

                var theLists = await qryLists.ToListAsync();

                foreach (var book in books)
                {
                    book.Lists = theLists.Where(l => l.BookId.Equals(book.Bookid)).ToList();
                }
            }

            string header = !string.IsNullOrEmpty(FilterDescription) ? FilterDescription : CurrentFilter.FilterName;

            if (Listid == 0)
            {
                return File(Export.ExportExcel(books, _context, header, User.Identity.Name),
                    Export.MIMETypes.Spreadsheet,
                    $"{header}.xlsx");
            }
            else
            {
                return File(Export.ExportExcel(books, header, User.Identity.Name),
                    Export.MIMETypes.Spreadsheet,
                    $"{header}.xlsx");
            }
        }

    }
    public async Task<IActionResult> OnPostSearchAsync(string SearchIn)
    {
        this.SearchIn = SearchIn;
        return await OnGetAsync();
    }
    public IActionResult OnPostFilter(int GroupId, int FilterId)
    {
        OptionBookFilter optionBookFilter = new()
        {
            GroupId = GroupId,
            FilterId = FilterId
        };

        OptionFilter = FilterId == 0 ? null : JsonSerializer.Serialize(optionBookFilter);

        return LocalRedirect("~/Books/Index"); //Employ PRG pattern to avoid form resubmit on refresh
    }
    public async Task<IActionResult> OnGetAsync()
    {
        if (OwnerId.Equals("*"))
        {
            OwnerId = DataOwner.Equals("All") ? ConfigOwner : DataOwner;
        }

        //Verify that this is a valid registered user
        var qryDataOwner = from o in _context.Options
                           where o.OwnerId.Equals(OwnerId)
                           select o;

        try
        {

            if (!qryDataOwner.Any())
            {
                return NotFound();
            }

            //Check if this user is authorized to see this data

            var qryBook = from b in _context.Books
                          where b.OwnerId.Equals(OwnerId)
                          select b;

            if (qryBook.FirstOrDefault() is Book theBook)
            {
                var isAuthorized = await AuthorizationService.AuthorizeAsync(
                                    User, theBook,
                                    BIRLOperations.Read);

                if (!isAuthorized.Succeeded)
                {
                    return RedirectToPage("/Errors/Forbid");
                }
            }

            //Handle filtering

            //Fetch all the filters for this user to display in the slide-out menu
            groupsFilters =
            [
                .. _context.FilterGroups.AsNoTracking()
                                .Include(g => g.Filters.OrderBy(f => f.SortOrder).ThenBy(f => f.Description)).AsNoTracking()
                                .Where(g => g.OwnerId == OwnerId)
                                .OrderBy(g => g.SortOrder).ThenBy(g => g.GroupName)
,
            ];

            //If we have some text in the search box...
            if (!string.IsNullOrEmpty(Search))
            {
                //In case a search was originated on a page previously used to display the books on a book list,
                //force the list id back to 0 to remove the Rank column and preclude subsequent errors.

                Listid = 0;

                char[] separators = ['|', ';'];
                string[] arFilters = Search.Split(separators, StringSplitOptions.TrimEntries);

                //Build the filter syntax.
                StringBuilder sbFilter;

                int i = 0;

                if (SearchIn == SearchCol.BookID)
                {
                    sbFilter = new("\n\tbookid in (");

                    foreach (string id in arFilters)
                    {
                        if (int.TryParse(id, out int BookID))
                        {
                            Query.cmdParams.Add(new($"@search_{i}", BookID));

                            if (i > 0)
                            {
                                sbFilter.Append(", ");
                            }

                            sbFilter.Append($"@search_{i}");
                        }

                        i++;
                    }

                    sbFilter.Append(')');
                }
                else
                {
                    sbFilter = new();

                    foreach (string search in arFilters)
                    {
                        if (i > 0)
                        {
                            sbFilter.Append("\n\tor");
                        }

                        Query.cmdParams.Add(new($"@search_{i}", search));

                        string SearchQry = SearchIn switch
                        {
                            SearchCol.Title => $"\n\tcharindex(@search_{i}, title) > 0 ",
                            SearchCol.Author => $"\n\tcharindex(@search_{i}, authorname) > 0 ",
                            SearchCol.Genre => $"\n\tcharindex(@search_{i}, genre) > 0 ",
                            SearchCol.FirstPublished => $"\n\tcharindex(@search_{i}, firstpublished) > 0 ",
                            SearchCol.Acquired => $"\n\tcharindex(@search_{i}, acquired) > 0 ",
                            _ => $"\n\tcharindex(@search_{i}, authorname) > 0 " +
                                    $"\n\tor charindex(@search_{i}, title) > 0"
                        };

                        sbFilter.Append(SearchQry);

                        i++;
                    }
                }

                Query.cmdParams.Add(new("@OwnerId", DataOwner));

                if (!DataOwner.Equals("All"))
                {
                    Query.cmd = $"\n({sbFilter}\n)\nand OwnerId = @OwnerId";
                }
                else
                {
                    Query.cmd = sbFilter.ToString();
                }

                PageTitle = $"Search: {Search}";
                SearchIn ??= "Author or Title";
                FilterDescription = $"{SearchIn} contains: {Search}";

            }
            else if (AuthorID != 0) //Default routing parameter value
            {
                //Verify that this author id is still in the AUTHORS table

                if (_context.Authors.Find(AuthorID, OwnerId) is Author theAuthor)
                {
                    Query.cmdParams.Add(new("@OwnerId", OwnerId));
                    Query.cmdParams.Add(new("@AuthorId", AuthorID));

                    Query.cmd = "BOOKID IN\n" +
                        "(\n" +
                        "\tselect bookid from booksauthorslink where authorid = @AuthorId\n" +
                        "\tand OwnerId = BIRL_TITLESANDAUTHORS.OwnerId\n)\nand OwnerId = @OwnerId";

                    PageTitle = $"Author: {theAuthor.AuthorName}";

                    FilterDescription = PageTitle;
                }
                else
                {
                    ReportError($"Author ID {AuthorID} was deleted by another process.");
                    PageTitle = "ERROR";
                    return Page();
                }
            }
            else if (Genreid != 0) //Default routing parameter value
            {
                //Verify that this Genre is still in the GENRES table

                if (_context.Genres.Find(Genreid, OwnerId) is Genre theGenre)
                {
                    Query.cmdParams.Add(new("@OwnerId", OwnerId));
                    Query.cmdParams.Add(new("@GenreId", Genreid));

                    Query.cmd = $"BOOKID IN\n" +
                        "(\n" +
                        $"\tselect bookid from booksgenrelink where genreid = {Genreid} and ownerid=BIRL_TITLESANDAUTHORS.OwnerId\n" +
                        $") and ownerid=@OwnerId";


                    PageTitle = $"Genre: {theGenre.GenreName}";

                    FilterDescription = PageTitle;
                }
                else
                {
                    ReportError($"Genreid {Genreid} was deleted by another process.");
                    PageTitle = "ERROR";
                    return Page();
                }
            }
            else if (Listid != 0)
            {
                //Verify that this booklist is still in the LISTS table

                if (_context.Lists.Find(Listid, OwnerId) is List theList)
                {
                    Query.cmdParams.Add(new("@OwnerId", OwnerId));
                    Query.cmdParams.Add(new("@ListId", Listid));

                    Query.cmd = "BOOKID IN\n" +
                        "(\n" +
                        "\tselect bookid from bookslistslink where listid = @ListId " +
                        "and OwnerId = BIRL_TITLESANDAUTHORS.OwnerId\n)" +
                        " and ownerid=@OwnerId";

                    PageTitle = $"Booklist: {theList.ListName}";
                    FilterDescription = $"Booklist: {theList.Description}";
                }
                else
                {
                    ReportError($"Booklist with Listid {Listid} was not found.");
                    PageTitle = "ERROR";
                    return Page();
                }
            }
            else if (YearAcquired != 0)
            {
                Query.cmdParams.Add(new("@OwnerId", OwnerId));
                Query.cmdParams.Add(new("@YearAcquired", YearAcquired));

                if (Media == "Physical")
                {
                    Query.cmd = "DATEPART(YEAR, acquired) = @YearAcquired and (Hardcover is not null or Paperback is not null) and OwnerId=@OwnerId";
                    PageTitle = $"Year acquired: {YearAcquired}";
                    FilterDescription = PageTitle + " (Physical)";
                }
                else if (Media == "Digital")
                {
                    Query.cmd = $"DATEPART(YEAR, acquired) = @YearAcquired and (Kindle is not null or Nook is not null) and OwnerId=@OwnerId";
                    PageTitle = $"Year acquired: {YearAcquired}";
                    FilterDescription = PageTitle + " (Digital)";

                }
                else
                {
                    Query.cmd = "DATEPART(YEAR, acquired) = @YearAcquired and OwnerId=@OwnerId";
                    PageTitle = $"Year acquired: {YearAcquired}";
                    FilterDescription = PageTitle;
                }
            }
            else //No filter parameter passed.  Apply the user-selected filter
            {
                Query.cmd = BuildFilter((CurrentFilter = GetCurrentFilter).Query);

                if (!DataOwner.Equals("All"))
                {
                    Query.cmdParams.Add(new("@OwnerId", OwnerId));

                    if (!string.IsNullOrEmpty(Query.cmd))
                    {
                        Query.cmd += "\r\nand OwnerId = @OwnerId";
                    }
                    else
                    {
                        Query.cmd = $"OwnerId = @OwnerId";
                    }
                }
            }

            //end filtering

            //Handle sorting

            if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
            {
                //Toggle the column sort direction if the same column was clicked.
                //Set all others to their respective default initial sort direction.

                BookIDSort = sortOrder == ColSort.BookID_Desc_Sort ? ColSort.BookID_Asc_Sort : ColSort.BookID_Desc_Sort;
                TitleSort = sortOrder == ColSort.Title_Asc_Sort ? ColSort.Title_Desc_Sort : ColSort.Title_Asc_Sort;
                AuthorSort = sortOrder == ColSort.Author_Asc_Sort ? ColSort.Author_Desc_Sort : ColSort.Author_Asc_Sort;
                GenreSort = sortOrder == ColSort.Genre_Asc_Sort ? ColSort.Genre_Desc_Sort : ColSort.Genre_Asc_Sort;
                PublishedSort = sortOrder == ColSort.Published_Asc_Sort ? ColSort.Published_Desc_Sort : ColSort.Published_Asc_Sort;
                ListsSort = sortOrder == ColSort.Lists_Asc_Sort ? ColSort.Lists_Desc_Sort : ColSort.Lists_Asc_Sort;
                HardcoverSort = sortOrder == ColSort.Hardcover_Asc_Sort ? ColSort.Hardcover_Desc_Sort : ColSort.Hardcover_Asc_Sort;
                PaperbackSort = sortOrder == ColSort.Paperback_Asc_Sort ? ColSort.Paperback_Desc_Sort : ColSort.Paperback_Asc_Sort;
                KindleSort = sortOrder == ColSort.Kindle_Asc_Sort ? ColSort.Kindle_Desc_Sort : ColSort.Kindle_Asc_Sort;
                NookSort = sortOrder == ColSort.Nook_Asc_Sort ? ColSort.Nook_Desc_Sort : ColSort.Nook_Asc_Sort;
                AcquiredSort = sortOrder == ColSort.Acquired_Desc_Sort ? ColSort.Acquired_Asc_Sort : ColSort.Acquired_Desc_Sort;
                ReadSort = sortOrder == ColSort.Read_Desc_Sort ? ColSort.Read_Asc_Sort : ColSort.Read_Desc_Sort;
                RankSort = sortOrder == ColSort.Rank_Desc_Sort ? ColSort.Rank_Asc_Sort : ColSort.Rank_Desc_Sort;

                Sort = sortOrder switch
                {
                    ColSort.BookID_Asc_Sort => GetSort(SortCol.BookId, SortDir.Asc),
                    ColSort.BookID_Desc_Sort => GetSort(SortCol.BookId, SortDir.Desc),
                    ColSort.Title_Asc_Sort => GetSort(SortCol.Title, SortDir.Asc),
                    ColSort.Title_Desc_Sort => GetSort(SortCol.Title, SortDir.Desc),
                    ColSort.Author_Asc_Sort => GetSort(SortCol.Author, SortDir.Asc),
                    ColSort.Author_Desc_Sort => GetSort(SortCol.Author, SortDir.Desc),
                    ColSort.Genre_Asc_Sort => GetSort(SortCol.Genre, SortDir.Asc),
                    ColSort.Genre_Desc_Sort => GetSort(SortCol.Genre, SortDir.Desc),
                    ColSort.Published_Asc_Sort => GetSort(SortCol.Published, SortDir.Asc),
                    ColSort.Published_Desc_Sort => GetSort(SortCol.Published, SortDir.Desc),
                    ColSort.Lists_Asc_Sort => GetSort(SortCol.Lists, SortDir.Asc),
                    ColSort.Lists_Desc_Sort => GetSort(SortCol.Lists, SortDir.Desc),
                    ColSort.Hardcover_Asc_Sort => GetSort(SortCol.Hardcover, SortDir.Asc),
                    ColSort.Hardcover_Desc_Sort => GetSort(SortCol.Hardcover, SortDir.Desc),
                    ColSort.Paperback_Asc_Sort => GetSort(SortCol.Paperback, SortDir.Asc),
                    ColSort.Paperback_Desc_Sort => GetSort(SortCol.Paperback, SortDir.Desc),
                    ColSort.Kindle_Asc_Sort => GetSort(SortCol.Kindle, SortDir.Asc),
                    ColSort.Kindle_Desc_Sort => GetSort(SortCol.Kindle, SortDir.Desc),
                    ColSort.Nook_Asc_Sort => GetSort(SortCol.Nook, SortDir.Asc),
                    ColSort.Nook_Desc_Sort => GetSort(SortCol.Nook, SortDir.Desc),
                    ColSort.Acquired_Asc_Sort => GetSort(SortCol.Acquired, SortDir.Asc),
                    ColSort.Acquired_Desc_Sort => GetSort(SortCol.Acquired, SortDir.Desc),
                    ColSort.Read_Asc_Sort => GetSort(SortCol.Read, SortDir.Asc),
                    ColSort.Read_Desc_Sort => GetSort(SortCol.Read, SortDir.Desc),
                    _ => GetSort(SortCol.Default, SortDir.Asc)
                };
            }
            else //Initial load.  Get the default sort
            {
                Sort = GetSort(SortCol.Default, SortDir.Asc);
            }

            //end sorting

            //Set any options

            chkDescriptions = ShowDescriptions;

            chkQueries = ShowQueries;
        }
        catch (DbException ex)
        {
            ReportError(ex.Message);
            return Page();
        }

        //Fetch the data

        try
        {
            Sql = BIRLBooksView.GetSql(Query.cmd, Sort);

            var stopWatch = Stopwatch.StartNew();

            books = await BIRLBooksView.GetBooks(Sql, _context, [.. Query.cmdParams], Listid);

            stopWatch.Stop();

            Debug.WriteLine($"Data load time (ms): {stopWatch.Elapsed.Milliseconds}");

            if (!Listid.Equals(0))
            {
                if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
                {
                    books = sortOrder switch //If it was the Rank column header...
                    {
                        ColSort.Rank_Asc_Sort => [.. books.OrderBy(r => r.List.Rank).ThenBy(a => a.AuthorsConcat).ThenBy(p => p.Firstpublished)],
                        ColSort.Rank_Desc_Sort => [.. books.OrderByDescending(r => r.List.Rank).ThenBy(a => a.AuthorsConcat).ThenBy(p => p.Firstpublished)],
                        _ => books //Other column sorting handled earlier
                    };
                }
            }
        }
        catch (InvalidOperationException ex)
        {
            ReportError(ex.Message, ex.InnerException?.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException?.Message);
            return Page();
        }

        NumBooks = books?.Length ?? 0;


        return Page();

        //end data fetch

        //Original EF code for reference

        //var qryBooks = from b in _context.Books
        //                                    .Include(authors => authors.Booksauthorslink)
        //                                        .ThenInclude(a => a.Author)
        //                                    .Include(genres => genres.Booksgenrelink)
        //                                    where b.Moddate >= DateTime.Now.AddDays(-90)
        //                                    orderby b.Moddate descending
        //                                    select b;

        //bookList = qryBooks.ToList();
    }
    public async Task<IActionResult> OnPostAsync()
    {
        return await OnGetAsync();
    }

}

