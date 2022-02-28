using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Data.Common;
using System.Text;
using System.Threading.Tasks;
using BIRL.Pages.Reports;
using BIRL_Lib;
using Microsoft.AspNetCore.Mvc.Rendering;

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
        Have = inBook.Have;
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
    public IList<GenreBooks> Genres { get; set; }
    public IList<AuthorBooks> Authors { get; set; }
    public string Have { get; set; }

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
    public int Rank { get; set; } //Set only in the context of a booklist query
    public DateTime? Moddate { get; set; }
    public decimal? Numlists { get; set; }
    public decimal? Age { get; set; }
    public string Ownerid { get; set; }
}
public static class BIRLBooksView
{
    public static List<BookEx> GetBooks(string Filter, string Sort, BIRLContext context, out string ErrorDetails)
    {
        ErrorDetails = string.Empty;

        List<BookEx> books = new();

        string sql;

        if (!string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Sort))
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS where {Filter} order by {Sort}";
        }
        else if (!string.IsNullOrEmpty(Filter) && string.IsNullOrEmpty(Sort))
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS where {Filter}";
        }
        else if (string.IsNullOrEmpty(Filter) && !string.IsNullOrEmpty(Sort))
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS order by {Sort}";
        }
        else
        {
            sql = $"select * from BIRL_TITLESANDAUTHORS";
        }

        try
        {
            var tempBooks = context.BirlTitlesAndAuthors.FromSqlRaw(sql).AsNoTracking().ToList();

            //Get all the author names, their ids, and associated bookids
            //We're going to hit the database once for this,
            //then query the resulting in-memory list within the loop

            var qryAuthorsAndBooks = from a in context.BooksAuthorsLinks
                                     .Include(authors => authors.Author)
                                     select new AuthorBooks(a.AuthorId, a.Author.AuthorName, a.BookId, a.OwnerId);

            var AuthorsAndBooksList = qryAuthorsAndBooks.AsNoTracking().ToList();

            //Take the same approach for the genres

            var qryGenresAndBooks = from g in context.BooksGenreLinks
                                    .Include(genres => genres.Genre)
                                    select new GenreBooks(g.GenreId, g.Genre.GenreName, g.BookId, g.OwnerId);

            var GenresAndBooksList = qryGenresAndBooks.AsNoTracking().ToList();

            foreach (var book in tempBooks)
            {
                var newBook = new BookEx(book)
                {
                    Authors = AuthorsAndBooksList.Where(b => b.BookId.Equals(book.BookId) && b.Owner.Equals(book.OwnerId))
                                    .OrderBy(a => a.AuthorName).ToList(),

                    Genres = GenresAndBooksList.Where(b => b.BookId.Equals(book.BookId) && b.Owner.Equals(book.OwnerId))
                                    .OrderBy(g => g.GenreName).ToList()
                };

                books.Add(newBook);
            }

        }
        catch (DbException)
        {
            ErrorDetails = sql;
            throw;
        }

        return books;

    }
}
public class BooksModel : BasePageModel
{
    private string Sort;
    private string Filter;
    public string PageTitle = "Books";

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

    public string BookIDSort { get; set; }
    public string TitleSort { get; set; }
    public string AuthorSort { get; set; }
    public string GenreSort { get; set; }
    public string PublishedSort { get; set; }
    public string HardcoverSort { get; set; }
    public string PaperbackSort { get; set; }
    public string KindleSort { get; set; }
    public string NookSort { get; set; }
    public string AcquiredSort { get; set; }
    public string ReadSort { get; set; }
    public string RankSort { get; set; }
    public int NumBooks { get; set; }

    [BindProperty(SupportsGet = true)]
    public string SelectedFilter { get; set; }
    public SelectList Filters { get; set; }
    public string FilterDescription { get; set; }

    public List<BookEx> books;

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
    public string Search { get; set; }

    public bool chkDescriptions { get; set; }
    public BooksModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
    {
        BookIDSort = ColSort.BookID_Desc_Sort;
        TitleSort = ColSort.Title_Asc_Sort;
        AuthorSort = ColSort.Author_Asc_Sort;
        GenreSort = ColSort.Genre_Asc_Sort;
        PublishedSort = ColSort.Published_Asc_Sort;
        HardcoverSort = ColSort.Hardcover_Asc_Sort;
        PaperbackSort = ColSort.Paperback_Asc_Sort;
        KindleSort = ColSort.Kindle_Asc_Sort;
        NookSort = ColSort.Nook_Asc_Sort;
        AcquiredSort = ColSort.Acquired_Desc_Sort;
        ReadSort = ColSort.Read_Desc_Sort;
        RankSort = ColSort.Rank_Desc_Sort;
    }
    private Filter GetDefaultFilter()
    {

        var qryDesc = from c in _context.Birlconfigs
                      from f in _context.Filters
                      where f.Description.Equals(c.ConfigValue)
                      && f.OwnerId.Equals(ConfigOwner)
                      && c.OwnerId.Equals(ConfigOwner)
                      && c.Configcategory.Equals("FILTER") && c.ConfigKey.Equals("BOOKS")
                      select f;

        return qryDesc.FirstOrDefault();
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

    private string FilterEnhance(string filter)
    {
        string result = filter;

        //See if strFilter is a "special case", defined as requiring an algorithm to produce a viable SQL query,
        //as opposed to strFilter being a SQL query itself.
        //Six special cases are handled:
        //  1. BOOKLIST INTERSECT
        //  2. BOOKLIST IN
        //  3. BOOKLIST NOT IN
        //  4. GENRE INTERSECT
        //  5. GENRE IN
        //  6. GENRE NOT IN
        //In each of these cases, an algorithm is applied to finally produce a BOOKID IN (id1, id2,...)
        //style SQL query that is passed to the dataset for display in the view.

        int firstParen;
        int lastParen;
        int lenList;

        string uFilter = StringOps.CompactWhitespace(filter).ToUpper();

        if (uFilter.StartsWith("BOOKLIST INTERSECT"))
        {
            firstParen = filter.IndexOf('(') + 1;
            lastParen = filter.LastIndexOf(')');
            lenList = lastParen - firstParen;
            string Booklists = filter.Substring(firstParen, lenList);

            string[] arBooklists = Booklists.Split(',');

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
        else if (uFilter.StartsWith("BOOKLIST IN"))
        {
            firstParen = filter.IndexOf('(') + 1;
            lastParen = filter.LastIndexOf(')');
            lenList = lastParen - firstParen;
            string Booklists = filter.Substring(firstParen, lenList);

            string[] arBooklists = Booklists.Split(',');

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
        else if (uFilter.StartsWith("BOOKLIST NOT IN"))
        {
            firstParen = filter.IndexOf('(') + 1;
            lastParen = filter.LastIndexOf(')');
            lenList = lastParen - firstParen;
            string Booklists = filter.Substring(firstParen, lenList);

            string[] arBooklists = Booklists.Split(',');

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
        else if (uFilter.StartsWith("GENRE INTERSECT"))
        {
            firstParen = filter.IndexOf('(') + 1;
            lastParen = filter.LastIndexOf(')');
            lenList = lastParen - firstParen;
            string Genres = filter.Substring(firstParen, lenList);

            string[] arGenres = Genres.Split(',');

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
        else if (uFilter.StartsWith("GENRE IN"))
        {
            firstParen = filter.IndexOf('(') + 1;
            lastParen = filter.LastIndexOf(')');
            lenList = lastParen - firstParen;
            string Genres = filter.Substring(firstParen, lenList);

            string[] arGenres = Genres.Split(',');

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
        else if (uFilter.StartsWith("GENRE NOT IN"))
        {
            firstParen = filter.IndexOf('(') + 1;
            lastParen = filter.LastIndexOf(')');
            lenList = lastParen - firstParen;
            string Genres = filter.Substring(firstParen, lenList);

            string[] arGenres = Genres.Split(',');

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

    public async Task<IActionResult> OnPostExport()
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

            return File(Export.ExportExcel(books, _context, User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                "BookList.xlsx");
        }

    }

    public async Task<IActionResult> OnPostSearch()
    {
        return await OnGetAsync();
    }

    public async Task<IActionResult> OnPostFilter()
    {
        var filter = _context.Birlconfigs
            .Where(c => c.Configcategory.Equals("FILTER") &&
            c.OwnerId.Equals(ConfigOwner) &&
            c.ConfigKey.Equals("BOOKS"))
            .FirstOrDefault();

        filter.ConfigValue = SelectedFilter;

        await _context.SaveChangesAsync();

        return await OnGetAsync();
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

        var qryFilters = from f in _context.Filters
                         where f.OwnerId.Equals(ConfigOwner)
                         orderby f.FilterId
                         select f.Description;

        Filters = new SelectList(await qryFilters.ToListAsync());

        //Locate the currently active filter

        var qryFilter = from f in _context.Birlconfigs
                        where f.Configcategory.Equals("FILTER") && f.ConfigKey.Equals("BOOKS")
                        && f.OwnerId.Equals(ConfigOwner)
                        select f.ConfigValue;

        //And set it as selected
        SelectedFilter = qryFilter.FirstOrDefault();

        //Handle filtering

        //If we have some text in the search box...
        if (!string.IsNullOrEmpty(Search))
        {
            //Booklist = string.Empty; //Search overrides Booklist filter.  Set to empty to remove the Rank column display.

            StringBuilder sbFilter = new();

            char[] separators = new char[] { '|', ';' };
            string[] arFilters = Search.Split(separators);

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

                sbFilter.Append($"lower(title) like '%{searchBuilder.ToString().Trim().ToLower()}%' or lower(authorname) like '%{searchBuilder.ToString().Trim().ToLower()}%'");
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
            FilterDescription = $"Title or Author like: {Search}";

        }
        else if (AuthorID != 0) //Default routing parameter value
        {
            //Verify that this author id is still in the AUTHORS table

            if (_context.Authors.Any(a => a.AuthorId.Equals(AuthorID) && a.OwnerId.Equals(OwnerId)))
            {
                Filter = $"BOOKID IN ( select a.bookid from booksauthorslink a where a.authorid = {AuthorID} and a.OwnerId = '{OwnerId}') and OwnerId = '{OwnerId}'";

                PageTitle = $"Author: {_context.Authors.First(a => a.AuthorId.Equals(AuthorID) && a.OwnerId.Equals(OwnerId)).AuthorName}";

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

            var theGenre = _context.Genres.FirstOrDefault(g => g.GenreId.Equals(Genreid) && g.OwnerId.Equals(OwnerId));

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

            if (_context.Lists.Any(l => l.ListId.Equals(Listid) && l.OwnerId.Equals(OwnerId)))
            {
                Filter = $"BOOKID IN (select l.bookid from bookslistslink l where l.listid = {Listid} and l.OwnerId = '{OwnerId}') and ownerid='{OwnerId}'";

                var theList = _context.Lists.FirstOrDefault(l => l.ListId.Equals(Listid) && l.OwnerId.Equals(OwnerId));

                if (theList != null)
                {
                    PageTitle = $"Booklist: {theList.ListName}";
                    FilterDescription = $"Booklist: {theList.Description}";
                }
            }
            else
            {
                ReportError($"Booklist with Listid {Listid} was not found.");
                PageTitle = "ERROR";
                return Page();
            }
        }
        else //No filter parameter passed.  Look up the default from the config table
        {
            FilterDescription = "";

            Filter filter;
            if ((filter = GetDefaultFilter()) != null)
            {
                Filter = FilterEnhance(filter.Query);
            }

            if (!DataOwner.Equals("All"))
            {
                if (!string.IsNullOrEmpty(Filter))
                {
                    Filter += $" and OwnerId = '{OwnerId}'";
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
                case ColSort.Rank_Asc_Sort:
                case ColSort.Rank_Desc_Sort:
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

        //Fetch the data

        string ErrorDetails = string.Empty;

        try
        {
            books = BIRLBooksView.GetBooks(Filter, Sort, _context, out ErrorDetails);

            if (!Listid.Equals(0))
            {
                //Get the listid
                var thelist = _context.Lists.Where(l => l.OwnerId.Equals(ConfigOwner) && l.ListId.Equals(Listid)).FirstOrDefault();
                //Fetch the rank for each book on this booklist, and put it into the Book record.
                var qryListsJoin = from b in books
                                   from l in _context.BooksListsLinks.Where(x => x.BookId == b.Bookid &&
                                   x.OwnerId == b.Ownerid &&
                                   x.ListId == thelist.ListId).DefaultIfEmpty()
                                   select new { b, l };

                foreach (var j in qryListsJoin)
                {
                    //Put in zero if rank is null, so the CompareTo will work for in-memory sorting.
                    j.b.Rank = j.l?.Rank == null ? 0 : (int)j.l.Rank;
                }

                if (!string.IsNullOrEmpty(sortOrder)) //Column header clicked
                {
                    switch (sortOrder) //If it was the Rank column header...
                    {
                        case ColSort.Rank_Asc_Sort:
                            books = books.OrderBy(r => r.Rank).ThenBy(a => a.AuthorsConcat).ThenBy(t => t.Title).ToList();
                            break;
                        case ColSort.Rank_Desc_Sort:
                            books = books.OrderByDescending(r => r.Rank).ThenBy(a => a.AuthorsConcat).ThenBy(t => t.Title).ToList();
                            break;
                        default: //Other column sorting handled earlier
                            break;
                    }
                }
            }
        }
        catch (DbException db)
        {
            ReportError(db.Message, ErrorDetails);
            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.StackTrace);
            return Page();
        }

        NumBooks = books.Count;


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
}

