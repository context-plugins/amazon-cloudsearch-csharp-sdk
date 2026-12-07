using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;
using AmazonCloudsearch.Models.Enums;

namespace AmazonCloudsearch.Models;

public record ScalingParameters
{
    /// <summary>
    /// The instance type that you want to preconfigure for your domain. For example, search.m1.small.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredInstanceType")]
    public DesiredInstanceType? DesiredInstanceType { get; init; }

    /// <summary>
    /// The number of replicas you want to preconfigure for each index partition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredReplicationCount")]
    public int? DesiredReplicationCount { get; init; }

    /// <summary>
    /// The number of partitions you want to preconfigure for your domain. Only valid when you select m2.2xlarge as the desired instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DesiredPartitionCount")]
    public int? DesiredPartitionCount { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
