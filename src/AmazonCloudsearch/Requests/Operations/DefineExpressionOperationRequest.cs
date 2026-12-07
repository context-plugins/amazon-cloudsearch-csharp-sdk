using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DefineExpression operation.
/// </summary>
public sealed record DefineExpressionOperationRequest
{
    public required ActionDefineExpressionRequest Body { get; init; }
}
