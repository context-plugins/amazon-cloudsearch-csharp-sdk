using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionUpdateServiceAccessPoliciesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "UpdateServiceAccessPolicies";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The access rules you want to configure. These rules replace any existing rules.
    /// </summary>
    [JsonPropertyName("AccessPolicies")]
    public required string AccessPolicies
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
