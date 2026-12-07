using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonCloudsearch.Core.ErrorResponse;
using AmazonCloudsearch.Core.Models;
using AmazonCloudsearch.Models;

namespace AmazonCloudsearch.Errors;

public sealed class SearchError : ApiError
{
    private readonly Optional<SearchException> _searchExceptionValue;

    private SearchError(Optional<SearchException> searchExceptionValue, Optional<RawError> fallback) : base(fallback)
    {
        _searchExceptionValue = searchExceptionValue;
    }

    private static SearchError AsSearchException(SearchException value) =>
        new(Optional<SearchException>.Some(value), default);

    private static SearchError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetSearchException([NotNullWhen(true)] out SearchException? value) =>
        _searchExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<SearchException, TResult> onSearchException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetSearchException(out var searchExceptionValue) => onSearchException(searchExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(SearchError)} holds no value.")
        };

    public void Match(Action<SearchException> onSearchException, Action<RawError> otherwise)
    {
        if (TryGetSearchException(out var searchExceptionValue)) onSearchException(searchExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(SearchError)} holds no value.");
    }

    private static Task<SearchError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<SearchException>().As(AsSearchException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<SearchError> Response { get; } = new(Create);
}
