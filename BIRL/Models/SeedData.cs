using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace BIRL.Models
{
    public static class SeedData
    {
        const string TemplateOwner = "TEMPLATE";
        const string SortCat = "SORT";
        const string Asc = "ASC";
        const string Desc = "DESC";
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            using var context = new BIRLContext(serviceProvider.GetRequiredService<DbContextOptions<BIRLContext>>());

            //If template records are already present, abort.
            if (context.Birlconfig.Any(c => c.OwnerId.Equals("TEMPLATE")))
            {
                return;
            }

            #region BIRLConfig
            context.Birlconfig.AddRange(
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
                    ConfigValue = "AUTHOR, TITLE, FIRSTPUBLISHED",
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
                    ConfigValue = "TITLE, AUTHOR",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "TITLE",
                    ConfigValue = "TITLE desc, AUTHOR",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "AUTHOR",
                    ConfigValue = "AUTHOR, TITLE, FIRSTPUBLISHED",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "AUTHOR",
                    ConfigValue = "AUTHOR desc, TITLE, FIRSTPUBLISHED",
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
                    ConfigValue = "FIRSTPUBLISHED desc, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PUBLISHED",
                    ConfigValue = "FIRSTPUBLISHED, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "HARDCOVER",
                    ConfigValue = "HARDCOVER desc, PAPERBACK desc, KINDLE desc, NOOK DESC, AUTHOR, ACQUIRED",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "HARDCOVER",
                    ConfigValue = "HARDCOVER, PAPERBACK, KINDLE, NOOK, AUTHOR, ACQUIRED",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PAPERBACK",
                    ConfigValue = "PAPERBACK desc, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "PAPERBACK",
                    ConfigValue = "PAPERBACK, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "KINDLE",
                    ConfigValue = "KINDLE desc, ACQUIRED, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "KINDLE",
                    ConfigValue = "KINDLE, ACQUIRED, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "NOOK",
                    ConfigValue = "NOOK desc, ACQUIRED, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "NOOK",
                    ConfigValue = "NOOK, ACQUIRED, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "ACQUIRED",
                    ConfigValue = "ACQUIRED, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "ACQUIRED",
                    ConfigValue = "ACQUIRED desc, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "READ",
                    ConfigValue = "READ, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Asc
                },
                new Birlconfig
                {
                    Configcategory = SortCat,
                    ConfigKey = "READ",
                    ConfigValue = "READ desc, AUTHOR, TITLE",
                    OwnerId = TemplateOwner,
                    Sortdir = Desc
                }
              );
            #endregion

            #region Lists
            context.Lists.AddRange(
                new Lists
                {
                    Name = "ABRL",
                    Description = "Amazon's 100 Books to Read in a Lifetime",
                    ListUrl = @"https://www.listchallenges.com/print-list/7423",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "B4UDIE",
                    Description = "1001 Books to Read Before You Die",
                    ListUrl = @"http://www.goodreads.com/shelf/show/1001-books-to-read-before-you-die",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "BAN",
                    Description = "BN Published",
                    ListUrl = null,
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "BBC",
                    Description = "British Broadcasting Company The Big Read",
                    ListUrl = @"http://www.bbc.com/culture/tags/books",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "BGB",
                    Description = "Book of Great Books",
                    ListUrl = @"http://www.goodreads.com/book/show/1010658.The_Book_of_Great_Books",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "BMM",
                    Description = "BookMarks Magazine",
                    ListUrl = @"http://www.bookmarksmagazine.com",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "BN",
                    Description = "Barnes & Noble Essential Reading",
                    ListUrl = @"http://www.goodreads.com/list/show/9055.Barnes_and_Noble_Library_of_Essential_Reading_Series",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "BOTC",
                    Description = "The Books of the Century: 1900-1999",
                    ListUrl = @"https://www.ocf.berkeley.edu/~immer/booksall",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "BTCTW",
                    Description = "Books that Changed the World",
                    ListUrl = @"https://www.listchallenges.com/50-books-that-changed-the-world",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "ELP",
                    Description = "Everyman's Library Published (EML copy)",
                    ListUrl = @"http://www.randomhouse.com/knopf/classics/",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "EML",
                    Description = "Everyman's Library",
                    ListUrl = @"http://www.randomhouse.com/knopf/classics/",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "HC",
                    Description = "Harvard Classics",
                    ListUrl = @"https://en.wikipedia.org/wiki/Harvard_Classics",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "HPB",
                    Description = "Half Price Books",
                    ListUrl = @"https://www.hpb.com/home",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "LJMI",
                    Description = "Library Journal's Most Influential Fiction of the 20th Century",
                    ListUrl = @"https://www.sldirectory.com/libsf/booksf/hundredbest.html",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "LOA",
                    Description = "Library of America",
                    ListUrl = @"https://loa.org/books",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "LOF",
                    Description = "Lifetime of Fiction",
                    ListUrl = null,
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "MBP",
                    Description = "Man Booker Prize",
                    ListUrl = @"http://themanbookerprize.com/",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "MLB",
                    Description = "Modern Library Board's List",
                    ListUrl = @"http://www.modernlibrary.com/top-100/100-best-novels/",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "MLBNiE",
                    Description = "Modern Library: The 200 Best Novels in English Since 1950",
                    ListUrl = null,
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "MLNB",
                    Description = "Modern Library NonFiction Board's List",
                    ListUrl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Board%27s+List",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "MLNR",
                    Description = "Modern Library NonFiction Reader's List",
                    ListUrl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Reader%27s+List",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "MLP",
                    Description = "Modern Library Published",
                    ListUrl = null,
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "MLR",
                    Description = "Modern Library Readers' List",
                    ListUrl = @"http://www.goodreads.com/list/show/9366.Modern_Library_100_Best_Novels_The_Readers_List",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "NBA",
                    Description = "National Book Award",
                    ListUrl = @"http://www.nationalbook.org/",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "NM",
                    Description = "Newbery Medal",
                    ListUrl = @"http://www.ala.org/alsc/awardsgrants/bookmedia/newberymedal/newberywinners/medalwinners",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "NP",
                    Description = "Nobel Prize",
                    ListUrl = @"https://www.goodreads.com/shelf/show/nobel-prize",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "NPR",
                    Description = "NPR Favorites",
                    ListUrl = null,
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "NRBN",
                    Description = "National Review's The 100 Best Non-Fiction Books of the Century",
                    ListUrl = @"https://www.nationalreview.com/1999/05/non-fiction-100/",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "NYT",
                    Description = "New York Times Notable Books",
                    ListUrl = @"https://www.nytimes.com/interactive/2019/books/notable-books.html",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "OBCL",
                    Description = "Oprah's Book Club List",
                    ListUrl = @"https://static.oprah.com/images/o2/201608/201608-obc-complete-list-01a.pdf",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "OLCB",
                    Description = "100 Life-Changing Books",
                    ListUrl = @"https://thegreatestbooks.org/lists/142",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "ONETH",
                    Description = "1000 Novels Everyone Must Read",
                    ListUrl = @"https://www.theguardian.com/books/2009/jan/23/bestbooks-fiction",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "PP",
                    Description = "Pulitzer Prize",
                    ListUrl = @"http://www.pulitzer.org/prize-winners-categories",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "RPH",
                    Description = "Radcliff Publishing House List",
                    ListUrl = @"http://www.modernlibrary.com/top-100/radcliffes-rival-100-best-novels-list/",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "TG",
                    Description = "The Guardian (Best novels in English)",
                    ListUrl = @"http://www.goodreads.com/list/tag/guardian",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "TGAR",
                    Description = "The Great American Read",
                    ListUrl = @"http://www.pbs.org/the-great-american-read/home/",
                    OwnerId = TemplateOwner
                },
                new Lists
                {
                    Name = "WOB",
                    Description = "Waterstone's 100 Books",
                    ListUrl = @"https://www.bookadvice.co/waterstones-books-of-the-century.html",
                    OwnerId = TemplateOwner
                }
                );
            #endregion

            #region Genres
            context.Genres.AddRange(
                new Genres
                {
                    Genre = "Anthology",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Anthropology",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Art History",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Autobiography",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Biography",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Biology",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Business",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Children's Fiction",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Classic",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Comedy",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Cooking",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Crime",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Culture",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Drama",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Economics",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Education",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Environment",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Essays",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Fable",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Fairy Tale",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Fantasy",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Fiction",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Finance",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Folklore",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Geography",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Health",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "History",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Horror",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Humor",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Legal",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Letters",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Literature",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Mathematics",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Memoir",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Mystery",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Mythology",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Nonfiction",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Novella",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Philosophy",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Physics",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Poetry",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Political Science",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Politics",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Psychology",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Recreation",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Reference",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Religion",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Romance",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Satire",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Science",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Science Fiction",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Self Help",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Short Story",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Social Science",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Sociology",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Spiritual",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Sports",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Technology",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Theology",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Thriller",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Tragedy",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Travel",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Western",
                    OwnerId = TemplateOwner
                },
                new Genres
                {
                    Genre = "Young Adult",
                    OwnerId = TemplateOwner
                }
                );
            #endregion

            await context.SaveChangesAsync();
        }
    }
}
