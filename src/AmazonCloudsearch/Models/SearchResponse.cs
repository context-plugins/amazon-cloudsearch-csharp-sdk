using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record SearchResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public SearchStatus? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hits")]
    public Hits? Hits { get; init; }

    /// <summary>
    /// The requested facet information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("facets")]
    public IReadOnlyDictionary<string, BucketInfo>? Facets
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The requested field statistics information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stats")]
    public IReadOnlyDictionary<string, FieldStats>? Stats
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SearchResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Hits.ValueEquals(other.Hits)
            && Facets.ValueEquals(other.Facets)
            && Stats.ValueEquals(other.Stats)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Hits);
        hash.AddValue(Facets);
        hash.AddValue(Stats);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
