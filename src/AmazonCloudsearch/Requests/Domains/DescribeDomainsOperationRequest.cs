using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Requests.Domains;

/// <summary>
/// The inputs of the DescribeDomains operation.
/// </summary>
public sealed record DescribeDomainsOperationRequest
{
    public required ActionDescribeDomainsRequest Body { get; init; }
}
