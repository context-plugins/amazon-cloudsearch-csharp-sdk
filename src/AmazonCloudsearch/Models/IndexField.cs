using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;
using AmazonCloudsearch.Models.Enums;

namespace AmazonCloudsearch.Models;

public record IndexField
{
    /// <summary>
    /// A string that represents the name of an index field. CloudSearch supports regular index fields as well as dynamic fields. A dynamic field's name defines a pattern that begins or ends with a wildcard. Any document fields that don't map to a regular index field but do match a dynamic field's pattern are configured with the dynamic field's indexing options. Regular field names begin with a letter and can contain the following characters: a-z (lowercase), 0-9, and _ (underscore). Dynamic field names must begin or end with a wildcard (*). The wildcard can also be the only character in a dynamic fie
    /// </summary>
    [JsonPropertyName("IndexFieldName")]
    public required string IndexFieldName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("IndexFieldType")]
    public required IndexFieldType IndexFieldType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntOptions")]
    public IntOptions? IntOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoubleOptions")]
    public DoubleOptions? DoubleOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LiteralOptions")]
    public LiteralOptions? LiteralOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TextOptions")]
    public TextOptions? TextOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateOptions")]
    public DateOptions? DateOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LatLonOptions")]
    public LatLonOptions? LatLonOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IntArrayOptions")]
    public IntArrayOptions? IntArrayOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DoubleArrayOptions")]
    public DoubleArrayOptions? DoubleArrayOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LiteralArrayOptions")]
    public LiteralArrayOptions? LiteralArrayOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TextArrayOptions")]
    public TextArrayOptions? TextArrayOptions { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DateArrayOptions")]
    public DateArrayOptions? DateArrayOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
