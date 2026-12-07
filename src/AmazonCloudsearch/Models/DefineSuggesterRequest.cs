using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record DefineSuggesterRequest
{
    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Suggester")]
    public required Suggester Suggester
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
