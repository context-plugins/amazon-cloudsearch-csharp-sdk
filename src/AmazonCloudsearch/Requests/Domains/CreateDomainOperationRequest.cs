using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Domains;

/// <summary>
/// The inputs of the CreateDomain operation.
/// </summary>
public sealed record CreateDomainOperationRequest
{
    public required ActionCreateDomainRequest Body { get; init; }
}
