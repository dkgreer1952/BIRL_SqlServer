use BIRL;
go
disable trigger TrgEditAuthor on [BIRL].[dbo].Authors;
disable trigger TrgInsertAuthor on [BIRL].[dbo].Authors;
disable trigger TrgEditBirlConfig on [BIRL].[dbo].BIRLCONFIG;
disable trigger TrgInsertBirlConfig on [BIRL].[dbo].BIRLCONFIG;
disable trigger TrgEditBook on [BIRL].[dbo].[Books];
disable trigger TrgInsertBook on [BIRL].[dbo].[Books];
disable trigger TrgBooksAuthorsLink on [BIRL].[dbo].BooksAuthorsLink;
disable trigger TrgBooksGenreLink on [BIRL].[dbo].BooksGenreLink;
disable trigger TrgInsertBooksListsLink on [BIRL].[dbo].BooksListsLink;
disable trigger TrgUpdateBooksListsLink on [BIRL].[dbo].BooksListsLink;
disable trigger TrgEditFilter on [BIRL].[dbo].FILTERS;
disable trigger TrgInsertFilter on [BIRL].[dbo].FILTERS;
disable trigger TrgInsertGenre on [BIRL].[dbo].Genres;
disable trigger TrgEditGenre on [BIRL].[dbo].Genres;
disable trigger TrgInsertList on [BIRL].[dbo].Lists;
disable trigger TrgEditList on [BIRL].[dbo].Lists;