using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record Limits
{
    [JsonPropertyName("MaximumReplicationCount")]
    public required int MaximumReplicationCount { get; init; }

    [JsonPropertyName("MaximumPartitionCount")]
    public required int MaximumPartitionCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
