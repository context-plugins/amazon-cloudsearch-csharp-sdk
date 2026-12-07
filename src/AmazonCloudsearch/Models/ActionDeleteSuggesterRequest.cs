using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionDeleteSuggesterRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteSuggester";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies the name of the suggester you want to delete.
    /// </summary>
    [JsonPropertyName("SuggesterName")]
    public required string SuggesterName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
