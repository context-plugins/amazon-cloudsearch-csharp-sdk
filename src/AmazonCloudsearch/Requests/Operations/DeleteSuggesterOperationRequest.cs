using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DeleteSuggester operation.
/// </summary>
public sealed record DeleteSuggesterOperationRequest
{
    public required ActionDeleteSuggesterRequest Body { get; init; }
}
