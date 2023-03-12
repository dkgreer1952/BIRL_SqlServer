namespace BIRL.Pages.Configuration;
public class ColumnSort
{
    public string ColumnName { get; set; }
    public string AscSort { get; set; }
    public string DescSort { get; set; }
}
public static class SortCol
{
    public static readonly string Default = "DEFAULT";
    public static readonly string BookId = "BOOKID";
    public static readonly string Author = "AUTHOR";
    public static readonly string Genre = "GENRE";
    public static readonly string Title = "TITLE";
    public static readonly string Published = "PUBLISHED";
    public static readonly string Lists = "LISTS";
    public static readonly string Hardcover = "HARDCOVER";
    public static readonly string Paperback = "PAPERBACK";
    public static readonly string Kindle = "KINDLE";
    public static readonly string Nook = "NOOK";
    public static readonly string Acquired = "ACQUIRED";
    public static readonly string Read = "READ";
}

public static class SortDir
{
    public static readonly string Asc = "ASC";
    public static readonly string Desc = "DESC";
}

[BindProperties]
public class SortingModel : BasePageModel
{
    private readonly string[] Cols =
    {
        SortCol.Default,
        SortCol.BookId,
        SortCol.Author,
        SortCol.Genre,
        SortCol.Title,
        SortCol.Published,
        SortCol.Lists,
        SortCol.Hardcover,
        SortCol.Paperback,
        SortCol.Kindle,
        SortCol.Nook,
        SortCol.Acquired,
        SortCol.Read
    };

    public SortingModel(BIRLContext context, IConfiguration configuration, IAuthorizationService authorizationService)
        : base(context, configuration, authorizationService)
    {
    }
    public List<ColumnSort> SortList { get; set; }
    public string FormOwner { get; set; }
    public async Task<IActionResult> OnGetAsync()
    {
        //If you're not an Administrator, you can only edit your own sorting values
        FormOwner = User.IsInRole(Constants.AdministratorsRole) ? ConfigOwner : User.Identity.Name.ToUpper();

        var qrySort = from s in _context.Sort
                      where s.OwnerId.Equals(FormOwner)
                      orderby s.SortCol, s.SortDir
                      select s;

        var sorts = await qrySort.ToListAsync();

        SortList = new();

        foreach (var col in Cols)
        {
            SortList.Add(new ColumnSort
            {
                ColumnName = col,
                AscSort = sorts.Where(s => s.SortDir.Equals(SortDir.Asc) && s.SortCol.Equals(col)).First().OrderBy,
                DescSort = sorts.Where(s => s.SortDir.Equals(SortDir.Desc) && s.SortCol.Equals(col)).First().OrderBy,
            });
        }

        return Page();

    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        try
        {
            //Update the column sort values

            var qrySort = from s in _context.Sort
                          where s.OwnerId.Equals(FormOwner)
                          orderby s.SortCol, s.SortDir
                          select s;


            foreach (var col in Cols)
            {
                var query = SortList.Find(a => a.ColumnName.Equals(col));

                var qryCol = qrySort.Where(c => c.SortCol.Equals(col) && c.SortDir.Equals(SortDir.Asc));
                qryCol.First().OrderBy = query.AscSort;

                qryCol = qrySort.Where(c => c.SortCol.Equals(col) && c.SortDir.Equals(SortDir.Desc));
                qryCol.First().OrderBy = query.DescSort;
            }

            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);
            return Page();
        }
        catch (Exception ex)
        {
            ReportError(ex.Message, ex.InnerException.Message);

            return Page();
        }

        return RedirectToPage("/ConfirmDatabaseOperation", new { Item = DataItems.Configuration, Action = "Updated" });
    }

}
