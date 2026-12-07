using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeExpressions operation.
/// </summary>
public sealed record DescribeExpressionsOperationRequest
{
    public required ActionDescribeExpressionsRequest Body { get; init; }
}
