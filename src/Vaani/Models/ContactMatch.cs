namespace Vaani.Models;

public sealed record ContactMatch(
    string Name,
    string PhoneNumber,
    string Source,
    int Score = 0);
