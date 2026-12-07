using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DefineSuggester operation.
/// </summary>
public sealed record DefineSuggesterOperationRequest
{
    public required ActionDefineSuggesterRequest Body { get; init; }
}
