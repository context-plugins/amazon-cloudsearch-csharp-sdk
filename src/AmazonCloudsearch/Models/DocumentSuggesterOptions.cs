using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;
using AmazonCloudsearch.Models.Enums;

namespace AmazonCloudsearch.Models;

public record DocumentSuggesterOptions
{
    /// <summary>
    /// The name of the index field you want to use for suggestions.
    /// </summary>
    [JsonPropertyName("SourceField")]
    public required string SourceField
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The level of fuzziness allowed when suggesting matches for a string: none, low, or high. With none, the specified string is treated as an exact prefix. With low, suggestions must differ from the specified string by no more than one character. With high, suggestions can differ by up to two characters. The default is none.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FuzzyMatching")]
    public FuzzyMatching? FuzzyMatching { get; init; }

    /// <summary>
    /// An expression that computes a score for each suggestion to control how they are sorted. The scores are rounded to the nearest integer, with a floor of 0 and a ceiling of 2^31-1. A document's relevance score is not computed for suggestions, so sort expressions cannot reference the _score value. To sort suggestions using a numeric field or existing expression, simply specify the name of the field or expression. If no expression is configured for the suggester, the suggestions are sorted with the closest matches listed first.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SortExpression")]
    public string? SortExpression { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
