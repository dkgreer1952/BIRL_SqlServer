use BIRL;
go
enable trigger TrgEditBook on [BIRL].[dbo].[Books];
enable trigger TrgInsertBook on [BIRL].[dbo].[Books];
enable trigger TrgEditAuthor on [BIRL].[dbo].Authors;
enable trigger TrgInsertAuthor on [BIRL].[dbo].Authors;
enable trigger TrgBooksAuthorsLink on [BIRL].[dbo].BooksAuthorsLink;
enable trigger TrgBooksGenreLink on [BIRL].[dbo].BooksGenreLink;
enable trigger TrgInsertBooksListsLink on [BIRL].[dbo].BooksListsLink;
enable trigger TrgUpdateBooksListsLink on [BIRL].[dbo].BooksListsLink;
enable trigger TrgInsertGenre on [BIRL].[dbo].Genres;
enable trigger TrgInsertList on [BIRL].[dbo].Lists;
enable trigger TrgEditList on [BIRL].[dbo].Lists;