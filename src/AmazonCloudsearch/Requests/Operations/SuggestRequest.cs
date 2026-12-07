namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the Suggest operation.
/// </summary>
public sealed record SuggestRequest
{
    /// <summary>
    /// Specifies the string for which you want to get suggestions.
    /// </summary>
    public required string Q { get; init; }

    /// <summary>
    /// Specifies the name of the suggester to use to find suggested matches.
    /// </summary>
    public required string Suggester { get; init; }

    /// <summary>
    /// Specifies the maximum number of suggestions to return.
    /// </summary>
    public int? Size { get; init; }
}
