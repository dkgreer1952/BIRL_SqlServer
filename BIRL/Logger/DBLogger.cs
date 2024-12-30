namespace BIRL.Logger;

public interface IDBLogger : ILogger
{
    public string Category { get; set; }
}
public class DBLogger : IDBLogger
{
    public string Category { get; set; }

    private readonly LogContext _context;
    public DBLogger([FromServices] LogContext context)
    {
        _context = context;
    }
    public IDisposable BeginScope<TState>(TState state) => null;

    public bool IsEnabled(LogLevel logLevel) =>
logLevel == LogLevel.Error || logLevel == LogLevel.Critical;

    public void Log<TState>(LogLevel logLevel, EventId eventId,
TState state, Exception exception, Func<TState,
Exception, string> formatter)
    {
        if (!IsEnabled(logLevel))
            return;

        var nextId = _context.Logs.Any() ? _context.Logs.Max(a => a.LogId) + 1 : 1;

        _context.Logs.Add(new()
        {
            LogId = nextId,
            Category = Category,
            LogLevel = logLevel.ToString(),
            EventId = eventId.Id,
            Message = state.ToString(),
            Source = exception?.Source,
            Stacktrace = exception?.StackTrace
        });
        _context.SaveChanges();
    }
}
