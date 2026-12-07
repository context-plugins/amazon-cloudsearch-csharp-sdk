using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the DefineIndexField2 operation.
/// </summary>
public sealed record DefineIndexField2Request
{
    public required ActionDefineIndexFieldRequest Body { get; init; }
}
