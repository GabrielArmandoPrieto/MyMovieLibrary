namespace MyMovieLibrary.Common;

using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

public static class ExceptionHandler
{
    #region [ LogExceptionWithContext ]
    public static void LogExceptionWithContext(
            this ILogger logger,
            Exception exception,
            object? contextParameters = null,
            [CallerMemberName] string memberName = "")
    {
        var jsonOptions = new JsonSerializerOptions { 
            WriteIndented = false,
            Converters = { new JsonStringEnumConverter() }
        };
        var serializedContext = contextParameters != null
            ? JsonSerializer.Serialize(contextParameters, jsonOptions)
            : "None";

        logger.LogError(
            exception,
            "Error on [{MethodName}]. Params: {ContextParams}",
            memberName,
            serializedContext);
    }
    #endregion
}