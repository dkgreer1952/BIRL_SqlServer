using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging.Configuration;
using Microsoft.Extensions.Options;
using System.Collections.Concurrent;

namespace BIRL.Logger;

public static class BIRLEventId
{
    public const int None = 0;
    public const int DbUpdateException = 1;
    public const int DbUpdateConcurrencyException = 2;
    public const int InvalidOperationException = 3;
    public const int InvalidArgumentException = 4;
}
public sealed class DBLoggerOptions
{
    public string ConnectionString { get; set; }
}
public sealed class DBLogger(
string name,
Func<DBLoggerOptions> getCurrentConfig) : ILogger
{
    public IDisposable BeginScope<TState>(TState state) => null;

    public bool IsEnabled(LogLevel logLevel) => logLevel switch
    {
        LogLevel.Warning => true,
        LogLevel.Error => true,
        LogLevel.Critical => true,
        _ => false
    };

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception exception,
        Func<TState, Exception, string> formatter)
    {
        if (!IsEnabled(logLevel))
        {
            return;
        }

        DBLoggerOptions config = getCurrentConfig();

        var options = new DbContextOptionsBuilder<LogContext>()
                .UseSqlServer(config.ConnectionString)
                .Options;
        try
        {

            using var context = new LogContext(options);

            var nextId = context.Logs.Any() ? context.Logs.Max(e => e.LogId) + 1 : 1;

            context.Logs.Add(new()
            {
                LogId = nextId,
                Category = name,
                LogLevel = logLevel.ToString(),
                EventId = eventId.Id,
                Message = state.ToString(),
                Source = exception?.Source,
                Stacktrace = exception?.StackTrace
            });
            context.SaveChanges();
        }
        catch
        {
            //Couldn't log to the database. Swallow the execption and move on.
        }
    }
}

[ProviderAlias("DBLogger")]
public sealed class DBLoggerProvider : ILoggerProvider
{
    private readonly IDisposable _onChangeToken;
    private readonly ConcurrentDictionary<string, DBLogger> _loggers =
        new(StringComparer.OrdinalIgnoreCase);
    public DBLoggerOptions Options;

    public DBLoggerProvider(IOptionsMonitor<DBLoggerOptions> options)
    {
        Options = options.CurrentValue;
        _onChangeToken = options.OnChange(updatedConfig => Options = updatedConfig);
    }

    public ILogger CreateLogger(string categoryName) =>
        _loggers.GetOrAdd(categoryName, name => new DBLogger(name, GetCurrentConfig));

    private DBLoggerOptions GetCurrentConfig() => Options;

    public void Dispose()
    {
        _loggers.Clear();
        _onChangeToken?.Dispose();
    }
}

public static class DBLoggerExtensions
{
    public static ILoggingBuilder AddDBLogger(
        this ILoggingBuilder builder)
    {
        builder.AddConfiguration();

        builder.Services.TryAddEnumerable(
            ServiceDescriptor.Singleton<ILoggerProvider, DBLoggerProvider>());

        LoggerProviderOptions.RegisterProviderOptions
            <DBLoggerOptions, DBLoggerProvider>(builder.Services);

        return builder;
    }

    public static ILoggingBuilder AddDBLogger(
        this ILoggingBuilder builder,
        Action<DBLoggerOptions> configure)
    {
        builder.AddDBLogger();
        builder.Services.Configure(configure);

        return builder;
    }
}
