using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DoubleOptions
{
    /// <summary>
    /// A value to use for the field if the field isn't specified for a document. This can be important if you are using the field in an expression and that field is not present in every document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultValue")]
    public double? DefaultValue { get; init; }

    /// <summary>
    /// The name of the source field to map to the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SourceField")]
    public string? SourceField { get; init; }

    /// <summary>
    /// Whether facet information can be returned for the field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FacetEnabled")]
    public bool? FacetEnabled { get; init; }

    /// <summary>
    /// Whether the contents of the field are searchable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SearchEnabled")]
    public bool? SearchEnabled { get; init; }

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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
