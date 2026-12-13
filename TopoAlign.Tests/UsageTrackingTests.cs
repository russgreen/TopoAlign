using Serilog.Events;
using TopoAlign.Services;

namespace TopoAlign.Tests;

public class UsageTrackingTests : TopoAlignTest
{
    [Test]
    public async Task Include_AcceptsMarkedTopoAlignCommandWithMessage()
    {
        var logEvent = CreateLogEvent(
            "TopoAlign.Commands.CommandAlignTopo",
            true,
            "CommandAlignTopo");

        await Assert.That(UsageTracking.Include(logEvent)).IsTrue();
    }

    [Test]
    public async Task Include_RejectsLogWithoutUsageMarker()
    {
        var logEvent = CreateLogEvent(
            "TopoAlign.Commands.CommandAlignTopo",
            false,
            "CommandAlignTopo");

        await Assert.That(UsageTracking.Include(logEvent)).IsFalse();
    }

    [Test]
    public async Task Include_RejectsLogFromAnotherAddin()
    {
        var logEvent = CreateLogEvent(
            "Another.Addin.Command",
            true,
            "CommandAlignTopo");

        await Assert.That(UsageTracking.Include(logEvent)).IsFalse();
    }

    [Test]
    public async Task Include_RejectsMarkedLogWithoutMessage()
    {
        var logEvent = new LogEvent(
            DateTimeOffset.UtcNow,
            LogEventLevel.Information,
            null,
            new MessageTemplate(string.Empty, []),
            [
                new LogEventProperty("UsageTracking", new ScalarValue(true)),
                new LogEventProperty("SourceContext", new ScalarValue("TopoAlign.Commands.CommandAlignTopo"))
            ]);

        await Assert.That(UsageTracking.Include(logEvent)).IsFalse();
    }

    private static LogEvent CreateLogEvent(
        string sourceContext,
        bool usageTracking,
        string message)
    {
        var properties = new List<LogEventProperty>
        {
            new("SourceContext", new ScalarValue(sourceContext))
        };

        if (usageTracking)
        {
            properties.Add(new LogEventProperty("UsageTracking", new ScalarValue(true)));
        }

        return new LogEvent(
            DateTimeOffset.UtcNow,
            LogEventLevel.Information,
            null,
            new MessageTemplate(message, []),
            properties);
    }
}
