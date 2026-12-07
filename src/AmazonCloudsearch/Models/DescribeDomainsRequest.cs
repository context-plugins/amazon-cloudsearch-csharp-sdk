using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DescribeDomainsRequest
{
    /// <summary>
    /// The names of the domains you want to include in the response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DomainNames")]
    public IReadOnlyList<string>? DomainNames { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeDomainsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainNames.ValueEquals(other.DomainNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
