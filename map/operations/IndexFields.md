<!-- Generated file — do not edit; regenerated with the SDK. -->

# IndexFields — operations

Accessor: `client.IndexFields` · Source: `src/AmazonCloudsearch/Api/IndexFields.cs` · 3 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DefineIndexField

- **Auth**: `options.Sigv4`
- **Signature**: `DefineIndexField(DefineIndexFieldOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DefineIndexFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DefineIndexFieldOperationRequest` | `src/AmazonCloudsearch/Requests/IndexFields/DefineIndexFieldOperationRequest.cs` |
| `ActionDefineIndexFieldRequest` | `src/AmazonCloudsearch/Models/ActionDefineIndexFieldRequest.cs` |
| `DefineIndexFieldError` | `src/AmazonCloudsearch/Errors/DefineIndexFieldError.cs` |

### DeleteIndexField

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteIndexField(DeleteIndexFieldOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteIndexFieldError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIndexFieldOperationRequest` | `src/AmazonCloudsearch/Requests/IndexFields/DeleteIndexFieldOperationRequest.cs` |
| `ActionDeleteIndexFieldRequest` | `src/AmazonCloudsearch/Models/ActionDeleteIndexFieldRequest.cs` |
| `DeleteIndexFieldError` | `src/AmazonCloudsearch/Errors/DeleteIndexFieldError.cs` |

### DescribeIndexFields

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeIndexFields(DescribeIndexFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Body`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeIndexFieldsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeIndexFieldsOperationRequest` | `src/AmazonCloudsearch/Requests/IndexFields/DescribeIndexFieldsOperationRequest.cs` |
| `ActionDescribeIndexFieldsRequest` | `src/AmazonCloudsearch/Models/ActionDescribeIndexFieldsRequest.cs` |
| `DescribeIndexFieldsError` | `src/AmazonCloudsearch/Errors/DescribeIndexFieldsError.cs` |

