using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.IndexFields;

/// <summary>
/// The inputs of the DefineIndexField operation.
/// </summary>
public sealed record DefineIndexFieldOperationRequest
{
    public required ActionDefineIndexFieldRequest Body { get; init; }
}
