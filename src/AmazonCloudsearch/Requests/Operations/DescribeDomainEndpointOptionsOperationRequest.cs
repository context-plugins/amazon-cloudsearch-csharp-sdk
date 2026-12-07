using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeDomainEndpointOptions operation.
/// </summary>
public sealed record DescribeDomainEndpointOptionsOperationRequest
{
    public required ActionDescribeDomainEndpointOptionsRequest Body { get; init; }
}
