<!-- Generated file — do not edit; regenerated with the SDK. -->

# Domains — operations

Accessor: `client.Domains` · Source: `src/AmazonCloudsearch/Api/Domains.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateDomain

- **Auth**: `options.Sigv4`
- **Signature**: `CreateDomain(CreateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateDomainOperationRequest` | `src/AmazonCloudsearch/Requests/Domains/CreateDomainOperationRequest.cs` |
| `ActionCreateDomainRequest` | `src/AmazonCloudsearch/Models/ActionCreateDomainRequest.cs` |
| `CreateDomainError` | `src/AmazonCloudsearch/Errors/CreateDomainError.cs` |

### DeleteDomain

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteDomain(DeleteDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteDomainError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDomainOperationRequest` | `src/AmazonCloudsearch/Requests/Domains/DeleteDomainOperationRequest.cs` |
| `ActionDeleteDomainRequest` | `src/AmazonCloudsearch/Models/ActionDeleteDomainRequest.cs` |
| `DeleteDomainError` | `src/AmazonCloudsearch/Errors/DeleteDomainError.cs` |

### DescribeDomains

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeDomains(DescribeDomainsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeDomainsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeDomainsOperationRequest` | `src/AmazonCloudsearch/Requests/Domains/DescribeDomainsOperationRequest.cs` |
| `ActionDescribeDomainsRequest` | `src/AmazonCloudsearch/Models/ActionDescribeDomainsRequest.cs` |
| `DescribeDomainsError` | `src/AmazonCloudsearch/Errors/DescribeDomainsError.cs` |

### IndexDocuments

- **Auth**: `options.Sigv4`
- **Signature**: `IndexDocuments(IndexDocumentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<IndexDocumentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `IndexDocumentsOperationRequest` | `src/AmazonCloudsearch/Requests/Domains/IndexDocumentsOperationRequest.cs` |
| `ActionIndexDocumentsRequest` | `src/AmazonCloudsearch/Models/ActionIndexDocumentsRequest.cs` |
| `IndexDocumentsError` | `src/AmazonCloudsearch/Errors/IndexDocumentsError.cs` |

