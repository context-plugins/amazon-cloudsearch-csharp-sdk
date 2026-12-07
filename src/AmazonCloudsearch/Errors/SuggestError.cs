using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudsearch.Core.ErrorResponse;
using AmazonCloudsearch.Core.Models;
using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Errors;

public sealed class SuggestError : ApiError
{
    private readonly Optional<SearchException> _searchExceptionValue;

    private SuggestError(Optional<SearchException> searchExceptionValue, Optional<RawError> fallback) : base(fallback)
    {
        _searchExceptionValue = searchExceptionValue;
    }

    private static SuggestError AsSearchException(SearchException value) =>
        new(Optional<SearchException>.Some(value), default);

    private static SuggestError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetSearchException([NotNullWhen(true)] out SearchException? value) =>
        _searchExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<SearchException, TResult> onSearchException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSearchException(out var searchExceptionValue) => onSearchException(searchExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SuggestError)} holds no value.")
        };

    public void Match(Action<SearchException> onSearchException, Action<RawError> otherwise)
    {
        if (TryGetSearchException(out var searchExceptionValue)) onSearchException(searchExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SuggestError)} holds no value.");
    }

    private static Task<SuggestError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SearchException>().As(AsSearchException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SuggestError> Response { get; } = new(Create);
}
