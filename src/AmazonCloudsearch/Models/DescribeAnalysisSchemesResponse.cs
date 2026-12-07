using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DescribeAnalysisSchemesResponse
{
    /// <summary>
    /// The analysis scheme descriptions.
    /// </summary>
    [JsonPropertyName("AnalysisSchemes")]
    public required IReadOnlyList<AnalysisSchemeStatus> AnalysisSchemes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAnalysisSchemesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AnalysisSchemes.ValueEquals(other.AnalysisSchemes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AnalysisSchemes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
