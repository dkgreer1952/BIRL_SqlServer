namespace BIRL.Pages.Reports;

public class LogsModel : PageModel
{
    private readonly LogContext _context;
    public Logs[] logs { get; set; }
    public LogsModel(LogContext context) : base()
    {
        _context = context;
    }
    public async Task<IActionResult> OnGetAsync()
    {
        logs = await _context.Logs.OrderByDescending(a => a.LogId).ToArrayAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostClearLogsAsync()
    {
        _context.Database.ExecuteSqlRaw("truncate table [Logs]");
        return await OnGetAsync();
    }
}
