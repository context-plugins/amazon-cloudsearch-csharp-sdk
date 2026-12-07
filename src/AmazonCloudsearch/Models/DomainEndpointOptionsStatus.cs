using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DomainEndpointOptionsStatus
{
    [JsonPropertyName("Options")]
    public required DomainEndpointOptions Options
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Status")]
    public required OptionStatus Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
