using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;
using AmazonCloudsearch.Models.Enums;

namespace AmazonCloudsearch.Models;

public record AnalysisScheme
{
    [JsonPropertyName("AnalysisSchemeName")]
    public required string AnalysisSchemeName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("AnalysisSchemeLanguage")]
    public required AnalysisSchemeLanguage AnalysisSchemeLanguage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisOptions")]
    public AnalysisOptions? AnalysisOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
