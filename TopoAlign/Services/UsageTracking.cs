using Serilog;
using Serilog.Events;

namespace TopoAlign.Services;

internal static class UsageTracking
{
    private const string PropertyName = "UsageTracking";

    public static void LogCommand(ILogger logger, string commandName)
    {
        logger
            .ForContext(PropertyName, true)
            .Information("{command}", commandName);
    }

    public static bool Include(LogEvent logEvent)
    {
        if (string.IsNullOrWhiteSpace(logEvent.RenderMessage()))
        {
            return false;
        }

        if (!logEvent.Properties.TryGetValue(PropertyName, out var usageTracking))
        {
            return false;
        }

        if (usageTracking is not ScalarValue { Value: true })
        {
            return false;
        }

        if (!logEvent.Properties.TryGetValue("SourceContext", out var sourceContext))
        {
            return false;
        }

        return sourceContext is ScalarValue { Value: string contextName }
            && contextName.StartsWith("TopoAlign.", StringComparison.Ordinal);
    }
}
