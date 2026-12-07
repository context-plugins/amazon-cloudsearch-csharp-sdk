using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record AvailabilityOptionsStatus
{
    /// <summary>
    /// The availability options configured for the domain.
    /// </summary>
    [JsonPropertyName("Options")]
    public required bool Options { get; init; }

    [JsonPropertyName("Status")]
    public required OptionStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
