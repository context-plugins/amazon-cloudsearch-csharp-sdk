using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the IndexDocuments2 operation.
/// </summary>
public sealed record IndexDocuments2Request
{
    public required ActionIndexDocumentsRequest Body { get; init; }
}
