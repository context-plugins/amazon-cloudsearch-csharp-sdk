using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record Hits
{
    /// <summary>
    /// The total number of documents that match the search request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("found")]
    public int? Found { get; init; }

    /// <summary>
    /// The index of the first matching document.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("start")]
    public int? Start { get; init; }

    /// <summary>
    /// A cursor that can be used to retrieve the next set of matching documents when you want to page through a large result set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cursor")]
    public string? Cursor { get; init; }

    /// <summary>
    /// A document that matches the search request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hit")]
    public IReadOnlyList<Hit>? Hit { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Hits? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Found.ValueEquals(other.Found)
            && Start.ValueEquals(other.Start)
            && Cursor.ValueEquals(other.Cursor)
            && Hit.ValueEquals(other.Hit)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Found);
        hash.AddValue(Start);
        hash.AddValue(Cursor);
        hash.AddValue(Hit);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
