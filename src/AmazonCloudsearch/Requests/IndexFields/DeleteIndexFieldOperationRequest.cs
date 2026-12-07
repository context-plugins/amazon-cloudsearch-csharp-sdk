using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.IndexFields;

/// <summary>
/// The inputs of the DeleteIndexField operation.
/// </summary>
public sealed record DeleteIndexFieldOperationRequest
{
    public required ActionDeleteIndexFieldRequest Body { get; init; }
}
