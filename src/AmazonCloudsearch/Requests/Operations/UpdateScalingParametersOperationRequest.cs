using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateScalingParameters operation.
/// </summary>
public sealed record UpdateScalingParametersOperationRequest
{
    public required ActionUpdateScalingParametersRequest Body { get; init; }
}
