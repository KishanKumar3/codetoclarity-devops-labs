namespace CodeToClarity.Core;

public sealed record SystemStatusResponse(
    string Status,
    string Runtime,
    string User,
    bool IsPrivilegedUser,
    int ProcessId,
    DateTimeOffset CurrentTimeUtc);
