using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;
using AmazonCloudsearch.Models.Enums;

namespace AmazonCloudsearch.Models;

public record OptionStatus
{
    /// <summary>
    /// A timestamp for when this option was created.
    /// </summary>
    [JsonPropertyName("CreationDate")]
    public required DateTimeOffset CreationDate { get; init; }

    /// <summary>
    /// A timestamp for when this option was last updated.
    /// </summary>
    [JsonPropertyName("UpdateDate")]
    public required DateTimeOffset UpdateDate { get; init; }

    /// <summary>
    /// A unique integer that indicates when this option was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpdateVersion")]
    public int? UpdateVersion { get; init; }

    /// <summary>
    /// The state of processing a change to an option. Possible values: RequiresIndexDocuments: the option's latest value will not be deployed until IndexDocuments has been called and indexing is complete. Processing: the option's latest value is in the process of being activated. Active: the option's latest value is completely deployed. FailedToValidate: the option value is not compatible with the domain's data and cannot be used to index the data. You must either modify the option value or update or remove the incompatible documents.
    /// </summary>
    [JsonPropertyName("State")]
    public required State State
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates that the option will be deleted once processing is complete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PendingDeletion")]
    public bool? PendingDeletion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
