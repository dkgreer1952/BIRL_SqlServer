namespace BIRL.Areas.Identity.Pages
{
    public static class SeedUserData
    {
        public static async Task Initialize(BIRLContext context, string user)
        {
            #region Configuration
            context.FilterGroups.Add(new FilterGroups
            {
                GroupId = 1,
                SortOrder = 1,
                GroupName = "Default",
                OwnerId = user
            });

            context.Options.AddRange(new
            Options
            {
                ConfigCategory = "FILTER",
                ConfigKey = "BOOKS",
                OwnerId = user
            },
            new Options
            {
                ConfigCategory = "OPTION",
                ConfigKey = "BookCover",
                ConfigValue = "X",
                OwnerId = user
            },
            new Options
            {
                ConfigCategory = "OPTION",
                ConfigKey = "DESCPOPUP",
                ConfigValue = "X",
                OwnerId = user
            },
            new Options
            {
                ConfigCategory = "OPTION",
                ConfigKey = "QUERYPOPUP",
                ConfigValue = "X",
                OwnerId = user
            }
            );
            #endregion

            #region Sorting
            if (!context.Sort.Any(c => c.OwnerId.Equals(user)))
            {

                context.Sort.AddRange(
                    new Sort
                    {
                        SortCol = "DEFAULT",
                        AscOrder = "AUTHORNAME, TITLE, FIRSTPUBLISHED",
                        DescOrder = "N/A",
                        ColOrder = 1,
                        OwnerId = user
                    },
                    new Sort
                    {
                        SortCol = "BOOKID",
                        AscOrder = "BOOKID",
                        DescOrder = "BOOKID desc",
                        ColOrder = 2,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "TITLE",
                        AscOrder = "TITLE, AUTHORNAME",
                        DescOrder = "TITLE desc, AUTHORNAME",
                        ColOrder = 3,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "AUTHOR",
                        AscOrder = "AUTHORNAME, TITLE, FIRSTPUBLISHED",
                        DescOrder = "AUTHORNAME desc, TITLE, FIRSTPUBLISHED",
                        ColOrder = 4,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "GENRE",
                        AscOrder = "GENRE, TITLE",
                        DescOrder = "GENRE desc, TITLE",
                        ColOrder = 5,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "PUBLISHED",
                        AscOrder = "FIRSTPUBLISHED desc, AUTHORNAME, TITLE",
                        DescOrder = "FIRSTPUBLISHED, AUTHORNAME, TITLE",
                        ColOrder = 6,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "LISTS",
                        AscOrder = "NUMLISTS, AUTHORNAME, TITLE",
                        DescOrder = "NUMLISTS desc, AUTHORNAME, TITLE",
                        ColOrder = 7,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "HARDCOVER",
                        AscOrder = "HARDCOVER desc, PAPERBACK desc, KINDLE desc, NOOK DESC, AUTHORNAME, ACQUIRED",
                        DescOrder = "HARDCOVER, PAPERBACK, KINDLE, NOOK, AUTHORNAME, ACQUIRED",
                        ColOrder = 8,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "PAPERBACK",
                        AscOrder = "PAPERBACK desc, AUTHORNAME, TITLE",
                        DescOrder = "PAPERBACK, AUTHORNAME, TITLE",
                        ColOrder = 9,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "KINDLE",
                        AscOrder = "KINDLE desc, ACQUIRED, AUTHORNAME, TITLE",
                        DescOrder = "KINDLE, ACQUIRED, AUTHORNAME, TITLE",
                        ColOrder = 10,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "NOOK",
                        AscOrder = "NOOK desc, ACQUIRED, AUTHORNAME, TITLE",
                        DescOrder = "NOOK, ACQUIRED, AUTHORNAME, TITLE",
                        ColOrder = 11,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "ACQUIRED",
                        AscOrder = "ACQUIRED, AUTHORNAME, TITLE",
                        DescOrder = "ACQUIRED desc, AUTHORNAME, TITLE",
                        ColOrder = 12,
                        OwnerId = user,
                    },
                    new Sort
                    {
                        SortCol = "READ",
                        AscOrder = "READ, TITLE",
                        DescOrder = "READ desc, AUTHORNAME, TITLE",
                        ColOrder = 13,
                        OwnerId = user,
                    }
                  );
            }
            #endregion

            #region Lists
            if (!context.Lists.Any(l => l.OwnerId.Equals(user)))
            {
                int ListId = 1;

                context.Lists.AddRange(
                new List
                {
                    ListId = ListId++,
                    ListName = "ABRL",
                    Description = "Amazon's 100 Books to Read in a Lifetime",
                    ListUrl = @"https://www.listchallenges.com/print-list/7423",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "B4UDIE",
                    Description = "1001 Books to Read Before You Die",
                    ListUrl = @"http://www.goodreads.com/shelf/show/1001-books-to-read-before-you-die",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "BAN",
                    Description = "BN Published",
                    ListUrl = null,
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "BBC",
                    Description = "British Broadcasting Company The Big Read",
                    ListUrl = @"http://www.bbc.com/culture/tags/books",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "BGB",
                    Description = "Book of Great Books",
                    ListUrl = @"http://www.goodreads.com/book/show/1010658.The_Book_of_Great_Books",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "BMM",
                    Description = "BookMarks Magazine",
                    ListUrl = @"http://www.bookmarksmagazine.com",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "BN",
                    Description = "Barnes & Noble Essential Reading",
                    ListUrl = @"http://www.goodreads.com/list/show/9055.Barnes_and_Noble_Library_of_Essential_Reading_Series",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "BOTC",
                    Description = "The Books of the Century: 1900-1999",
                    ListUrl = @"https://www.ocf.berkeley.edu/~immer/booksall",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "BTCTW",
                    Description = "Books that Changed the World",
                    ListUrl = @"https://www.listchallenges.com/50-books-that-changed-the-world",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "ELP",
                    Description = "Everyman's Library Published (EML copy)",
                    ListUrl = @"http://www.randomhouse.com/knopf/classics/",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "EML",
                    Description = "Everyman's Library",
                    ListUrl = @"http://www.randomhouse.com/knopf/classics/",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "HC",
                    Description = "Harvard Classics",
                    ListUrl = @"https://en.wikipedia.org/wiki/Harvard_Classics",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "HPB",
                    Description = "Half Price Books",
                    ListUrl = @"https://www.hpb.com/home",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "LJMI",
                    Description = "Library Journal's Most Influential Fiction of the 20th Century",
                    ListUrl = @"https://www.sldirectory.com/libsf/booksf/hundredbest.html",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "LOA",
                    Description = "Library of America",
                    ListUrl = @"https://loa.org/books",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "LOF",
                    Description = "Lifetime of Fiction",
                    ListUrl = null,
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "MBP",
                    Description = "Man Booker Prize",
                    ListUrl = @"http://themanbookerprize.com/",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "MLB",
                    Description = "Modern Library Board's List",
                    ListUrl = @"http://www.modernlibrary.com/top-100/100-best-novels/",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "MLBNiE",
                    Description = "Modern Library: The 200 Best Novels in English Since 1950",
                    ListUrl = null,
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "MLNB",
                    Description = "Modern Library NonFiction Board's List",
                    ListUrl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Board%27s+List",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "MLNR",
                    Description = "Modern Library NonFiction Reader's List",
                    ListUrl = @"https://www.librarything.com/bookaward/The+Modern+Library%27s+100+Best+Nonfiction%3A+The+Reader%27s+List",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "MLP",
                    Description = "Modern Library Published",
                    ListUrl = null,
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "MLR",
                    Description = "Modern Library Readers' List",
                    ListUrl = @"http://www.goodreads.com/list/show/9366.Modern_Library_100_Best_Novels_The_Readers_List",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "NBA",
                    Description = "National Book Award",
                    ListUrl = @"http://www.nationalbook.org/",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "NM",
                    Description = "Newbery Medal",
                    ListUrl = @"http://www.ala.org/alsc/awardsgrants/bookmedia/newberymedal/newberywinners/medalwinners",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "NP",
                    Description = "Nobel Prize",
                    ListUrl = @"https://www.goodreads.com/shelf/show/nobel-prize",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "NPR",
                    Description = "NPR Favorites",
                    ListUrl = null,
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "NRBN",
                    Description = "National Review's The 100 Best Non-Fiction Books of the Century",
                    ListUrl = @"https://www.nationalreview.com/1999/05/non-fiction-100/",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "NYT",
                    Description = "New York Times Notable Books",
                    ListUrl = @"https://www.nytimes.com/interactive/2019/books/notable-books.html",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "OBCL",
                    Description = "Oprah's Book Club List",
                    ListUrl = @"https://static.oprah.com/images/o2/201608/201608-obc-complete-list-01a.pdf",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "OLCB",
                    Description = "100 Life-Changing Books",
                    ListUrl = @"https://thegreatestbooks.org/lists/142",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "ONETH",
                    Description = "1000 Novels Everyone Must Read",
                    ListUrl = @"https://www.theguardian.com/books/2009/jan/23/bestbooks-fiction",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "PP",
                    Description = "Pulitzer Prize",
                    ListUrl = @"http://www.pulitzer.org/prize-winners-categories",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "RPH",
                    Description = "Radcliff Publishing House List",
                    ListUrl = @"http://www.modernlibrary.com/top-100/radcliffes-rival-100-best-novels-list/",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "TG",
                    Description = "The Guardian (Best novels in English)",
                    ListUrl = @"http://www.goodreads.com/list/tag/guardian",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "TGAR",
                    Description = "The Great American Read",
                    ListUrl = @"http://www.pbs.org/the-great-american-read/home/",
                    OwnerId = user
                },
                new List
                {
                    ListId = ListId++,
                    ListName = "WOB",
                    Description = "Waterstone's 100 Books",
                    ListUrl = @"https://www.bookadvice.co/waterstones-books-of-the-century.html",
                    OwnerId = user
                }
                );
            }
            #endregion

            #region Genres
            if (!context.Genres.Any(g => g.OwnerId.Equals(user)))
            {
                int GenreId = 1;
                context.Genres.AddRange(
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Anthology",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Anthropology",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Art History",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Autobiography",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Biography",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Biology",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Business",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Children's Fiction",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Classic",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Comedy",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Cooking",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Crime",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Culture",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Drama",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Economics",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Education",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Environment",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Essays",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Fable",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Fairy Tale",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Fantasy",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Fiction",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Finance",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Folklore",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Geography",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Health",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "History",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Horror",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Humor",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Legal",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Letters",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Literature",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Mathematics",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Memoir",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Mystery",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Mythology",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Nonfiction",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Novella",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Philosophy",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Physics",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Poetry",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Political Science",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Politics",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Psychology",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Recreation",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Reference",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Religion",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Romance",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Satire",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Science",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Science Fiction",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Self Help",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Short Story",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Social Science",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Sociology",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Spiritual",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Sports",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Technology",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Theology",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Thriller",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Tragedy",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Travel",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Western",
                    OwnerId = user
                },
                new Genre
                {
                    GenreId = GenreId++,
                    GenreName = "Young Adult",
                    OwnerId = user
                }
                );
            }
            #endregion

            await context.SaveChangesAsync();
        }
    }
}
