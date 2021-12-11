using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using BIRL.Models;
using BIRL.Pages.Books;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Collections;
using System.Data.Common;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Authorization;

namespace BIRL.Pages.Reports
{
    public static class Export
    {
        private static class ColumnNames
        {
            public static readonly string BookID = "BookID";
            public static readonly string Title = "Title";
            public static readonly string Author = "Author";
            public static readonly string Genre = "Genre";
            public static readonly string Edition = "Edition";
            public static readonly string FirstPublished = "First Published";
            public static readonly string Published = "Published";
            public static readonly string Hardcover = "H";
            public static readonly string Paperback = "P";
            public static readonly string Kindle = "K";
            public static readonly string Nook = "N";
            public static readonly string Acquired = "Acquired";
            public static readonly string Have = "Have";
            public static readonly string Read = "Read";
            public static readonly string ISBN = "ISBN";
            public static readonly string Comments = "Comments";
            public static readonly string Description = "Description";
            public static readonly string Thumbnail = "Thumbnail";
            public static readonly string Preview = "Preview";
            public static readonly string ModDate = "ModDate";
            public static readonly string NumLists = "NumLists";
        }

        public static class MIMETypes
        {
            public const string Spreadsheet = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            public const string XMLFile = "application/xhtml+xml";
        }
        public static MemoryStream ExportExcel(IList<Book> books, BIRLContext _context, string user = "BIRL")
        {
            //This array sets the order of the columns
            var Columns = new string[]
            {
                ColumnNames.BookID,
                ColumnNames.Title,
                ColumnNames.Author,
                ColumnNames.Genre,
                ColumnNames.Edition,
                ColumnNames.FirstPublished,
                ColumnNames.Published,
                ColumnNames.Hardcover,
                ColumnNames.Paperback,
                ColumnNames.Kindle,
                ColumnNames.Nook,
                ColumnNames.Acquired,
                ColumnNames.Read,
                ColumnNames.ISBN,
                ColumnNames.Comments,
                ColumnNames.Description,
                ColumnNames.Thumbnail,
                ColumnNames.Preview,
                ColumnNames.ModDate,
                ColumnNames.NumLists
            };

            if (books == null || books.Count == 0)
            {
                //Nothing to export
                return null;
            }

            //Build and return an Excel spreadsheet
            XSSFWorkbook workbook = new();
            var xmlProps = workbook.GetProperties();
            var underlyingProps = xmlProps.ExtendedProperties.GetUnderlyingProperties();
            underlyingProps.Application = "BIRL";
            var coreProps = xmlProps.CoreProperties;
            coreProps.Creator = user;

            ICreationHelper helper = workbook.GetCreationHelper();

            //Create column styles

            ICellStyle VertStyle = workbook.CreateCellStyle();
            VertStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle WrapStyle = workbook.CreateCellStyle();
            WrapStyle.WrapText = true;
            WrapStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle dateStyle = workbook.CreateCellStyle();
            dateStyle.DataFormat = helper.CreateDataFormat().GetFormat("mm/dd/yyyy");
            dateStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle longdateStyle = workbook.CreateCellStyle();
            longdateStyle.DataFormat = helper.CreateDataFormat().GetFormat("mm/dd/yyyy hh:mm:ss");
            longdateStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle centerStyle = workbook.CreateCellStyle();
            centerStyle.Alignment = HorizontalAlignment.Center;
            centerStyle.VerticalAlignment = VerticalAlignment.Top;

            ISheet excelSheet = workbook.CreateSheet("Booklist");


            //This hash table is used to look up the column numbers by column name
            Hashtable ColHash = new();
            IRow HeaderRow = excelSheet.CreateRow(0);

            for (int c = 0; c < Columns.Length; c++)
            {
                ColHash.Add(Columns[c], c);
                HeaderRow.CreateCell(c).SetCellValue(Columns[c]);
            }

            //set media header styles and column widths

            HeaderRow.GetCell((int)ColHash[ColumnNames.Hardcover]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Paperback]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Kindle]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Nook]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.ModDate]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Read]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Acquired]).CellStyle = centerStyle;

            const int MediaWidth = 3 * 256;
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Hardcover], MediaWidth);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Paperback], MediaWidth);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Kindle], MediaWidth);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Nook], MediaWidth);

            excelSheet.CreateFreezePane((int)ColHash[ColumnNames.Genre], 1);

            //Set column widths.
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Title], 30 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Author], 35 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Genre], 20 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.FirstPublished], 14 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Published], 14 * 256);

            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Acquired], 12 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Read], 12 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.ISBN], 18 * 256);

            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.ModDate], 20 * 256);

            //Add headers for the booklists
            const int ListColWidth = 6 * 256;

            var qryLists = from l in _context.Lists
                           where l.OwnerId.Equals(books[0].OwnerId)
                           orderby l.Name
                           select l.Name;

            int col = Columns.Length;

            foreach (string ListName in qryLists)
            {
                ColHash.Add(ListName, col);

                ICell ListCell = HeaderRow.CreateCell(col);
                excelSheet.SetColumnWidth(col, ListColWidth);
                ListCell.CellStyle = centerStyle;
                ListCell.SetCellValue(ListName);

                col++;
            }

            int r = 1;

            ICell cell;

            var lstBooksForUser = _context.BooksListsLink.Where(o => o.OwnerId.Equals(books[0].OwnerId)).ToList();

            foreach (var book in books)
            {
                IRow row = excelSheet.CreateRow(r);

                cell = row.CreateCell((int)ColHash[ColumnNames.BookID]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.Bookid);

                cell = row.CreateCell((int)ColHash[ColumnNames.Title]);
                cell.CellStyle = WrapStyle;
                cell.SetCellValue(book.Title);

                cell = row.CreateCell((int)ColHash[ColumnNames.Author]);
                cell.CellStyle = WrapStyle;
                cell.SetCellValue(book.AuthorsConcat);

                cell = row.CreateCell((int)ColHash[ColumnNames.Genre]);
                cell.CellStyle = WrapStyle;
                cell.SetCellValue(book.GenresConcat);

                cell = row.CreateCell((int)ColHash[ColumnNames.Edition]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.Edition);

                cell = row.CreateCell((int)ColHash[ColumnNames.FirstPublished]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.Firstpublished);

                cell = row.CreateCell((int)ColHash[ColumnNames.Published]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.Published);

                cell = row.CreateCell((int)ColHash[ColumnNames.Hardcover]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Hardcover);

                cell = row.CreateCell((int)ColHash[ColumnNames.Paperback]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Paperback);

                cell = row.CreateCell((int)ColHash[ColumnNames.Kindle]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Kindle);

                cell = row.CreateCell((int)ColHash[ColumnNames.Nook]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Nook);

                cell = row.CreateCell((int)ColHash[ColumnNames.Acquired]);
                cell.CellStyle = dateStyle;

                if (book.Acquired != null)
                {
                    cell.SetCellValue((DateTime)book.Acquired);
                }

                cell = row.CreateCell((int)ColHash[ColumnNames.Read]);
                cell.CellStyle = dateStyle;

                if (book.Read != null)
                {
                    cell.SetCellValue((DateTime)book.Read);
                }

                cell = row.CreateCell((int)ColHash[ColumnNames.ISBN]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.Isbn);

                cell = row.CreateCell((int)ColHash[ColumnNames.Comments]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.Comments);

                cell = row.CreateCell((int)ColHash[ColumnNames.Description]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.Description);

                cell = row.CreateCell((int)ColHash[ColumnNames.Thumbnail]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.ThumbnailUrl);

                cell = row.CreateCell((int)ColHash[ColumnNames.Preview]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.PreviewUrl);

                cell = row.CreateCell((int)ColHash[ColumnNames.ModDate]);
                cell.CellStyle = longdateStyle;
                cell.SetCellValue(book.Moddate);

                cell = row.CreateCell((int)ColHash[ColumnNames.NumLists]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue((int)book.Numlists);

                //Populate the booklists

                foreach (BooksListsLink list in lstBooksForUser.Where(b => b.BookId.Equals(book.Bookid)))
                {
                    cell = row.CreateCell((int)ColHash[list.ListId]);
                    cell.CellStyle = centerStyle;

                    if (list.Rank == null)
                    {
                        cell.SetCellValue("X");
                    }
                    else
                    {
                        cell.SetCellValue((int)list.Rank);
                    }
                }

                r++;
            }

            MemoryStream memory = new();

            workbook.Write(memory);  //memory stream is closed by the Write

            //So, we must create a new stream for output or else an exception will be thrown
            MemoryStream outstream = new(memory.ToArray());
            memory.Dispose();

            return outstream;
        }
        public static MemoryStream ExportExcel(IList<BirlBooksListsReport> books, BIRLContext _context, string user = "BIRL")
        {
            //This array sets the order of the columns
            var Columns = new string[]
            {
                ColumnNames.BookID,
                ColumnNames.Title,
                ColumnNames.Author,
                ColumnNames.FirstPublished,
                ColumnNames.Have,
                ColumnNames.Read,
                ColumnNames.NumLists
            };

            if (books == null || books.Count == 0)
            {
                //Nothing to export
                return null;
            }

            //Build and return an Excel spreadsheet
            XSSFWorkbook workbook = new();
            var xmlProps = workbook.GetProperties();
            var underlyingProps = xmlProps.ExtendedProperties.GetUnderlyingProperties();
            underlyingProps.Application = "BIRL";
            var coreProps = xmlProps.CoreProperties;
            coreProps.Creator = user;

            ISheet excelSheet = workbook.CreateSheet("BooksByLists");

            //Create column styles
            ICellStyle VertStyle = workbook.CreateCellStyle();
            VertStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle centerStyle = workbook.CreateCellStyle();
            centerStyle.Alignment = HorizontalAlignment.Center;
            centerStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle WrapStyle = workbook.CreateCellStyle();
            WrapStyle.WrapText = true;
            WrapStyle.VerticalAlignment = VerticalAlignment.Top;

            //This hash table is used to look up the column numbers by column name
            Hashtable ColHash = new();
            IRow HeaderRow = excelSheet.CreateRow(0);

            for (int c = 0; c < Columns.Length; c++)
            {
                ColHash.Add(Columns[c], c);
                HeaderRow.CreateCell(c).SetCellValue(Columns[c]);
            }

            excelSheet.CreateFreezePane(3, 1);

            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Title], 30 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Author], 35 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.FirstPublished], 14 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Have], 5 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Read], 5 * 256);

            //Add headers for the booklists
            const int ListColWidth = 6 * 256;

            var qryLists = from l in _context.Lists
                           where l.OwnerId.Equals(books[0].OwnerId)
                           orderby l.Name
                           select l.Name;

            int col = Columns.Length;

            foreach (string ListName in qryLists)
            {
                ColHash.Add(ListName, col);

                ICell ListCell = HeaderRow.CreateCell(col);
                excelSheet.SetColumnWidth(col, ListColWidth);
                ListCell.CellStyle = centerStyle;
                ListCell.SetCellValue(ListName);
                col++;
            }

            int r = 1;

            ICell cell;

            var lstBooksForUser = _context.BooksListsLink.Where(o => o.OwnerId.Equals(books[0].OwnerId)).ToList();

            foreach (var book in books)
            {
                IRow row = excelSheet.CreateRow(r);

                cell = row.CreateCell((int)ColHash[ColumnNames.BookID]);
                cell.SetCellValue(book.BookId);
                cell.CellStyle = VertStyle;

                cell = row.CreateCell((int)ColHash[ColumnNames.Title]);
                cell.SetCellValue(book.Title);
                cell.CellStyle = WrapStyle;

                cell = row.CreateCell((int)ColHash[ColumnNames.Author]);
                cell.SetCellValue(book.Author);
                cell.CellStyle = WrapStyle;

                cell = row.CreateCell((int)ColHash[ColumnNames.FirstPublished]);
                cell.SetCellValue(book.FirstPublished);
                cell.CellStyle = VertStyle;

                cell = row.CreateCell((int)ColHash[ColumnNames.NumLists]);
                cell.SetCellValue((int)book.NumLists);
                cell.CellStyle = VertStyle;

                cell = row.CreateCell((int)ColHash[ColumnNames.Have]);
                cell.SetCellValue(book.Have);
                cell.CellStyle = centerStyle;

                cell = row.CreateCell((int)ColHash[ColumnNames.Read]);
                cell.SetCellValue(book.Read);
                cell.CellStyle = centerStyle;

                //Populate the booklists

                foreach (BooksListsLink list in lstBooksForUser.Where(b => b.BookId.Equals(book.BookId)))
                {
                    cell = row.CreateCell((int)ColHash[list.ListId]);
                    cell.CellStyle = centerStyle;

                    if (list.Rank == null)
                    {
                        cell.SetCellValue("X");
                    }
                    else
                    {
                        cell.SetCellValue((int)list.Rank);
                    }
                }

                r++;
            }

            MemoryStream memory = new();

            workbook.Write(memory);  //memory stream is closed by the Write

            //So, we must create a new stream for output or else an exception will be thrown
            MemoryStream outstream = new(memory.ToArray());
            memory.Dispose();

            return outstream;

        }
        public static MemoryStream ExportExcel(IList<BirlAuthorsNumBooks> Items, string user = "BIRL")
        {
            if (Items == null || Items.Count == 0)
            {
                //Nothing to export
                return null;
            }

            //Build and return an Excel spreadsheet
            XSSFWorkbook workbook = new();
            var xmlProps = workbook.GetProperties();
            var underlyingProps = xmlProps.ExtendedProperties.GetUnderlyingProperties();
            underlyingProps.Application = "BIRL";
            var coreProps = xmlProps.CoreProperties;
            coreProps.Creator = user;

            ISheet excelSheet = workbook.CreateSheet("BooksByAuthor");

            ICellStyle VertStyle = workbook.CreateCellStyle();
            VertStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle centerStyle = workbook.CreateCellStyle();
            centerStyle.Alignment = HorizontalAlignment.Center;
            centerStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle WrapStyle = workbook.CreateCellStyle();
            WrapStyle.WrapText = true;
            WrapStyle.VerticalAlignment = VerticalAlignment.Top;

            excelSheet.SetColumnWidth(0, 20 * 256);

            IRow HeaderRow = excelSheet.CreateRow(0);
            HeaderRow.CreateCell(0).SetCellValue("Author");
            HeaderRow.CreateCell(1).SetCellValue("# Books");
            HeaderRow.CreateCell(2).SetCellValue("Have");
            HeaderRow.CreateCell(3).SetCellValue("Read");

            excelSheet.CreateFreezePane(1, 1);

            int r = 1;

            foreach (var item in Items)
            {
                IRow row = excelSheet.CreateRow(r);

                ICell AuthorCell = row.CreateCell(0);
                AuthorCell.SetCellValue(item.Author);
                AuthorCell.CellStyle = WrapStyle;

                ICell NumbooksCell = row.CreateCell(1);
                NumbooksCell.SetCellValue((int)item.NumBooks);
                NumbooksCell.CellStyle = VertStyle;

                ICell HaveCell = row.CreateCell(2);
                HaveCell.SetCellValue((int)item.Have);
                HaveCell.CellStyle = VertStyle;

                ICell ReadCell = row.CreateCell(3);
                ReadCell.SetCellValue((int)item.Read);
                ReadCell.CellStyle = VertStyle;

                r++;
            }

            MemoryStream memory = new();

            workbook.Write(memory);  //memory stream is closed by the Write

            //So, we must create a new stream for output or else an exception will be thrown
            MemoryStream outstream = new(memory.ToArray());
            memory.Dispose();

            return outstream;
        }
        public static MemoryStream ExportExcel(IList<Book> books, string user = "BIRL")
        {

            //This array sets the order of the columns
            var Columns = new string[]
            {
                ColumnNames.BookID,
                ColumnNames.Title,
                ColumnNames.Author,
                ColumnNames.Genre,
                ColumnNames.Have,
                ColumnNames.Read,
                ColumnNames.FirstPublished,
                ColumnNames.Hardcover,
                ColumnNames.Paperback,
                ColumnNames.Kindle,
                ColumnNames.Nook
            };

            if (books == null)
            {
                return null;
            }

            XSSFWorkbook workbook = new();
            var xmlProps = workbook.GetProperties();
            var underlyingProps = xmlProps.ExtendedProperties.GetUnderlyingProperties();
            underlyingProps.Application = "BIRL";
            var coreProps = xmlProps.CoreProperties;
            coreProps.Creator = user;

            ICellStyle VertStyle = workbook.CreateCellStyle();
            VertStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle WrapStyle = workbook.CreateCellStyle();
            WrapStyle.WrapText = true;
            WrapStyle.VerticalAlignment = VerticalAlignment.Top;

            ICellStyle centerStyle = workbook.CreateCellStyle();
            centerStyle.Alignment = HorizontalAlignment.Center;
            centerStyle.VerticalAlignment = VerticalAlignment.Top;

            ISheet excelSheet = workbook.CreateSheet("Books and Media");
            IRow HeaderRow = excelSheet.CreateRow(0);

            //This hash table is used to look up the column numbers by column name
            Hashtable ColHash = new();

            for (int c = 0; c < Columns.Length; c++)
            {
                ColHash.Add(Columns[c], c);
                HeaderRow.CreateCell(c).SetCellValue(Columns[c]);
            }

            //set media header styles and column widths

            HeaderRow.GetCell((int)ColHash[ColumnNames.Hardcover]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Paperback]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Kindle]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Nook]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Have]).CellStyle = centerStyle;
            HeaderRow.GetCell((int)ColHash[ColumnNames.Read]).CellStyle = centerStyle;

            const int MediaWidth = 3 * 256;
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Hardcover], MediaWidth);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Paperback], MediaWidth);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Kindle], MediaWidth);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Nook], MediaWidth);

            //Set column widths.
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Title], 30 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Author], 35 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Genre], 20 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Have], 6 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Read], 6 * 256);
            excelSheet.SetColumnWidth((int)ColHash[ColumnNames.FirstPublished], 14 * 256);


            excelSheet.CreateFreezePane((int)ColHash[ColumnNames.Genre], 1);

            int r = 1;
            ICell cell;

            foreach (var book in books)
            {
                IRow row = excelSheet.CreateRow(r);

                cell = row.CreateCell((int)ColHash[ColumnNames.BookID]);
                cell.CellStyle = VertStyle;
                cell.SetCellValue(book.Bookid);

                cell = row.CreateCell((int)ColHash[ColumnNames.Title]);
                cell.CellStyle = WrapStyle;
                cell.SetCellValue(book.Title);

                cell = row.CreateCell((int)ColHash[ColumnNames.Author]);
                cell.CellStyle = WrapStyle;
                cell.SetCellValue(book.AuthorsConcat);

                cell = row.CreateCell((int)ColHash[ColumnNames.Genre]);
                cell.CellStyle = WrapStyle;
                cell.SetCellValue(book.GenresConcat);

                cell = row.CreateCell((int)ColHash[ColumnNames.Have]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Have);

                cell = row.CreateCell((int)ColHash[ColumnNames.Read]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Read == null ? string.Empty : "X");

                cell = row.CreateCell((int)ColHash[ColumnNames.FirstPublished]);
                cell.SetCellValue(book.Firstpublished);

                cell = row.CreateCell((int)ColHash[ColumnNames.Hardcover]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Hardcover);

                cell = row.CreateCell((int)ColHash[ColumnNames.Paperback]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Paperback);

                cell = row.CreateCell((int)ColHash[ColumnNames.Kindle]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Kindle);

                cell = row.CreateCell((int)ColHash[ColumnNames.Nook]);
                cell.CellStyle = centerStyle;
                cell.SetCellValue(book.Nook);

                r++;
            }

            MemoryStream memory = new();

            workbook.Write(memory);  //memory stream is closed by the Write

            //So, we must create a new stream for output or else an exception will be thrown
            MemoryStream outstream = new(memory.ToArray());
            memory.Dispose();

            return outstream;
        }
        public static MemoryStream ExportXML(List<BooksEx> books)
        {
            if (books == null || books.Count == 0)
            {
                return null;
            }

            XmlDocument returnXml = new();

            returnXml.LoadXml(@"<?xml version=""1.0"" encoding=""utf-8""?>
				<ArrayOfBooks xmlns:xsd=""http://www.w3.org/2001/XMLSchema"" xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xsi:noNamespaceSchemaLocation=""https://birl/Public/Books.xsd"">
				</ArrayOfBooks>");

            foreach (var book in books)
            {
                //Create a Books node
                XmlNode newBook = returnXml.CreateNode("element", "Book", "");
                returnXml.DocumentElement.AppendChild(newBook);
                XmlNode newTitle = returnXml.CreateNode("element", "Title", "");
                newTitle.InnerText = book.Title;
                newBook.AppendChild(newTitle);

                foreach (var author in book.SortedAuthors)
                {
                    XmlNode authorNode = returnXml.CreateNode("element", "Author", "");
                    authorNode.InnerText = author.Authors.Author;
                    newBook.AppendChild(authorNode);
                }

                if (!string.IsNullOrEmpty(book.FirstPublished))
                {
                    XmlNode firstpublished = returnXml.CreateNode("element", "FirstPublished", "");
                    firstpublished.InnerText = book.FirstPublished;
                    newBook.AppendChild(firstpublished);
                }

                if (!string.IsNullOrEmpty(book.Published))
                {
                    XmlNode published = returnXml.CreateNode("element", "Published", "");
                    published.InnerText = book.Published;
                    newBook.AppendChild(published);
                }

                if (!string.IsNullOrEmpty(book.Hardcover))
                {
                    XmlNode Hardcover = returnXml.CreateNode("element", "Hardcover", "");
                    Hardcover.InnerText = "true";
                    newBook.AppendChild(Hardcover);
                }

                if (!string.IsNullOrEmpty(book.Paperback))
                {
                    XmlNode Paperback = returnXml.CreateNode("element", "Paperback", "");
                    Paperback.InnerText = "true";
                    newBook.AppendChild(Paperback);
                }

                if (!string.IsNullOrEmpty(book.Kindle))
                {
                    XmlNode Kindle = returnXml.CreateNode("element", "Kindle", "");
                    Kindle.InnerText = "true";
                    newBook.AppendChild(Kindle);
                }

                if (!string.IsNullOrEmpty(book.Nook))
                {
                    XmlNode Nook = returnXml.CreateNode("element", "Nook", "");
                    Nook.InnerText = "true";
                    newBook.AppendChild(Nook);
                }

                if (book.Acquired != null)
                {
                    XmlNode Acquired = returnXml.CreateNode("element", "Acquired", "");
                    Acquired.InnerText = XmlConvert.ToString((DateTime)book.Acquired, "yyyy-MM-dd");
                    newBook.AppendChild(Acquired);
                }

                if (book.Read != null)
                {
                    XmlNode Read = returnXml.CreateNode("element", "Read", "");
                    Read.InnerText = XmlConvert.ToString((DateTime)book.Read, "yyyy-MM-dd");
                    newBook.AppendChild(Read);
                }

                if (!string.IsNullOrEmpty(book.Isbn))
                {
                    XmlNode ISBN = returnXml.CreateNode("element", "ISBN", "");
                    ISBN.InnerText = book.Isbn;
                    newBook.AppendChild(ISBN);
                }

                if (!string.IsNullOrEmpty(book.Description))
                {
                    XmlNode Description = returnXml.CreateNode("element", "Description", "");
                    Description.InnerText = book.Description;
                    newBook.AppendChild(Description);
                }

                if (!string.IsNullOrEmpty(book.Comments))
                {
                    XmlNode comments = returnXml.CreateNode("element", "Comments", "");
                    comments.InnerText = book.Comments;
                    newBook.AppendChild(comments);
                }

                foreach (var list in book.SortedLists)
                {
                    XmlNode BookList = returnXml.CreateNode("element", "BookList", "");
                    newBook.AppendChild(BookList);
                    XmlNode ListID = returnXml.CreateNode("element", "ListID", "");
                    BookList.AppendChild(ListID);
                    ListID.InnerText = list.ListId;

                    if (list.Rank != null)
                    {
                        XmlNode Rank = returnXml.CreateNode("element", "Rank", "");
                        BookList.AppendChild(Rank);
                        Rank.InnerText = list.Rank.ToString();
                    }
                }

                foreach (var genre in book.SortedGenres)
                {
                    XmlNode genreNode = returnXml.CreateNode("element", "Genre", "");
                    genreNode.InnerText = genre.GenreId;
                    newBook.AppendChild(genreNode);
                }
            }

            MemoryStream memory = new(Encoding.Unicode.GetBytes(returnXml.InnerXml));

            return memory;
        }
    }

    public class BooksEx : Models.Books
    {
        public BooksEx()
        {
        }

        public BooksEx(Models.Books book)
        {
            BookId = book.BookId;
            Title = book.Title;
            Edition = book.Edition;
            FirstPublished = book.FirstPublished;
            Published = book.Published;
            Hardcover = book.Hardcover;
            Paperback = book.Paperback;
            Kindle = book.Kindle;
            Nook = book.Nook;
            Acquired = book.Acquired;
            Read = book.Read;
            Isbn = book.Isbn;
            Comments = book.Comments;
            Description = book.Description;
            Moddate = book.Moddate;
            ThumbnailUrl = book.ThumbnailUrl;
            PreviewUrl = book.PreviewUrl;
            BooksAuthorsLink = book.BooksAuthorsLink;
            BooksGenreLink = book.BooksGenreLink;
            BooksListsLink = book.BooksListsLink;
        }
        public string AuthorsConcat
        {
            get
            {
                if (BooksAuthorsLink != null)
                {
                    StringBuilder sbAuthor = new();

                    foreach (var author in SortedAuthors)
                    {
                        sbAuthor.Append($"{author.Authors.Author};");
                    }

                    return sbAuthor.ToString();
                }
                else
                {
                    return string.Empty;
                }
            }
        }

        public ICollection<BooksAuthorsLink> SortedAuthors
        {
            get
            {
                var qrySortAuthors = from a in BooksAuthorsLink
                                     orderby a.Authors.Author
                                     select a;

                return qrySortAuthors.ToList();
            }
        }

        public ICollection<BooksListsLink> SortedLists
        {
            get
            {
                var qrySortedLists = from l in BooksListsLink
                                     orderby l.ListId
                                     select l;

                return qrySortedLists.ToList();
            }
        }

        public ICollection<BooksGenreLink> SortedGenres
        {
            get
            {
                var qrySortedGenres = from g in BooksGenreLink
                                      orderby g.GenreId
                                      select g;

                return qrySortedGenres.ToList();
            }
        }
    }

    public class ExportModel : BasePageModel
    {
        public List<BooksEx> BooksExList { get; set; }

        private IList<Book> books;

        public string message;

        public ExportModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService) : base(context, configuration, authorizationService)
        {
        }

        [BindProperty(SupportsGet = true)]
        public string ExportType { get; set; }

        private string GetSort(string Column, string SortDir, string User)
        {
            //Look up the sort query for this column from the BIRLCONFIG table
            var qrySort = from c in _context.Birlconfig
                          where c.OwnerId.Equals(User)
                          && c.Configcategory.Equals("SORT")
                          && c.Sortdir.Equals(SortDir)
                          && c.ConfigKey.Equals(Column)
                          select c.ConfigValue;

            return qrySort.FirstOrDefault();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            message = "Export Page";

            if (string.IsNullOrEmpty(ExportType))
            {
                ReportError("Export type is empty.  Must be Booklist, Media, or XML.");
                return Page();
            }

            if (DataOwner.Equals("All"))
            {
                ReportError("Select a specific user before exporting.");
                return Page();
            }

            if (ExportType == "BookList" || ExportType == "Media")
            {
                //Fetch data
                //No filter, default sort for user

                string Sort = GetSort("DEFAULT", "ASC", DataOwner);

                string ErrorDetails = string.Empty;

                try
                {
                    books = BIRLBooksView.GetBooks($"OwnerId = '{DataOwner}'", Sort, _context, out ErrorDetails);
                }
                catch (DbException db)
                {
                    ReportError(db.Message, ErrorDetails);
                    return Page();
                }
                catch (Exception ex)
                {
                    ReportError(ex.Message, ex.StackTrace);
                    return Page();
                }

                if (ExportType == "BookList")
                {
                    return File(Export.ExportExcel(books, _context, User.Identity.Name),
                        Export.MIMETypes.Spreadsheet,
                        "BookList.xlsx");
                }

                if (ExportType == "Media")
                {
                    return File(Export.ExportExcel(books, User.Identity.Name),
                        Export.MIMETypes.Spreadsheet,
                        "BooksAndMedia.xlsx");
                }
            }
            else if (ExportType == "XML")
            {
                var qryBooks = from b in _context.Books
                                .Include(authors => authors.BooksAuthorsLink)
                                    .ThenInclude(a => a.Authors)
                                .Include(lists => lists.BooksListsLink)
                                .Include(genres => genres.BooksGenreLink)
                               where b.OwnerId.Equals(DataOwner)
                               select b;

                BooksExList = new List<BooksEx>();

                foreach (var book in await qryBooks.ToListAsync())
                {
                    BooksExList.Add(new BooksEx(book));
                }

                var qrySortBooks = from b in BooksExList
                                   orderby b.AuthorsConcat.ToLower(), b.Title.ToLower()
                                   select b;

                return File(Export.ExportXML(qrySortBooks.ToList()), Export.MIMETypes.XMLFile, "Booklist.xml");
            }
            else
            {
                message = $"Unhandled export type: {ExportType}";
            }

            return Page();
        }
    }
}
