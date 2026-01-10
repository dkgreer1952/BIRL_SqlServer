using BIRL.Pages.Reports;
using Microsoft.Data.SqlClient;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using static BIRL_Lib.StringOps;

namespace BIRL.Pages.Books;

#region classes
public class AuthorBooks
{
    public AuthorBooks() { }

    public AuthorBooks(int authorId, int bookId, string authorName, string owner)
    {
        AuthorID = authorId;
        AuthorName = authorName;
        BookId = bookId;
        Owner = owner;
    }
    public int BookId { get; private set; }
    public int AuthorID { get; private set; }
    public string AuthorName { get; private set; }
    public string Owner { get; private set; }
}

public class ListBooks
{
    public int BookId { get; set; }
    public int ListId { get; set; }
    public int? Rank { get; set; }
    public string ListName { get; set; }
    public string Owner { get; set; }
    public ListBooks() { }

    public ListBooks(BooksListsLink link)
    {
        BookId = link.BookId;
        ListId = link.ListId;
        Rank = link.Rank;
        ListName = link.List.ListName;
        Owner = link.OwnerId;
    }
}


public class GenreBooks
{
    public GenreBooks() { }

    public GenreBooks(BooksGenreLink link)
    {
        BookId = link.BookId;
        GenreID = link.GenreId;
        GenreName = link.Genre.GenreName;
        Owner = link.OwnerId;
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
        Numlists = inBook.NumLists;
        Ownerid = inBook.OwnerId;
    }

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
    public IList<ListBooks> Lists { get; set; } //Only used for Excel export
    public ListBooks List { get; set; }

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

    [Display(Name = "Acquired")]
    public DateTime? Acquired { get; set; }

    [Display(Name = "First\nPublished")]
    public string Firstpublished { get; set; }
    public string Published { get; set; } //Referenced for Excel exports only

    [Display(Name = "ISBN")]
    public string Isbn { get; set; } //Referenced for Excel exports only

    [Display(Name = "Description")]
    public string Description { get; set; }

    [Display(Name = "Lists")]
    public int? Numlists { get; set; }
    public string Ownerid { get; set; }

}
public static class BIRLBooksView
{
    public static string GetSql(string Filter, string Sort, bool bGetDescriptions)
    {
        StringBuilder Cols = new(
           "BOOKID, TITLE, AUTHORNAME, GENRE, EDITION, HARDCOVER, PAPERBACK, KINDLE, NOOK,\n" +
           "ACQUIRED, [READ], FIRSTPUBLISHED, PUBLISHED, ISBN, NUMLISTS, OWNERID");

        if (bGetDescriptions)
        {
            Cols.Append(", DESCRIPTION");
        }

        string sql;

        if (!string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Sort))
        {
            sql = $"select {Cols}\nfrom BIRL_TITLESANDAUTHORS\nwhere {Filter}\norder by {Sort} offset 0 rows";
        }
        else if (!string.IsNullOrEmpty(Filter) && string.IsNullOrEmpty(Sort))
        {
            sql = $"select {Cols}\nfrom BIRL_TITLESANDAUTHORS\nwhere {Filter}";
        }
        else if (string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Sort))
        {
            sql = $"select {Cols}\nfrom BIRL_TITLESANDAUTHORS\norder by {Sort} offset 0 rows";
        }
        else
        {
            sql = $"select {Cols}\nfrom BIRL_TITLESANDAUTHORS";
        }

        return sql;
    }
    public static async Task<BookEx[]> GetBooks(string Sql, BIRLContext context, int? MaxBooks, bool getDescriptions, SqlParameter[] p, int Listid = 0)
    {
        BookEx[] books = null;

        IQueryable<BirlTitlesAndAuthor> qryBooks = context.BirlTitlesAndAuthors.FromSqlRaw(Sql, p);

        if (MaxBooks.HasValue)
        {
            qryBooks = qryBooks.Take(MaxBooks.Value);
        }

        try
        {
            books = getDescriptions ? await qryBooks
                                        .Select(b => new BookEx
                                        {
                                            Bookid = b.BookId,
                                            Title = b.Title,
                                            GenresConcat = b.Genre,
                                            AuthorsConcat = b.AuthorName,
                                            Isbn = b.Isbn,
                                            Edition = b.Edition,
                                            Hardcover = b.Hardcover,
                                            Paperback = b.Paperback,
                                            Kindle = b.Kindle,
                                            Nook = b.Nook,
                                            Acquired = b.Acquired,
                                            Read = b.Read,
                                            Firstpublished = b.FirstPublished,
                                            Published = b.Published,
                                            Description = b.Description,
                                            Ownerid = b.OwnerId,
                                            Numlists = b.NumLists
                                        }
                                        ).ToArrayAsync()
                                        :
                                        await qryBooks
                                        .Select(b => new BookEx
                                        {
                                            Bookid = b.BookId,
                                            Title = b.Title,
                                            GenresConcat = b.Genre,
                                            AuthorsConcat = b.AuthorName,
                                            Isbn = b.Isbn,
                                            Edition = b.Edition,
                                            Hardcover = b.Hardcover,
                                            Paperback = b.Paperback,
                                            Kindle = b.Kindle,
                                            Nook = b.Nook,
                                            Acquired = b.Acquired,
                                            Read = b.Read,
                                            Firstpublished = b.FirstPublished,
                                            Published = b.Published,
                                            Ownerid = b.OwnerId,
                                            Numlists = b.NumLists
                                        }).ToArrayAsync();

            //Because BirlTitlesandauthors is a view and therefore un-keyed, we cannot employ conventional Entity Framework techniques to 
            //join the many-to-many linking tables and their respective references to the view.
            //Thus, begin hammer and chisel approach:
            //We're going to hit the database once for the links to improve performance, then query the resulting in-memory lists
            //within the loop below to populate the Authors, Genres, and List array properties in each BookEx item of the books array.

            if (books.Length > 0)
            {
                //Fetch all the records from the linking tables having a bookid in the books records set

                var bookids = books.Select(b => b.Bookid).ToArray();

                var qryAuthorsAndBooks = context.BooksAuthorsLinks
                                         .Include(authors => authors.Author)
                                         .Where(l => bookids.Contains(l.BookId) && l.OwnerId == books[0].Ownerid)
                                         .Select(a => new AuthorBooks(a.AuthorId, a.BookId, a.Author.AuthorName, a.OwnerId));

                var qryGenresAndBooks = context.BooksGenreLinks
                                        .Include(genres => genres.Genre)
                                        .Where(l => bookids.Contains(l.BookId) && l.OwnerId == books[0].Ownerid)
                                        .Select(g => new GenreBooks(g));

                var AuthorsAndBooksList = await qryAuthorsAndBooks.AsNoTracking().ToListAsync();

                var GenresAndBooksList = await qryGenresAndBooks.AsNoTracking().ToListAsync();

                //Listid == 0: Regular Books view.  There will be no records in Bookslistslinks having Bookid == 0
                //Listid != 0: Show the books on that list

                var qryListsAndBooks = context.BooksListsLinks
                                        .Include(l => l.List)
                                        .Where(l => l.OwnerId.Equals(books[0].Ownerid) && l.ListId.Equals(Listid))
                                        .Select(l => new ListBooks(l));

                var ListsAndBooksList = await qryListsAndBooks.AsNoTracking().ToListAsync();

                for (int i = 0; i < books.Length; i++)
                {
                    //In-memory queries

                    books[i].Authors = [.. AuthorsAndBooksList.Where(b => b.Owner.Equals(books[i].Ownerid) && b.BookId.Equals(books[i].Bookid)).OrderBy(a => a.AuthorName)];

                    books[i].Genres = [.. GenresAndBooksList.Where(b => b.Owner.Equals(books[i].Ownerid) && b.BookId.Equals(books[i].Bookid)).OrderBy(g => g.GenreName)];

                    books[i].List = ListsAndBooksList.FirstOrDefault(l => l.Owner.Equals(books[i].Ownerid) && l.BookId.Equals(books[i].Bookid));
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

//Manually synchronize this class with the ColumnCounts class in globals.ts
public class ColumnCounts
{
    public bool ShowColumnCounts { get; set; }
    public int NumHardcover { get; set; }
    public int NumPaperback { get; set; }
    public int NumKindle { get; set; }
    public int NumNook { get; set; }
    public int NumAcquired { get; set; }
    public int NumRead { get; set; }
}
public enum ParamType
{
    String,
    Int32
}
public class BirlParam
{
    public ParamType pType { get; set; }
    public string pName { get; set; }
    public string sValue { get; set; }
    public int iValue { get; set; }

    public BirlParam() { }
    public BirlParam(string name, string value)
    {
        pType = ParamType.String;
        pName = name;
        sValue = value;
    }

    public BirlParam(string name, int value)
    {
        pType = ParamType.Int32;
        pName = name;
        iValue = value;
    }
}

#endregion

public partial class BooksModel : BasePageModel
{
    static public class SearchCol
    {
        public const string BookID = "ID";
        public const string Title = "Title";
        public const string Author = "Author";
        public const string Genre = "Genre";
        public const string FirstPublished = "First Published";
        public const string Acquired = "Acquired";
        public const string Comments = "Comments";
        public const string Description = "Description";
    }

    #region Properties

    private const string Asc = "ASC";
    private const string Desc = "DESC";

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

    private string Sort;
    private (string cmd, List<SqlParameter> cmdParams) Query;
    public string PageTitle = "Books";
    private string Sql;
    public string SqlAndParams;

    [BindProperty(SupportsGet = true)]
    public string jsonQuery { get; set; }

    [BindProperty(SupportsGet = true)]
    public string jsonParams { get; set; }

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

    [GeneratedRegex(
        @"^
            (\s*                    #Consume leading whitespace
            (?<ids>[\d]+)           #Capture a number into group ids
            (?:[\s,]*)              #Match, but do not capture, whitespace ',', or '.' optionally, repeatedly
            )+                      #Get any remaining numbers
            $                       #to end of line
            |                       #or...
            ^\s*                    #Consume leading whitespace
            (?<span1>[\d]+)         #Capture a number into group span1
            \s*>\s*                 #Consume whitepace, followed by > and more whitespace
            (?<span2>[\d]+)         #Capture another number into group span2
            .*$                     #Toss everything to the end of string"
            , RegexOptions.IgnorePatternWhitespace, "en-US"
        )]
    public static partial Regex RegexId();

    public string BookIDSort { get; set; } = BookID_Desc_Sort;
    public string TitleSort { get; set; } = Title_Asc_Sort;
    public string AuthorSort { get; set; } = Author_Asc_Sort;
    public string GenreSort { get; set; } = Genre_Asc_Sort;
    public string PublishedSort { get; set; } = Published_Desc_Sort;
    public string ListsSort { get; set; } = Lists_Desc_Sort;
    public string HardcoverSort { get; set; } = Hardcover_Asc_Sort;
    public string PaperbackSort { get; set; } = Paperback_Asc_Sort;
    public string KindleSort { get; set; } = Kindle_Asc_Sort;
    public string NookSort { get; set; } = Nook_Asc_Sort;
    public string AcquiredSort { get; set; } = Acquired_Desc_Sort;
    public string ReadSort { get; set; } = Read_Desc_Sort;
    public string RankSort { get; set; } = Rank_Asc_Sort;
    public int NumBooks { get; set; }

    [BindProperty(SupportsGet = true)]
    public string FilterDescription { get; set; }

    public BookEx[] books = [];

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

    [BindProperty(SupportsGet = true)]
    public int? Rank { get; set; }
    public bool chkDescriptions { get; set; }
    public bool chkQueries { get; set; }
    public List<FilterGroups> groupsFilters { get; set; }
    public FilterType CurrentFilter { get; set; }
    public ColumnCounts columnCounts { get; set; } = new();

    #endregion
    public BooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<BooksModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, options, logger)
    {
        Query.cmdParams = [];
        _options = options;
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
            Asc => sort.AscOrder,
            Desc => sort.DescOrder,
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
            var (DelimitedItems, Suffix, _) = ParseFilter(filter);

            result.Clear();

            result.Append("bookid in\n(\n");

            int i = 0;
            foreach (var booklist in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@booklist_{i}", booklist));

                result.Append(
                    $"""
                        select bookid from BOOKSLISTSLINK
                        where listid=(select listid from lists where
                        listname=@booklist_{i} and ownerid=BIRL_TITLESANDAUTHORS.OwnerId)
                        and ownerid=BIRL_TITLESANDAUTHORS.OwnerId
                    """
                    );
                i++;
                if (i < DelimitedItems.Length)
                    result.Append("\n    intersect\n");
            }

            result.Append("\n)");

            if (!string.IsNullOrEmpty(Suffix))
                result.Append($" {Suffix}");
        }
        else if (RegexBooklistIn().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, RankQuery) = ParseFilter(filter);

            result.Clear();

            result.Append(
                """
                bookid in
                (   select distinct (bookid) from BOOKSLISTSLINK
                    where ownerid = BIRL_TITLESANDAUTHORS.OwnerId
                    and listid in
                    (
                        select listid from lists
                        where listname in (
                """
                );

            int i = 0;
            foreach (var bookList in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@booklist_{i}", bookList));

                if (i > 0)
                    result.Append(',');
                result.Append($"@booklist_{i}");
                i++;
            }

            result.Append(") and ownerid = BIRL_TITLESANDAUTHORS.OwnerId\n    )");

            if (!string.IsNullOrEmpty(RankQuery))
            {
                result.Append($" {RankQuery}\n");
            }

            result.Append($") {Suffix}");
        }
        else if (RegexBooklistNotIn().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, _) = ParseFilter(filter);

            result.Clear();

            result.Append(
                """
                bookid in
                (
                    select bookid from BOOKS where ownerid=BIRL_TITLESANDAUTHORS.OwnerId
                    except
                    select distinct(bookid) from bookslistslink
                    where ownerid=BIRL_TITLESANDAUTHORS.OwnerId and listid in
                    (
                        select listid from lists
                        where ownerid=BIRL_TITLESANDAUTHORS.OwnerId
                        and listname in (
                """
                );

            int i = 0;
            foreach (var bookList in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@booklist_{i}", bookList));

                if (i > 0)
                    result.Append(',');
                result.Append($"@booklist_{i}");
                i++;
            }

            result.Append($")\n   )\n){Suffix}");
        }
        else if (RegexGenreIntersect().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, _) = ParseFilter(filter);

            result.Clear();

            result.Append("bookid in \n(\n");

            int i = 0;
            foreach (var genre in DelimitedItems)
            {
                Query.cmdParams.Add(new($"@genreName_{i}", genre));

                result.Append(
                    $"""
                        select bookid from BOOKSGENRELINK
                        where genreid=(select genreid from genres
                        where genrename=@genreName_{i} and ownerid=BIRL_TITLESANDAUTHORS.OwnerId)
                        and ownerid=BIRL_TITLESANDAUTHORS.OwnerId
                    """
                    );
                i++;
                if (i < DelimitedItems.Length)
                    result.Append("\n    intersect\n");
            }

            result.Append("\n)");

            if (!string.IsNullOrEmpty(Suffix))
                result.Append($" {Suffix}");

        }
        else if (RegexGenreIn().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, _) = ParseFilter(filter);

            result.Clear();

            result.Append(
                """
                bookid in
                (
                    select distinct(bookid) from booksgenrelink
                    where genreid in
                    (
                        select genreid from genres where genrename in (
                """
                );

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
                $"    ) and Ownerid=BIRL_TITLESANDAUTHORS.OwnerId\n){Suffix}");

        }
        else if (RegexGenreNotIn().IsMatch(filter))
        {
            var (DelimitedItems, Suffix, _) = ParseFilter(filter);

            result.Clear();

            result.Append(
                """
                bookid in
                (
                    select bookid from books where ownerid=BIRL_TITLESANDAUTHORS.OwnerId
                    except
                    select distinct(bookid) from booksgenrelink
                    where ownerid=BIRL_TITLESANDAUTHORS.OwnerId and genreid in
                    (select genreid from genres where ownerid=BIRL_TITLESANDAUTHORS.OwnerId and genrename in (
                """
                );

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
    private void SetFilter()
    {
        //Check filter parameters in the following priority order...
        if (!string.IsNullOrEmpty(Search))
        {
            //In case a search was originated on a page previously used to display the books on a book list,
            //force the list id back to 0 to remove the Rank column and preclude subsequent errors.

            Listid = 0;

            //Build the filter syntax.
            StringBuilder sbFilter = new();

            int i = 0;

            //Prioritize column-based searches other than BookId (handled below)
            if (!string.IsNullOrEmpty(SearchIn))
            {
                string[] arFilters = Search.Split(['|', ';'], StringSplitOptions.TrimEntries);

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
                        SearchCol.Comments => $"\n\tcharindex(@search_{i}, comments) > 0 ",
                        SearchCol.Description => $"\n\tcharindex(@search_{i}, description) > 0 ",
                        _ => throw new ArgumentException("Invalid search column")
                    };

                    sbFilter.Append(SearchQry);

                    i++;
                }

                PageTitle = $"Search: {Search}";
                FilterDescription = $"{SearchIn} contains: {Search}";
            }
            else if (RegexId().Match(Search) is Match theMatch && theMatch.Success) //It's a BookId search...
            {
                if (theMatch.Groups["span1"].Success) // BookId range search
                {
                    int id1 = int.Parse(theMatch.Groups["span1"].Value); int id2 = int.Parse(theMatch.Groups["span2"].Value);

                    if (id1 > id2)
                    {
                        throw new ArgumentException("id1 must be <= id2");
                    }

                    Query.cmdParams.Add(new("@id1", id1)); Query.cmdParams.Add(new("@id2", id2));

                    sbFilter.Append("\n\tbookid between @id1 and @id2");
                }
                else if (theMatch.Groups["ids"].Success) //id[<non-digit except dash> id2 ...]
                {
                    sbFilter.Append("\n\tbookid in (");

                    int BookID;

                    foreach (Capture capture in theMatch.Groups["ids"].Captures)
                    {
                        BookID = int.Parse(capture.Value);

                        Query.cmdParams.Add(new($"@search_{i}", BookID));

                        if (i > 0)
                        {
                            sbFilter.Append(", ");
                        }

                        sbFilter.Append($"@search_{i}");

                        i++;
                    }
                    sbFilter.Append(')');
                }

                PageTitle = $"Search: {Search}";
                FilterDescription = $"BookID contains: {Search}";
            }
            else //default search
            {
                string[] arFilters = Search.Split(['|', ';'], StringSplitOptions.TrimEntries);

                foreach (string search in arFilters)
                {
                    if (i > 0)
                    {
                        sbFilter.Append("\n\tor");
                    }

                    Query.cmdParams.Add(new($"@search_{i}", search));

                    string SearchQry = $"\n\tcharindex(@search_{i}, authorname) > 0 " +
                        $"\n\tor charindex(@search_{i}, title) > 0";

                    sbFilter.Append(SearchQry);

                    i++;
                }

                PageTitle = $"Search: {Search}";
                FilterDescription = string.IsNullOrEmpty(SearchIn) ? $"Title or Author contains: {Search}" : $"{SearchIn} contains: {Search}";

            }

            Query.cmdParams.Add(new("@OwnerId", OwnerId));

            if (!DataOwner.Equals("All"))
            {
                Query.cmd = $"\n({sbFilter}\n)\nand OwnerId = @OwnerId";
            }
            else
            {
                Query.cmd = sbFilter.ToString();
            }
        }
        else if (AuthorID != 0) //Default routing parameter value
        {
            //Verify that this author id is still in the AUTHORS table

            if (_context.Authors.Find(AuthorID, OwnerId) is Author theAuthor)
            {
                Query.cmdParams.Add(new("@OwnerId", OwnerId));
                Query.cmdParams.Add(new("@AuthorId", AuthorID));

                Query.cmd = """
                    BOOKID IN
                    (
                        select bookid from booksauthorslink where authorid = @AuthorId
                        and OwnerId = BIRL_TITLESANDAUTHORS.OwnerId
                    )
                    and OwnerId = @OwnerId
                    """;

                PageTitle = $"Author: {theAuthor.AuthorName}";

                FilterDescription = PageTitle;
            }
            else
            {
                throw new DataException($"Author id {AuthorID} was not found.");
            }
        }
        else if (Genreid != 0) //Default routing parameter value
        {
            //Verify that this Genre is still in the GENRES table

            if (_context.Genres.Find(Genreid, OwnerId) is Genre theGenre)
            {
                Query.cmdParams.Add(new("@OwnerId", OwnerId));
                Query.cmdParams.Add(new("@GenreId", Genreid));

                Query.cmd = """
                    BOOKID IN
                    (
                        select bookid from booksgenrelink where genreid = @GenreId and ownerid=BIRL_TITLESANDAUTHORS.OwnerId
                    )
                    and ownerid=@OwnerId
                    """;


                PageTitle = $"Genre: {theGenre.GenreName}";

                FilterDescription = PageTitle;
            }
            else
            {
                throw new DataException($"Genre id {Genreid} was not found.");
            }
        }
        else if (Listid != 0)
        {
            //Verify that this booklist is still in the LISTS table

            if (_context.Lists.Find(Listid, OwnerId) is List theList)
            {
                Query.cmdParams.Add(new("@OwnerId", OwnerId));
                Query.cmdParams.Add(new("@ListId", Listid));

                if (Rank.HasValue)
                {
                    if (Rank.Value > 0)
                    {
                        Query.cmdParams.Add(new("@Rank", Rank.Value));

                        Query.cmd = """
                        BOOKID IN
                        (
                            select bookid from bookslistslink where listid = @ListId
                            and OwnerId = BIRL_TITLESANDAUTHORS.OwnerId
                            and Rank = @Rank
                        )
                        and ownerid=@OwnerId
                        """;
                    }
                    else
                    {
                        Query.cmd = """
                        BOOKID IN
                        (
                            select bookid from bookslistslink where listid = @ListId
                            and OwnerId = BIRL_TITLESANDAUTHORS.OwnerId
                            and Rank is null
                        )
                        and ownerid=@OwnerId
                        """;

                    }
                }
                else
                {
                    Query.cmd = """
                    BOOKID IN
                    (
                        select bookid from bookslistslink where listid = @ListId
                        and OwnerId = BIRL_TITLESANDAUTHORS.OwnerId
                    )
                    and ownerid=@OwnerId
                    """;
                }

                if (Rank.HasValue)
                {
                    if (Rank.Value > 0)
                    {
                        PageTitle = $"List: {theList.ListName}/{Rank.Value}";
                        FilterDescription = $"List: {theList.Description} with Rank: {Rank.Value}";
                    }
                    else
                    {
                        PageTitle = $"List: {theList.ListName}/null";
                        FilterDescription = $"List: {theList.Description} with Rank is null";
                    }
                }
                else
                {
                    PageTitle = $"List: {theList.ListName}";
                    FilterDescription = $"List: {theList.Description}";
                }
            }
            else
            {
                throw new DataException($"Book List id {Listid} was not found.");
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
            Query.cmd = BuildFilter((CurrentFilter = _options.CurrentFilter).Query);

            if (!DataOwner.Equals("All"))
            {
                Query.cmdParams.Add(new("@OwnerId", OwnerId));

                if (!string.IsNullOrEmpty(Query.cmd))
                {
                    Query.cmd += "\r\nand OwnerId = @OwnerId";
                }
                else
                {
                    Query.cmd = "OwnerId = @OwnerId";
                }
            }
        }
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

            await OnGetAsync(); //Get the data

            //Now augment each book with all its lists and ranks

            if (books.Length > 0)
            {
                IQueryable<ListBooks> qryLists;

                if (Listid == 0)
                {
                    qryLists = _context.BooksListsLinks
                                .Include(lists => lists.List)
                                .Where(l => l.OwnerId.Equals(books[0].Ownerid))
                                .Select(l => new ListBooks(l));
                }
                else
                {
                    qryLists = _context.BooksListsLinks
                                .Include(lists => lists.List)
                                .Where(l => l.OwnerId.Equals(books[0].Ownerid) && l.ListId.Equals(Listid))
                                .Select(l => new ListBooks(l));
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
    public IActionResult OnPostFilter(int GroupId, int FilterId)
    {
        _options.BookFilter = GroupId == 0 && FilterId == 0 ? null : new() { GroupId = GroupId, FilterId = FilterId };

        //Employ PRG pattern to avoid form resubmit on reload
        return RedirectToPage("./Index", new { BookFilterChanged = true }); //Pass indicator to JavaScipt Initialize function to notify other tabs
    }
    public async Task<IActionResult> OnGetAsync()
    {
        if (OwnerId.Equals("*"))
        {
            OwnerId = DataOwner;
        }

        //Verify that this is a valid registered user
        var qryDataOwner = from o in _context.Options
                           where o.OwnerId.Equals(OwnerId)
                           select o;

        try
        {

            if (!qryDataOwner.Any())
            {
                throw new Exception("User is not properly configured. Delete and recreate user.");
            }

            //Check if this user is authorized to see this data

            var qryBook = from b in _context.Books
                          where b.OwnerId.Equals(OwnerId)
                          select b;

            if (qryBook.FirstOrDefault() is Book theBook)
            {
                var isAuthorized = await _authorizationService.AuthorizeAsync(
                                    User, theBook,
                                    BIRLOperations.Read);

                if (!isAuthorized.Succeeded)
                {
                    return StatusCode(StatusCodes.Status403Forbidden);
                }
            }

            //Handle filtering

            //Fetch all the filters for this user to display in the slide-out menu
            groupsFilters =
            [
                .. _context.FilterGroups.AsNoTracking()
                                .Include(g => g.Filters.OrderBy(f => f.SortOrder).ThenBy(f => f.Description)).AsNoTracking()
                                .Where(g => g.OwnerId == ConfigOwner)
                                .OrderBy(g => g.SortOrder).ThenBy(g => g.GroupName)
,
            ];

            try
            {
                SetFilter();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("Search", ex.Message);
                return Page();
            }

            //end filtering

            //Handle sorting

            if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
            {
                //Toggle the column sort direction if the same column was clicked.
                //Set all others to their respective default initial sort direction.

                BookIDSort = sortOrder == BookID_Desc_Sort ? BookID_Asc_Sort : BookID_Desc_Sort;
                TitleSort = sortOrder == Title_Asc_Sort ? Title_Desc_Sort : Title_Asc_Sort;
                AuthorSort = sortOrder == Author_Asc_Sort ? Author_Desc_Sort : Author_Asc_Sort;
                GenreSort = sortOrder == Genre_Asc_Sort ? Genre_Desc_Sort : Genre_Asc_Sort;
                PublishedSort = sortOrder == Published_Desc_Sort ? Published_Asc_Sort : Published_Desc_Sort;
                ListsSort = sortOrder == Lists_Desc_Sort ? Lists_Asc_Sort : Lists_Desc_Sort;
                HardcoverSort = sortOrder == Hardcover_Asc_Sort ? Hardcover_Desc_Sort : Hardcover_Asc_Sort;
                PaperbackSort = sortOrder == Paperback_Asc_Sort ? Paperback_Desc_Sort : Paperback_Asc_Sort;
                KindleSort = sortOrder == Kindle_Asc_Sort ? Kindle_Desc_Sort : Kindle_Asc_Sort;
                NookSort = sortOrder == Nook_Asc_Sort ? Nook_Desc_Sort : Nook_Asc_Sort;
                AcquiredSort = sortOrder == Acquired_Desc_Sort ? Acquired_Asc_Sort : Acquired_Desc_Sort;
                ReadSort = sortOrder == Read_Desc_Sort ? Read_Asc_Sort : Read_Desc_Sort;
                RankSort = sortOrder == Rank_Desc_Sort ? Rank_Asc_Sort : Rank_Desc_Sort;

                Sort = sortOrder switch
                {
                    BookID_Asc_Sort => GetSort(SortCol.BookId, Asc),
                    BookID_Desc_Sort => GetSort(SortCol.BookId, Desc),
                    Title_Asc_Sort => GetSort(SortCol.Title, Asc),
                    Title_Desc_Sort => GetSort(SortCol.Title, Desc),
                    Author_Asc_Sort => GetSort(SortCol.Author, Asc),
                    Author_Desc_Sort => GetSort(SortCol.Author, Desc),
                    Genre_Asc_Sort => GetSort(SortCol.Genre, Asc),
                    Genre_Desc_Sort => GetSort(SortCol.Genre, Desc),
                    Published_Asc_Sort => GetSort(SortCol.Published, Asc),
                    Published_Desc_Sort => GetSort(SortCol.Published, Desc),
                    Lists_Asc_Sort => GetSort(SortCol.Lists, Asc),
                    Lists_Desc_Sort => GetSort(SortCol.Lists, Desc),
                    Hardcover_Asc_Sort => GetSort(SortCol.Hardcover, Asc),
                    Hardcover_Desc_Sort => GetSort(SortCol.Hardcover, Desc),
                    Paperback_Asc_Sort => GetSort(SortCol.Paperback, Asc),
                    Paperback_Desc_Sort => GetSort(SortCol.Paperback, Desc),
                    Kindle_Asc_Sort => GetSort(SortCol.Kindle, Asc),
                    Kindle_Desc_Sort => GetSort(SortCol.Kindle, Desc),
                    Nook_Asc_Sort => GetSort(SortCol.Nook, Asc),
                    Nook_Desc_Sort => GetSort(SortCol.Nook, Desc),
                    Acquired_Asc_Sort => GetSort(SortCol.Acquired, Asc),
                    Acquired_Desc_Sort => GetSort(SortCol.Acquired, Desc),
                    Read_Asc_Sort => GetSort(SortCol.Read, Asc),
                    Read_Desc_Sort => GetSort(SortCol.Read, Desc),
                    _ => GetSort(SortCol.Default, Asc)
                };
            }
            else //Initial load.  Get the default sort
            {
                Sort = GetSort(SortCol.Default, SortDir.Asc);
            }

            //end sorting

            //Fetch the options into page memory

            chkDescriptions = _options.DescPopup;

            chkQueries = _options.QueryPopup;

        }
        catch (DbException ex)
        {
            throw new Exception(ex.Message);
        }

        //Fetch the data

        try
        {
            Sql = BIRLBooksView.GetSql(Query.cmd, Sort, chkDescriptions);

            SqlParameter[] sqlParams = [.. Query.cmdParams];

            //Save sql and parameters as JSON for passing to minimal API functions later
            //Note: SqlParameter cannot be serialized, so using BirlParam as a Data Transfer Object (DTO)
            BirlParam[] birlParams = Array.ConvertAll(sqlParams, element =>
            {
                return element.DbType switch
                {
                    DbType.String => new BirlParam(element.ParameterName, element.Value.ToString()),
                    DbType.Int32 => new BirlParam(element.ParameterName, (int)element.Value),
                    _ => null
                };
            });

            //Prevent encoding of special characters, such as apostrophe and Unicode
            var jsonOptions = new JsonSerializerOptions
            {
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                WriteIndented = false,
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                NumberHandling = JsonNumberHandling.AllowReadingFromString
            };

            jsonQuery = JsonSerializer.Serialize(Sql, jsonOptions);
            jsonParams = JsonSerializer.Serialize(birlParams, jsonOptions);

            //var options = new JsonSerializerOptions
            //{
            //    Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
            //    WriteIndented = true
            //};
            //var options = new JsonSerializerOptions
            //{
            //    Encoder = JavaScriptEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic),
            //    WriteIndented = true
            //};

            //End minimal API code

            StringBuilder sb = new();


            foreach (var param in sqlParams)
            {
                sb.Append($"{param.ParameterName}: {param.Value}\n");
            }

            SqlAndParams = $"Parameters:\n{sb}\nSQL:\n{Sql}";

            var stopWatch = Stopwatch.StartNew();

            books = await BIRLBooksView.GetBooks(Sql, _context, _options.MaxBooks, chkDescriptions, sqlParams, Listid);

            stopWatch.Stop();

            _logger.LogInformation("OnGet Books:\n{sql}\n\nExecution time: {elapsed} ms", SqlAndParams, stopWatch.ElapsedMilliseconds);

            if (!Listid.Equals(0)) //This is a books-on-list view
            {
                if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
                {
                    books = sortOrder switch //If it was the Rank column header...
                    {
                        Rank_Asc_Sort => [.. books.OrderBy(r => r.List.Rank).ThenBy(a => a.AuthorsConcat).ThenBy(p => p.Firstpublished)],
                        Rank_Desc_Sort => [.. books.OrderByDescending(r => r.List.Rank).ThenBy(a => a.AuthorsConcat).ThenBy(p => p.Firstpublished)],
                        _ => books //Other column sorting handled earlier
                    };
                }
                else //Initial load
                {
                    books = [.. books.OrderByDescending(r => r.List.Rank).ThenBy(a => a.AuthorsConcat).ThenBy(p => p.Firstpublished)];
                }
            }
        }
        catch (InvalidOperationException ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(BIRLEventId.InvalidOperationException, ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message, ex.InnerException?.Message);
            _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
            return Page();
        }

        NumBooks = books?.Length ?? 0;

        columnCounts.ShowColumnCounts = _options.ShowColumnCounts;

        columnCounts.NumHardcover = books.Count(b => b.Hardcover != null);
        columnCounts.NumPaperback = books.Count(b => b.Paperback != null);
        columnCounts.NumKindle = books.Count(b => b.Kindle != null);
        columnCounts.NumNook = books.Count(b => b.Nook != null);
        columnCounts.NumAcquired = books.Count(b => b.Acquired != null);
        columnCounts.NumRead = books.Count(b => b.Read != null);

        return Page();

        //end data fetch
    }
    public IActionResult OnPost()
    {
        //Here if performing a search.  Reset any existing routing.

        //Employ PRG pattern to avoid form resubmit on refresh
        //https://en.wikipedia.org/wiki/Post/Redirect/Get
        return RedirectToPage($"/Books/Index", new
        {
            OwnerId = DataOwner,
            AuthorID = (int?)null,
            Genreid = (int?)null,
            Listid = (int?)null,
            YearAcquired = (int?)null,
            Search,
            SearchIn
        });
    }
    public PartialViewResult OnGetBookRowPartial(int id, string owner, bool bDescriptions)
    {
        if (_context.BirlTitlesAndAuthors
            .FirstOrDefault(b => b.OwnerId == owner && b.BookId == id) is BirlTitlesAndAuthor theBook)
        {
            if (!bDescriptions)
            {
                theBook.Description = null;
            }

            BookEx book = new(theBook);

            var qryAuthorsAndBooks = _context.BooksAuthorsLinks.AsNoTracking()
                                     .Where(l => l.OwnerId == owner && l.BookId == id)
                                     .Include(authors => authors.Author)
                                     .Select(a => new { a.AuthorId, a.BookId, a.Author.AuthorName, a.OwnerId })
                                     .OrderBy(a => a.AuthorName)
                                     .Select(a => new AuthorBooks(a.AuthorId, a.BookId, a.AuthorName, a.OwnerId));

            var qryGenresAndBooks = _context.BooksGenreLinks.AsNoTracking()
                                    .Where(l => l.OwnerId == owner && l.BookId == id)
                                    .Include(genres => genres.Genre).OrderBy(g => g.Genre.GenreName)
                                    .Select(g => new GenreBooks(g));

            book.Authors = qryAuthorsAndBooks.ToList();
            book.Genres = qryGenresAndBooks.ToList();

            if (Listid != 0)
            {
                var qryListsAndBooks = _context.BooksListsLinks.AsNoTracking()
                                       .Where(l => l.OwnerId == owner && l.BookId == id && l.ListId == Listid)
                                       .Include(lists => lists.List).OrderBy(l => l.List.ListName)
                                       .Select(l => new ListBooks(l));

                book.List = qryListsAndBooks.FirstOrDefault();
            }

            return Partial("_BookRowPartial", book);
        }

        return default;
    }
    public PartialViewResult OnGetAssignedListsPartial(int id, string owner)
    {
        var qryAssignedLists = from l in _context.BooksListsLinks.Include(l => l.List)
                               where l.BookId.Equals(id) && l.OwnerId.Equals(owner)
                               orderby l.List.ListName
                               select new Booklist(l.List, l.Rank, l.CreateDate.Date, false);

        var assignedLists = qryAssignedLists.AsNoTracking().ToList();

        return Partial("_AssignedListsModalPartial", assignedLists);
    }
}

