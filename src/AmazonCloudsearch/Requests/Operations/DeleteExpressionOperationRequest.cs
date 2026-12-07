using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DeleteExpression operation.
/// </summary>
public sealed record DeleteExpressionOperationRequest
{
    public required ActionDeleteExpressionRequest Body { get; init; }
}
