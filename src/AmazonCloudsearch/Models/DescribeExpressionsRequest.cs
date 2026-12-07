using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DescribeExpressionsRequest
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
    /// Limits the DescribeExpressions response to the specified expressions. If not specified, all expressions are shown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpressionNames")]
    public IReadOnlyList<string>? ExpressionNames { get; init; }

    /// <summary>
    /// Whether to display the deployed configuration (true) or include any pending changes (false). Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Deployed")]
    public bool? Deployed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeExpressionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DomainName.ValueEquals(other.DomainName)
            && ExpressionNames.ValueEquals(other.ExpressionNames)
            && Deployed.ValueEquals(other.Deployed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DomainName);
        hash.AddValue(ExpressionNames);
        hash.AddValue(Deployed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
