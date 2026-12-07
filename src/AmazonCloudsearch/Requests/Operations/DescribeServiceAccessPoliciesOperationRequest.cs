using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeServiceAccessPolicies operation.
/// </summary>
public sealed record DescribeServiceAccessPoliciesOperationRequest
{
    public required ActionDescribeServiceAccessPoliciesRequest Body { get; init; }
}
