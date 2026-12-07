using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateAvailabilityOptions operation.
/// </summary>
public sealed record UpdateAvailabilityOptionsOperationRequest
{
    public required ActionUpdateAvailabilityOptionsRequest Body { get; init; }
}
