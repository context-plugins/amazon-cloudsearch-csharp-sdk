using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record TextArrayOptions
{
    /// <summary>
    /// A value to use for the field if the field isn't specified for a document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultValue")]
    public string? DefaultValue { get; init; }

    /// <summary>
    /// A list of source fields to map to the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceFields")]
    public string? SourceFields { get; init; }

    /// <summary>
    /// Whether the contents of the field can be returned in the search results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReturnEnabled")]
    public bool? ReturnEnabled { get; init; }

    /// <summary>
    /// Whether highlights can be returned for the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HighlightEnabled")]
    public bool? HighlightEnabled { get; init; }

    /// <summary>
    /// The name of an analysis scheme for a text-array field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisScheme")]
    public string? AnalysisScheme { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
