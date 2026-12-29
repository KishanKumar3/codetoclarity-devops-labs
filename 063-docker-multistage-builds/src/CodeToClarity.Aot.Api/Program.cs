using System.Text.Json.Serialization;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AotApiJsonContext.Default);
    options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

builder.Services.AddHealthChecks();

var app = builder.Build();

app.MapHealthChecks("/healthz");

app.MapGet("/api/v1/system-info", () =>
    Results.Ok(new AotSystemStatusResponse(
        Status: "Healthy",
        Runtime: Environment.Version.ToString(),
        User: Environment.UserName,
        IsPrivilegedUser: string.Equals(Environment.UserName, "root", StringComparison.Ordinal),
        ProcessId: Environment.ProcessId,
        CurrentTimeUtc: DateTimeOffset.UtcNow)));

app.Run();

public sealed record AotSystemStatusResponse(
    string Status,
    string Runtime,
    string User,
    bool IsPrivilegedUser,
    int ProcessId,
    DateTimeOffset CurrentTimeUtc);

[JsonSerializable(typeof(AotSystemStatusResponse))]
internal partial class AotApiJsonContext : JsonSerializerContext;
