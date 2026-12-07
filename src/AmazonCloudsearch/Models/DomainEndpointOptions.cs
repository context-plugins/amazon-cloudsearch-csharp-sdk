using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;
using AmazonCloudsearch.Models.Enums;

namespace AmazonCloudsearch.Models;

public record DomainEndpointOptions
{
    /// <summary>
    /// Whether the domain is HTTPS only enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnforceHTTPS")]
    public bool? EnforceHttps { get; init; }

    /// <summary>
    /// The minimum required TLS version
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TLSSecurityPolicy")]
    public TlsSecurityPolicy? TlsSecurityPolicy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
