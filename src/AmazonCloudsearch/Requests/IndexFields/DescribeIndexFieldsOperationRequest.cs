using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.IndexFields;

/// <summary>
/// The inputs of the DescribeIndexFields operation.
/// </summary>
public sealed record DescribeIndexFieldsOperationRequest
{
    public required ActionDescribeIndexFieldsRequest Body { get; init; }
}
