USE [BIRL]
GO
/****** Object:  Table [dbo].[Authors]    Script Date: 3/8/2022 7:01:10 AM ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY],
 CONSTRAINT [UK_Authors] UNIQUE NONCLUSTERED 
(
	[OwnerId] ASC,
	[AuthorName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BooksAuthorsLink]    Script Date: 3/8/2022 7:01:10 AM ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[BIRL_Authors_Without_Books]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_Authors_Without_Books]
AS
SELECT        dbo.Authors.AuthorId, dbo.Authors.AuthorName, dbo.Authors.Moddate, dbo.Authors.OwnerId
FROM            dbo.Authors LEFT OUTER JOIN
                         dbo.BooksAuthorsLink ON dbo.Authors.OwnerId = dbo.BooksAuthorsLink.OwnerId AND dbo.Authors.AuthorId = dbo.BooksAuthorsLink.AuthorId
WHERE        (dbo.BooksAuthorsLink.BookId IS NULL)
GO
/****** Object:  Table [dbo].[Lists]    Script Date: 3/8/2022 7:01:10 AM ******/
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
 CONSTRAINT [PK_Lists] PRIMARY KEY CLUSTERED 
(
	[ListId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BooksListsLink]    Script Date: 3/8/2022 7:01:10 AM ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[BIRL_Lists]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_Lists]
AS
SELECT        dbo.Lists.ListId, dbo.Lists.ListName, dbo.Lists.Description, dbo.Lists.ListURL, dbo.Lists.OwnerId, COUNT(dbo.BooksListsLink.BookId) AS NumBooks
FROM            dbo.BooksListsLink RIGHT OUTER JOIN
                         dbo.Lists ON dbo.BooksListsLink.OwnerId = dbo.Lists.OwnerId AND dbo.BooksListsLink.ListId = dbo.Lists.ListId
GROUP BY dbo.Lists.ListId, dbo.Lists.ListName, dbo.Lists.Description, dbo.Lists.ListURL, dbo.Lists.OwnerId
GO
/****** Object:  Table [dbo].[Books]    Script Date: 3/8/2022 7:01:10 AM ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  View [dbo].[BookIdAuthor]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  Table [dbo].[BooksGenreLink]    Script Date: 3/8/2022 7:01:10 AM ******/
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
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Genres]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Genres](
	[GenreId] [int] NOT NULL,
	[GenreName] [varchar](25) NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[Moddate] [datetime] NULL,
 CONSTRAINT [PK_Genres] PRIMARY KEY CLUSTERED 
(
	[GenreId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[BookIdGenre]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  View [dbo].[BookIdLists]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  View [dbo].[BIRL_TitlesAndAuthors]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_TitlesAndAuthors]
AS
SELECT        TOP (100) PERCENT book.BookId, book.Title,  genres.Genre, authors.AuthorName,
                         (SELECT        IIF((Acquired IS NOT NULL), 'X', NULL)) AS Have,
                         book.[Read],
                         book.Edition, book.Hardcover, book.Paperback, book.Kindle, book.Nook, book.Acquired, book.FirstPublished, book.Published, book.ISBN, book.Comments, 
                         book.Description, book.Thumbnail_URL, book.Preview_URL, book.CreateDate, book.Moddate,  book.OwnerId, dbo.BookIdLists.NumLists,
                             (SELECT        DATEDIFF(DAY, book.Moddate, GETDATE()) AS Expr1) AS Age
FROM            dbo.BookIdGenre AS genres RIGHT OUTER JOIN
                         dbo.Books AS book ON genres.OwnerId = book.OwnerId AND genres.BookId = book.BookId LEFT OUTER JOIN
                         dbo.BookIdAuthor as authors ON book.OwnerId = authors.OwnerId AND book.BookId = authors.BookId LEFT OUTER JOIN
                         dbo.BookIdLists ON book.OwnerId = dbo.BookIdLists.OwnerId AND book.BookId = dbo.BookIdLists.BookId
GO
/****** Object:  View [dbo].[BIRL_Duplicate_Titles]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_Duplicate_Titles]
AS
SELECT        TOP (100) PERCENT BookId, Title, AuthorName, Edition, FirstPublished, Acquired, ISBN, OwnerId
FROM            dbo.BIRL_TitlesAndAuthors AS b
WHERE        (Title IN
                             (SELECT        Title
                               FROM            dbo.Books
                               GROUP BY Title, OwnerId
                               HAVING         (COUNT(Title) > 1)))
GO
/****** Object:  View [dbo].[BIRL_Duplicate_ISBN_Report]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_Duplicate_ISBN_Report]
AS
SELECT        BookId, Title, AuthorName, ISBN, OwnerId
FROM            dbo.BIRL_TitlesAndAuthors AS b
WHERE        (ISBN IN
                             (SELECT        ISBN
                               FROM            dbo.Books
                               GROUP BY ISBN, OwnerId
                               HAVING         (COUNT(ISBN) > 1)))
GO
/****** Object:  View [dbo].[BIRL_Books_Lists_Report]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_Books_Lists_Report]
AS
SELECT        b.BookId, b.Title, b.AuthorName, b.FirstPublished, b.NumLists, b.Have, IIF(b.[Read] IS NULL, NULL, 'X') AS [Read], b.OwnerId
FROM            BIRL_TitlesAndAuthors b
GO
/****** Object:  View [dbo].[BIRL_Authors_NumBooks]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_Authors_NumBooks]
AS
SELECT        dbo.Authors.AuthorId, dbo.Authors.AuthorName, COUNT(dbo.Books.BookId) AS NumBooks, COUNT(dbo.Books.Acquired) AS Have, COUNT(dbo.Books.[Read]) AS [Read], dbo.Authors.OwnerId
FROM            dbo.Authors INNER JOIN
                         dbo.Books ON dbo.Authors.OwnerId = dbo.Books.OwnerId INNER JOIN
                         dbo.BooksAuthorsLink ON dbo.Authors.AuthorId = dbo.BooksAuthorsLink.AuthorId AND dbo.Authors.OwnerId = dbo.BooksAuthorsLink.OwnerId AND dbo.Books.BookId = dbo.BooksAuthorsLink.BookId AND 
                         dbo.Books.OwnerId = dbo.BooksAuthorsLink.OwnerId
GROUP BY dbo.Authors.AuthorId, dbo.Authors.AuthorName, dbo.Authors.OwnerId
GO
/****** Object:  Table [dbo].[Activity_Log]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Activity_Log](
	[Id] [int] NOT NULL,
	[Type] [varchar](25) NOT NULL,
	[Log_Date] [datetime] NULL,
	[Entry] [varchar](2048) NULL,
 CONSTRAINT [PK_Activity_Log] PRIMARY KEY CLUSTERED 
(
	[Id] ASC,
	[Type] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BIRLCONFIG]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BIRLCONFIG](
	[CONFIGCATEGORY] [varchar](25) NOT NULL,
	[CONFIG_KEY] [varchar](25) NOT NULL,
	[CONFIG_VALUE] [varchar](2048) NULL,
	[OwnerId] [varchar](256) NOT NULL,
	[SORTDIR] [varchar](4) NOT NULL,
	[CreateDate] [datetime] NULL,
	[Moddate] [datetime] NULL,
 CONSTRAINT [PK_BIRLCONFIG] PRIMARY KEY CLUSTERED 
(
	[CONFIGCATEGORY] ASC,
	[CONFIG_KEY] ASC,
	[OwnerId] ASC,
	[SORTDIR] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FILTERS]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FILTERS](
	[FilterId] [int] NOT NULL,
	[Description] [varchar](50) NOT NULL,
	[Query] [varchar](2048) NOT NULL,
	[OwnerId] [varchar](256) NOT NULL,
	[CreateDate] [datetime] NULL,
	[Moddate] [datetime] NULL,
 CONSTRAINT [PK_FILTERS] PRIMARY KEY CLUSTERED 
(
	[FilterId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [idx_Title]    Script Date: 3/8/2022 7:01:10 AM ******/
CREATE NONCLUSTERED INDEX [idx_Title] ON [dbo].[Books]
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO
ALTER TABLE [dbo].[BIRLCONFIG] ADD  CONSTRAINT [DF_BIRLCONFIG_SORTDIR]  DEFAULT ('NA') FOR [SORTDIR]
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
ALTER TABLE [dbo].[Activity_Log]  WITH CHECK ADD  CONSTRAINT [CK_Activity_Log] CHECK  (([Type]='Feature' OR [Type]='Request' OR [Type]='Bug' OR [Type]='Fix'))
GO
ALTER TABLE [dbo].[Activity_Log] CHECK CONSTRAINT [CK_Activity_Log]
GO
/****** Object:  Trigger [dbo].[TrgInsertLog]    Script Date: 3/8/2022 7:01:10 AM ******/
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
	declare @Type varchar(25);
	declare @Log_date datetime;
	declare @Entry varchar(2048);

	DECLARE the_Entry CURSOR FOR
	SELECT
	Id,
	Type,
	Log_Date,
	Entry
	from inserted;

	Open the_Entry;

	FETCH NEXT FROM the_Entry INTO
	@Id,
	@Type,
	@Log_Date,
	@Entry;

	select @Id = ISNULL((select max(Id)+1 from Activity_Log where Type = @Type), 1);

	WHILE @@FETCH_STATUS=0
	BEGIN
	select @Log_Date = ISNULL(@Log_Date, GETDATE());

	insert into Activity_Log (Id, Type, Log_Date, Entry)
	select @Id, @Type, @Log_date, @Entry

	set @Id += 1;

	FETCH NEXT FROM the_Entry INTO
	@Id,
	@Type,
	@Log_Date,
	@Entry
	END
	CLOSE the_Entry
	DEALLOCATE the_entry

END
GO
ALTER TABLE [dbo].[Activity_Log] ENABLE TRIGGER [TrgInsertLog]
GO
/****** Object:  Trigger [dbo].[TrgUpdateLog]    Script Date: 3/8/2022 7:01:10 AM ******/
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
	declare @Type varchar(25);
	declare @Log_Date datetime;
	declare @Entry varchar(2048);

	DECLARE the_Entry CURSOR FOR
	SELECT
	Id,
	Type,
	Log_Date,
	Entry
	from inserted;

	Open the_Entry;

	FETCH NEXT FROM the_Entry INTO
	@Id,
	@Type,
	@Log_Date,
	@Entry

	WHILE @@FETCH_STATUS=0
	BEGIN

	select @Log_Date = ISNULL(@Log_Date, GETDATE());

	update Activity_Log
	set
	Entry = @Entry,
	Log_Date = @Log_Date
	where Id = @Id and Type = @Type


	FETCH NEXT FROM the_Entry INTO
	@Id,
	@Type,
	@Log_Date,
	@Entry;
	END
	CLOSE the_Entry
	DEALLOCATE the_entry


END
GO
ALTER TABLE [dbo].[Activity_Log] ENABLE TRIGGER [TrgUpdateLog]
GO
/****** Object:  Trigger [dbo].[TrgEditAuthor]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  Trigger [dbo].[TrgInsertAuthor]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  Trigger [dbo].[TrgEditBirlConfig]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Keith Greer
-- Create date: 02/25/2022
-- Description:	BIRLCONFIG Update Operations
-- =============================================
CREATE TRIGGER [dbo].[TrgEditBirlConfig]
   ON  [dbo].[BIRLCONFIG] 
  INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @ConfigCategory varchar(25);
	declare @Config_Key nvarchar(25);
	declare @Config_Value varchar(2048);
	declare @OwnerId nvarchar(256);
	declare @SortDir varchar(4);

	DECLARE the_Config CURSOR FOR
	SELECT
	CONFIGCATEGORY,
	CONFIG_KEY,
	CONFIG_VALUE,
	Upper(OwnerId),
	SORTDIR
	from inserted

	Open the_Config;

	FETCH NEXT FROM the_Config INTO
	@ConfigCategory,
	@Config_Key,
	@Config_Value,
	@OwnerId,
	@SortDir;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update BIRLCONFIG
	set
	CONFIG_VALUE = @Config_Value,
	Moddate = GETDATE()
	where CONFIGCATEGORY = @ConfigCategory and
	CONFIG_KEY = @Config_Key and
	OwnerId = @OwnerId and
	SORTDIR = @SortDir


	FETCH NEXT FROM the_Config INTO
	@ConfigCategory,
	@Config_Key,
	@Config_Value,
	@OwnerId,
	@SortDir;
	END
	CLOSE the_Config
	DEALLOCATE the_Config

END
GO
ALTER TABLE [dbo].[BIRLCONFIG] ENABLE TRIGGER [TrgEditBirlConfig]
GO
/****** Object:  Trigger [dbo].[TrgInsertBirlConfig]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Keith Greer
-- Create date: 02/25/2022
-- Description:	BIRCONFIG Insert Operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertBirlConfig]
   ON  [dbo].[BIRLCONFIG]
  INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @ConfigCategory varchar(25);
	declare @Config_Key nvarchar(25);
	declare @Config_Value varchar(2048);
	declare @OwnerId nvarchar(256);
	declare @SortDir varchar(4);

	DECLARE the_Config CURSOR FOR
	SELECT
	CONFIGCATEGORY,
	CONFIG_KEY,
	CONFIG_VALUE,
	Upper(OwnerId),
	SORTDIR
	from inserted

	Open the_Config;

	FETCH NEXT FROM the_Config INTO
	@ConfigCategory,
	@Config_Key,
	@Config_Value,
	@OwnerId,
	@SortDir;

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into BIRLCONFIG (CONFIGCATEGORY, CONFIG_KEY, CONFIG_VALUE, OwnerId, SORTDIR, CreateDate, Moddate)
	select @ConfigCategory, @Config_Key, @Config_Value, @OwnerId, @SortDir, GETDATE(), GETDATE()

	FETCH NEXT FROM the_Config INTO
	@ConfigCategory,
	@Config_Key,
	@Config_Value,
	@OwnerId,
	@SortDir;
	END
	CLOSE the_Config
	DEALLOCATE the_Config

END
GO
ALTER TABLE [dbo].[BIRLCONFIG] ENABLE TRIGGER [TrgInsertBirlConfig]
GO
/****** Object:  Trigger [dbo].[TrgEditBook]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  Trigger [dbo].[TrgInsertBook]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  Trigger [dbo].[TrgBooksAuthorsLink]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  Trigger [dbo].[TrgBooksGenreLink]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  Trigger [dbo].[TrgInsertBooksListsLink]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  Trigger [dbo].[TrgUpdateBooksListsLink]    Script Date: 3/8/2022 7:01:10 AM ******/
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
/****** Object:  Trigger [dbo].[TrgEditFilter]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Keith Greer
-- Create date: 02/25/2022
-- Description:	Filter Edit Operations
-- =============================================
CREATE TRIGGER [dbo].[TrgEditFilter] 
   ON  [dbo].[FILTERS]
   INSTEAD OF UPDATE
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @FilterId int;
	declare @Description nvarchar(50);
	declare @Query varchar(2048);
	declare @OwnerId nvarchar(256);

	DECLARE the_Filter CURSOR FOR
	SELECT
	FilterId,
	Description,
	Query,
	Upper(OwnerId)
	from inserted

	Open the_Filter;

	FETCH NEXT FROM the_Filter INTO
	@FilterId,
	@Description,
	@Query,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update FILTERS
	set
	Description = @Description,
	Query = @Query,
	Moddate = GETDATE()
	where FilterId = @FilterId and OwnerId = @OwnerId

	FETCH NEXT FROM the_Filter INTO
	@FilterId,
	@Description,
	@Query,
	@OwnerId;
	END
	CLOSE the_Filter
	DEALLOCATE the_Filter

END
GO
ALTER TABLE [dbo].[FILTERS] ENABLE TRIGGER [TrgEditFilter]
GO
/****** Object:  Trigger [dbo].[TrgInsertFilter]    Script Date: 3/8/2022 7:01:10 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		Keith Greer
-- Create date: 02/25/2022
-- Description:	Filter Insert Operations
-- =============================================
CREATE TRIGGER [dbo].[TrgInsertFilter] 
   ON  [dbo].[FILTERS] 
   INSTEAD OF INSERT
AS 
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    declare @FilterId int;
	declare @Description nvarchar(50);
	declare @Query varchar(2048);
	declare @OwnerId nvarchar(256);

	DECLARE the_Filter CURSOR FOR
	SELECT
	FilterId,
	Description,
	Query,
	Upper(OwnerId)
	from inserted

	Open the_Filter;

	FETCH NEXT FROM the_Filter INTO
	@FilterId,
	@Description,
	@Query,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into FILTERS (FilterId, Description, Query, OwnerId, CreateDate, Moddate)
	select @FilterId, @Description, @Query, @OwnerId, GETDATE(), GETDATE()

	FETCH NEXT FROM the_Filter INTO
	@FilterId,
	@Description,
	@Query,
	@OwnerId;
	END
	CLOSE the_Filter
	DEALLOCATE the_Filter
END
GO
ALTER TABLE [dbo].[FILTERS] ENABLE TRIGGER [TrgInsertFilter]
GO
/****** Object:  Trigger [dbo].[TrgEditGenre]    Script Date: 3/8/2022 7:01:11 AM ******/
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
	declare @GenreName nvarchar(25);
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
/****** Object:  Trigger [dbo].[TrgInsertGenre]    Script Date: 3/8/2022 7:01:11 AM ******/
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
	declare @GenreName varchar(25);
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
/****** Object:  Trigger [dbo].[TrgEditList]    Script Date: 3/8/2022 7:01:11 AM ******/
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

	DECLARE the_List CURSOR FOR
	SELECT
	ListId,
	trim(replace(replace(ListName, '’', ''''), '‘', '''')),
	Description,
	ListURL,
	Upper(OwnerId)
	from inserted

	Open the_List;

	FETCH NEXT FROM the_List INTO
	@ListId,
	@ListName,
	@Description,
	@ListURL,
	@OwnerId;

	WHILE @@FETCH_STATUS=0
	BEGIN

	update Lists
	set
	ListName = @ListName,
	Description = @Description,
	ListURL = @ListURL,
	Moddate = GETDATE()
	where ListId = @ListId and OwnerId = @OwnerId


	FETCH NEXT FROM the_List INTO
	@ListId,
	@ListName,
	@Description,
	@ListURL,
	@OwnerId;
	END
	CLOSE the_List
	DEALLOCATE the_List
END
GO
ALTER TABLE [dbo].[Lists] ENABLE TRIGGER [TrgEditList]
GO
/****** Object:  Trigger [dbo].[TrgInsertList]    Script Date: 3/8/2022 7:01:11 AM ******/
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

	DECLARE the_List CURSOR FOR
	SELECT
	trim(replace(replace(ListName, '’', ''''), '‘', '''')),
	Description,
	ListURL,
	Upper(OwnerId)
	from inserted

	Open the_List;

	FETCH NEXT FROM the_List INTO
	@ListName,
	@Description,
	@ListURL,
	@OwnerId;


	select @ListId = ISNULL((select max(ListId)+1 from Lists where OwnerId = @OwnerId), 1);

	WHILE @@FETCH_STATUS=0
	BEGIN

	insert into Lists (ListId, ListName, Description, ListURL, OwnerId, CreateDate, Moddate)
	select @ListId, @ListName, @Description, @ListURL, @OwnerId, GETDATE(), GETDATE()

	set @ListId += 1;

	FETCH NEXT FROM the_List INTO
	@ListName,
	@Description,
	@ListURL,
	@OwnerId;
	END
	CLOSE the_List
	DEALLOCATE the_List

END
GO
ALTER TABLE [dbo].[Lists] ENABLE TRIGGER [TrgInsertList]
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
         Begin Table = "Authors"
            Begin Extent = 
               Top = 23
               Left = 64
               Bottom = 207
               Right = 234
            End
            DisplayFlags = 280
            TopColumn = 3
         End
         Begin Table = "Books"
            Begin Extent = 
               Top = 5
               Left = 760
               Bottom = 284
               Right = 932
            End
            DisplayFlags = 280
            TopColumn = 6
         End
         Begin Table = "BooksAuthorsLink"
            Begin Extent = 
               Top = 24
               Left = 366
               Bottom = 154
               Right = 536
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
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Authors_NumBooks'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Authors_NumBooks'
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
         Begin Table = "Authors"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 208
            End
            DisplayFlags = 280
            TopColumn = 3
         End
         Begin Table = "BooksAuthorsLink"
            Begin Extent = 
               Top = 6
               Left = 246
               Bottom = 119
               Right = 416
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
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Authors_Without_Books'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Authors_Without_Books'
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
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Books_Lists_Report'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Books_Lists_Report'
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
         Begin Table = "b"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 210
            End
            DisplayFlags = 280
            TopColumn = 19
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
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Duplicate_ISBN_Report'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Duplicate_ISBN_Report'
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
         Begin Table = "b"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 210
            End
            DisplayFlags = 280
            TopColumn = 19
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
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Duplicate_Titles'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Duplicate_Titles'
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
         Begin Table = "BooksListsLink"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 208
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Lists"
            Begin Extent = 
               Top = 9
               Left = 285
               Bottom = 139
               Right = 455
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
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Lists'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'BIRL_Lists'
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
         Begin Table = "Books"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 177
               Right = 210
            End
            DisplayFlags = 280
            TopColumn = 12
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
