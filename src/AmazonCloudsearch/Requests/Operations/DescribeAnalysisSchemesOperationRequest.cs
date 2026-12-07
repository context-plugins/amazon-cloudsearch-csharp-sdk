using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DescribeAnalysisSchemes operation.
/// </summary>
public sealed record DescribeAnalysisSchemesOperationRequest
{
    public required ActionDescribeAnalysisSchemesRequest Body { get; init; }
}
