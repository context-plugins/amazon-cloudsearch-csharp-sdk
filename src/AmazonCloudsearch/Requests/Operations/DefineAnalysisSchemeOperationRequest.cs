using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DefineAnalysisScheme operation.
/// </summary>
public sealed record DefineAnalysisSchemeOperationRequest
{
    public required ActionDefineAnalysisSchemeRequest Body { get; init; }
}
