using AmazonCloudsearch.Models.Enums;

namespace AmazonCloudsearch.Requests.Operations;

/// <summary>
/// The inputs of the UploadDocuments operation.
/// </summary>
public sealed record UploadDocumentsRequest
{
    /// <summary>
    /// The format of the batch you are uploading. Amazon CloudSearch supports two document batch formats: application/json application/xml
    /// </summary>
    public required ContentType ContentType { get; init; }

    public string? Body { get; init; }
}
