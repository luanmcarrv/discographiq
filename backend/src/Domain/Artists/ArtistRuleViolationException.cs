namespace DiscographIQ.Domain.Artists;

public sealed class ArtistRuleViolationException(string propertyName, string message) : Exception(message)
{
    public string PropertyName { get; } = propertyName;
}
