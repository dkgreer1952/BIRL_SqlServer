USE [BIRL]
GO
/****** Object:  Table [dbo].[Authors]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Authors](
	[AuthorId] [int] NOT NULL,
	[AuthorName] [nvarchar](255) NOT NULL,
	[Born] [varchar](25) NULL,
	[Died] [varchar](25) NULL,
	[Description] [ntext] NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[Moddate] [datetime] NULL,
 CONSTRAINT [PK_Authors] PRIMARY KEY CLUSTERED 
(
	[AuthorId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UK_Authors] UNIQUE NONCLUSTERED 
(
	[OwnerId] ASC,
	[AuthorName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BooksAuthorsLink]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BooksAuthorsLink](
	[BookId] [int] NOT NULL,
	[AuthorId] [int] NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
 CONSTRAINT [PK_BooksAuthorsLink] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[AuthorId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Books]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Books](
	[BookId] [int] NOT NULL,
	[Title] [nvarchar](255) NOT NULL,
	[Edition] [varchar](20) NULL,
	[FirstPublished] [varchar](20) NULL,
	[Published] [varchar](20) NULL,
	[Hardcover] [char](1) NULL,
	[Paperback] [char](1) NULL,
	[Kindle] [char](1) NULL,
	[Nook] [char](1) NULL,
	[Acquired] [date] NULL,
	[Read] [date] NULL,
	[ISBN] [varchar](30) NULL,
	[Comments] [nvarchar](1000) NULL,
	[Description] [ntext] NULL,
	[Thumbnail_URL] [varchar](1024) NULL,
	[Preview_URL] [varchar](1024) NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[ModDate] [datetime] NULL,
 CONSTRAINT [PK_Books] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  View [dbo].[BIRL_Books_By_Author]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_Books_By_Author]
AS
SELECT        dbo.Authors.AuthorId, dbo.Authors.AuthorName, COUNT(dbo.Books.BookId) AS NumBooks, COUNT(dbo.Books.Acquired) AS NumAcquired, COUNT(dbo.Books.[Read]) AS NumRead, dbo.Authors.OwnerId
FROM            dbo.Books INNER JOIN
                         dbo.BooksAuthorsLink ON dbo.Books.BookId = dbo.BooksAuthorsLink.BookId AND dbo.Books.OwnerId = dbo.BooksAuthorsLink.OwnerId RIGHT OUTER JOIN
                         dbo.Authors ON dbo.BooksAuthorsLink.AuthorId = dbo.Authors.AuthorId AND dbo.BooksAuthorsLink.OwnerId = dbo.Authors.OwnerId
GROUP BY dbo.Authors.AuthorId, dbo.Authors.AuthorName, dbo.Authors.OwnerId
GO
/****** Object:  View [dbo].[BookIdAuthor]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BookIdAuthor]
AS
SELECT        TOP (100) PERCENT books.BookId, string_agg(authors.AuthorName, '; ') AS AuthorName, authors.OwnerId
FROM            dbo.Authors AS authors INNER JOIN
                         dbo.BooksAuthorsLink AS link ON authors.AuthorId = link.AuthorId AND authors.OwnerId = link.OwnerId RIGHT OUTER JOIN
                         dbo.Books AS books ON link.OwnerId = books.OwnerId AND link.BookId = books.BookId
GROUP BY books.BookId, authors.OwnerId
GO
/****** Object:  Table [dbo].[BooksListsLink]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BooksListsLink](
	[BookId] [int] NOT NULL,
	[ListId] [int] NOT NULL,
	[Rank] [int] NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[Moddate] [datetime] NULL,
 CONSTRAINT [PK_BooksListsLink] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[ListId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[BookIdLists]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BookIdLists]
AS
SELECT        dbo.Books.BookId, COUNT(dbo.BooksListsLink.ListId) AS NumLists, dbo.Books.OwnerId
FROM            dbo.Books LEFT OUTER JOIN
                         dbo.BooksListsLink ON dbo.Books.OwnerId = dbo.BooksListsLink.OwnerId AND dbo.Books.BookId = dbo.BooksListsLink.BookId
GROUP BY dbo.Books.BookId, dbo.Books.OwnerId
GO
/****** Object:  View [dbo].[BIRL_Books]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_Books]
AS
SELECT        TOP (100) PERCENT dbo.Books.BookId, dbo.Books.Title, dbo.BookIdAuthor.AuthorName, dbo.Books.Edition, dbo.Books.FirstPublished, dbo.Books.Published, dbo.Books.Hardcover, dbo.Books.Paperback, dbo.Books.Kindle, 
                         dbo.Books.Nook, dbo.Books.Acquired, dbo.Books.[Read], dbo.Books.ISBN, dbo.Books.CreateDate, dbo.Books.ModDate, dbo.Books.OwnerId, dbo.BookIdLists.NumLists
FROM            dbo.Books LEFT OUTER JOIN
                         dbo.BookIdAuthor ON dbo.Books.OwnerId = dbo.BookIdAuthor.OwnerId AND dbo.Books.BookId = dbo.BookIdAuthor.BookId LEFT OUTER JOIN
                         dbo.BookIdLists ON dbo.Books.BookId = dbo.BookIdLists.BookId AND dbo.Books.OwnerId = dbo.BookIdLists.OwnerId
GO
/****** Object:  Table [dbo].[Genres]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Genres](
	[GenreId] [int] NOT NULL,
	[GenreName] [varchar](35) NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[Moddate] [datetime] NULL,
 CONSTRAINT [PK_Genres] PRIMARY KEY CLUSTERED 
(
	[GenreId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BooksGenreLink]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BooksGenreLink](
	[BookId] [int] NOT NULL,
	[GenreId] [int] NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
 CONSTRAINT [PK_BooksGenreLink] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[GenreId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[BookIdGenre]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BookIdGenre]
AS
SELECT        dbo.Books.BookId, string_agg(dbo.Genres.GenreName, '; ') AS Genre, dbo.Books.OwnerId
FROM            dbo.Genres INNER JOIN
                         dbo.BooksGenreLink ON dbo.Genres.GenreId = dbo.BooksGenreLink.GenreId AND dbo.Genres.OwnerId = dbo.BooksGenreLink.OwnerId RIGHT OUTER JOIN
                         dbo.Books ON dbo.BooksGenreLink.OwnerId = dbo.Books.OwnerId AND dbo.BooksGenreLink.BookId = dbo.Books.BookId
GROUP BY dbo.Books.BookId, dbo.Books.OwnerId
GO
/****** Object:  View [dbo].[BIRL_TitlesAndAuthors]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_TitlesAndAuthors]
AS
SELECT        TOP (100) PERCENT book.BookId, book.Title, dbo.BookIdGenre.Genre, dbo.BookIdAuthor.AuthorName, book.[Read], book.Edition, book.Hardcover, book.Paperback, book.Kindle, book.Nook, book.Acquired, book.FirstPublished, 
                         book.Published, book.ISBN, book.Comments, book.Description, book.Thumbnail_URL, book.Preview_URL, book.CreateDate, book.ModDate, book.OwnerId, dbo.BookIdLists.NumLists,
                             (SELECT        DATEDIFF(DAY, book.Moddate, GETDATE()) AS Expr1) AS Age
FROM            dbo.BookIdLists RIGHT OUTER JOIN
                         dbo.Books AS book ON dbo.BookIdLists.BookId = book.BookId AND dbo.BookIdLists.OwnerId = book.OwnerId LEFT OUTER JOIN
                         dbo.BookIdAuthor ON book.BookId = dbo.BookIdAuthor.BookId AND book.OwnerId = dbo.BookIdAuthor.OwnerId LEFT OUTER JOIN
                         dbo.BookIdGenre ON book.BookId = dbo.BookIdGenre.BookId AND book.OwnerId = dbo.BookIdGenre.OwnerId
GO
/****** Object:  Table [dbo].[Activity_Log]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Activity_Log](
	[Id] [int] NOT NULL,
	[Log_Date] [datetime] NULL,
	[Entry] [varchar](2048) NULL,
	[Status] [varchar](2048) NULL,
	[Moddate] [datetime] NULL,
 CONSTRAINT [PK_Activity_Log] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Err_Log]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Err_Log](
	[ID] [int] NOT NULL,
	[Message] [varchar](2048) NOT NULL,
	[Err_Details] [varchar](2048) NULL,
	[Err_Date] [datetime] NULL,
 CONSTRAINT [PK_Err_Log] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FilterGroups]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FilterGroups](
	[GroupId] [int] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[GroupName] [varchar](50) NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[ModDate] [datetime] NULL,
 CONSTRAINT [PK_FilterGroups] PRIMARY KEY CLUSTERED 
(
	[GroupId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Filters]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Filters](
	[FilterId] [int] NOT NULL,
	[GroupId] [int] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[Description] [varchar](50) NOT NULL,
	[Query] [varchar](max) NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[ModDate] [datetime] NULL,
 CONSTRAINT [PK_Filters] PRIMARY KEY CLUSTERED 
(
	[FilterId] ASC,
	[GroupId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FiltersRecycle]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FiltersRecycle](
	[Description] [varchar](50) NOT NULL,
	[Query] [varchar](max) NOT NULL,
	[OwnerId] [nvarchar](max) NOT NULL,
	[CreateDate] [datetime] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Lists]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Lists](
	[ListId] [int] NOT NULL,
	[ListName] [varchar](10) NOT NULL,
	[Description] [varchar](255) NULL,
	[ListURL] [varchar](255) NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[Moddate] [datetime] NULL,
	[Status] [varchar](25) NULL,
 CONSTRAINT [PK_Lists] PRIMARY KEY CLUSTERED 
(
	[ListId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Options]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Options](
	[ConfigCategory] [varchar](25) NOT NULL,
	[ConfigKey] [varchar](25) NOT NULL,
	[ConfigValue] [varchar](2048) NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[ModDate] [datetime] NULL,
 CONSTRAINT [PK_Options] PRIMARY KEY CLUSTERED 
(
	[ConfigCategory] ASC,
	[ConfigKey] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Sort]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sort](
	[SortCol] [varchar](25) NOT NULL,
	[Asc_Order] [varchar](2048) NOT NULL,
	[Desc_Order] [varchar](2048) NOT NULL,
	[ColOrder] [int] NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[ModDate] [datetime] NULL,
 CONSTRAINT [PK_Sort] PRIMARY KEY CLUSTERED 
(
	[SortCol] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [idx_Title]    Script Date: 1/2/2024 5:14:32 AM ******/
CREATE NONCLUSTERED INDEX [idx_Title] ON [dbo].[Books]
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[BooksAuthorsLink]  WITH NOCHECK ADD  CONSTRAINT [FK_AuthorBook] FOREIGN KEY([BookId], [OwnerId])
REFERENCES [dbo].[Books] ([BookId], [OwnerId])
ON DELETE CASCADE
NOT FOR REPLICATION 
GO
ALTER TABLE [dbo].[BooksAuthorsLink] CHECK CONSTRAINT [FK_AuthorBook]
GO
ALTER TABLE [dbo].[BooksAuthorsLink]  WITH NOCHECK ADD  CONSTRAINT [FK_BookAuthor] FOREIGN KEY([AuthorId], [OwnerId])
REFERENCES [dbo].[Authors] ([AuthorId], [OwnerId])
ON DELETE CASCADE
NOT FOR REPLICATION 
GO
ALTER TABLE [dbo].[BooksAuthorsLink] CHECK CONSTRAINT [FK_BookAuthor]
GO
ALTER TABLE [dbo].[BooksGenreLink]  WITH NOCHECK ADD  CONSTRAINT [FK_Book_Genre] FOREIGN KEY([GenreId], [OwnerId])
REFERENCES [dbo].[Genres] ([GenreId], [OwnerId])
ON DELETE CASCADE
NOT FOR REPLICATION 
GO
ALTER TABLE [dbo].[BooksGenreLink] CHECK CONSTRAINT [FK_Book_Genre]
GO
ALTER TABLE [dbo].[BooksGenreLink]  WITH NOCHECK ADD  CONSTRAINT [FK_Genre_Book] FOREIGN KEY([BookId], [OwnerId])
REFERENCES [dbo].[Books] ([BookId], [OwnerId])
ON DELETE CASCADE
NOT FOR REPLICATION 
GO
ALTER TABLE [dbo].[BooksGenreLink] CHECK CONSTRAINT [FK_Genre_Book]
GO
ALTER TABLE [dbo].[BooksListsLink]  WITH NOCHECK ADD  CONSTRAINT [FK_Book_List] FOREIGN KEY([ListId], [OwnerId])
REFERENCES [dbo].[Lists] ([ListId], [OwnerId])
ON DELETE CASCADE
NOT FOR REPLICATION 
GO
ALTER TABLE [dbo].[BooksListsLink] CHECK CONSTRAINT [FK_Book_List]
GO
ALTER TABLE [dbo].[BooksListsLink]  WITH NOCHECK ADD  CONSTRAINT [FK_List_Book] FOREIGN KEY([BookId], [OwnerId])
REFERENCES [dbo].[Books] ([BookId], [OwnerId])
ON DELETE CASCADE
NOT FOR REPLICATION 
GO
ALTER TABLE [dbo].[BooksListsLink] CHECK CONSTRAINT [FK_List_Book]
GO
ALTER TABLE [dbo].[Filters]  WITH CHECK ADD  CONSTRAINT [FK_Filters_FilterGroups] FOREIGN KEY([GroupId], [OwnerId])
REFERENCES [dbo].[FilterGroups] ([GroupId], [OwnerId])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Filters] CHECK CONSTRAINT [FK_Filters_FilterGroups]
GO
/****** Object:  Trigger [dbo].[TrgInsertLog]    Script Date: 1/2/2024 5:14:32 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO






-- =============================================
-- Author:		Keith Greer
-- Create date: 03/06/2022
-- Description:	Insert Log operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertLog] 
   ON  [dbo].[Activity_Log] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @Id int;
	declare @Log_date datetime;
	declare @Entry varchar(2048);
	declare @Status varchar(2048);

	DECLARE the_Entry CURSOR FOR
	SELECT
	Id,
	Log_Date,
	Entry,
	Status
	from inserted;

	Open the_Entry;

	FETCH NEXT FROM the_Entry INTO
	@Id,
	@Log_Date,
	@Entry,
	@Status;

	select @Id = ISNULL((select max(Id)+1 from Activity_Log), 1);

	WHILE @@FETCH_STATUS=0
	BEGIN
	select @Log_Date = ISNULL(@Log_Date, GETDATE());

	insert into Activity_Log (Id, Log_Date, Entry, Status)
	select @Id, @Log_date, @Entry, @Status

	set @Id += 1;

	FETCH NEXT FROM the_Entry INTO
	@Id,
	@Log_Date,
	@Entry,
	@Status
	END
	CLOSE the_Entry
	DEALLOCATE the_entry

END
GO
ALTER TABLE [dbo].[Activity_Log] ENABLE TRIGGER [TrgInsertLog]
GO
/****** Object:  Trigger [dbo].[TrgUpdateLog]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO






-- =============================================
-- Author:		Keith Greer
-- Create date: 03/06/2022
-- Description:	Edit Log operations
-- =============================================
CREATE TRIGGER [dbo].[TrgUpdateLog] 
   ON  [dbo].[Activity_Log] 
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @Id int;
	declare @Log_Date datetime;
	declare @Entry varchar(2048);
	declare @Status varchar(2048);
	declare @Moddate datetime;

	DECLARE the_Entry CURSOR FOR
	SELECT
	Id,
	Log_Date,
	Entry,
	Status,
	Moddate
	from inserted;

	Open the_Entry;

	FETCH NEXT FROM the_Entry INTO
	@Id,
	@Log_Date,
	@Entry,
	@Status,
	@Moddate

	WHILE @@FETCH_STATUS=0
	BEGIN

	update Activity_Log
	set
	Log_Date = @Log_Date,
	Entry = @Entry,
	Status = @Status,
	Moddate = GETDATE()
	where Id = @Id


	FETCH NEXT FROM the_Entry INTO
	@Id,
	@Log_Date,
	@Entry,
	@Status,
	@Moddate;
	END
	CLOSE the_Entry
	DEALLOCATE the_entry


END
GO
ALTER TABLE [dbo].[Activity_Log] ENABLE TRIGGER [TrgUpdateLog]
GO
/****** Object:  Trigger [dbo].[TrgEditAuthor]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Keith Greer
-- Create date: 09/09/2020
-- Description:	Edit Author operations
-- =============================================
CREATE TRIGGER [dbo].[TrgEditAuthor] 
   ON  [dbo].[Authors] 
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @AuthorId int;
	declare @AuthorName nvarchar(255);
	declare @Born varchar(25);
	declare @Died varchar(25);
	declare @Description nvarchar(max);
	declare @OwnerId nvarchar(256);

	DECLARE the_Author CURSOR FOR
	SELECT
	AuthorId,
	trim(replace(replace(AuthorName, '’', ''''), '‘', '''')),
	Born,
	Died,
	Description,
	Upper(OwnerId)
	from inserted

	Open the_Author;

	FETCH NEXT FROM the_Author INTO
	@AuthorId,
	@AuthorName,
	@Born,
	@Died,
	@Description,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update Authors
	set
	AuthorName = @AuthorName,
	Born = @Born,
	Died = @Died,
	Description = @Description,
	Moddate = GETDATE()
	where AuthorId = @AuthorId and OwnerId = @OwnerId


	FETCH NEXT FROM the_Author INTO
	@AuthorId,
	@AuthorName,
	@Born,
	@Died,
	@Description,
	@OwnerId;
	END
	CLOSE the_Author
	DEALLOCATE the_author


END
GO
ALTER TABLE [dbo].[Authors] ENABLE TRIGGER [TrgEditAuthor]
GO
/****** Object:  Trigger [dbo].[TrgInsertAuthor]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Keith Greer
-- Create date: 09/09/2020
-- Description:	Insert Author operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertAuthor] 
   ON  [dbo].[Authors] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @AuthorId int;
	declare @AuthorName nvarchar(255);
	declare @Born varchar(25);
	declare @Died varchar(25);
	declare @Description nvarchar(max);
	declare @OwnerId nvarchar(256);

	DECLARE the_Author CURSOR FOR
	SELECT
	trim(replace(replace(AuthorName, '’', ''''), '‘', '''')),
	Born,
	Died,
	Description,
	Upper(OwnerId)
	from inserted

	Open the_Author;

	FETCH NEXT FROM the_Author INTO
	@AuthorName,
	@Born,
	@Died,
	@Description,
	@OwnerId;

	select @AuthorId = ISNULL((select max(AuthorId)+1 from Authors where OwnerId = @OwnerId), 1);

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into Authors (AuthorId, AuthorName, Born, Died, Description, OwnerId, CreateDate, Moddate)
	select @AuthorId, @AuthorName, @Born, @Died, @Description, @OwnerId, GETDATE(), GETDATE()

	set @AuthorId += 1;

	FETCH NEXT FROM the_Author INTO
	@AuthorName,
	@Born,
	@Died,
	@Description,
	@OwnerId;
	END
	CLOSE the_Author
	DEALLOCATE the_author

END
GO
ALTER TABLE [dbo].[Authors] ENABLE TRIGGER [TrgInsertAuthor]
GO
/****** Object:  Trigger [dbo].[TrgEditBook]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




-- =============================================
-- Author:		Keith Greer
-- Create date: 09/09/2020
-- Description:	Update Book operations
-- =============================================
CREATE       TRIGGER [dbo].[TrgEditBook]
   ON  [dbo].[Books]
   INSTEAD OF UPDATE
AS 
BEGIN

	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @BookId int;
	declare @OwnerId nvarchar(256);
	declare @Title nvarchar(255);
	declare @Edition varchar(20);
	declare @FirstPublished varchar(20);
	declare @Published varchar(20);
	declare @Hardcover char(1);
	declare @Paperback char(1);
	declare @Kindle char(1);
	declare @Nook char(1);
	declare @Acquired date;
	declare @Read date;
	declare @ISBN varchar(30);
	declare @Comments nvarchar(1000);
	declare @Description nvarchar(max);
	declare @Thumbnail_URL varchar(1024);
	declare @Preview_URL varchar(1024);

	DECLARE the_Book CURSOR FOR
	SELECT
	BookId,
	trim(replace(replace(Title, '’', ''''), '‘', '''')),
	Edition,
	FirstPublished,
	Published,
	Hardcover,
	Paperback,
	Kindle,
	Nook,
	Acquired,
	[Read],
	ISBN,
	Comments,
	Description,
	Thumbnail_URL,
	Preview_URL,
	Upper(OwnerId)
	from inserted

	Open the_Book;

	FETCH NEXT FROM the_Book INTO
	@BookId,
	@Title,
	@Edition,
	@FirstPublished,
	@Published,
	@Hardcover,
	@Paperback,
	@Kindle,
	@Nook,
	@Acquired,
	@Read,
	@ISBN,
	@Comments,
	@Description,
	@Thumbnail_URL,
	@Preview_URL,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update Books
	set
	Title = @Title,
	Edition = @Edition,
	FirstPublished = @FirstPublished,
	Published = @Published,
	Hardcover = @Hardcover,
	Paperback = @Paperback,
	Kindle = @Kindle,
	Nook = @Nook,
	Acquired = @Acquired,
	[Read] = @Read,
	ISBN = @ISBN,
	Comments = @Comments,
	Description = @Description,
	Thumbnail_URL = @Thumbnail_URL,
	Preview_URL = @Preview_URL,
	Moddate = GETDATE()
	where BookId = @BookId and OwnerId = @OwnerId;

	FETCH NEXT FROM the_Book INTO
	@BookId,
	@Title,
	@Edition,
	@FirstPublished,
	@Published,
	@Hardcover,
	@Paperback,
	@Kindle,
	@Nook,
	@Acquired,
	@Read,
	@ISBN,
	@Comments,
	@Description,
	@Thumbnail_URL,
	@Preview_URL,
	@OwnerId;

	END
	CLOSE the_Book
	DEALLOCATE the_Book

END
GO
ALTER TABLE [dbo].[Books] ENABLE TRIGGER [TrgEditBook]
GO
/****** Object:  Trigger [dbo].[TrgInsertBook]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



-- =============================================
-- Author:		Keith Greer
-- Create date: 09/09/2020
-- Description:	Insert Book operations
-- =============================================
CREATE     TRIGGER [dbo].[TrgInsertBook]
   ON  [dbo].[Books] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @id int;
	declare @OwnerId nvarchar(256);
	declare @Title nvarchar(255);
	declare @Edition varchar(20);
	declare @FirstPublished varchar(20);
	declare @Published varchar(20);
	declare @Hardcover char(1);
	declare @Paperback char(1);
	declare @Kindle char(1);
	declare @Nook char(1);
	declare @Acquired date;
	declare @Read date;
	declare @ISBN varchar(30);
	declare @Comments nvarchar(1000);
	declare @Description nvarchar(max);
	declare @Thumbnail_URL varchar(1024);
	declare @Preview_URL varchar(1024);

	DECLARE the_Book CURSOR FOR
	SELECT
	trim(replace(replace(Title, '’', ''''), '‘', '''')),
	Edition,
	FirstPublished,
	Published,
	Hardcover,
	Paperback,
	Kindle,
	Nook,
	Acquired,
	[Read],
	ISBN,
	Comments,
	Description,
	Thumbnail_URL,
	Preview_URL,
	Upper(OwnerId)
	from inserted

	Open the_Book;

	FETCH NEXT FROM the_Book INTO
	@Title,
	@Edition,
	@FirstPublished,
	@Published,
	@Hardcover,
	@Paperback,
	@Kindle,
	@Nook,
	@Acquired,
	@Read,
	@ISBN,
	@Comments,
	@Description,
	@Thumbnail_URL,
	@Preview_URL,
	@OwnerId;

	select @id = ISNULL((select max(BookId) + 1 from Books where OwnerId = @OwnerId), 1);

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into Books 
	(
		BookId, Title, Edition, FirstPublished, Published, Hardcover, Paperback, Kindle, Nook, 
		Acquired, [Read], ISBN, Comments, Description, Thumbnail_URL, Preview_URL, OwnerId, CreateDate, Moddate
	)
	select
	@id, @Title, @Edition, @FirstPublished, @Published, @Hardcover, @Paperback, @Kindle, @Nook,
	@Acquired, @Read, @ISBN, @Comments, @Description, @Thumbnail_URL, @Preview_URL, @OwnerId, GETDATE(), GETDATE()

	set @id += 1;

	FETCH NEXT FROM the_Book INTO
	@Title,
	@Edition,
	@FirstPublished,
	@Published,
	@Hardcover,
	@Paperback,
	@Kindle,
	@Nook,
	@Acquired,
	@Read,
	@ISBN,
	@Comments,
	@Description,
	@Thumbnail_URL,
	@Preview_URL,
	@OwnerId;

	END
	CLOSE the_Book
	DEALLOCATE the_Book

END
GO
ALTER TABLE [dbo].[Books] ENABLE TRIGGER [TrgInsertBook]
GO
/****** Object:  Trigger [dbo].[TrgBooksAuthorsLink]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Keith Greer
-- Create date: 09/09/2020
-- Description:	Linking table operations
-- =============================================
CREATE TRIGGER [dbo].[TrgBooksAuthorsLink] 
   ON  [dbo].[BooksAuthorsLink] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    insert into BooksAuthorsLink
	select
	i.BookId,
	i.AuthorId,
	Upper(i.OwnerId),
	GETDATE()
	from inserted i

END
GO
ALTER TABLE [dbo].[BooksAuthorsLink] ENABLE TRIGGER [TrgBooksAuthorsLink]
GO
/****** Object:  Trigger [dbo].[TrgBooksGenreLink]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Keith Greer
-- Create date: 09/09/2020
-- Description:	Linking table operations
-- =============================================
CREATE TRIGGER [dbo].[TrgBooksGenreLink] 
   ON  [dbo].[BooksGenreLink] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    insert into BooksGenreLink
	select
	i.BookId,
	i.GenreId,
	Upper(i.OwnerId),
	GETDATE()
	from inserted i

END
GO
ALTER TABLE [dbo].[BooksGenreLink] ENABLE TRIGGER [TrgBooksGenreLink]
GO
/****** Object:  Trigger [dbo].[TrgInsertBooksListsLink]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Keith Greer
-- Create date: 09/09/2020
-- Description:	Linking table operations
-- =============================================
CREATE   TRIGGER [dbo].[TrgInsertBooksListsLink] 
   ON  [dbo].[BooksListsLink] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    insert into BooksListsLink
	select
	i.BookId,
	i.ListId,
	IIF(i.Rank=0, null, i.Rank),
	Upper(i.OwnerId),
	GETDATE(),
	GETDATE()
	from inserted i

END
GO
ALTER TABLE [dbo].[BooksListsLink] ENABLE TRIGGER [TrgInsertBooksListsLink]
GO
/****** Object:  Trigger [dbo].[TrgUpdateBooksListsLink]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Keith Greer
-- Create date: 09/09/2020
-- Description:	Linking table operations
-- =============================================
CREATE   TRIGGER [dbo].[TrgUpdateBooksListsLink] 
   ON  [dbo].[BooksListsLink] 
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	DECLARE @BookId int;
	DECLARE @ListId int;
	DECLARE @Rank int;
	DECLARE @OwnerId nvarchar(256);

	DECLARE the_ListLink CURSOR FOR
	SELECT
	BookId,
	ListId,
	Rank,
	Upper(OwnerId)
	from inserted

	Open the_ListLink;

	FETCH NEXT FROM the_ListLink INTO @BookId, @ListId, @Rank, @OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN
		update BooksListsLink
		set
		Rank = IIF(@Rank=0, null, @Rank),
		Moddate = GETDATE()
		where BookId=@BookId and ListId=@ListId and OwnerId=@OwnerId
	FETCH NEXT FROM the_ListLink INTO @BookId, @ListId, @Rank, @OwnerId;
	END
	CLOSE the_ListLink
	DEALLOCATE the_ListLink

END
GO
ALTER TABLE [dbo].[BooksListsLink] ENABLE TRIGGER [TrgUpdateBooksListsLink]
GO
/****** Object:  Trigger [dbo].[TrgInsertErrLog]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Keith Greer
-- Create date: 05/24/2022
-- Description:	Insert Log operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertErrLog] 
   ON  [dbo].[Err_Log] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @Id int;
	declare @Message nvarchar(2048);
	declare @Err_Details varchar(2048);
	declare @Err_Date datetime;

	DECLARE the_Log CURSOR FOR
	SELECT
	Id,
	Message,
	Err_Details,
	Err_date
	from inserted

	Open the_Log;

	FETCH NEXT FROM the_Log INTO
	@Id,
	@Message,
	@Err_Details,
	@Err_Date;

	select @Id = ISNULL((select max(Id)+1 from Err_Log), 1);

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into Err_log (Id, Message, Err_Details, Err_Date)
	select @Id, @Message, @Err_Details, GETDATE()

	set @Id += 1;

	FETCH NEXT FROM the_Log INTO
	@Id,
	@Message,
	@Err_Details,
	@Err_Date;
	END
	CLOSE the_Log
	DEALLOCATE the_Log

END
GO
ALTER TABLE [dbo].[Err_Log] ENABLE TRIGGER [TrgInsertErrLog]
GO
/****** Object:  Trigger [dbo].[TrgEditFilterGroup]    Script Date: 1/2/2024 5:14:33 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Keith Greer
-- Create date: 02/11/2023
-- Description:	Edit FilterGroup operations
-- =============================================
CREATE TRIGGER [dbo].[TrgEditFilterGroup] 
   ON  [dbo].[FilterGroups]
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @GroupId int;
	declare @SortOrder int;
	declare @GroupName varchar(50);
	declare @OwnerId nvarchar(256);

	DECLARE the_Group CURSOR FOR
	SELECT
	GroupId,
	SortOrder,
	trim(GroupName),
	Upper(OwnerId)
	from inserted

	Open the_Groupr;

	FETCH NEXT FROM the_Group INTO
	@GroupId,
	@SortOrder,
	@GroupName,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update FilterGroups
	set
	SortOrder = @SortOrder,
	GroupName = @GroupName,
	Moddate = GETDATE()
	where GroupId = @GroupId and OwnerId = @OwnerId


	FETCH NEXT FROM the_Group INTO
	@GroupId,
	@SortOrder,
	@GroupName,
	@OwnerId;
	END
	CLOSE the_Group
	DEALLOCATE the_Group


END
GO
ALTER TABLE [dbo].[FilterGroups] ENABLE TRIGGER [TrgEditFilterGroup]
GO
/****** Object:  Trigger [dbo].[TrgInsertFilterGroup]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Keith Greer
-- Create date: 02/11/2023
-- Description:	Insert FilterGroup operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertFilterGroup] 
   ON  [dbo].[FilterGroups] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @GroupId int;
	declare @SortOrder int;
	declare @GroupName varchar(50);
	declare @OwnerId nvarchar(256);

	DECLARE the_Group CURSOR FOR
	SELECT
	SortOrder,
	trim(GroupName),
	Upper(OwnerId)
	from inserted

	Open the_Group;

	FETCH NEXT FROM the_Group INTO
	@SortOrder,
	@GroupName,
	@OwnerId;

	select @GroupId = ISNULL((select max(GroupId)+1 from FilterGroups where OwnerId = @OwnerId), 1);

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into FilterGroups(GroupId, SortOrder, GroupName, OwnerId, CreateDate, Moddate)
	select @GroupId, @SortOrder, @GroupName, @OwnerId, GETDATE(), GETDATE()

	set @GroupId += 1;

	FETCH NEXT FROM the_Group INTO
	@SortOrder,
	@GroupName,
	@OwnerId;
	END
	CLOSE the_Group
	DEALLOCATE the_Group

END
GO
ALTER TABLE [dbo].[FilterGroups] ENABLE TRIGGER [TrgInsertFilterGroup]
GO
/****** Object:  Trigger [dbo].[TrgDeleteFilter]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Description:	Delete Filter operations
-- =============================================
CREATE TRIGGER [dbo].[TrgDeleteFilter] 
   ON  [dbo].[Filters]
   FOR DELETE
AS 
BEGIN
insert into dbo.FiltersRecycle (Description, Query, OwnerId, CreateDate)
select Description, Query, OwnerId, GETDATE() from deleted
END
GO
ALTER TABLE [dbo].[Filters] ENABLE TRIGGER [TrgDeleteFilter]
GO
/****** Object:  Trigger [dbo].[TrgEditFilter]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



-- =============================================
-- Author:		Keith Greer
-- Create date: 02/11/2023
-- Description:	Edit Filter operations
-- =============================================
CREATE TRIGGER [dbo].[TrgEditFilter] 
   ON  [dbo].[Filters]
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @FilterId int;
	declare @GroupId int;
	declare @SortOrder int;
	declare @Description varchar(50);
	declare @Query varchar(max);
	declare @OwnerId nvarchar(256);

	DECLARE the_Filter CURSOR FOR
	SELECT
	FilterId,
	GroupId,
	SortOrder,
	trim(Description),
	trim(Query),
	Upper(OwnerId)
	from inserted

	Open the_Filter;

	FETCH NEXT FROM the_Filter INTO
	@FilterId,
	@GroupId,
	@SortOrder,
	@Description,
	@Query,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update Filters
	set
	SortOrder = @SortOrder,
	Description = @Description,
	Query = @Query,
	Moddate = GETDATE()
	where FilterId = @FilterId and GroupId = @GroupId and OwnerId = @OwnerId


	FETCH NEXT FROM the_Filter INTO
	@FilterId,
	@GroupId,
	@SortOrder,
	@Description,
	@Query,
	@OwnerId;
	END
	CLOSE the_Filter
	DEALLOCATE the_Filter


END
GO
ALTER TABLE [dbo].[Filters] ENABLE TRIGGER [TrgEditFilter]
GO
/****** Object:  Trigger [dbo].[TrgInsertFilter]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Keith Greer
-- Create date: 02/11/2023
-- Description:	Insert Filter operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertFilter] 
   ON  [dbo].[Filters] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @FilterId int;
	declare @GroupId int;
	declare @SortOrder int;
	declare @Description varchar(50);
	declare @Query varchar(max);
	declare @OwnerId nvarchar(256);

	DECLARE the_Filter CURSOR FOR
	SELECT
	GroupId,
	SortOrder,
	trim(Description),
	trim(Query),
	Upper(OwnerId)
	from inserted

	Open the_Filter;

	FETCH NEXT FROM the_Filter INTO
	@GroupId,
	@SortOrder,
	@Description,
	@Query,
	@OwnerId;


	WHILE @@FETCH_STATUS=0
	BEGIN

	select @FilterId = ISNULL((select max(FilterId)+1 from Filters where OwnerId = @OwnerId and GroupId = @GroupId), 1);

	insert into Filters(FilterId, GroupId, SortOrder, Description, Query, OwnerId, CreateDate, Moddate)
	select @FilterId, @GroupId, @SortOrder, @Description, @Query, @OwnerId, GETDATE(), GETDATE()

	FETCH NEXT FROM the_Filter INTO
	@GroupId,
	@SortOrder,
	@Description,
	@Query,
	@OwnerId;
	END
	CLOSE the_Filter
	DEALLOCATE the_Filter

END
GO
ALTER TABLE [dbo].[Filters] ENABLE TRIGGER [TrgInsertFilter]
GO
/****** Object:  Trigger [dbo].[TrgEditGenre]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TRIGGER [dbo].[TrgEditGenre] 
   ON  [dbo].[Genres]
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @GenreId int;
	declare @GenreName nvarchar(35);
	declare @OwnerId nvarchar(256);

	DECLARE the_Genre CURSOR FOR
	SELECT
	GenreId,
	trim(replace(replace(GenreName, '’', ''''), '‘', '''')),
	Upper(OwnerId)
	from inserted

	Open the_Genre;

	FETCH NEXT FROM the_Genre INTO
	@GenreId,
	@GenreName,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update Genres
	set
	GenreName = @GenreName,
	Moddate = GETDATE()
	where GenreId = @GenreId and OwnerId = @OwnerId


	FETCH NEXT FROM the_Genre INTO
	@GenreId,
	@GenreName,
	@OwnerId;
	END
	CLOSE the_Genre
	DEALLOCATE the_Genre
END
GO
ALTER TABLE [dbo].[Genres] ENABLE TRIGGER [TrgEditGenre]
GO
/****** Object:  Trigger [dbo].[TrgInsertGenre]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Keith Greer
-- Create date: 09/09/2020
-- Description:	Insert Genre operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertGenre] 
   ON  [dbo].[Genres] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @GenreId int;
	declare @GenreName varchar(35);
	declare @OwnerId nvarchar(256);

	DECLARE the_Genre CURSOR FOR
	SELECT
	trim(replace(replace(GenreName, '’', ''''), '‘', '''')),
	Upper(OwnerId)
	from inserted

	Open the_Genre;

	FETCH NEXT FROM the_Genre INTO
	@GenreName,
	@OwnerId;


	select @GenreId = ISNULL((select max(GenreId)+1 from Genres where OwnerId = @OwnerId), 1);

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into Genres (GenreId, GenreName, OwnerId, CreateDate, Moddate)
	select @GenreId, @GenreName, @OwnerId, GETDATE(), GETDATE()

	set @GenreId += 1;

	FETCH NEXT FROM the_Genre INTO
	@GenreName,
	@OwnerId;
	END
	CLOSE the_Genre
	DEALLOCATE the_Genre


END
GO
ALTER TABLE [dbo].[Genres] ENABLE TRIGGER [TrgInsertGenre]
GO
/****** Object:  Trigger [dbo].[TrgEditList]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Keith Greer
-- Create date: 02/25/2022
-- Description:	List Update Operations
-- =============================================
CREATE TRIGGER [dbo].[TrgEditList]
   ON  [dbo].[Lists]
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @ListId int;
	declare @ListName nvarchar(10);
	declare @Description varchar(255);
	declare @ListURL varchar(255);
	declare @OwnerId nvarchar(256);
	declare @Status varchar(25);

	DECLARE the_List CURSOR FOR
	SELECT
	ListId,
	trim(replace(replace(ListName, '’', ''''), '‘', '''')),
	Description,
	ListURL,
	Upper(OwnerId),
	Status
	from inserted

	Open the_List;

	FETCH NEXT FROM the_List INTO
	@ListId,
	@ListName,
	@Description,
	@ListURL,
	@OwnerId,
	@Status;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update Lists
	set
	ListName = @ListName,
	Description = @Description,
	ListURL = @ListURL,
	Status = @Status,
	Moddate = GETDATE()
	where ListId = @ListId and OwnerId = @OwnerId


	FETCH NEXT FROM the_List INTO
	@ListId,
	@ListName,
	@Description,
	@ListURL,
	@OwnerId,
	@Status;
	END
	CLOSE the_List
	DEALLOCATE the_List
END
GO
ALTER TABLE [dbo].[Lists] ENABLE TRIGGER [TrgEditList]
GO
/****** Object:  Trigger [dbo].[TrgInsertList]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Keith Greer
-- Create date: 02/25/2022
-- Description:	Insert List operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertList] 
   ON  [dbo].[Lists]
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @ListId int;
	declare @ListName varchar(10);
	declare @Description varchar(255);
	declare @ListURL varchar(255);
	declare @OwnerId nvarchar(256);
	declare @Status varchar(25);

	DECLARE the_List CURSOR FOR
	SELECT
	trim(replace(replace(ListName, '’', ''''), '‘', '''')),
	Description,
	ListURL,
	Upper(OwnerId),
	Status
	from inserted

	Open the_List;

	FETCH NEXT FROM the_List INTO
	@ListName,
	@Description,
	@ListURL,
	@OwnerId,
	@Status;

	WHILE @@FETCH_STATUS=0
	BEGIN

	select @ListId = ISNULL((select max(ListId)+1 from Lists where OwnerId = @OwnerId), 1);

	insert into Lists (ListId, ListName, Description, ListURL, OwnerId, CreateDate, Moddate, Status)
	select @ListId, @ListName, @Description, @ListURL, @OwnerId, GETDATE(), GETDATE(), @Status

	FETCH NEXT FROM the_List INTO
	@ListName,
	@Description,
	@ListURL,
	@OwnerId,
	@Status;
	END
	CLOSE the_List
	DEALLOCATE the_List

END
GO
ALTER TABLE [dbo].[Lists] ENABLE TRIGGER [TrgInsertList]
GO
/****** Object:  Trigger [dbo].[TrgEditOption]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE TRIGGER [dbo].[TrgEditOption] 
   ON  [dbo].[Options]
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @ConfigCategory varchar(25);
	declare @ConfigKey varchar(25);
	declare @ConfigValue varchar(2048);
	declare @OwnerId nvarchar(256);

	DECLARE the_Option CURSOR FOR
	SELECT
	ConfigCategory,
	ConfigKey,
	ConfigValue,
	Upper(OwnerId)
	from inserted

	Open the_Option;

	FETCH NEXT FROM the_Option INTO
	@ConfigCategory,
	@ConfigKey,
	@ConfigValue,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update Options
	set
	ConfigValue = @ConfigValue,
	Moddate = GETDATE()
	where ConfigCategory = @ConfigCategory and ConfigKey = @ConfigKey and OwnerId = @OwnerId


	FETCH NEXT FROM the_Option INTO
	@ConfigCategory,
	@ConfigKey,
	@ConfigValue,
	@OwnerId;
	END
	CLOSE the_Option
	DEALLOCATE the_Option
END
GO
ALTER TABLE [dbo].[Options] ENABLE TRIGGER [TrgEditOption]
GO
/****** Object:  Trigger [dbo].[TrgInsertOption]    Script Date: 1/2/2024 5:14:34 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- Author:		Keith Greer
-- Create date: 03/15/2023
-- Description:	Insert Option operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertOption] 
   ON  [dbo].[Options]
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @ConfigCategory varchar(25);
	declare @ConfigKey varchar(25);
	declare @ConfigValue varchar(2048);
	declare @OwnerId nvarchar(256);

	DECLARE the_Option CURSOR FOR
	SELECT
	ConfigCategory,
	ConfigKey,
	ConfigValue,
	Upper(OwnerId)
	from inserted

	Open the_Option;

	FETCH NEXT FROM the_Option INTO
	@ConfigCategory,
	@ConfigKey,
	@ConfigValue,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into Options (ConfigCategory, ConfigKey, ConfigValue, OwnerId, CreateDate, Moddate)
	select @ConfigCategory, @ConfigKey, @ConfigValue, @OwnerId, GETDATE(), GETDATE()

	FETCH NEXT FROM the_Option INTO
	@ConfigCategory,
	@ConfigKey,
	@ConfigValue,
	@OwnerId;
	END
	CLOSE the_Option
	DEALLOCATE the_Option


END
GO
ALTER TABLE [dbo].[Options] ENABLE TRIGGER [TrgInsertOption]
GO
/****** Object:  Trigger [dbo].[TrgEditSort]    Script Date: 1/2/2024 5:14:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO





-- =============================================
-- Author:		Keith Greer
-- Create date: 03/12/2023
-- Description:	Edit Sort operations
-- =============================================
CREATE TRIGGER [dbo].[TrgEditSort] 
   ON  [dbo].[Sort]
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

	declare @SortCol varchar(25);
	declare @Asc_Order varchar(2048);
	declare @Desc_Order varchar(2048);
	declare @ColOrder int;
	declare @OwnerId nvarchar(256);

	DECLARE the_Sort CURSOR FOR
	SELECT
	SortCol,
	trim(Asc_Order),
	trim(Desc_Order),
	ColOrder,
	Upper(OwnerId)
	from inserted

	Open the_Sort;

	FETCH NEXT FROM the_Sort INTO
	@SortCol,
	@Asc_Order,
	@Desc_Order,
	@ColOrder,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update Sort
	set
	Asc_Order = @Asc_Order,
	Desc_Order = @Desc_Order,
	Moddate = GETDATE()
	where SortCol = @SortCol and OwnerId = @OwnerId


	FETCH NEXT FROM the_Sort INTO
	@SortCol,
	@Asc_Order,
	@Desc_Order,
	@ColOrder,
	@OwnerId;
	END
	CLOSE the_Sort
	DEALLOCATE the_Sort


END
GO
ALTER TABLE [dbo].[Sort] ENABLE TRIGGER [TrgEditSort]
GO
/****** Object:  Trigger [dbo].[TrgInsertSort]    Script Date: 1/2/2024 5:14:35 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


-- =============================================
-- Author:		Keith Greer
-- Create date: 03/14/2023
-- Description:	Insert Sort operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertSort] 
   ON  [dbo].[Sort] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @SortCol varchar(25);
	declare @Asc_Order varchar(2048);
	declare @Desc_Order varchar(2048);
	declare @ColOrder int;
	declare @OwnerId nvarchar(256);

	DECLARE the_Sort CURSOR FOR
	SELECT
	SortCol,
	trim(Asc_Order),
	trim(Desc_Order),
	ColOrder,
	Upper(OwnerId)
	from inserted

	Open the_Sort;

	FETCH NEXT FROM the_Sort INTO
	@SortCol,
	@Asc_Order,
	@Desc_Order,
	@ColOrder,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into Sort (SortCol, Asc_Order, Desc_Order, ColOrder, OwnerId, CreateDate, Moddate)
	select @SortCol, @Asc_Order, @Desc_Order, @ColOrder, @OwnerId, GETDATE(), GETDATE()

	FETCH NEXT FROM the_Sort INTO
	@SortCol,
	@Asc_Order,
	@Desc_Order,
	@ColOrder,
	@OwnerId;
	END
	CLOSE the_Sort
	DEALLOCATE the_Sort

END
GO
ALTER TABLE [dbo].[Sort] ENABLE TRIGGER [TrgInsertSort]
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Books"
            Begin Extent = 
               Top = 23
               Left = 34
               Bottom = 153
               Right = 206
            End
            DisplayFlags = 280
            TopColumn = 15
         End
         Begin Table = "BookIdAuthor"
            Begin Extent = 
               Top = 18
               Left = 438
               Bottom = 131
               Right = 608
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "BookIdLists"
            Begin Extent = 
               Top = 157
               Left = 453
               Bottom = 270
               Right = 623
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Books'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Books'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Books"
            Begin Extent = 
               Top = 88
               Left = 602
               Bottom = 218
               Right = 790
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "BooksAuthorsLink"
            Begin Extent = 
               Top = 8
               Left = 344
               Bottom = 138
               Right = 530
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Authors"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 209
               Right = 224
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 12
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Books_By_Author'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Books_By_Author'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "BookIdLists"
            Begin Extent = 
               Top = 250
               Left = 537
               Bottom = 363
               Right = 707
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "book"
            Begin Extent = 
               Top = 23
               Left = 96
               Bottom = 227
               Right = 268
            End
            DisplayFlags = 280
            TopColumn = 5
         End
         Begin Table = "BookIdAuthor"
            Begin Extent = 
               Top = 3
               Left = 530
               Bottom = 116
               Right = 700
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "BookIdGenre"
            Begin Extent = 
               Top = 124
               Left = 534
               Bottom = 237
               Right = 704
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_TitlesAndAuthors'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_TitlesAndAuthors'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "authors"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 156
               Right = 208
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "link"
            Begin Extent = 
               Top = 6
               Left = 283
               Bottom = 152
               Right = 453
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "books"
            Begin Extent = 
               Top = 0
               Left = 491
               Bottom = 136
               Right = 663
            End
            DisplayFlags = 280
            TopColumn = 14
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 12
         Column = 1440
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BookIdAuthor'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BookIdAuthor'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Genres"
            Begin Extent = 
               Top = 17
               Left = 590
               Bottom = 147
               Right = 776
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "BooksGenreLink"
            Begin Extent = 
               Top = 17
               Left = 293
               Bottom = 130
               Right = 463
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Books"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 293
               Right = 210
            End
            DisplayFlags = 280
            TopColumn = 12
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 12
         Column = 3810
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BookIdGenre'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BookIdGenre'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Books"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 210
            End
            DisplayFlags = 280
            TopColumn = 14
         End
         Begin Table = "BooksListsLink"
            Begin Extent = 
               Top = 6
               Left = 248
               Bottom = 136
               Right = 418
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 12
         Column = 3240
         Alias = 900
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BookIdLists'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BookIdLists'
GO
