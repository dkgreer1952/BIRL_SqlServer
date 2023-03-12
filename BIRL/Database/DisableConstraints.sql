use BIRL;
go
EXEC sp_msforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT all";

