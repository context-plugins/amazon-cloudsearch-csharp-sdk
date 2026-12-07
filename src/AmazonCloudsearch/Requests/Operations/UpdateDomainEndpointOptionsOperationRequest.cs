using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateDomainEndpointOptions operation.
/// </summary>
public sealed record UpdateDomainEndpointOptionsOperationRequest
{
    public required ActionUpdateDomainEndpointOptionsRequest Body { get; init; }
}
