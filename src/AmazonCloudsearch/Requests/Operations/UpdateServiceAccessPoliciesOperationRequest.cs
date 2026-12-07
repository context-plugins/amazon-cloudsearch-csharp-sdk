using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the UpdateServiceAccessPolicies operation.
/// </summary>
public sealed record UpdateServiceAccessPoliciesOperationRequest
{
    public required ActionUpdateServiceAccessPoliciesRequest Body { get; init; }
}
