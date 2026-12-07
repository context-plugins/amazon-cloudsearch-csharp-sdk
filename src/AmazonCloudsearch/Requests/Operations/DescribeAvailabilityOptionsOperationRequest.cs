using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAvailabilityOptions operation.
/// </summary>
public sealed record DescribeAvailabilityOptionsOperationRequest
{
    public required ActionDescribeAvailabilityOptionsRequest Body { get; init; }
}
