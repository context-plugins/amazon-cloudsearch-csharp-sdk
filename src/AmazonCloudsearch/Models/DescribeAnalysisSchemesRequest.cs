using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DescribeAnalysisSchemesRequest
{
    /// <summary>
    /// The name of the domain you want to describe.
    /// </summary>
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The analysis schemes you want to describe.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalysisSchemeNames")]
    public IReadOnlyList<string>? AnalysisSchemeNames { get; init; }

    /// <summary>
    /// Whether to display the deployed configuration (true) or include any pending changes (false). Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Deployed")]
    public bool? Deployed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAnalysisSchemesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainName.ValueEquals(other.DomainName)
            && AnalysisSchemeNames.ValueEquals(other.AnalysisSchemeNames)
            && Deployed.ValueEquals(other.Deployed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainName);
        hash.AddValue(AnalysisSchemeNames);
        hash.AddValue(Deployed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
