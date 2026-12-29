using System.Text.Json.Serialization;
using CodeToClarity.Core;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/healthz");

app.MapGet("/api/v1/system-info", () =>
    Results.Ok(new SystemStatusResponse(
        Status: "Healthy",
        Runtime: Environment.Version.ToString(),
        User: Environment.UserName,
        IsPrivilegedUser: string.Equals(Environment.UserName, "root", StringComparison.Ordinal),
        ProcessId: Environment.ProcessId,
        CurrentTimeUtc: DateTimeOffset.UtcNow)));

app.Run();
