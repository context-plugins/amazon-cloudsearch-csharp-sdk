using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the BuildSuggesters operation.
/// </summary>
public sealed record BuildSuggestersOperationRequest
{
    public required ActionBuildSuggestersRequest Body { get; init; }
}
