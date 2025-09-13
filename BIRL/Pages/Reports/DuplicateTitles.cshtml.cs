namespace BIRL.Pages.Reports;

public class DuplicateTitleItem
{
    public int Bookid { get; set; }
    public string Title { get; set; }
    public string Authorname { get; set; }
    public string Edition { get; set; }
    public string Firstpublished { get; set; }
    public DateTime? Acquired { get; set; }
    public string Isbn { get; set; }
    public string Ownerid { get; set; }

}

public class DuplicateTitlesModel : BasePageModel
{
    public DuplicateTitlesModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService, IOptionsValues options, ILogger<DuplicateTitlesModel> logger)
        : base(context, configuration, authorizationService, options, logger) { }

    public List<DuplicateTitleItem> Items;

    public async Task<IActionResult> OnGetAsync()
    {
        /*
            LINQ generated query:

            SELECT [b0].[BookId] AS [Bookid], [b0].[Title], [b0].[OwnerId] AS [Ownerid], [b0].[Edition], [b0].[FirstPublished] AS [Firstpublished], [b0].[Acquired], [b0].[ISBN] AS [Isbn], [b0].[AuthorName] AS [Authorname]
            FROM (
                SELECT [b].[Title], [b].[OwnerId], [b].[AuthorName]
                FROM [BIRL_TitlesAndAuthors] AS [b]
                GROUP BY [b].[Title], [b].[OwnerId], [b].[AuthorName]
                HAVING COUNT(*) > 1
            ) AS [b1]
            CROSS JOIN [BIRL_TitlesAndAuthors] AS [b0]
            WHERE [b0].[Title] = [b1].[Title] AND [b0].[OwnerId] = [b1].[OwnerId] AND ([b0].[AuthorName] = [b1].[AuthorName] OR ([b0].[AuthorName] IS NULL AND [b1].[AuthorName] IS NULL)) AND [b0].[OwnerId] = @__DataOwner_0
            ORDER BY [b1].[Title]

            Fluent generated query:

            SELECT [b0].[BookId] AS [Bookid], [b0].[Title], [b0].[OwnerId] AS [Ownerid], [b0].[Edition], [b0].[FirstPublished] AS [Firstpublished], [b0].[Acquired], [b0].[ISBN] AS [Isbn], [b0].[AuthorName] AS [Authorname]
            FROM (
                SELECT [b].[Title], [b].[OwnerId], [b].[AuthorName]
                FROM [BIRL_TitlesAndAuthors] AS [b]
                GROUP BY [b].[Title], [b].[OwnerId], [b].[AuthorName]
                HAVING COUNT(*) > 1
            ) AS [b1]
            INNER JOIN [BIRL_TitlesAndAuthors] AS [b0] ON [b1].[Title] = [b0].[Title] AND [b1].[OwnerId] = [b0].[OwnerId] AND ([b1].[AuthorName] = [b0].[AuthorName] OR ([b1].[AuthorName] IS NULL AND [b0].[AuthorName] IS NULL))
            WHERE [b0].[OwnerId] = @__DataOwner_0
            ORDER BY [b0].[Title]

         */

        //LINQ (aka query syntax)

        //Find the records we want...
        var qryItems = from book in _context.BirlTitlesAndAuthors
                       group book by new { book.Title, book.OwnerId, book.AuthorName }
                       into grp
                       where grp.Count() > 1
                       select new
                       {
                           grp.Key.Title,
                           grp.Key.OwnerId,
                           grp.Key.AuthorName
                       } into grp
                       //...and join them to the table
                       from row in _context.BirlTitlesAndAuthors
                       where row.Title == grp.Title && row.OwnerId == grp.OwnerId && row.AuthorName == grp.AuthorName
                       orderby grp.Title
                       select new DuplicateTitleItem
                       {
                           Bookid = row.BookId,
                           Title = row.Title,
                           Ownerid = row.OwnerId,
                           Edition = row.Edition,
                           Firstpublished = row.FirstPublished,
                           Acquired = row.Acquired,
                           Isbn = row.Isbn,
                           Authorname = row.AuthorName
                       };

        // Alternative Fluent API (aka method syntax) implementation.

        //IQueryable<DuplicateTitleItem> qryItems = _context.BirlTitlesAndAuthors
        //                                          .GroupBy(x => new { x.Title, x.OwnerId, x.AuthorName })
        //                                          .Where(x => x.Count() > 1)
        //                                          .Select(x => new
        //                                          {
        //                                              x.Key.Title,
        //                                              x.Key.OwnerId,
        //                                              x.Key.AuthorName,
        //                                          }).Join(_context.BirlTitlesAndAuthors,
        //                                               x => x,
        //                                               b => new { b.Title, b.OwnerId, b.AuthorName },
        //                                              (x, b) => new DuplicateTitleItem
        //                                              {
        //                                                  Bookid = b.BookId,
        //                                                  Title = b.Title,
        //                                                  Ownerid = b.OwnerId,
        //                                                  Edition = b.Edition,
        //                                                  Firstpublished = b.FirstPublished,
        //                                                  Acquired = b.Acquired,
        //                                                  Isbn = b.Isbn,
        //                                                  Authorname = b.AuthorName
        //                                              }).OrderBy(b => b.Title); ;

        if (!DataOwner.Equals("All"))
        {
            qryItems = qryItems.Where(o => o.Ownerid.Equals(DataOwner));
        }

        _logger.LogInformation("OnGet DuplicateTitles:\n{sql}", qryItems.ToQueryString());

        Items = await qryItems.AsNoTracking().ToListAsync();

        return Page();
    }
}
