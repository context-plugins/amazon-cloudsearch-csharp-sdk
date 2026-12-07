using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudsearch.Core.ErrorResponse;
using AmazonCloudsearch.Core.Models;
using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Errors;

public sealed class UploadDocumentsError : ApiError
{
    private readonly Optional<DocumentServiceException> _documentServiceExceptionValue;

    private UploadDocumentsError(Optional<DocumentServiceException> documentServiceExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _documentServiceExceptionValue = documentServiceExceptionValue;
    }

    private static UploadDocumentsError AsDocumentServiceException(DocumentServiceException value) =>
        new(Optional<DocumentServiceException>.Some(value), default);

    private static UploadDocumentsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetDocumentServiceException([NotNullWhen(true)] out DocumentServiceException? value) =>
        _documentServiceExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<DocumentServiceException, TResult> onDocumentServiceException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetDocumentServiceException(out var documentServiceExceptionValue) => onDocumentServiceException(
                documentServiceExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UploadDocumentsError)} holds no value.")
        };

    public void Match(Action<DocumentServiceException> onDocumentServiceException, Action<RawError> otherwise)
    {
        if (TryGetDocumentServiceException(out var documentServiceExceptionValue)) onDocumentServiceException(
            documentServiceExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UploadDocumentsError)} holds no value.");
    }

    private static Task<UploadDocumentsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<DocumentServiceException>().As(AsDocumentServiceException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UploadDocumentsError> Response { get; } = new(Create);
}
