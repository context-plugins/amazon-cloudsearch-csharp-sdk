using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionDefineIndexFieldRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DefineIndexField";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("IndexField")]
    public required IndexField IndexField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
