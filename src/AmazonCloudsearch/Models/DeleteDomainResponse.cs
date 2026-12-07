using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DeleteDomainResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainStatus")]
    public DomainStatus? DomainStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
