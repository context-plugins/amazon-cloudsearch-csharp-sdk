using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record TextOptions
{
    /// <summary>
    /// A value to use for the field if the field isn't specified for a document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultValue")]
    public string? DefaultValue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceField")]
    public string? SourceField { get; init; }

    /// <summary>
    /// Whether the contents of the field can be returned in the search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnEnabled")]
    public bool? ReturnEnabled { get; init; }

    /// <summary>
    /// Whether the field can be used to sort the search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortEnabled")]
    public bool? SortEnabled { get; init; }

    /// <summary>
    /// Whether highlights can be returned for the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HighlightEnabled")]
    public bool? HighlightEnabled { get; init; }

    /// <summary>
    /// The name of an analysis scheme for a text field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisScheme")]
    public string? AnalysisScheme { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
