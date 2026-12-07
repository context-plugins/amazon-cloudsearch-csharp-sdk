using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DeleteAnalysisScheme operation.
/// </summary>
public sealed record DeleteAnalysisSchemeOperationRequest
{
    public required ActionDeleteAnalysisSchemeRequest Body { get; init; }
}
