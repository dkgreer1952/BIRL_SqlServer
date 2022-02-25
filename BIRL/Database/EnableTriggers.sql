use BIRL;
go
enable trigger TrgEditAuthor on [BIRL].[dbo].Authors;
enable trigger TrgInsertAuthor on [BIRL].[dbo].Authors;
enable trigger TrgEditBirlConfig on [BIRL].[dbo].BIRLCONFIG;
enable trigger TrgInsertBirlConfig on [BIRL].[dbo].BIRLCONFIG;
enable trigger TrgEditBook on [BIRL].[dbo].[Books];
enable trigger TrgInsertBook on [BIRL].[dbo].[Books];
enable trigger TrgBooksAuthorsLink on [BIRL].[dbo].BooksAuthorsLink;
enable trigger TrgBooksGenreLink on [BIRL].[dbo].BooksGenreLink;
enable trigger TrgInsertBooksListsLink on [BIRL].[dbo].BooksListsLink;
enable trigger TrgUpdateBooksListsLink on [BIRL].[dbo].BooksListsLink;
enable trigger TrgEditFilter on [BIRL].[dbo].FILTERS;
enable trigger TrgInsertFilter on [BIRL].[dbo].FILTERS;
enable trigger TrgInsertGenre on [BIRL].[dbo].Genres;
enable trigger TrgEditGenre on [BIRL].[dbo].Genres;
enable trigger TrgInsertList on [BIRL].[dbo].Lists;
enable trigger TrgEditList on [BIRL].[dbo].Lists;