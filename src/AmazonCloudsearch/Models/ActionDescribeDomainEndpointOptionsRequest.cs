using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionDescribeDomainEndpointOptionsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeDomainEndpointOptions";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

    /// <summary>
    /// A string that represents the name of a domain.
    /// </summary>
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether to retrieve the latest configuration (which might be in a Processing state) or the current, active configuration. Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Deployed")]
    public bool? Deployed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
