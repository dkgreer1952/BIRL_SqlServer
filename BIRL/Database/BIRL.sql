USE [BIRL]
GO
/****** Object:  Table [dbo].[Authors]    Script Date: 1/8/2024 6:36:47 AM ******/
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
	[CreateDate] [datetime] NOT NULL,
	[Moddate] [datetime] NOT NULL,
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
/****** Object:  Table [dbo].[Books]    Script Date: 1/8/2024 6:36:47 AM ******/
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
	[CreateDate] [datetime] NOT NULL,
	[ModDate] [datetime] NOT NULL,
 CONSTRAINT [PK_Books] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BooksAuthorsLink]    Script Date: 1/8/2024 6:36:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BooksAuthorsLink](
	[BookId] [int] NOT NULL,
	[AuthorId] [int] NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
 CONSTRAINT [PK_BooksAuthorsLink] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[AuthorId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[BIRL_Books_By_Author]    Script Date: 1/8/2024 6:36:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[BIRL_Books_By_Author]
AS
SELECT        dbo.Authors.AuthorId, dbo.Authors.AuthorName, COUNT(dbo.Books.BookId) AS NumBooks, COUNT(dbo.Books.Acquired) AS NumAcquired, COUNT(dbo.Books.[Read]) AS NumRead, dbo.Authors.OwnerId
FROM            dbo.Books RIGHT OUTER JOIN
                         dbo.BooksAuthorsLink ON dbo.Books.BookId = dbo.BooksAuthorsLink.BookId AND dbo.Books.OwnerId = dbo.BooksAuthorsLink.OwnerId RIGHT OUTER JOIN
                         dbo.Authors ON dbo.BooksAuthorsLink.AuthorId = dbo.Authors.AuthorId AND dbo.BooksAuthorsLink.OwnerId = dbo.Authors.OwnerId
GROUP BY dbo.Authors.AuthorId, dbo.Authors.AuthorName, dbo.Authors.OwnerId
GO
/****** Object:  View [dbo].[BookIdAuthor]    Script Date: 1/8/2024 6:36:47 AM ******/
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
/****** Object:  Table [dbo].[BooksListsLink]    Script Date: 1/8/2024 6:36:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BooksListsLink](
	[BookId] [int] NOT NULL,
	[ListId] [int] NOT NULL,
	[Rank] [int] NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
	[Moddate] [datetime] NOT NULL,
 CONSTRAINT [PK_BooksListsLink] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[ListId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[BookIdLists]    Script Date: 1/8/2024 6:36:47 AM ******/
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
/****** Object:  View [dbo].[BIRL_Books]    Script Date: 1/8/2024 6:36:47 AM ******/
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
/****** Object:  Table [dbo].[Genres]    Script Date: 1/8/2024 6:36:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Genres](
	[GenreId] [int] NOT NULL,
	[GenreName] [varchar](35) NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
	[Moddate] [datetime] NOT NULL,
 CONSTRAINT [PK_Genres] PRIMARY KEY CLUSTERED 
(
	[GenreId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[BooksGenreLink]    Script Date: 1/8/2024 6:36:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BooksGenreLink](
	[BookId] [int] NOT NULL,
	[GenreId] [int] NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
 CONSTRAINT [PK_BooksGenreLink] PRIMARY KEY CLUSTERED 
(
	[BookId] ASC,
	[GenreId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[BookIdGenre]    Script Date: 1/8/2024 6:36:47 AM ******/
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
/****** Object:  View [dbo].[BIRL_TitlesAndAuthors]    Script Date: 1/8/2024 6:36:47 AM ******/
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
/****** Object:  Table [dbo].[Activity_Log]    Script Date: 1/8/2024 6:36:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Activity_Log](
	[Id] [int] NOT NULL,
	[Log_Date] [datetime] NOT NULL,
	[Entry] [varchar](2048) NULL,
	[Status] [varchar](2048) NULL,
	[Moddate] [datetime] NOT NULL,
 CONSTRAINT [PK_Activity_Log] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Err_Log]    Script Date: 1/8/2024 6:36:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Err_Log](
	[ID] [int] NOT NULL,
	[Message] [varchar](2048) NOT NULL,
	[Err_Details] [varchar](2048) NULL,
	[Err_Date] [datetime] NOT NULL,
 CONSTRAINT [PK_Err_Log] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[FilterGroups]    Script Date: 1/8/2024 6:36:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[FilterGroups](
	[GroupId] [int] NOT NULL,
	[SortOrder] [int] NOT NULL,
	[GroupName] [varchar](50) NOT NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
	[ModDate] [datetime] NOT NULL,
 CONSTRAINT [PK_FilterGroups] PRIMARY KEY CLUSTERED 
(
	[GroupId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Filters]    Script Date: 1/8/2024 6:36:47 AM ******/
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
	[CreateDate] [datetime] NOT NULL,
	[ModDate] [datetime] NOT NULL,
 CONSTRAINT [PK_Filters] PRIMARY KEY CLUSTERED 
(
	[FilterId] ASC,
	[GroupId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Lists]    Script Date: 1/8/2024 6:36:47 AM ******/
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
	[CreateDate] [datetime] NOT NULL,
	[Moddate] [datetime] NOT NULL,
	[Status] [varchar](25) NULL,
 CONSTRAINT [PK_Lists] PRIMARY KEY CLUSTERED 
(
	[ListId] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Options]    Script Date: 1/8/2024 6:36:47 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Options](
	[ConfigCategory] [varchar](25) NOT NULL,
	[ConfigKey] [varchar](25) NOT NULL,
	[ConfigValue] [varchar](2048) NULL,
	[OwnerId] [nvarchar](256) NOT NULL,
	[CreateDate] [datetime] NOT NULL,
	[ModDate] [datetime] NOT NULL,
 CONSTRAINT [PK_Options] PRIMARY KEY CLUSTERED 
(
	[ConfigCategory] ASC,
	[ConfigKey] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Sort]    Script Date: 1/8/2024 6:36:47 AM ******/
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
	[CreateDate] [datetime] NOT NULL,
	[ModDate] [datetime] NOT NULL,
 CONSTRAINT [PK_Sort] PRIMARY KEY CLUSTERED 
(
	[SortCol] ASC,
	[OwnerId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AuthorNameAsc]    Script Date: 1/8/2024 6:36:47 AM ******/
CREATE NONCLUSTERED INDEX [IX_AuthorNameAsc] ON [dbo].[Authors]
(
	[AuthorName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_AuthorNameDesc]    Script Date: 1/8/2024 6:36:47 AM ******/
CREATE NONCLUSTERED INDEX [IX_AuthorNameDesc] ON [dbo].[Authors]
(
	[AuthorName] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TitleAsc]    Script Date: 1/8/2024 6:36:47 AM ******/
CREATE NONCLUSTERED INDEX [IX_TitleAsc] ON [dbo].[Books]
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_TitleDesc]    Script Date: 1/8/2024 6:36:47 AM ******/
CREATE NONCLUSTERED INDEX [IX_TitleDesc] ON [dbo].[Books]
(
	[Title] DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Activity_Log] ADD  CONSTRAINT [DF_Activity_Log_Log_Date]  DEFAULT (getdate()) FOR [Log_Date]
GO
ALTER TABLE [dbo].[Activity_Log] ADD  CONSTRAINT [DF_Activity_Log_Moddate]  DEFAULT (getdate()) FOR [Moddate]
GO
ALTER TABLE [dbo].[Authors] ADD  CONSTRAINT [DF_Authors_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[Authors] ADD  CONSTRAINT [DF_Authors_Moddate]  DEFAULT (getdate()) FOR [Moddate]
GO
ALTER TABLE [dbo].[Books] ADD  CONSTRAINT [DF_Books_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[Books] ADD  CONSTRAINT [DF_Books_ModDate]  DEFAULT (getdate()) FOR [ModDate]
GO
ALTER TABLE [dbo].[BooksAuthorsLink] ADD  CONSTRAINT [DF_BooksAuthorsLink_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[BooksGenreLink] ADD  CONSTRAINT [DF_BooksGenreLink_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[BooksListsLink] ADD  CONSTRAINT [DF_BooksListsLink_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[BooksListsLink] ADD  CONSTRAINT [DF_BooksListsLink_Moddate]  DEFAULT (getdate()) FOR [Moddate]
GO
ALTER TABLE [dbo].[Err_Log] ADD  CONSTRAINT [DF_Err_Log_Err_Date]  DEFAULT (getdate()) FOR [Err_Date]
GO
ALTER TABLE [dbo].[FilterGroups] ADD  CONSTRAINT [DF_FilterGroups_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[FilterGroups] ADD  CONSTRAINT [DF_FilterGroups_ModDate]  DEFAULT (getdate()) FOR [ModDate]
GO
ALTER TABLE [dbo].[Filters] ADD  CONSTRAINT [DF_Filters_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[Filters] ADD  CONSTRAINT [DF_Filters_ModDate]  DEFAULT (getdate()) FOR [ModDate]
GO
ALTER TABLE [dbo].[Genres] ADD  CONSTRAINT [DF_Genres_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[Genres] ADD  CONSTRAINT [DF_Genres_Moddate]  DEFAULT (getdate()) FOR [Moddate]
GO
ALTER TABLE [dbo].[Lists] ADD  CONSTRAINT [DF_Lists_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[Lists] ADD  CONSTRAINT [DF_Lists_Moddate]  DEFAULT (getdate()) FOR [Moddate]
GO
ALTER TABLE [dbo].[Options] ADD  CONSTRAINT [DF_Options_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[Options] ADD  CONSTRAINT [DF_Options_ModDate]  DEFAULT (getdate()) FOR [ModDate]
GO
ALTER TABLE [dbo].[Sort] ADD  CONSTRAINT [DF_Sort_CreateDate]  DEFAULT (getdate()) FOR [CreateDate]
GO
ALTER TABLE [dbo].[Sort] ADD  CONSTRAINT [DF_Sort_ModDate]  DEFAULT (getdate()) FOR [ModDate]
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
               Top = 21
               Left = 634
               Bottom = 151
               Right = 822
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
