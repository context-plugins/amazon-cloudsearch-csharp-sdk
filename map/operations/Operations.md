<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonCloudsearch/Api/Operations.cs` · 24 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### BuildSuggesters

- **Auth**: `options.Sigv4`
- **Signature**: `BuildSuggesters(BuildSuggestersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<BuildSuggestersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `BuildSuggestersOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/BuildSuggestersOperationRequest.cs` |
| `ActionBuildSuggestersRequest` | `src/AmazonCloudsearch/Models/ActionBuildSuggestersRequest.cs` |
| `BuildSuggestersError` | `src/AmazonCloudsearch/Errors/BuildSuggestersError.cs` |

### DefineAnalysisScheme

- **Auth**: `options.Sigv4`
- **Signature**: `DefineAnalysisScheme(DefineAnalysisSchemeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DefineAnalysisSchemeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DefineAnalysisSchemeOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DefineAnalysisSchemeOperationRequest.cs` |
| `ActionDefineAnalysisSchemeRequest` | `src/AmazonCloudsearch/Models/ActionDefineAnalysisSchemeRequest.cs` |
| `DefineAnalysisSchemeError` | `src/AmazonCloudsearch/Errors/DefineAnalysisSchemeError.cs` |

### DefineExpression

- **Auth**: `options.Sigv4`
- **Signature**: `DefineExpression(DefineExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DefineExpressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DefineExpressionOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DefineExpressionOperationRequest.cs` |
| `ActionDefineExpressionRequest` | `src/AmazonCloudsearch/Models/ActionDefineExpressionRequest.cs` |
| `DefineExpressionError` | `src/AmazonCloudsearch/Errors/DefineExpressionError.cs` |

### DefineIndexField2

- **Auth**: `options.Sigv4`
- **Signature**: `DefineIndexField2(DefineIndexField2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DefineIndexField2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DefineIndexField2Request` | `src/AmazonCloudsearch/Requests/Operations/DefineIndexField2Request.cs` |
| `ActionDefineIndexFieldRequest` | `src/AmazonCloudsearch/Models/ActionDefineIndexFieldRequest.cs` |
| `DefineIndexField2Error` | `src/AmazonCloudsearch/Errors/DefineIndexField2Error.cs` |

### DefineSuggester

- **Auth**: `options.Sigv4`
- **Signature**: `DefineSuggester(DefineSuggesterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DefineSuggesterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DefineSuggesterOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DefineSuggesterOperationRequest.cs` |
| `ActionDefineSuggesterRequest` | `src/AmazonCloudsearch/Models/ActionDefineSuggesterRequest.cs` |
| `DefineSuggesterError` | `src/AmazonCloudsearch/Errors/DefineSuggesterError.cs` |

### DeleteAnalysisScheme

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAnalysisScheme(DeleteAnalysisSchemeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAnalysisSchemeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAnalysisSchemeOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DeleteAnalysisSchemeOperationRequest.cs` |
| `ActionDeleteAnalysisSchemeRequest` | `src/AmazonCloudsearch/Models/ActionDeleteAnalysisSchemeRequest.cs` |
| `DeleteAnalysisSchemeError` | `src/AmazonCloudsearch/Errors/DeleteAnalysisSchemeError.cs` |

### DeleteExpression

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteExpression(DeleteExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteExpressionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteExpressionOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DeleteExpressionOperationRequest.cs` |
| `ActionDeleteExpressionRequest` | `src/AmazonCloudsearch/Models/ActionDeleteExpressionRequest.cs` |
| `DeleteExpressionError` | `src/AmazonCloudsearch/Errors/DeleteExpressionError.cs` |

### DeleteSuggester

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteSuggester(DeleteSuggesterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteSuggesterError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteSuggesterOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DeleteSuggesterOperationRequest.cs` |
| `ActionDeleteSuggesterRequest` | `src/AmazonCloudsearch/Models/ActionDeleteSuggesterRequest.cs` |
| `DeleteSuggesterError` | `src/AmazonCloudsearch/Errors/DeleteSuggesterError.cs` |

### DescribeAnalysisSchemes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAnalysisSchemes(DescribeAnalysisSchemesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAnalysisSchemesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAnalysisSchemesOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DescribeAnalysisSchemesOperationRequest.cs` |
| `ActionDescribeAnalysisSchemesRequest` | `src/AmazonCloudsearch/Models/ActionDescribeAnalysisSchemesRequest.cs` |
| `DescribeAnalysisSchemesError` | `src/AmazonCloudsearch/Errors/DescribeAnalysisSchemesError.cs` |

### DescribeAvailabilityOptions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAvailabilityOptions(DescribeAvailabilityOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAvailabilityOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAvailabilityOptionsOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DescribeAvailabilityOptionsOperationRequest.cs` |
| `ActionDescribeAvailabilityOptionsRequest` | `src/AmazonCloudsearch/Models/ActionDescribeAvailabilityOptionsRequest.cs` |
| `DescribeAvailabilityOptionsError` | `src/AmazonCloudsearch/Errors/DescribeAvailabilityOptionsError.cs` |

### DescribeDomainEndpointOptions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomainEndpointOptions(DescribeDomainEndpointOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeDomainEndpointOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainEndpointOptionsOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DescribeDomainEndpointOptionsOperationRequest.cs` |
| `ActionDescribeDomainEndpointOptionsRequest` | `src/AmazonCloudsearch/Models/ActionDescribeDomainEndpointOptionsRequest.cs` |
| `DescribeDomainEndpointOptionsError` | `src/AmazonCloudsearch/Errors/DescribeDomainEndpointOptionsError.cs` |

### DescribeExpressions

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeExpressions(DescribeExpressionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeExpressionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeExpressionsOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DescribeExpressionsOperationRequest.cs` |
| `ActionDescribeExpressionsRequest` | `src/AmazonCloudsearch/Models/ActionDescribeExpressionsRequest.cs` |
| `DescribeExpressionsError` | `src/AmazonCloudsearch/Errors/DescribeExpressionsError.cs` |

### DescribeScalingParameters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeScalingParameters(DescribeScalingParametersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeScalingParametersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeScalingParametersOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DescribeScalingParametersOperationRequest.cs` |
| `ActionDescribeScalingParametersRequest` | `src/AmazonCloudsearch/Models/ActionDescribeScalingParametersRequest.cs` |
| `DescribeScalingParametersError` | `src/AmazonCloudsearch/Errors/DescribeScalingParametersError.cs` |

### DescribeServiceAccessPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeServiceAccessPolicies(DescribeServiceAccessPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeServiceAccessPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeServiceAccessPoliciesOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DescribeServiceAccessPoliciesOperationRequest.cs` |
| `ActionDescribeServiceAccessPoliciesRequest` | `src/AmazonCloudsearch/Models/ActionDescribeServiceAccessPoliciesRequest.cs` |
| `DescribeServiceAccessPoliciesError` | `src/AmazonCloudsearch/Errors/DescribeServiceAccessPoliciesError.cs` |

### DescribeSuggesters

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeSuggesters(DescribeSuggestersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeSuggestersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeSuggestersOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/DescribeSuggestersOperationRequest.cs` |
| `ActionDescribeSuggestersRequest` | `src/AmazonCloudsearch/Models/ActionDescribeSuggestersRequest.cs` |
| `DescribeSuggestersError` | `src/AmazonCloudsearch/Errors/DescribeSuggestersError.cs` |

### IndexDocuments2

- **Auth**: `options.Sigv4`
- **Signature**: `IndexDocuments2(IndexDocuments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<IndexDocuments2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IndexDocuments2Request` | `src/AmazonCloudsearch/Requests/Operations/IndexDocuments2Request.cs` |
| `ActionIndexDocumentsRequest` | `src/AmazonCloudsearch/Models/ActionIndexDocumentsRequest.cs` |
| `IndexDocuments2Error` | `src/AmazonCloudsearch/Errors/IndexDocuments2Error.cs` |

### ListDomainNames

- **Auth**: `options.Sigv4`
- **Signature**: `ListDomainNames(ListDomainNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListDomainNamesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListDomainNamesRequest` | `src/AmazonCloudsearch/Requests/Operations/ListDomainNamesRequest.cs` |
| `ActionListDomainNamesRequest` | `src/AmazonCloudsearch/Models/ActionListDomainNamesRequest.cs` |
| `ListDomainNamesError` | `src/AmazonCloudsearch/Errors/ListDomainNamesError.cs` |

### Search

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `Search(SearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`
- **Query params (wire ← C#)**: `q` ← `Q`, `cursor` ← `Cursor`, `expr` ← `Expr`, `facet` ← `Facet`, `fq` ← `Fq`, `highlight` ← `Highlight`, `partial` ← `Partial`, `q.options` ← `QOptions`, `q.parser` ← `QParser`, `return` ← `Return`, `size` ← `Size`, `sort` ← `Sort`, `start` ← `Start`, `stats` ← `Stats`
- **Returns**: `SearchResponse`
- **Error**: `ApiException<SearchError>` — **Case A (typed)**
- **Error accessors**: `TryGetSearchException([NotNullWhen(true)] out SearchException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SearchRequest` | `src/AmazonCloudsearch/Requests/Operations/SearchRequest.cs` |
| `QParser` | `src/AmazonCloudsearch/Models/Enums/QParser.cs` |
| `SearchResponse` | `src/AmazonCloudsearch/Models/SearchResponse.cs` |
| `SearchError` | `src/AmazonCloudsearch/Errors/SearchError.cs` |
| `SearchException` | `src/AmazonCloudsearch/Models/SearchException.cs` |

### Suggest

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `Suggest(SuggestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Q`, `Suggester`
- **Query params (wire ← C#)**: `q` ← `Q`, `suggester` ← `Suggester`, `size` ← `Size`
- **Returns**: `SuggestResponse`
- **Error**: `ApiException<SuggestError>` — **Case A (typed)**
- **Error accessors**: `TryGetSearchException([NotNullWhen(true)] out SearchException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SuggestRequest` | `src/AmazonCloudsearch/Requests/Operations/SuggestRequest.cs` |
| `SuggestResponse` | `src/AmazonCloudsearch/Models/SuggestResponse.cs` |
| `SuggestError` | `src/AmazonCloudsearch/Errors/SuggestError.cs` |
| `SearchException` | `src/AmazonCloudsearch/Models/SearchException.cs` |

### UpdateAvailabilityOptions

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAvailabilityOptions(UpdateAvailabilityOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateAvailabilityOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAvailabilityOptionsOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/UpdateAvailabilityOptionsOperationRequest.cs` |
| `ActionUpdateAvailabilityOptionsRequest` | `src/AmazonCloudsearch/Models/ActionUpdateAvailabilityOptionsRequest.cs` |
| `UpdateAvailabilityOptionsError` | `src/AmazonCloudsearch/Errors/UpdateAvailabilityOptionsError.cs` |

### UpdateDomainEndpointOptions

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateDomainEndpointOptions(UpdateDomainEndpointOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateDomainEndpointOptionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateDomainEndpointOptionsOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/UpdateDomainEndpointOptionsOperationRequest.cs` |
| `ActionUpdateDomainEndpointOptionsRequest` | `src/AmazonCloudsearch/Models/ActionUpdateDomainEndpointOptionsRequest.cs` |
| `UpdateDomainEndpointOptionsError` | `src/AmazonCloudsearch/Errors/UpdateDomainEndpointOptionsError.cs` |

### UpdateScalingParameters

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateScalingParameters(UpdateScalingParametersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateScalingParametersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateScalingParametersOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/UpdateScalingParametersOperationRequest.cs` |
| `ActionUpdateScalingParametersRequest` | `src/AmazonCloudsearch/Models/ActionUpdateScalingParametersRequest.cs` |
| `UpdateScalingParametersError` | `src/AmazonCloudsearch/Errors/UpdateScalingParametersError.cs` |

### UpdateServiceAccessPolicies

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateServiceAccessPolicies(UpdateServiceAccessPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateServiceAccessPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateServiceAccessPoliciesOperationRequest` | `src/AmazonCloudsearch/Requests/Operations/UpdateServiceAccessPoliciesOperationRequest.cs` |
| `ActionUpdateServiceAccessPoliciesRequest` | `src/AmazonCloudsearch/Models/ActionUpdateServiceAccessPoliciesRequest.cs` |
| `UpdateServiceAccessPoliciesError` | `src/AmazonCloudsearch/Errors/UpdateServiceAccessPoliciesError.cs` |

### UploadDocuments

- **Server group**: `Secondary`
- **Auth**: `options.Sigv4`
- **Signature**: `UploadDocuments(UploadDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ContentType`
- **Returns**: `UploadDocumentsResponse`
- **Error**: `ApiException<UploadDocumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetDocumentServiceException([NotNullWhen(true)] out DocumentServiceException? value)` [400] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UploadDocumentsRequest` | `src/AmazonCloudsearch/Requests/Operations/UploadDocumentsRequest.cs` |
| `ContentType` | `src/AmazonCloudsearch/Models/Enums/ContentType.cs` |
| `UploadDocumentsResponse` | `src/AmazonCloudsearch/Models/UploadDocumentsResponse.cs` |
| `UploadDocumentsError` | `src/AmazonCloudsearch/Errors/UploadDocumentsError.cs` |
| `DocumentServiceException` | `src/AmazonCloudsearch/Models/DocumentServiceException.cs` |

