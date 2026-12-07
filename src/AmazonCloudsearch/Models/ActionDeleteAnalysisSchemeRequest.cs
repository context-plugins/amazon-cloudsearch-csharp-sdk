using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionDeleteAnalysisSchemeRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteAnalysisScheme";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the analysis scheme you want to delete.
    /// </summary>
    [JsonPropertyName("AnalysisSchemeName")]
    public required string AnalysisSchemeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
