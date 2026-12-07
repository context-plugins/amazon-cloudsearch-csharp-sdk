using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record Hit
{
    /// <summary>
    /// The document ID of a document that matches the search request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    /// <summary>
    /// The fields returned from a document that matches the search request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fields")]
    public IReadOnlyDictionary<string, JsonElement>? Fields
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The expressions returned from a document that matches the search request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exprs")]
    public IReadOnlyDictionary<string, string>? Exprs
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The highlights returned from a document that matches the search request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("highlights")]
    public IReadOnlyDictionary<string, string>? Highlights
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Hit? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Fields.ValueEquals(other.Fields)
            && Exprs.ValueEquals(other.Exprs)
            && Highlights.ValueEquals(other.Highlights)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Fields);
        hash.AddValue(Exprs);
        hash.AddValue(Highlights);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
