using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeScalingParameters operation.
/// </summary>
public sealed record DescribeScalingParametersOperationRequest
{
    public required ActionDescribeScalingParametersRequest Body { get; init; }
}
