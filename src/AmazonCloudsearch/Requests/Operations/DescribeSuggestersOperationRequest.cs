using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeSuggesters operation.
/// </summary>
public sealed record DescribeSuggestersOperationRequest
{
    public required ActionDescribeSuggestersRequest Body { get; init; }
}
