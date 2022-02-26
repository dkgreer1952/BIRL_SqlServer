USE [BIRL]
GO

ALTER TABLE [dbo].[BooksAuthorsLink]  WITH NOCHECK ADD  CONSTRAINT [FK_AuthorBook] FOREIGN KEY([BookId], [OwnerId])
REFERENCES [dbo].[Books] ([BookId], [OwnerId])
ON DELETE CASCADE
NOT FOR REPLICATION 
GO

ALTER TABLE [dbo].[BooksAuthorsLink] CHECK CONSTRAINT [FK_AuthorBook]
GO


