using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Domains;

/// <summary>
/// The inputs of the IndexDocuments operation.
/// </summary>
public sealed record IndexDocumentsOperationRequest
{
    public required ActionIndexDocumentsRequest Body { get; init; }
}
