using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;
using BIRL.Models;
using BIRL.Pages.Reports;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BIRL.Pages.Books;
public class GroupsFilters
{
    public int GroupId { get; set; }
    public int SortOrder { get; set; }
    public string Name { get; set; }
    public string OwnerId { get; set; }
    public List<Filters> Filters { get; set; }
}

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
        Rank = inRank == null ? 0 : (int)inRank;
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
        Comments = inBook.Comments;
        Description = inBook.Description != null && inBook.Description.Length > 400 ? inBook.Description[0..400] + "…" : inBook.Description;
        ThumbnailUrl = inBook.ThumbnailUrl;
        PreviewUrl = inBook.PreviewUrl;
        Moddate = inBook.Moddate;
        Numlists = inBook.NumLists;
        Age = inBook.Age;
        Ownerid = inBook.OwnerId;
    }
    public int Bookid { get; set; }
    public string Title { get; set; }
    public string AuthorsConcat { get; set; }
    public string GenresConcat { get; set; }
    public IList<AuthorBooks> Authors { get; set; }
    public IList<ListBooks> Lists { get; set; }
    public IList<GenreBooks> Genres { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? Read { get; set; }
    public string Edition { get; set; }
    public string Hardcover { get; set; }
    public string Paperback { get; set; }
    public string Kindle { get; set; }
    public string Nook { get; set; }

    [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
    public DateTime? Acquired { get; set; }
    public string Firstpublished { get; set; }
    public string Published { get; set; }
    public string Isbn { get; set; }
    public string Comments { get; set; }
    public string Description { get; set; }
    public string ThumbnailUrl { get; set; }
    public string PreviewUrl { get; set; }
    public DateTime? Moddate { get; set; }
    public decimal? Numlists { get; set; }
    public decimal? Age { get; set; }
    public string Ownerid { get; set; }
}
public static class BIRLBooksView
{
    public static async Task<BookEx[]> GetBooks(string Filter, string Sort, BIRLContext context, int Listid = 0)
    {
        BookEx[] books = null;

        string sql;

        if (!string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Sort))
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS where {Filter}\r\norder by {Sort}";
        }
        else if (!string.IsNullOrEmpty(Filter) && string.IsNullOrEmpty(Sort))
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS where {Filter}";
        }
        else if (string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Sort))
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS\r\norder by {Sort}";
        }
        else
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS";
        }

        try
        {
            var tempBooks = await context.BirlTitlesAndAuthors.FromSqlRaw(sql).AsNoTracking().ToArrayAsync();

            //We're going to hit the database once for the links,
            //then query the resulting in-memory lists within the loop

            if (tempBooks.Length > 0)
            {
                books = new BookEx[tempBooks.Length];

                var qryAuthorsAndBooks = from a in context.BooksAuthorsLinks
                                         .Include(authors => authors.Author)
                                         .Where(link => link.OwnerId.Equals(tempBooks[0].OwnerId))
                                         select new AuthorBooks(a.AuthorId, a.Author.AuthorName, a.BookId, a.OwnerId);

                var qryGenresAndBooks = from g in context.BooksGenreLinks
                                        .Include(genres => genres.Genre)
                                        .Where(g => g.OwnerId.Equals(tempBooks[0].OwnerId))
                                        select new GenreBooks(g.GenreId, g.Genre.GenreName, g.BookId, g.OwnerId);

                var AuthorsAndBooksList = await qryAuthorsAndBooks.AsNoTracking().ToListAsync();
                var GenresAndBooksList = await qryGenresAndBooks.AsNoTracking().ToListAsync();

                //We only need to load the Lists member if Listid is other than 0, indicating this is
                //a books-on-list view.

                List<ListBooks> ListsAndBooksList;

                if (Listid == 0)
                {
                    //Not a books-on-list view.  Just initialize the Lists member, but don't load it.
                    ListsAndBooksList = new List<ListBooks>();
                }
                else
                {
                    //We have a list specified.  Load the Lists member.
                    var qryListsAndBooks = from l in context.BooksListsLinks
                                            .Include(lists => lists.List)
                                            .Where(l => l.OwnerId.Equals(tempBooks[0].OwnerId) && l.ListId.Equals(Listid))
                                           select new ListBooks(l.BookId, l.ListId, l.Rank, l.List.ListName, l.OwnerId);

                    ListsAndBooksList = await qryListsAndBooks.AsNoTracking().ToListAsync();
                }

                int b = 0;

                foreach (var book in tempBooks)
                {
                    var newBook = new BookEx(book)
                    {
                        Authors = AuthorsAndBooksList.Where(b => b.BookId.Equals(book.BookId) && b.Owner.Equals(book.OwnerId))
                                        .OrderBy(a => a.AuthorName).ToList(),

                        Lists = ListsAndBooksList.Where(l => l.BookId.Equals(book.BookId))
                                        .ToList(),

                        Genres = GenresAndBooksList.Where(b => b.BookId.Equals(book.BookId) && b.Owner.Equals(book.OwnerId))
                                        .OrderBy(g => g.GenreName).ToList()
                    };

                    books[b++] = newBook;
                }
            }
        }
        catch (DbException ex)
        {
            throw new InvalidOperationException($"Error while executing: {sql}", ex);
        }

        return books;

    }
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

    #region Properties
    private string Sort;
    private string Filter;
    public string PageTitle = "Books";

    [GeneratedRegex(@"\([^\)]*\)")]
    private static partial Regex RegexSearchParens();

    const string AllowedCharacters = @"'\-/&\s\d\w"; // in the pattern strings below

    [GeneratedRegex($"\\bbooklist\\b\\s+\\bintersect\\b\\s*\\(\\s*[{AllowedCharacters}]+(?:\\s*,\\s*[{AllowedCharacters}]+)+?\\)", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexBooklistIntersect();

    [GeneratedRegex($"\\bbooklist\\b\\s+\\bin\\b\\s*\\(\\s*[{AllowedCharacters}]+(?:\\s*,\\s*[{AllowedCharacters}]+)*?\\)", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexBooklistIn();

    [GeneratedRegex($"\\bbooklist\\b\\s+\\bnot\\b\\s+\\bin\\b\\s*\\(\\s*[{AllowedCharacters}]+(?:\\s*,\\s*[{AllowedCharacters}]+)*?\\)", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexBooklistNotIn();

    [GeneratedRegex($"\\bgenre\\b\\s+\\bintersect\\b\\s*\\(\\s*[{AllowedCharacters}]+(?:\\s*,\\s*[{AllowedCharacters}]+)+?\\)", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexGenreIntersect();

    [GeneratedRegex($"\\bgenre\\b\\s+\\bin\\b\\s*\\(\\s*[{AllowedCharacters}]+(?:\\s*,\\s*[{AllowedCharacters}]+)*?\\)", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex RegexGenreIn();

    [GeneratedRegex($"\\bgenre\\b\\s+\\bnot\\b\\s+\\bin\\b\\s*\\(\\s*[{AllowedCharacters}]+(?:\\s*,\\s*[{AllowedCharacters}]+)*?\\)", RegexOptions.IgnoreCase, "en-US")]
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
    public bool Physical { get; set; }

    [BindProperty(SupportsGet = true)]
    public string Search { get; set; }

    public bool chkDescriptions { get; set; }
    public List<GroupsFilters> groupsFilters { get; set; }
    private string ConfigFilter
    {
        get
        {
            var f = _context.Birlconfigs.Where(c => c.OwnerId == ConfigOwner && c.Configcategory == "FILTER" && c.ConfigKey == "BOOKS").FirstOrDefault();

            return f?.ConfigValue;
        }

        set
        {
            var f = _context.Birlconfigs.Where(c => c.OwnerId == ConfigOwner && c.Configcategory == "FILTER" && c.ConfigKey == "BOOKS").FirstOrDefault();

            if (f != null)
            {
                f.ConfigValue = value;
            }
            else
            {
                _context.Birlconfigs.Add(new()
                {
                    Configcategory = "FILTER",
                    ConfigKey = "BOOKS",
                    OwnerId = ConfigOwner,
                    ConfigValue = value
                });
            }

            _context.SaveChanges();
        }
    }
    public (string GroupName, string FilterName, string Query) CurrentFilter
    {
        get
        {
            string groupName = "Default";
            string filterName = "None";
            string filterQuery = string.Empty;

            if (ConfigFilter != null)
            {
                string[] configValues = ConfigFilter.Split('/', StringSplitOptions.TrimEntries);

                if (configValues != null && configValues.Length == 2 && int.TryParse(configValues[0], out int groupId) && int.TryParse(configValues[1], out int filterId))
                {
                    var group = _context.FilterGroups.Where(g => g.GroupId == groupId && g.OwnerId == OwnerId).FirstOrDefault();
                    if (group != null)
                    {
                        groupName = group.GroupName;
                    }
                    var filter = _context.Filters.Where(f => f.FilterId == filterId && f.GroupId == groupId && f.OwnerId == OwnerId).FirstOrDefault();
                    if (filter != null)
                    {
                        filterName = filter.Description;
                        filterQuery = filter.Query;
                    }

                }
            }
            return (groupName, filterName, filterQuery);
        }
    }

    #endregion
    public BooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
    }

    private string GetSort(string Column, string SortDir)
    {
        //Look up the sort query for this column from the BIRLCONFIG table
        var qrySort = from c in _context.Birlconfigs
                      where c.OwnerId.Equals(ConfigOwner)
                      && c.Configcategory.Equals("SORT")
                      && c.Sortdir.Equals(SortDir)
                      && c.ConfigKey.Equals(Column)
                      select c.ConfigValue;

        return qrySort.FirstOrDefault();
    }

    private string BuildFilter(string filter)
    {
        string result = filter;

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

        Regex searchParens = RegexSearchParens();

        if (RegexBooklistIntersect().IsMatch(filter))
        {
            string Booklists = searchParens.Match(filter).Value[1..^1];

            string[] arBooklists = Booklists.Split(',', StringSplitOptions.TrimEntries);

            StringBuilder sbSelect = new("bookid in (");

            int i = 0;
            foreach (string booklist in arBooklists)
            {
                sbSelect.Append($"(select l.bookid from BOOKSLISTSLINK l where " +
                    $"l.listid=(select l2.listid from lists l2 where " +
                    $"l2.listname='{booklist.Trim()}' and l2.ownerid='{OwnerId}') and l.ownerid='{OwnerId}')");
                i++;
                if (i < arBooklists.Length)
                    sbSelect.Append(" intersect ");
            }

            sbSelect.Append(')');

            result = sbSelect.ToString();
        }
        else if (RegexBooklistIn().IsMatch(filter))
        {
            string Booklists = searchParens.Match(filter).Value[1..^1];

            string[] arBooklists = Booklists.Split(',', StringSplitOptions.TrimEntries);

            StringBuilder sbSelect = new("bookid in ((select distinct (l.bookid) from BOOKSLISTSLINK l " +
                "where l.listid in (select l2.listid from lists l2 where l2.listname in (");

            int i = 0;
            foreach (string bookList in arBooklists)
            {
                if (i > 0)
                    sbSelect.Append(',');
                sbSelect.Append($"'{bookList.Trim()}'");
                i++;
            }

            sbSelect.Append($") and l2.OwnerId='{OwnerId}') and l.ownerid='{OwnerId}'))");

            result = sbSelect.ToString();
        }
        else if (RegexBooklistNotIn().IsMatch(filter))
        {
            string Booklists = searchParens.Match(filter).Value[1..^1];

            string[] arBooklists = Booklists.Split(',', StringSplitOptions.TrimEntries);

            StringBuilder sbSelect = new($"bookid in (select b.bookid from BOOKS b where b.ownerid='{OwnerId}' " +
                $"except select distinct(l.bookid) from bookslistslink l where l.ownerid='{OwnerId}' " +
                $"and l.listid in (select l2.listid from lists l2 where l2.ownerid='{OwnerId}' " +
                $"and l2.listname in (");

            int i = 0;
            foreach (string bookList in arBooklists)
            {
                if (i > 0)
                    sbSelect.Append(',');
                sbSelect.Append($"'{bookList.Trim()}'");
                i++;
            }

            sbSelect.Append($")))");

            result = sbSelect.ToString();

        }
        else if (RegexGenreIntersect().IsMatch(filter))
        {
            string Genres = searchParens.Match(filter).Value[1..^1];

            string[] arGenres = Genres.Split(',', StringSplitOptions.TrimEntries);

            StringBuilder sbSelect = new("bookid in (");

            int i = 0;
            foreach (string genre in arGenres)
            {
                sbSelect.Append($"select distinct(gl.bookid) from BOOKSGENRELINK gl " +
                    $"where gl.genreid=(select g.genreid from genres g " +
                    $"where g.genrename='{genre.Replace("'", "''").Trim()}' and g.ownerid='{OwnerId}')");
                i++;
                if (i < arGenres.Length)
                    sbSelect.Append(" intersect ");
            }

            sbSelect.Append(')');

            result = sbSelect.ToString();
        }
        else if (RegexGenreIn().IsMatch(filter))
        {
            string Genres = searchParens.Match(filter).Value[1..^1];

            string[] arGenres = Genres.Split(',', StringSplitOptions.TrimEntries);

            StringBuilder sbSelect = new(
                "bookid in ((select distinct(gl.bookid) from booksgenrelink gl where gl.genreid in (" +
                "select g.genreid from genres g where g.genrename in (");

            int i = 0;
            foreach (string genre in arGenres)
            {
                if (i > 0)
                    sbSelect.Append(',');
                sbSelect.Append($"'{genre.Trim().Replace("'", "''")}'");
                i++;
            }
            sbSelect.Append($") and g.OwnerId = '{OwnerId}') and gl.OwnerId='{OwnerId}'))");

            result = sbSelect.ToString();
        }
        else if (RegexGenreNotIn().IsMatch(filter))
        {
            string Genres = searchParens.Match(filter).Value[1..^1];

            string[] arGenres = Genres.Split(',', StringSplitOptions.TrimEntries);

            StringBuilder sbSelect = new(
                $"bookid in (select b.bookid from books b where b.ownerid='{OwnerId}' except " +
                $"select distinct(gl.bookid) from booksgenrelink gl where gl.ownerid='{OwnerId}' " +
                $"and gl.genreid in (select g.genreid from genres g where g.ownerid='{OwnerId}' " +
                $"and g.genrename in (");

            int i = 0;
            foreach (string genre in arGenres)
            {
                if (i > 0)
                    sbSelect.Append(',');
                sbSelect.Append($"'{genre.Trim().Replace("'", "''")}'");
                i++;
            }
            sbSelect.Append($")))");

            result = sbSelect.ToString();
        }

        return result;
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
                    book.Lists.Clear();

                    book.Lists = theLists.Where(l => l.BookId.Equals(book.Bookid)).ToList();
                }
            }

            string header = "Books List";

            if (!string.IsNullOrEmpty(FilterDescription))
            {
                header = FilterDescription;
            }
            else header = CurrentFilter.FilterName;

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
    public async Task<IActionResult> OnPostSearchAsync()
    {
        return await OnGetAsync();
    }
    public async Task<IActionResult> OnPostFilterAsync(int GroupId, int FilterId)
    {
        await Task.Run(() => ConfigFilter = FilterId == 0 ? null : $"{GroupId}/{FilterId}");

        return LocalRedirect("~/Books/Index"); //Employ PRG pattern to avoid form resubmit on refresh
    }
    public async Task<IActionResult> OnGetAsync()
    {
        if (OwnerId.Equals("*"))
        {
            OwnerId = DataOwner.Equals("All") ? ConfigOwner : DataOwner;
        }

        //Verify that this is a valid registered user
        var qryDataOwner = from o in _context.Birlconfigs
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

            var theBook = qryBook.FirstOrDefault();

            if (theBook != null)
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
            IQueryable<GroupsFilters> qryGroups = from g in _context.FilterGroups
                                                  where g.OwnerId == OwnerId
                                                  orderby g.SortOrder, g.GroupName
                                                  select new GroupsFilters
                                                  {
                                                      GroupId = g.GroupId,
                                                      SortOrder = g.SortOrder,
                                                      Name = g.GroupName,
                                                      OwnerId = g.OwnerId
                                                  };

            groupsFilters = qryGroups.ToList();

            IQueryable<Filters> qryFilters = from f in _context.Filters
                                            where f.OwnerId == OwnerId
                                            orderby f.SortOrder, f.Description
                                            select f;

            foreach (var group in groupsFilters)
            {
                group.Filters = qryFilters.Where(f => f.GroupId == group.GroupId).ToList();
            }

            //If we have some text in the search box...
            if (!string.IsNullOrEmpty(Search))
            {
                //In case a search was originated on a page previously used to display the books on a book list,
                //force the list id back to 0 to remove the Rank column and preclude subsequent errors.

                Listid = 0;
                StringBuilder sbFilter = new();

                char[] separators = new char[] { '|', ';' };
                string[] arFilters = Search.Split(separators, StringSplitOptions.TrimEntries);

                //Build the filter syntax.

                int i = 0;
                StringBuilder searchBuilder = new();
                foreach (string search in arFilters)
                {
                    //Prepare search filter for special characters

                    if (i > 0)
                    {
                        sbFilter.Append(" or ");
                    }

                    searchBuilder.Clear();
                    searchBuilder.Append(search);

                    searchBuilder.Replace("'", "''");
                    searchBuilder.Replace("%", "\\%");

                    sbFilter.Append($"title like '%{searchBuilder.ToString().Trim()}%' or authorname like '%{searchBuilder.ToString().Trim()}%'");
                    i++;
                }

                if (!DataOwner.Equals("All"))
                {
                    Filter = $"({sbFilter}) and OwnerId = '{OwnerId}'";
                }
                else
                {
                    Filter = sbFilter.ToString();
                }

                PageTitle = $"Search: {Search}";
                FilterDescription = $"Title or Author contains: {Search}";

            }
            else if (AuthorID != 0) //Default routing parameter value
            {
                //Verify that this author id is still in the AUTHORS table

                var theAuthor = _context.Authors.Find(AuthorID, OwnerId);

                if (theAuthor != null)
                {
                    Filter = $"BOOKID IN ( select a.bookid from booksauthorslink a where a.authorid = {AuthorID} and a.OwnerId = '{OwnerId}') and OwnerId = '{OwnerId}'";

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

                var theGenre = _context.Genres.Find(Genreid, OwnerId);

                if (theGenre != null)
                {
                    Filter = $"BOOKID IN ( select l.bookid from booksgenrelink l where l.genreid = {Genreid} and l.ownerid='{OwnerId}') and ownerid='{OwnerId}'";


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
            else if (!Listid.Equals(0))
            {
                //Verify that this booklist is still in the LISTS table

                var theList = _context.Lists.Find(Listid, OwnerId);

                if (theList != null)
                {
                    Filter = $"BOOKID IN (select l.bookid from bookslistslink l where l.listid = {Listid} and l.OwnerId = '{OwnerId}') and ownerid='{OwnerId}'";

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
            else if (!YearAcquired.Equals(0))
            {
                if (Physical)
                {
                    Filter = $"DATEPART(YEAR, acquired) ={YearAcquired} and (Hardcover is not null or Paperback is not null) and OwnerId='{OwnerId}'";
                    PageTitle = $"Year acquired: {YearAcquired}";
                    FilterDescription = PageTitle + " (Physical)";
                }
                else
                {
                    Filter = $"DATEPART(YEAR, acquired) ={YearAcquired} and OwnerId='{OwnerId}'";
                    PageTitle = $"Year acquired: {YearAcquired}";
                    FilterDescription = PageTitle;
                }
            }
            else //No filter parameter passed.  Apply the user-selected filter
            {
                Filter = BuildFilter(CurrentFilter.Query);

                if (!DataOwner.Equals("All"))
                {
                    if (!string.IsNullOrEmpty(Filter))
                    {
                        Filter += $"\r\nand OwnerId = '{OwnerId}'";
                    }
                    else
                    {
                        Filter = $"OwnerId = '{OwnerId}'";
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

                switch (sortOrder)
                {
                    case ColSort.BookID_Asc_Sort:
                        Sort = GetSort("BOOKID", "ASC"); break;
                    case ColSort.BookID_Desc_Sort:
                        Sort = GetSort("BOOKID", "DESC"); break;
                    case ColSort.Title_Asc_Sort:
                        Sort = GetSort("TITLE", "ASC"); break;
                    case ColSort.Title_Desc_Sort:
                        Sort = GetSort("TITLE", "DESC"); break;
                    case ColSort.Author_Asc_Sort:
                        Sort = GetSort("AUTHOR", "ASC"); break;
                    case ColSort.Author_Desc_Sort:
                        Sort = GetSort("AUTHOR", "DESC"); break;
                    case ColSort.Genre_Asc_Sort:
                        Sort = GetSort("GENRE", "ASC"); break;
                    case ColSort.Genre_Desc_Sort:
                        Sort = GetSort("GENRE", "DESC"); break;
                    case ColSort.Published_Asc_Sort:
                        Sort = GetSort("PUBLISHED", "ASC"); break;
                    case ColSort.Published_Desc_Sort:
                        Sort = GetSort("PUBLISHED", "DESC"); break;
                    case ColSort.Lists_Asc_Sort:
                        Sort = GetSort("LISTS", "ASC"); break;
                    case ColSort.Lists_Desc_Sort:
                        Sort = GetSort("LISTS", "DESC"); break;
                    case ColSort.Hardcover_Asc_Sort:
                        Sort = GetSort("HARDCOVER", "ASC"); break;
                    case ColSort.Hardcover_Desc_Sort:
                        Sort = GetSort("HARDCOVER", "DESC"); break;
                    case ColSort.Paperback_Asc_Sort:
                        Sort = GetSort("PAPERBACK", "ASC"); break;
                    case ColSort.Paperback_Desc_Sort:
                        Sort = GetSort("PAPERBACK", "DESC"); break;
                    case ColSort.Kindle_Asc_Sort:
                        Sort = GetSort("KINDLE", "ASC"); break;
                    case ColSort.Kindle_Desc_Sort:
                        Sort = GetSort("KINDLE", "DESC"); break;
                    case ColSort.Nook_Asc_Sort:
                        Sort = GetSort("NOOK", "ASC"); break;
                    case ColSort.Nook_Desc_Sort:
                        Sort = GetSort("NOOK", "DESC"); break;
                    case ColSort.Acquired_Asc_Sort:
                        Sort = GetSort("ACQUIRED", "ASC"); break;
                    case ColSort.Acquired_Desc_Sort:
                        Sort = GetSort("ACQUIRED", "DESC"); break;
                    case ColSort.Read_Asc_Sort:
                        Sort = GetSort("READ", "ASC"); break;
                    case ColSort.Read_Desc_Sort:
                        Sort = GetSort("READ", "DESC"); break;
                    default: break;
                }
            }
            else //Initial load.  Get the default sort
            {
                Sort = GetSort("DEFAULT", "ASC");
            }

            //end sorting

            //Set any options

            var qryToolTipOption = from o in _context.Birlconfigs
                                   where o.OwnerId.Equals(ConfigOwner)
                                   && o.Configcategory.Equals("OPTION")
                                   && o.ConfigKey.Equals("TOOLTIPS")
                                   select o;

            var ToolTipOption = await qryToolTipOption.FirstOrDefaultAsync();

            chkDescriptions = ToolTipOption?.ConfigValue != null && ToolTipOption.ConfigValue.Equals("X");

        }
        catch (DbException ex)
        {
            ReportError(ex.Message);
            return Page();
        }

        //Fetch the data

        try
        {
            DateTime beginLoad = DateTime.Now;

            books = await BIRLBooksView.GetBooks(Filter, Sort, _context, Listid);

            var ElaspedLoad = DateTime.Now - beginLoad;

            Debug.WriteLine($"Data load time (ms): {ElaspedLoad.Milliseconds}");

            if (!Listid.Equals(0))
            {
                if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
                {
                    switch (sortOrder) //If it was the Rank column header...
                    {
                        case ColSort.Rank_Asc_Sort:
                            books = books.OrderBy(r => r.Lists[0].Rank).ThenBy(a => a.AuthorsConcat).ThenBy(p => p.Firstpublished).ToArray();
                            break;
                        case ColSort.Rank_Desc_Sort:
                            books = books.OrderByDescending(r => r.Lists[0].Rank).ThenBy(a => a.AuthorsConcat).ThenBy(p => p.Firstpublished).ToArray();
                            break;
                        default: //Other column sorting handled earlier
                            break;
                    }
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

