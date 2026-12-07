using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Domains;

/// <summary>
/// The inputs of the DeleteDomain operation.
/// </summary>
public sealed record DeleteDomainOperationRequest
{
    public required ActionDeleteDomainRequest Body { get; init; }
}
