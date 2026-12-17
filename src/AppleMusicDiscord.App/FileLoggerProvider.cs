using Microsoft.Extensions.Logging;
namespace AppleMusicDiscord;

public sealed class FileLoggerProvider : ILoggerProvider
{
    private readonly object _sync = new();
    private readonly string _directory;
    private StreamWriter? _writer;
    private DateOnly _activeDate;

    public FileLoggerProvider(string directory)
    {
        _directory = directory; Directory.CreateDirectory(directory);
        OpenWriter(DateOnly.FromDateTime(DateTime.Now));
    }

    private void OpenWriter(DateOnly date)
    {
        _writer?.Dispose(); _activeDate = date;
        var path = Path.Combine(_directory, $"app-{date:yyyy-MM-dd}.log");
        _writer = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite)) { AutoFlush = true };
    }

    public ILogger CreateLogger(string categoryName) => new FileLogger(this, categoryName);

    private void Write<TState>(string category, LogLevel level, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        lock (_sync)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            if (today != _activeDate) OpenWriter(today);
            _writer?.WriteLine($"{DateTimeOffset.Now:O} [{level}] {category}: {formatter(state, exception)}");
            if (exception is not null) _writer?.WriteLine(exception);
        }
    }

    public void Dispose() { lock (_sync) { _writer?.Dispose(); _writer = null; } }

    private sealed class FileLogger(FileLoggerProvider owner, string category) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => NullScope.Instance;
        public bool IsEnabled(LogLevel logLevel) => logLevel != LogLevel.None && logLevel >= LogLevel.Information;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        { if (IsEnabled(logLevel)) owner.Write(category, logLevel, state, exception, formatter); }
    }

    private sealed class NullScope : IDisposable
    {
        public static readonly NullScope Instance = new();
        public void Dispose() { }
    }
}