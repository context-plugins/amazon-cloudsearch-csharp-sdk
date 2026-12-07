using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionDescribeIndexFieldsRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DescribeIndexFields";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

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
    /// A list of the index fields you want to describe. If not specified, information is returned for all configured index fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FieldNames")]
    public IReadOnlyList<string>? FieldNames { get; init; }

    /// <summary>
    /// Whether to display the deployed configuration (true) or include any pending changes (false). Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Deployed")]
    public bool? Deployed { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ActionDescribeIndexFieldsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Action.ValueEquals(other.Action)
            && Version.ValueEquals(other.Version)
            && DomainName.ValueEquals(other.DomainName)
            && FieldNames.ValueEquals(other.FieldNames)
            && Deployed.ValueEquals(other.Deployed)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Action);
        hash.AddValue(Version);
        hash.AddValue(DomainName);
        hash.AddValue(FieldNames);
        hash.AddValue(Deployed);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
