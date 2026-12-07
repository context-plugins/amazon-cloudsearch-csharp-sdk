using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DescribeSuggestersResponse
{
    /// <summary>
    /// The suggesters configured for the domain specified in the request.
    /// </summary>
    [JsonPropertyName("Suggesters")]
    public required IReadOnlyList<SuggesterStatus> Suggesters
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeSuggestersResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Suggesters.ValueEquals(other.Suggesters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Suggesters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
