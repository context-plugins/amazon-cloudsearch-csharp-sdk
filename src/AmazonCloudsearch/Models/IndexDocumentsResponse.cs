using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record IndexDocumentsResponse
{
    /// <summary>
    /// The names of the fields that are currently being indexed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldNames")]
    public IReadOnlyList<string>? FieldNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IndexDocumentsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldNames.ValueEquals(other.FieldNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
