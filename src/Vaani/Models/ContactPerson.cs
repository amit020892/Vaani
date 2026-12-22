namespace Vaani.Models;

public sealed record ContactPhoneNumber(string Number, string Label);

public sealed record ContactPerson(
    string ContactId,
    string Name,
    IReadOnlyList<ContactPhoneNumber> PhoneNumbers,
    int Score);

public enum ContactSearchStatus
{
    Success,
    NoMatches,
    PermissionDenied,
    ProviderUnavailable,
    InvalidQuery,
    Failure
}

public sealed record ContactSearchResult(
    ContactSearchStatus Status,
    IReadOnlyList<ContactPerson> People,
    string? Message = null);
