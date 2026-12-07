using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DescribeDomainEndpointOptionsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainEndpointOptions")]
    public DomainEndpointOptionsStatus? DomainEndpointOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
