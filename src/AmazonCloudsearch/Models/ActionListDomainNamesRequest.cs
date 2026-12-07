using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionListDomainNamesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "ListDomainNames";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
