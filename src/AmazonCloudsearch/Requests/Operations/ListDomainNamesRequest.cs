using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the ListDomainNames operation.
/// </summary>
public sealed record ListDomainNamesRequest
{
    public required ActionListDomainNamesRequest Body { get; init; }
}
