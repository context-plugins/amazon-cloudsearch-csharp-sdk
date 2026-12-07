using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Extensions;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record UploadDocumentsResponse
{
    /// <summary>
    /// The status of an UploadDocumentsRequest.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// The number of documents that were added to the search domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adds")]
    public int? Adds { get; init; }

    /// <summary>
    /// The number of documents that were deleted from the search domain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deletes")]
    public int? Deletes { get; init; }

    /// <summary>
    /// Any warnings returned by the document service about the documents being uploaded.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("warnings")]
    public IReadOnlyList<DocumentServiceWarning>? Warnings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UploadDocumentsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Status.ValueEquals(other.Status)
            && Adds.ValueEquals(other.Adds)
            && Deletes.ValueEquals(other.Deletes)
            && Warnings.ValueEquals(other.Warnings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Status);
        hash.AddValue(Adds);
        hash.AddValue(Deletes);
        hash.AddValue(Warnings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
