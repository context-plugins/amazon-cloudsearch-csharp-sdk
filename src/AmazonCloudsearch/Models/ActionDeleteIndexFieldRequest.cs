using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionDeleteIndexFieldRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteIndexField";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the index field your want to remove from the domain's indexing options.
    /// </summary>
    [JsonPropertyName("IndexFieldName")]
    public required string IndexFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
