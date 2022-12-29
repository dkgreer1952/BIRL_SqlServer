global using System.Linq;

namespace BIRL.Models;

public static class SeedData
{
    const string TemplateOwner = "TEMPLATE";
    const string SortCat = "SORT";
    const string Asc = "ASC";
    const string Desc = "DESC";
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var context = new BIRLContext(serviceProvider.GetRequiredService<DbContextOptions<BIRLContext>>());

        #region BIRLConfig
        //If no template records are present, populate.
        if (!context.Birlconfigs.Any(c => c.OwnerId.Equals("TEMPLATE")))
        {

            context.Birlconfigs.AddRange(
                new Birlconfig
                {
                    Configcategory = "OPTION",
                    ConfigKey = "TOOLTIPS",
                    ConfigValue = "X",
                    OwnerId = TemplateOwner,
                    Sortdir = "NA"
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "DEFAULT",
                    ConfigValue = "AUTHORNAME, TITLE, FIRSTPUBLISHED",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "DEFAULT",
                    ConfigValue = string.Empty,
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "BOOKID",
                    ConfigValue = "BOOKID",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "BOOKID",
                    ConfigValue = "BOOKID desc",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "TITLE",
                    ConfigValue = "TITLE, AUTHORNAME",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "TITLE",
                    ConfigValue = "TITLE desc, AUTHORNAME",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "AUTHOR",
                    ConfigValue = "AUTHORNAME, TITLE, FIRSTPUBLISHED",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "AUTHOR",
                    ConfigValue = "AUTHORNAME desc, TITLE, FIRSTPUBLISHED",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "GENRE",
                    ConfigValue = "GENRE, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "GENRE",
                    ConfigValue = "GENRE desc, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PUBLISHED",
                    ConfigValue = "FIRSTPUBLISHED desc, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PUBLISHED",
                    ConfigValue = "FIRSTPUBLISHED, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "LISTS",
                    ConfigValue = "NUMLISTS, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "LISTS",
                    ConfigValue = "NUMLISTS desc, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "HARDCOVER",
                    ConfigValue = "HARDCOVER desc, PAPERBACK desc, KINDLE desc, NOOK DESC, AUTHORNAME, ACQUIRED",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "HARDCOVER",
                    ConfigValue = "HARDCOVER, PAPERBACK, KINDLE, NOOK, AUTHORNAME, ACQUIRED",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PAPERBACK",
                    ConfigValue = "PAPERBACK desc, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PAPERBACK",
                    ConfigValue = "PAPERBACK, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "KINDLE",
                    ConfigValue = "KINDLE desc, ACQUIRED, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "KINDLE",
                    ConfigValue = "KINDLE, ACQUIRED, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "NOOK",
                    ConfigValue = "NOOK desc, ACQUIRED, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "NOOK",
                    ConfigValue = "NOOK, ACQUIRED, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "ACQUIRED",
                    ConfigValue = "ACQUIRED, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "ACQUIRED",
                    ConfigValue = "ACQUIRED desc, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "READ",
                    ConfigValue = "[READ], TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "READ",
                    ConfigValue = "[READ] desc, AUTHORNAME, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                }
              );
        }
        #endregion

        #region Lists
        //If no template records are present, populate.
        if (!context.Lists.Any(l => l.OwnerId.Equals("TEMPLATE")))
        {
            context.Lists.AddRange(
            new List
            {
                ListName = "ABRL",
                Description = "Amazon's 100 Books to Read in a Lifetime",
                ListUrl = @"https://www.listchallenges.com/print-list/7423",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "B4UDIE",
                Description = "1001 Books to Read Before You Die",
                ListUrl = @"http://www.goodreads.com/shelf/show/1001-books-to-read-before-you-die",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "BAN",
                Description = "BN Published",
                ListUrl = null,
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "BBC",
                Description = "British Broadcasting Company The Big Read",
                ListUrl = @"http://www.bbc.com/culture/tags/books",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "BGB",
                Description = "Book of Great Books",
                ListUrl = @"http://www.goodreads.com/book/show/1010658.The_Book_of_Great_Books",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "BMM",
                Description = "BookMarks Magazine",
                ListUrl = @"http://www.bookmarksmagazine.com",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "BN",
                Description = "Barnes & Noble Essential Reading",
                ListUrl = @"http://www.goodreads.com/list/show/9055.Barnes_and_Noble_Library_of_Essential_Reading_Series",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "BOTC",
                Description = "The Books of the Century: 1900-1999",
                ListUrl = @"https://www.ocf.berkeley.edu/~immer/booksall",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "BTCTW",
                Description = "Books that Changed the World",
                ListUrl = @"https://www.listchallenges.com/50-books-that-changed-the-world",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "ELP",
                Description = "Everyman's Library Published (EML copy)",
                ListUrl = @"http://www.randomhouse.com/knopf/classics/",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "EML",
                Description = "Everyman's Library",
                ListUrl = @"http://www.randomhouse.com/knopf/classics/",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "HC",
                Description = "Harvard Classics",
                ListUrl = @"https://en.wikipedia.org/wiki/Harvard_Classics",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "HPB",
                Description = "Half Price Books",
                ListUrl = @"https://www.hpb.com/home",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "LJMI",
                Description = "Library Journal's Most Influential Fiction of the 20th Century",
                ListUrl = @"https://www.sldirectory.com/libsf/booksf/hundredbest.html",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "LOA",
                Description = "Library of America",
                ListUrl = @"https://loa.org/books",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "LOF",
                Description = "Lifetime of Fiction",
                ListUrl = null,
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "MBP",
                Description = "Man Booker Prize",
                ListUrl = @"http://themanbookerprize.com/",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "MLB",
                Description = "Modern Library Board's List",
                ListUrl = @"http://www.modernlibrary.com/top-100/100-best-novels/",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "MLBNiE",
                Description = "Modern Library: The 200 Best Novels in English Since 1950",
                ListUrl = null,
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "MLNB",
                Description = "Modern Library NonFiction Board's List",
                ListUrl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Board%27s+List",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "MLNR",
                Description = "Modern Library NonFiction Reader's List",
                ListUrl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Reader%27s+List",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "MLP",
                Description = "Modern Library Published",
                ListUrl = null,
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "MLR",
                Description = "Modern Library Readers' List",
                ListUrl = @"http://www.goodreads.com/list/show/9366.Modern_Library_100_Best_Novels_The_Readers_List",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "NBA",
                Description = "National Book Award",
                ListUrl = @"http://www.nationalbook.org/",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "NM",
                Description = "Newbery Medal",
                ListUrl = @"http://www.ala.org/alsc/awardsgrants/bookmedia/newberymedal/newberywinners/medalwinners",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "NP",
                Description = "Nobel Prize",
                ListUrl = @"https://www.goodreads.com/shelf/show/nobel-prize",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "NPR",
                Description = "NPR Favorites",
                ListUrl = null,
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "NRBN",
                Description = "National Review's The 100 Best Non-Fiction Books of the Century",
                ListUrl = @"https://www.nationalreview.com/1999/05/non-fiction-100/",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "NYT",
                Description = "New York Times Notable Books",
                ListUrl = @"https://www.nytimes.com/interactive/2019/books/notable-books.html",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "OBCL",
                Description = "Oprah's Book Club List",
                ListUrl = @"https://static.oprah.com/images/o2/201608/201608-obc-complete-list-01a.pdf",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "OLCB",
                Description = "100 Life-Changing Books",
                ListUrl = @"https://thegreatestbooks.org/lists/142",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "ONETH",
                Description = "1000 Novels Everyone Must Read",
                ListUrl = @"https://www.theguardian.com/books/2009/jan/23/bestbooks-fiction",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "PP",
                Description = "Pulitzer Prize",
                ListUrl = @"http://www.pulitzer.org/prize-winners-categories",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "RPH",
                Description = "Radcliff Publishing House List",
                ListUrl = @"http://www.modernlibrary.com/top-100/radcliffes-rival-100-best-novels-list/",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "TG",
                Description = "The Guardian (Best novels in English)",
                ListUrl = @"http://www.goodreads.com/list/tag/guardian",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "TGAR",
                Description = "The Great American Read",
                ListUrl = @"http://www.pbs.org/the-great-american-read/home/",
                OwnerId = TemplateOwner
            },
            new List
            {
                ListName = "WOB",
                Description = "Waterstone's 100 Books",
                ListUrl = @"https://www.bookadvice.co/waterstones-books-of-the-century.html",
                OwnerId = TemplateOwner
            }
            );
        }
        #endregion

        #region Genres
        //If no template records are present, populate.
        if (!context.Genres.Any(g => g.OwnerId.Equals("TEMPLATE")))
        {
            context.Genres.AddRange(
            new Genre
            {
                GenreName = "Anthology",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Anthropology",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Art History",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Autobiography",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Biography",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Biology",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Business",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Children's Fiction",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Classic",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Comedy",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Cooking",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Crime",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Culture",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Drama",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Economics",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Education",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Environment",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Essays",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Fable",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Fairy Tale",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Fantasy",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Fiction",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Finance",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Folklore",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Geography",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Health",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "History",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Horror",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Humor",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Legal",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Letters",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Literature",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Mathematics",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Memoir",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Mystery",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Mythology",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Nonfiction",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Novella",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Philosophy",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Physics",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Poetry",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Political Science",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Politics",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Psychology",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Recreation",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Reference",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Religion",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Romance",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Satire",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Science",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Science Fiction",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Self Help",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Short Story",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Social Science",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Sociology",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Spiritual",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Sports",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Technology",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Theology",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Thriller",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Tragedy",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Travel",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Western",
                OwnerId = TemplateOwner
            },
            new Genre
            {
                GenreName = "Young Adult",
                OwnerId = TemplateOwner
            }
            );
        }
        #endregion

        await context.SaveChangesAsync();
    }
}
