using BIRL.Pages.Authors;
using BIRL.Pages.Booklists;
using BIRL.Pages.Books;
using BIRL.Pages.Genres;
using Microsoft.Data.SqlClient;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Collections;
using System.Data;
using System.Text;
using System.Xml;

namespace BIRL.Pages.Reports;

public static class Export
{
    //The names of the columns as they appear in the spreadsheet
    private static class ColumnNames
    {
        public static readonly string BookID = "ID";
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
        public static readonly string Rank = "Rank";
        public static readonly string Acquired = "Acquired";
        public static readonly string Have = "Have";
        public static readonly string Read = "Read";
        public static readonly string ISBN = "ISBN";
        //public static readonly string ModDate = "ModDate";
        public static readonly string NumLists = "Lists";
    }

    public static class MIMETypes
    {
        public const string Spreadsheet = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        public const string XMLFile = "application/xhtml+xml";
    }
    public static MemoryStream ExportExcel(BookEx[] books, BIRLContext _context, string Header, string user = "BIRL")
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
                //ColumnNames.ModDate,
                ColumnNames.NumLists
        };

        if (books is null || books.Length == 0)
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

        ICellStyle rightStyle = workbook.CreateCellStyle();
        rightStyle.VerticalAlignment = VerticalAlignment.Top;
        rightStyle.Alignment = HorizontalAlignment.Right;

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

        //ICellStyle headerStyle = workbook.CreateCellStyle();
        //headerStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
        //headerStyle.FillPattern = FillPattern.ThinBackwardDiagonals;

        ISheet excelSheet = workbook.CreateSheet("Booklist");

        //This hash table is used to look up the column numbers by column name
        Hashtable ColHash = [];
        IRow HeaderRow = excelSheet.CreateRow(0);

        for (int c = 0; c < Columns.Length; c++)
        {
            ColHash.Add(Columns[c], c);
            var headerCell = HeaderRow.CreateCell(c);
            headerCell.SetCellValue(Columns[c]);
            //headerCell.CellStyle = headerStyle;
        }

        HeaderRow.GetCell((int)ColHash[ColumnNames.BookID]).CellStyle = rightStyle;

        //set media header styles and column widths

        HeaderRow.GetCell((int)ColHash[ColumnNames.Hardcover]).CellStyle = centerStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.Paperback]).CellStyle = centerStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.Kindle]).CellStyle = centerStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.Nook]).CellStyle = centerStyle;
        //HeaderRow.GetCell((int)ColHash[ColumnNames.ModDate]).CellStyle = centerStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.Read]).CellStyle = centerStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.Acquired]).CellStyle = centerStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.NumLists]).CellStyle = rightStyle;

        const int MediaWidth = 3 * 256;
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Hardcover], MediaWidth);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Paperback], MediaWidth);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Kindle], MediaWidth);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Nook], MediaWidth);

        excelSheet.CreateFreezePane((int)ColHash[ColumnNames.Genre], 1);

        //Set column widths.
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Title], 30 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Author], 25 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Genre], 20 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.FirstPublished], 14 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Published], 14 * 256);

        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Acquired], 12 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Read], 12 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.ISBN], 18 * 256);

        //excelSheet.SetColumnWidth((int)ColHash[ColumnNames.ModDate], 20 * 256);

        //Add headers for the booklists

        var qryLists = from l in _context.Lists
                       where l.OwnerId.Equals(books[0].Ownerid)
                       orderby l.ListName
                       select l.ListName;

        int col = Columns.Length;

        foreach (string ListName in qryLists)
        {
            ColHash.Add(ListName, col);

            ICell ListCell = HeaderRow.CreateCell(col);
            ListCell.CellStyle = centerStyle;
            ListCell.SetCellValue(ListName);

            col++;
        }

        excelSheet.Header.Center = "&\"Arial Black,Regular\"&12" + (string.IsNullOrEmpty(Header) ? "Books" : Header.Replace("&", "&&"));
        excelSheet.Footer.Center = $"Page {HeaderFooter.Page} of {HeaderFooter.NumPages}";
        excelSheet.Footer.Right = DateTime.Now.ToString("g");

        excelSheet.PrintSetup.Landscape = true; //Must be set before RepeatingRows
        excelSheet.RepeatingRows = new NPOI.SS.Util.CellRangeAddress(0, 0, 0, col);

        excelSheet.SetMargin(MarginType.LeftMargin, 0.25);
        excelSheet.SetMargin(MarginType.RightMargin, 0.25);
        excelSheet.SetMargin(MarginType.TopMargin, 0.75);
        excelSheet.SetMargin(MarginType.BottomMargin, 0.75);

        var printSetup = (XSSFPrintSetup)excelSheet.PrintSetup;
        printSetup.PageOrder = PageOrder.OVER_THEN_DOWN;
        //printSetup.PaperSize = (short)PaperSize.US_Statement;  //Don't ask why, but this properly sets Legal size.  PaperSize.US_Legal doesn't.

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

            if (book.Acquired.HasValue)
            {
                cell.SetCellValue(book.Acquired.Value);
            }

            cell = row.CreateCell((int)ColHash[ColumnNames.Read]);
            cell.CellStyle = dateStyle;

            if (book.Read.HasValue)
            {
                cell.SetCellValue(book.Read.Value);
            }

            cell = row.CreateCell((int)ColHash[ColumnNames.ISBN]);
            cell.CellStyle = VertStyle;
            cell.SetCellValue(book.Isbn);

            //cell = row.CreateCell((int)ColHash[ColumnNames.ModDate]);
            //cell.CellStyle = longdateStyle;
            //cell.SetCellValue((DateTime)book.Moddate);

            cell = row.CreateCell((int)ColHash[ColumnNames.NumLists]);
            cell.CellStyle = rightStyle;
            cell.SetCellValue((int)book.Numlists);

            //Populate the booklists

            foreach (var list in book.Lists)
            {
                cell = row.CreateCell((int)ColHash[list.ListName]);
                cell.CellStyle = centerStyle;

                if (list.Rank.HasValue)
                {
                    cell.SetCellValue(list.Rank.Value);
                }
                else
                {
                    cell.SetCellValue("X");
                }
            }

            r++;
        }

        foreach (string ListName in qryLists)
        {
            excelSheet.AutoSizeColumn((int)ColHash[ListName]);
        }

        MemoryStream memory = new();

        workbook.Write(memory);  //memory stream is closed by the Write

        //So, we must create a new stream for output or else an exception will be thrown
        MemoryStream outstream = new(memory.ToArray());
        memory.Dispose();

        return outstream;
    }
    public static MemoryStream ExportExcel(BookEx[] books, string Header, string user = "BIRL")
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
                ColumnNames.Rank,
                ColumnNames.Acquired,
                ColumnNames.Read,
                ColumnNames.ISBN,
                //ColumnNames.ModDate,
        };

        if (books is null || books.Length == 0)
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

        ICellStyle rightStyle = workbook.CreateCellStyle();
        rightStyle.VerticalAlignment = VerticalAlignment.Top;
        rightStyle.Alignment = HorizontalAlignment.Right;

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

        //ICellStyle headerStyle = workbook.CreateCellStyle();
        //headerStyle.FillForegroundColor = IndexedColors.Grey25Percent.Index;
        //headerStyle.FillPattern = FillPattern.ThinBackwardDiagonals;

        ISheet excelSheet = workbook.CreateSheet("Booklist");

        //This hash table is used to look up the column numbers by column name
        Hashtable ColHash = [];
        IRow HeaderRow = excelSheet.CreateRow(0);

        for (int c = 0; c < Columns.Length; c++)
        {
            ColHash.Add(Columns[c], c);
            var headerCell = HeaderRow.CreateCell(c);
            headerCell.SetCellValue(Columns[c]);
            //headerCell.CellStyle = headerStyle;
        }

        HeaderRow.GetCell((int)ColHash[ColumnNames.BookID]).CellStyle = rightStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.Rank]).CellStyle = rightStyle;

        //set media header styles and column widths

        HeaderRow.GetCell((int)ColHash[ColumnNames.Hardcover]).CellStyle = centerStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.Paperback]).CellStyle = centerStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.Kindle]).CellStyle = centerStyle;
        HeaderRow.GetCell((int)ColHash[ColumnNames.Nook]).CellStyle = centerStyle;
        //HeaderRow.GetCell((int)ColHash[ColumnNames.ModDate]).CellStyle = centerStyle;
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
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Author], 25 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Genre], 20 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.FirstPublished], 14 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Published], 14 * 256);

        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Acquired], 12 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Read], 12 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.ISBN], 18 * 256);

        //excelSheet.SetColumnWidth((int)ColHash[ColumnNames.ModDate], 20 * 256);

        excelSheet.Header.Center = "&\"Arial Black,Regular\"&12" + (string.IsNullOrEmpty(Header) ? "Books" : Header.Replace("&", "&&"));
        excelSheet.Footer.Center = $"Page {HeaderFooter.Page} of {HeaderFooter.NumPages}";
        excelSheet.Footer.Right = DateTime.Now.ToString("g");

        excelSheet.PrintSetup.Landscape = true; //Must be set before RepeatingRows
        excelSheet.RepeatingRows = new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 16);

        excelSheet.SetMargin(MarginType.LeftMargin, 0.25);
        excelSheet.SetMargin(MarginType.RightMargin, 0.25);
        excelSheet.SetMargin(MarginType.TopMargin, 0.75);
        excelSheet.SetMargin(MarginType.BottomMargin, 0.75);

        var printSetup = (XSSFPrintSetup)excelSheet.PrintSetup;
        printSetup.PageOrder = PageOrder.OVER_THEN_DOWN;
        //printSetup.PaperSize = (short)PaperSize.US_Statement;  //Don't ask why, but this properly sets Legal size.  PaperSize.US_Legal doesn't.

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

            cell = row.CreateCell((int)ColHash[ColumnNames.Rank]);
            cell.CellStyle = rightStyle;
            if (book.Lists[0].Rank.HasValue)
                cell.SetCellValue((int)book.Lists[0].Rank.Value);

            cell = row.CreateCell((int)ColHash[ColumnNames.Acquired]);
            cell.CellStyle = dateStyle;

            if (book.Acquired.HasValue)
            {
                cell.SetCellValue(book.Acquired.Value);
            }

            cell = row.CreateCell((int)ColHash[ColumnNames.Read]);
            cell.CellStyle = dateStyle;

            if (book.Read.HasValue)
            {
                cell.SetCellValue(book.Read.Value);
            }

            cell = row.CreateCell((int)ColHash[ColumnNames.ISBN]);
            cell.CellStyle = VertStyle;
            cell.SetCellValue(book.Isbn);

            //cell = row.CreateCell((int)ColHash[ColumnNames.ModDate]);
            //cell.CellStyle = longdateStyle;
            //cell.SetCellValue((DateTime)book.Moddate);

            r++;
        }

        MemoryStream memory = new();

        workbook.Write(memory);  //memory stream is closed by the Write

        //So, we must create a new stream for output or else an exception will be thrown
        MemoryStream outstream = new(memory.ToArray());
        memory.Dispose();

        return outstream;
    }
    public static MemoryStream ExportExcel(BooksAndAuthors[] books, BIRLContext _context, string Header, string user = "BIRL")
    {
        //This array sets the order of the columns
        var Columns = new string[]
        {
                ColumnNames.BookID,
                ColumnNames.Title,
                ColumnNames.Author,
                ColumnNames.FirstPublished,
                ColumnNames.Acquired,
                ColumnNames.Read,
                ColumnNames.NumLists
        };

        if (books is null || books.Length == 0)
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

        ICreationHelper helper = workbook.GetCreationHelper();

        ICellStyle rightStyle = workbook.CreateCellStyle();
        rightStyle.VerticalAlignment = VerticalAlignment.Top;
        rightStyle.Alignment = HorizontalAlignment.Right;

        ICellStyle VertStyle = workbook.CreateCellStyle();
        VertStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle centerStyle = workbook.CreateCellStyle();
        centerStyle.Alignment = HorizontalAlignment.Center;
        centerStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle WrapStyle = workbook.CreateCellStyle();
        WrapStyle.WrapText = true;
        WrapStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle dateStyle = workbook.CreateCellStyle();
        dateStyle.DataFormat = helper.CreateDataFormat().GetFormat("mm/dd/yyyy");
        dateStyle.VerticalAlignment = VerticalAlignment.Top;

        //This hash table is used to look up the column numbers by column name
        Hashtable ColHash = [];
        IRow HeaderRow = excelSheet.CreateRow(0);

        for (int c = 0; c < Columns.Length; c++)
        {
            ColHash.Add(Columns[c], c);
            HeaderRow.CreateCell(c).SetCellValue(Columns[c]);
        }

        excelSheet.CreateFreezePane(3, 1);

        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Title], 30 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Author], 25 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.FirstPublished], 14 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Acquired], 12 * 256);
        excelSheet.SetColumnWidth((int)ColHash[ColumnNames.Read], 12 * 256);

        //Add headers for the booklists

        var qryLists = from l in _context.Lists
                       where l.OwnerId.Equals(books[0].Ownerid)
                       orderby l.ListName
                       select l.ListName;

        int col = Columns.Length;

        foreach (string ListName in qryLists)
        {
            ColHash.Add(ListName, col);

            ICell ListCell = HeaderRow.CreateCell(col);
            ListCell.CellStyle = centerStyle;
            ListCell.SetCellValue(ListName);
            col++;
        }

        HeaderRow.GetCell((int)ColHash[ColumnNames.BookID]).CellStyle = rightStyle;

        excelSheet.Header.Center = "&\"Arial Black,Regular\"&12" + (string.IsNullOrEmpty(Header) ? "Books" : Header.Replace("&", "&&"));
        excelSheet.Footer.Center = $"Page {HeaderFooter.Page} of {HeaderFooter.NumPages}";
        excelSheet.Footer.Right = DateTime.Now.ToString("g");

        excelSheet.PrintSetup.Landscape = true; //Must be set before RepeatingRows
        excelSheet.RepeatingRows = new NPOI.SS.Util.CellRangeAddress(0, 0, 0, col);

        excelSheet.SetMargin(MarginType.LeftMargin, 0.25);
        excelSheet.SetMargin(MarginType.RightMargin, 0.25);
        excelSheet.SetMargin(MarginType.TopMargin, 0.75);
        excelSheet.SetMargin(MarginType.BottomMargin, 0.75);

        var printSetup = (XSSFPrintSetup)excelSheet.PrintSetup;
        printSetup.PageOrder = PageOrder.OVER_THEN_DOWN;
        //printSetup.PaperSize = (short)PaperSize.US_Statement;

        int r = 1;

        ICell cell;

        var lstBooksForUser = _context.BooksListsLinks.Include(list => list.List).Where(o => o.OwnerId.Equals(books[0].Ownerid)).ToList();

        foreach (var book in books)
        {
            IRow row = excelSheet.CreateRow(r);

            cell = row.CreateCell((int)ColHash[ColumnNames.BookID]);
            cell.SetCellValue(book.Bookid);
            cell.CellStyle = VertStyle;

            cell = row.CreateCell((int)ColHash[ColumnNames.Title]);
            cell.SetCellValue(book.Title);
            cell.CellStyle = WrapStyle;

            cell = row.CreateCell((int)ColHash[ColumnNames.Author]);
            cell.SetCellValue(book.authors[0].AuthorName);
            cell.CellStyle = WrapStyle;

            cell = row.CreateCell((int)ColHash[ColumnNames.FirstPublished]);
            cell.SetCellValue(book.Firstpublished);
            cell.CellStyle = VertStyle;

            cell = row.CreateCell((int)ColHash[ColumnNames.NumLists]);
            cell.SetCellValue((int)book.Numlists);
            cell.CellStyle = VertStyle;

            cell = row.CreateCell((int)ColHash[ColumnNames.Acquired]);
            if (book.Acquired is not null)
            {
                cell.SetCellValue((DateTime)book.Acquired);
            }
            cell.CellStyle = dateStyle;

            cell = row.CreateCell((int)ColHash[ColumnNames.Read]);
            if (book.Read is not null)
            {
                cell.SetCellValue((DateTime)book.Read);
            }
            cell.CellStyle = dateStyle;

            //Populate the booklists

            foreach (BooksListsLink list in lstBooksForUser.Where(b => b.BookId.Equals(book.Bookid)))
            {
                cell = row.CreateCell((int)ColHash[list.List.ListName]);
                cell.CellStyle = centerStyle;

                if (list.Rank.HasValue)
                {
                    cell.SetCellValue(list.Rank.Value);
                }
                else
                {
                    cell.SetCellValue("X");
                }
            }

            r++;
        }

        foreach (string ListName in qryLists)
        {
            excelSheet.AutoSizeColumn((int)ColHash[ListName]);
        }

        MemoryStream memory = new();

        workbook.Write(memory);  //memory stream is closed by the Write

        //So, we must create a new stream for output or else an exception will be thrown
        MemoryStream outstream = new(memory.ToArray());
        memory.Dispose();

        return outstream;

    }
    public static MemoryStream ExportExcel(BirlBooksByAuthor[] Items, string Header, string user = "BIRL")
    {
        if (Items is null || Items.Length == 0)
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

        ICellStyle rightStyle = workbook.CreateCellStyle();
        rightStyle.Alignment = HorizontalAlignment.Right;
        rightStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle WrapStyle = workbook.CreateCellStyle();
        WrapStyle.WrapText = true;
        WrapStyle.VerticalAlignment = VerticalAlignment.Top;

        excelSheet.SetColumnWidth(0, 20 * 256);

        ICell cell;

        IRow HeaderRow = excelSheet.CreateRow(0);
        HeaderRow.CreateCell(0).SetCellValue("Author");

        cell = HeaderRow.CreateCell(1);
        cell.SetCellValue("# Books");
        cell.CellStyle = rightStyle;

        cell = HeaderRow.CreateCell(2);
        cell.SetCellValue("Have");
        cell.CellStyle = rightStyle;

        cell = HeaderRow.CreateCell(3);
        cell.SetCellValue("Read");
        cell.CellStyle = rightStyle;

        excelSheet.CreateFreezePane(1, 1);

        int r = 1;

        foreach (var item in Items)
        {
            IRow row = excelSheet.CreateRow(r);

            ICell AuthorCell = row.CreateCell(0);
            AuthorCell.SetCellValue(item.AuthorName);
            AuthorCell.CellStyle = WrapStyle;

            ICell NumbooksCell = row.CreateCell(1);
            NumbooksCell.SetCellValue((int)item.NumBooks);
            NumbooksCell.CellStyle = VertStyle;

            ICell HaveCell = row.CreateCell(2);
            HaveCell.SetCellValue((int)item.NumAcquired);
            HaveCell.CellStyle = VertStyle;

            ICell ReadCell = row.CreateCell(3);
            ReadCell.SetCellValue((int)item.NumRead);
            ReadCell.CellStyle = VertStyle;

            r++;
        }

        excelSheet.Header.Center = "&\"Arial Black,Regular\"&12" + (string.IsNullOrEmpty(Header) ? "Books" : Header.Replace("&", "&&"));
        excelSheet.Footer.Center = $"Page {HeaderFooter.Page} of {HeaderFooter.NumPages}";
        excelSheet.Footer.Right = DateTime.Now.ToString("g");

        excelSheet.PrintSetup.Landscape = false; //Must be set before RepeatingRows
        excelSheet.RepeatingRows = new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 3);

        excelSheet.SetMargin(MarginType.LeftMargin, 0.25);
        excelSheet.SetMargin(MarginType.RightMargin, 0.25);
        excelSheet.SetMargin(MarginType.TopMargin, 0.75);
        excelSheet.SetMargin(MarginType.BottomMargin, 0.75);

        var printSetup = (XSSFPrintSetup)excelSheet.PrintSetup;
        printSetup.PageOrder = PageOrder.OVER_THEN_DOWN;

        MemoryStream memory = new();

        workbook.Write(memory);  //memory stream is closed by the Write

        //So, we must create a new stream for output or else an exception will be thrown
        MemoryStream outstream = new(memory.ToArray());
        memory.Dispose();

        return outstream;
    }
    public static MemoryStream ExportXML(IList<BooksExport> books)
    {
        if (books is null || books.Count == 0)
        {
            //Nothing to export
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

            foreach (var author in book.Authors)
            {
                XmlNode authorNode = returnXml.CreateNode("element", "Author", "");
                newBook.AppendChild(authorNode);
                XmlNode Name = returnXml.CreateNode("element", "Name", "");
                authorNode.AppendChild(Name);
                Name.InnerText = author.Authorname;

                if (!string.IsNullOrEmpty(author.AKA))
                {
                    XmlNode AKA = returnXml.CreateNode("element", "AKA", "");
                    authorNode.AppendChild(AKA);
                    AKA.InnerText = author.AKA;
                }
            }

            if (!string.IsNullOrEmpty(book.Firstpublished))
            {
                XmlNode firstpublished = returnXml.CreateNode("element", "FirstPublished", "");
                firstpublished.InnerText = book.Firstpublished;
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

            if (book.Acquired is not null)
            {
                XmlNode Acquired = returnXml.CreateNode("element", "Acquired", "");
                Acquired.InnerText = XmlConvert.ToString((DateTime)book.Acquired, "yyyy-MM-dd");
                newBook.AppendChild(Acquired);
            }

            if (book.Read is not null)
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

            foreach (var list in book.Booklists)
            {
                XmlNode BookList = returnXml.CreateNode("element", "BookList", "");
                newBook.AppendChild(BookList);
                XmlNode ListID = returnXml.CreateNode("element", "ListID", "");
                BookList.AppendChild(ListID);
                ListID.InnerText = list.Listname;

                if (list.Rank.HasValue)
                {
                    XmlNode Rank = returnXml.CreateNode("element", "Rank", "");
                    BookList.AppendChild(Rank);
                    Rank.InnerText = list.Rank.Value.ToString();
                }
            }

            foreach (var genre in book.Genres)
            {
                XmlNode genreNode = returnXml.CreateNode("element", "Genre", "");
                genreNode.InnerText = genre.Genrename;
                newBook.AppendChild(genreNode);
            }

            if (!string.IsNullOrEmpty(book.ThumbnailUrl))
            {
                XmlNode thumbnail = returnXml.CreateNode("element", "Thumbnail", "");
                thumbnail.InnerText = book.ThumbnailUrl;
                newBook.AppendChild(thumbnail);
            }

            if (!string.IsNullOrEmpty(book.PreviewUrl))
            {
                XmlNode preview = returnXml.CreateNode("element", "Preview", "");
                preview.InnerText = book.PreviewUrl;
                newBook.AppendChild(preview);
            }
        }

        MemoryStream memory = new(Encoding.Unicode.GetBytes(returnXml.InnerXml));

        return memory;
    }
    public static MemoryStream ExportExcel(AuthorItem[] authors, string Header, string user = "BIRL")
    {
        if (authors is null || authors.Length == 0)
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

        ISheet excelSheet = workbook.CreateSheet("Authors");

        ICellStyle VertStyle = workbook.CreateCellStyle();
        VertStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle rightStyle = workbook.CreateCellStyle();
        rightStyle.Alignment = HorizontalAlignment.Right;
        rightStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle WrapStyle = workbook.CreateCellStyle();
        WrapStyle.WrapText = true;
        WrapStyle.VerticalAlignment = VerticalAlignment.Top;

        excelSheet.SetColumnWidth(0, 10 * 256);
        excelSheet.SetColumnWidth(1, 30 * 256);
        excelSheet.SetColumnWidth(2, 10 * 256);
        excelSheet.SetColumnWidth(3, 10 * 256);
        excelSheet.SetColumnWidth(4, 7 * 256);
        excelSheet.SetColumnWidth(5, 50 * 256);

        ICell cell;

        IRow HeaderRow = excelSheet.CreateRow(0);

        cell = HeaderRow.CreateCell(0);
        cell.SetCellValue("ID");
        cell.CellStyle = rightStyle;

        cell = HeaderRow.CreateCell(1);
        cell.SetCellValue("Name");

        cell = HeaderRow.CreateCell(2);
        cell.SetCellValue("Born");

        cell = HeaderRow.CreateCell(3);
        cell.SetCellValue("Died");

        cell = HeaderRow.CreateCell(4);
        cell.SetCellValue("Books");
        cell.CellStyle = rightStyle;

        cell = HeaderRow.CreateCell(5);
        cell.SetCellValue("Description");

        excelSheet.CreateFreezePane(1, 1);

        int r = 1;

        foreach (var item in authors)
        {
            IRow row = excelSheet.CreateRow(r);

            ICell IDCell = row.CreateCell(0);
            IDCell.SetCellValue(item.AuthorId);
            IDCell.CellStyle = rightStyle;

            ICell NameCell = row.CreateCell(1);
            NameCell.SetCellValue(item.AuthorName);
            NameCell.CellStyle = VertStyle;

            ICell BornCell = row.CreateCell(2);
            BornCell.SetCellValue(item.Born);
            BornCell.CellStyle = VertStyle;

            ICell DiedCell = row.CreateCell(3);
            DiedCell.SetCellValue(item.Died);
            DiedCell.CellStyle = VertStyle;

            ICell BooksCell = row.CreateCell(4);
            BooksCell.SetCellValue(item.NumBooks);
            BooksCell.CellStyle = rightStyle;

            ICell DescriptionCell = row.CreateCell(5);
            DescriptionCell.SetCellValue(item.Description);
            DescriptionCell.CellStyle = WrapStyle;

            r++;
        }

        excelSheet.Header.Center = "&\"Arial Black,Regular\"&12" + (string.IsNullOrEmpty(Header) ? "Books" : Header.Replace("&", "&&"));
        excelSheet.Footer.Center = $"Page {HeaderFooter.Page} of {HeaderFooter.NumPages}";
        excelSheet.Footer.Right = DateTime.Now.ToString("g");

        excelSheet.PrintSetup.Landscape = true; //Must be set before RepeatingRows
        excelSheet.RepeatingRows = new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 3);

        excelSheet.SetMargin(MarginType.LeftMargin, 0.25);
        excelSheet.SetMargin(MarginType.RightMargin, 0.25);
        excelSheet.SetMargin(MarginType.TopMargin, 0.75);
        excelSheet.SetMargin(MarginType.BottomMargin, 0.75);

        var printSetup = (XSSFPrintSetup)excelSheet.PrintSetup;
        printSetup.PageOrder = PageOrder.OVER_THEN_DOWN;

        workbook.SetPrintArea(0, 0, 5, 0, r);

        MemoryStream memory = new();

        workbook.Write(memory);  //memory stream is closed by the Write

        //So, we must create a new stream for output or else an exception will be thrown
        MemoryStream outstream = new(memory.ToArray());
        memory.Dispose();

        return outstream;

    }
    public static MemoryStream ExportExcel(BooklistItem[] booklists, string Header, string user = "BIRL")
    {
        if (booklists is null || booklists.Length == 0)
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

        ISheet excelSheet = workbook.CreateSheet("Book Lists");

        ICellStyle VertStyle = workbook.CreateCellStyle();
        VertStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle rightStyle = workbook.CreateCellStyle();
        rightStyle.Alignment = HorizontalAlignment.Right;
        rightStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle centerStyle = workbook.CreateCellStyle();
        centerStyle.Alignment = HorizontalAlignment.Center;
        centerStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle WrapStyle = workbook.CreateCellStyle();
        WrapStyle.WrapText = true;
        WrapStyle.VerticalAlignment = VerticalAlignment.Top;

        excelSheet.SetColumnWidth(0, 10 * 256);
        excelSheet.SetColumnWidth(1, 20 * 256);
        excelSheet.SetColumnWidth(2, 50 * 256);
        excelSheet.SetColumnWidth(3, 15 * 256);
        excelSheet.SetColumnWidth(4, 10 * 256);
        excelSheet.SetColumnWidth(5, 50 * 256);

        ICell cell;

        IRow HeaderRow = excelSheet.CreateRow(0);

        cell = HeaderRow.CreateCell(0);
        cell.SetCellValue("ID");
        cell.CellStyle = rightStyle;

        cell = HeaderRow.CreateCell(1);
        cell.SetCellValue("Name");

        cell = HeaderRow.CreateCell(2);
        cell.SetCellValue("Description");

        cell = HeaderRow.CreateCell(3);
        cell.SetCellValue("Completed");
        cell.CellStyle = centerStyle;

        cell = HeaderRow.CreateCell(4);
        cell.SetCellValue("Books");
        cell.CellStyle = rightStyle;

        cell = HeaderRow.CreateCell(5);
        cell.SetCellValue("Url");

        excelSheet.CreateFreezePane(1, 1);

        int r = 1;

        foreach (var item in booklists)
        {
            IRow row = excelSheet.CreateRow(r);

            ICell ListIDCell = row.CreateCell(0);
            ListIDCell.SetCellValue(item.Listid);
            ListIDCell.CellStyle = rightStyle;

            ICell ListNameCell = row.CreateCell(1);
            ListNameCell.SetCellValue(item.Listname);
            ListNameCell.CellStyle = VertStyle;

            ICell DescriptionCell = row.CreateCell(2);
            DescriptionCell.SetCellValue(item.Description);
            DescriptionCell.CellStyle = VertStyle;

            ICell StatusCell = row.CreateCell(3);
            StatusCell.SetCellValue(item.Completed);
            StatusCell.CellStyle = centerStyle;

            ICell BooksCell = row.CreateCell(4);
            BooksCell.SetCellValue((int)item.NumBooks);
            BooksCell.CellStyle = rightStyle;

            ICell UrlCell = row.CreateCell(5);
            UrlCell.SetCellValue(item.Listurl);
            UrlCell.CellStyle = VertStyle;

            r++;
        }

        excelSheet.Header.Center = "&\"Arial Black,Regular\"&12" + (string.IsNullOrEmpty(Header) ? "Books" : Header.Replace("&", "&&"));
        excelSheet.Footer.Center = $"Page {HeaderFooter.Page} of {HeaderFooter.NumPages}";
        excelSheet.Footer.Right = DateTime.Now.ToString("g");

        excelSheet.PrintSetup.Landscape = false; //Must be set before RepeatingRows
        excelSheet.RepeatingRows = new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 3);

        excelSheet.SetMargin(MarginType.LeftMargin, 0.25);
        excelSheet.SetMargin(MarginType.RightMargin, 0.25);
        excelSheet.SetMargin(MarginType.TopMargin, 0.75);
        excelSheet.SetMargin(MarginType.BottomMargin, 0.75);

        var printSetup = (XSSFPrintSetup)excelSheet.PrintSetup;
        printSetup.PageOrder = PageOrder.OVER_THEN_DOWN;

        workbook.SetPrintArea(0, 0, 3, 0, r); //Do not print the Url in column 4

        MemoryStream memory = new();

        workbook.Write(memory);  //memory stream is closed by the Write

        //So, we must create a new stream for output or else an exception will be thrown
        MemoryStream outstream = new(memory.ToArray());
        memory.Dispose();

        return outstream;

    }
    public static MemoryStream ExportExcel(GenreItem[] genres, string Header, string user = "BIRL")
    {
        if (genres is null || genres.Length == 0)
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

        ISheet excelSheet = workbook.CreateSheet("Book Lists");

        ICellStyle VertStyle = workbook.CreateCellStyle();
        VertStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle rightStyle = workbook.CreateCellStyle();
        rightStyle.Alignment = HorizontalAlignment.Right;
        rightStyle.VerticalAlignment = VerticalAlignment.Top;

        ICellStyle WrapStyle = workbook.CreateCellStyle();
        WrapStyle.WrapText = true;
        WrapStyle.VerticalAlignment = VerticalAlignment.Top;

        excelSheet.SetColumnWidth(0, 10 * 256);
        excelSheet.SetColumnWidth(1, 20 * 256);
        excelSheet.SetColumnWidth(2, 10 * 256);

        ICell cell;

        IRow HeaderRow = excelSheet.CreateRow(0);

        cell = HeaderRow.CreateCell(0);
        cell.SetCellValue("ID");
        cell.CellStyle = rightStyle;

        cell = HeaderRow.CreateCell(1);
        cell.SetCellValue("Name");

        cell = HeaderRow.CreateCell(2);
        cell.SetCellValue("Books");
        cell.CellStyle = rightStyle;

        excelSheet.CreateFreezePane(1, 1);

        int r = 1;

        foreach (var item in genres)
        {
            IRow row = excelSheet.CreateRow(r);

            ICell IDCell = row.CreateCell(0);
            IDCell.SetCellValue(item.GenreId);
            IDCell.CellStyle = rightStyle;

            ICell NameCell = row.CreateCell(1);
            NameCell.SetCellValue(item.GenreName);
            NameCell.CellStyle = VertStyle;

            ICell BooksCell = row.CreateCell(2);
            BooksCell.SetCellValue(item.NumBooks);
            BooksCell.CellStyle = rightStyle;

            r++;
        }

        excelSheet.Header.Center = "&\"Arial Black,Regular\"&12" + (string.IsNullOrEmpty(Header) ? "Books" : Header.Replace("&", "&&"));
        excelSheet.Footer.Center = $"Page {HeaderFooter.Page} of {HeaderFooter.NumPages}";
        excelSheet.Footer.Right = DateTime.Now.ToString("g");

        excelSheet.PrintSetup.Landscape = false; //Must be set before RepeatingRows
        excelSheet.RepeatingRows = new NPOI.SS.Util.CellRangeAddress(0, 0, 0, 3);

        excelSheet.SetMargin(MarginType.LeftMargin, 0.25);
        excelSheet.SetMargin(MarginType.RightMargin, 0.25);
        excelSheet.SetMargin(MarginType.TopMargin, 0.75);
        excelSheet.SetMargin(MarginType.BottomMargin, 0.75);

        var printSetup = (XSSFPrintSetup)excelSheet.PrintSetup;
        printSetup.PageOrder = PageOrder.OVER_THEN_DOWN;

        workbook.SetPrintArea(0, 0, 2, 0, r);

        MemoryStream memory = new();

        workbook.Write(memory);  //memory stream is closed by the Write

        //So, we must create a new stream for output or else an exception will be thrown
        MemoryStream outstream = new(memory.ToArray());
        memory.Dispose();

        return outstream;

    }

}

public class AuthorsExport
{
    public int Authorid;
    public string Authorname;
    public string AKA;
    public AuthorsExport()
    { }
}
public class BookListsExport
{
    public int Listid;
    public string Listname;
    public int? Rank;
    public BookListsExport() { }

    public BookListsExport(List inList)
    {
        Listid = inList.ListId;
        Listname = inList.ListName;
    }
}
public class GenresExport
{
    public int Genreid;
    public string Genrename;
    public GenresExport() { }
    public GenresExport(Genre inGenre)
    {
        Genreid = inGenre.GenreId;
        Genrename = inGenre.GenreName;
    }

}
public class BooksExport
{
    public int Bookid;
    public string Title;
    public string Edition;
    public string Firstpublished;
    public string Published;
    public string Hardcover;
    public string Paperback;
    public string Kindle;
    public string Nook;
    public DateTime? Acquired;
    public DateTime? Read;
    public string Isbn;
    public string Comments;
    public string Description;
    public DateTime? Moddate;
    public string ThumbnailUrl;
    public string PreviewUrl;
    public string AuthorsConcat;
    public List<AuthorsExport> Authors;
    public List<BookListsExport> Booklists;
    public List<GenresExport> Genres;

    public BooksExport()
    {
    }

    public BooksExport(Book book)
    {
        Bookid = book.BookId;
        Title = book.Title;
        Edition = book.Edition;
        Firstpublished = book.FirstPublished;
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
        Moddate = book.ModDate;
        ThumbnailUrl = book.ThumbnailUrl;
        PreviewUrl = book.PreviewUrl;

        Authors = [];

        foreach (var author in book.BooksAuthorsLinks)
        {
            Authors.Add(new AuthorsExport
            {
                Authorid = author.Author.AuthorId,
                Authorname = author.Author.AuthorName,
                AKA = author.Author.Aka
            });
        }

        Booklists = [];

        foreach (var list in book.BooksListsLinks)
        {
            Booklists.Add(new BookListsExport
            {
                Listid = list.List.ListId,
                Listname = list.List.ListName,
                Rank = list.Rank
            });
        }

        Genres = [];

        foreach (var genre in book.BooksGenreLinks)
        {
            Genres.Add(new GenresExport
            {
                Genreid = genre.Genre.GenreId,
                Genrename = genre.Genre.GenreName
            });
        }

        Authors.Sort((a, b) => a.Authorname.CompareTo(b.Authorname));
        Booklists.Sort((a, b) => a.Listname.CompareTo(b.Listname));
        Genres.Sort((a, b) => a.Genrename.CompareTo(b.Genrename));

        StringBuilder sbAuthors = new();

        foreach (var author in Authors)
        {
            sbAuthors.Append($"{author.Authorname}; ");
        }

        AuthorsConcat = sbAuthors.ToString();
    }
}

public class ExportModel : BasePageModel
{
    public ExportModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, ILogger<ExportModel> logger, IOptionsValues options)
        : base(context, configuration, authorizationService, logger)
    {
        _options = options;
    }
    public List<BooksExport> BooksExList { get; set; }

    private BookEx[] books;

    [BindProperty(SupportsGet = true)]
    public string ExportType { get; set; }

    private string GetSort(string Column, string User)
    {
        //Look up the sort query for this column from the Sort table
        var qrySort = from s in _context.Sort
                      where s.OwnerId.Equals(User)
                      && s.SortCol.Equals(Column)
                      select s.AscOrder;

        return qrySort.FirstOrDefault();
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (string.IsNullOrEmpty(ExportType))
        {
            ShowError("Export type is empty.  Must be Booklist or XML.");
            return Page();
        }

        if (DataOwner.Equals("All"))
        {
            ShowError("Select a specific user before exporting.");
            return Page();
        }

        if (ExportType == "BookList")
        {
            //Fetch data
            //No filter, default sort for user

            string Sort = GetSort("DEFAULT", DataOwner);

            string ErrorDetails = string.Empty;

            try
            {
                SqlParameter[] theParam = [
                    new("@OwnerId", $"{DataOwner}")
                ];

                books = await BIRLBooksView.GetBooks($"select * from birl_titlesandauthors where OwnerId = @OwnerId order by{Sort}", _context, _options.MaxBooks, false, theParam);

                IQueryable<ListBooks> qryLists = _context.BooksListsLinks
                            .Include(lists => lists.List)
                            .Where(l => l.OwnerId.Equals(books[0].Ownerid))
                            .Select(l => new ListBooks(l));

                var theLists = await qryLists.AsNoTracking().ToListAsync();

                foreach (var book in books)
                {
                    book.Lists = theLists.Where(l => l.BookId.Equals(book.Bookid)).ToList();
                }

            }
            catch (Exception ex)
            {
                ShowError(ex.Message, ex.InnerException?.Message);
                _logger.LogError(ex, ex.Message + " Details: {details}", ex.InnerException?.Message);
                return Page();
            }

            return File(Export.ExportExcel(books, _context, "Books List", User.Identity.Name),
                Export.MIMETypes.Spreadsheet,
                "BookList.xlsx");
        }
        else if (ExportType == "XML")
        {
            var qryBooks = from b in _context.Books
                            .Include(authors => authors.BooksAuthorsLinks)
                                .ThenInclude(a => a.Author)
                            .Include(lists => lists.BooksListsLinks)
                                .ThenInclude(l => l.List)
                            .Include(genres => genres.BooksGenreLinks)
                                .ThenInclude(g => g.Genre)
                           where b.OwnerId.Equals(DataOwner)
                           select b;

            var theBooks = qryBooks.ToList();

            BooksExList = [];

            foreach (var book in await qryBooks.ToListAsync())
            {
                BooksExList.Add(new BooksExport(book));
            }

            var qrySortBooks = from b in BooksExList
                               orderby b.AuthorsConcat, b.Title
                               select b;

            return File(Export.ExportXML(qrySortBooks.ToList()), Export.MIMETypes.XMLFile, "Booklist.xml");
        }
        else
        {
            ShowError($"Unhandled export type: {ExportType}");
        }

        return Page();
    }
}
