using Microsoft.Extensions.Logging;
using System;
using System.IO;

namespace MyMovieLibrary.Common;

/// <summary>
/// Provides custom <see cref="CustomFileLogger"/> instances that write log entries to a file on disk.
/// </summary>
public class FileLoggerProvider : ILoggerProvider
{
    private readonly string _filePath;

    /// <summary>
    /// Initializes a new instance of <see cref="FileLoggerProvider"/> targeting the specified log file path.
    /// </summary>
    public FileLoggerProvider(string filePath)
    {
        _filePath = filePath;
    }

    /// <summary>
    /// Creates a logger instance for the given category name.
    /// </summary>
    public ILogger CreateLogger(string categoryName)
    {
        return new CustomFileLogger(_filePath, categoryName);
    }

    /// <summary>
    /// Releases resources used by the logger provider.
    /// </summary>
    public void Dispose() { }
}

/// <summary>
/// Thread-safe file logger implementation that appends formatted log entries to disk.
/// </summary>
public class CustomFileLogger : ILogger
{
    private readonly string _filePath;
    private readonly string _categoryName;
    private static readonly object _lock = new();

    /// <summary>
    /// Initializes a new instance of <see cref="CustomFileLogger"/> for a specific file and category.
    /// </summary>
    public CustomFileLogger(string filePath, string categoryName)
    {
        _filePath = filePath;
        _categoryName = categoryName;
    }

    /// <summary>
    /// Begins a logical operation scope (not used; returns <c>null</c>).
    /// </summary>
    public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

    /// <summary>
    /// Determines whether logging is enabled for the specified <see cref="LogLevel"/>.
    /// </summary>
    public bool IsEnabled(LogLevel logLevel)
    {
        // Delegate minimum log level filtering to the framework / appsettings configuration
        return logLevel != LogLevel.None;
    }

    /// <summary>
    /// Formats and appends a log entry and optional exception details to the target log file.
    /// </summary>
    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;

        var message = formatter(state, exception);
        if (string.IsNullOrEmpty(message) && exception == null) return;

        var logRecord = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{logLevel}] [{_categoryName}] {message}";

        if (exception != null)
        {
            logRecord += $"{Environment.NewLine}{exception}";
        }

        // Synchronize file access across threads and async callers
        lock (_lock)
        {
            var directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.AppendAllText(_filePath, logRecord + Environment.NewLine + new string('-', 80) + Environment.NewLine);
        }
    }
}