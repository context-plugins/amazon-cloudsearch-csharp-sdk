using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionDescribeServiceAccessPoliciesRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeServiceAccessPolicies";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

    /// <summary>
    /// The name of the domain you want to describe.
    /// </summary>
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether to display the deployed configuration (true) or include any pending changes (false). Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Deployed")]
    public bool? Deployed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
