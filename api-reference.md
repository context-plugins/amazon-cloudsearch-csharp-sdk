# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonCloudsearchClient](src/AmazonCloudsearch/AmazonCloudsearchClient.cs)

## Domains

> Source: [Domains](src/AmazonCloudsearch/Api/Domains.cs)

<details>
<summary><code>Task CreateDomain(CreateDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new search domain. For more information, see Creating a Search Domain in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Domains.CreateDomain(new CreateDomainOperationRequest
    {
        Body = new ActionCreateDomainRequest { DomainName = "some example string" },
    });
}
catch (ApiException<CreateDomainError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateDomainOperationRequest](src/AmazonCloudsearch/Requests/Domains/CreateDomainOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[CreateDomainError](src/AmazonCloudsearch/Errors/CreateDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteDomain(DeleteDomainOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Permanently deletes a search domain and all of its data. Once a domain has been deleted, it cannot be recovered. For more information, see Deleting a Search Domain in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Domains.DeleteDomain(new DeleteDomainOperationRequest
    {
        Body = new ActionDeleteDomainRequest { DomainName = "some example string" },
    });
}
catch (ApiException<DeleteDomainError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteDomainOperationRequest](src/AmazonCloudsearch/Requests/Domains/DeleteDomainOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DeleteDomainError](src/AmazonCloudsearch/Errors/DeleteDomainError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDomains(DescribeDomainsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the search domains owned by this account. Can be limited to specific domains. Shows all domains by default. To get the number of searchable documents in a domain, use the console or submit a matchall request to your domain's search endpoint: q=matchall&amp;q.parser=structured&amp;size=0. For more information, see Getting Information about a Search Domain in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Domains.DescribeDomains(new DescribeDomainsOperationRequest
    {
        Body = new ActionDescribeDomainsRequest(),
    });
}
catch (ApiException<DescribeDomainsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainsOperationRequest](src/AmazonCloudsearch/Requests/Domains/DescribeDomainsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainsError](src/AmazonCloudsearch/Errors/DescribeDomainsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task IndexDocuments(IndexDocumentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tells the search domain to start indexing its documents using the latest indexing options. This operation must be invoked to activate options whose OptionStatus is RequiresIndexDocuments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Domains.IndexDocuments(new IndexDocumentsOperationRequest
    {
        Body = new ActionIndexDocumentsRequest { DomainName = "some example string" },
    });
}
catch (ApiException<IndexDocumentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IndexDocumentsOperationRequest](src/AmazonCloudsearch/Requests/Domains/IndexDocumentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[IndexDocumentsError](src/AmazonCloudsearch/Errors/IndexDocumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## IndexFields

> Source: [IndexFields](src/AmazonCloudsearch/Api/IndexFields.cs)

<details>
<summary><code>Task DefineIndexField(DefineIndexFieldOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures an IndexField for the search domain. Used to create new fields and modify existing ones. You must specify the name of the domain you are configuring and an index field configuration. The index field configuration specifies a unique name, the index field type, and the options you want to configure for the field. The options you can specify depend on the IndexFieldType. If the field exists, the new configuration replaces the old one. For more information, see Configuring Index Fields in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexFields.DefineIndexField(new DefineIndexFieldOperationRequest
    {
        Body = new ActionDefineIndexFieldRequest
        {
            DomainName = "some example string",
            IndexField = new IndexField { IndexFieldName = "some example string", IndexFieldType = IndexFieldType.Int },
        },
    });
}
catch (ApiException<DefineIndexFieldError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DefineIndexFieldOperationRequest](src/AmazonCloudsearch/Requests/IndexFields/DefineIndexFieldOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DefineIndexFieldError](src/AmazonCloudsearch/Errors/DefineIndexFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteIndexField(DeleteIndexFieldOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an IndexField from the search domain. For more information, see Configuring Index Fields in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexFields.DeleteIndexField(new DeleteIndexFieldOperationRequest
    {
        Body = new ActionDeleteIndexFieldRequest
        {
            DomainName = "some example string",
            IndexFieldName = "some example string",
        },
    });
}
catch (ApiException<DeleteIndexFieldError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteIndexFieldOperationRequest](src/AmazonCloudsearch/Requests/IndexFields/DeleteIndexFieldOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DeleteIndexFieldError](src/AmazonCloudsearch/Errors/DeleteIndexFieldError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeIndexFields(DescribeIndexFieldsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the index fields configured for the search domain. Can be limited to specific fields by name. By default, shows all fields and includes any pending changes to the configuration. Set the Deployed option to true to show the active configuration and exclude pending changes. For more information, see Getting Domain Information in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.IndexFields.DescribeIndexFields(new DescribeIndexFieldsOperationRequest
    {
        Body = new ActionDescribeIndexFieldsRequest { DomainName = "some example string" },
    });
}
catch (ApiException<DescribeIndexFieldsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeIndexFieldsOperationRequest](src/AmazonCloudsearch/Requests/IndexFields/DescribeIndexFieldsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DescribeIndexFieldsError](src/AmazonCloudsearch/Errors/DescribeIndexFieldsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonCloudsearch/Api/Operations.cs)

<details>
<summary><code>Task BuildSuggesters(BuildSuggestersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Indexes the search suggestions. For more information, see Configuring Suggesters in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.BuildSuggesters(new BuildSuggestersOperationRequest
    {
        Body = new ActionBuildSuggestersRequest { DomainName = "some example string" },
    });
}
catch (ApiException<BuildSuggestersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[BuildSuggestersOperationRequest](src/AmazonCloudsearch/Requests/Operations/BuildSuggestersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[BuildSuggestersError](src/AmazonCloudsearch/Errors/BuildSuggestersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DefineAnalysisScheme(DefineAnalysisSchemeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures an analysis scheme that can be applied to a text or text-array field to define language-specific text processing options. For more information, see Configuring Analysis Schemes in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DefineAnalysisScheme(new DefineAnalysisSchemeOperationRequest
    {
        Body = new ActionDefineAnalysisSchemeRequest
        {
            DomainName = "some example string",
            AnalysisScheme = new AnalysisScheme
            {
                AnalysisSchemeName = "some example string",
                AnalysisSchemeLanguage = AnalysisSchemeLanguage.Ar,
            },
        },
    });
}
catch (ApiException<DefineAnalysisSchemeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DefineAnalysisSchemeOperationRequest](src/AmazonCloudsearch/Requests/Operations/DefineAnalysisSchemeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DefineAnalysisSchemeError](src/AmazonCloudsearch/Errors/DefineAnalysisSchemeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DefineExpression(DefineExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures an Expression for the search domain. Used to create new expressions and modify existing ones. If the expression exists, the new configuration replaces the old one. For more information, see Configuring Expressions in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DefineExpression(new DefineExpressionOperationRequest
    {
        Body = new ActionDefineExpressionRequest
        {
            DomainName = "some example string",
            Expression = new Expression
            {
                ExpressionName = "some example string",
                ExpressionValue = "some example string",
            },
        },
    });
}
catch (ApiException<DefineExpressionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DefineExpressionOperationRequest](src/AmazonCloudsearch/Requests/Operations/DefineExpressionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DefineExpressionError](src/AmazonCloudsearch/Errors/DefineExpressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DefineIndexField2(DefineIndexField2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures an IndexField for the search domain. Used to create new fields and modify existing ones. You must specify the name of the domain you are configuring and an index field configuration. The index field configuration specifies a unique name, the index field type, and the options you want to configure for the field. The options you can specify depend on the IndexFieldType. If the field exists, the new configuration replaces the old one. For more information, see Configuring Index Fields in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DefineIndexField2(new DefineIndexField2Request
    {
        Body = new ActionDefineIndexFieldRequest
        {
            DomainName = "some example string",
            IndexField = new IndexField { IndexFieldName = "some example string", IndexFieldType = IndexFieldType.Int },
        },
    });
}
catch (ApiException<DefineIndexField2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DefineIndexField2Request](src/AmazonCloudsearch/Requests/Operations/DefineIndexField2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DefineIndexField2Error](src/AmazonCloudsearch/Errors/DefineIndexField2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DefineSuggester(DefineSuggesterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures a suggester for a domain. A suggester enables you to display possible matches before users finish typing their queries. When you configure a suggester, you must specify the name of the text field you want to search for possible matches and a unique name for the suggester. For more information, see Getting Search Suggestions in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DefineSuggester(new DefineSuggesterOperationRequest
    {
        Body = new ActionDefineSuggesterRequest
        {
            DomainName = "some example string",
            Suggester = new Suggester
            {
                SuggesterName = "some example string",
                DocumentSuggesterOptions = new DocumentSuggesterOptions { SourceField = "some example string" },
            },
        },
    });
}
catch (ApiException<DefineSuggesterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DefineSuggesterOperationRequest](src/AmazonCloudsearch/Requests/Operations/DefineSuggesterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DefineSuggesterError](src/AmazonCloudsearch/Errors/DefineSuggesterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAnalysisScheme(DeleteAnalysisSchemeOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes an analysis scheme. For more information, see Configuring Analysis Schemes in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteAnalysisScheme(new DeleteAnalysisSchemeOperationRequest
    {
        Body = new ActionDeleteAnalysisSchemeRequest
        {
            DomainName = "some example string",
            AnalysisSchemeName = "some example string",
        },
    });
}
catch (ApiException<DeleteAnalysisSchemeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAnalysisSchemeOperationRequest](src/AmazonCloudsearch/Requests/Operations/DeleteAnalysisSchemeOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DeleteAnalysisSchemeError](src/AmazonCloudsearch/Errors/DeleteAnalysisSchemeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteExpression(DeleteExpressionOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes an Expression from the search domain. For more information, see Configuring Expressions in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteExpression(new DeleteExpressionOperationRequest
    {
        Body = new ActionDeleteExpressionRequest
        {
            DomainName = "some example string",
            ExpressionName = "some example string",
        },
    });
}
catch (ApiException<DeleteExpressionError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteExpressionOperationRequest](src/AmazonCloudsearch/Requests/Operations/DeleteExpressionOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DeleteExpressionError](src/AmazonCloudsearch/Errors/DeleteExpressionError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteSuggester(DeleteSuggesterOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deletes a suggester. For more information, see Getting Search Suggestions in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeleteSuggester(new DeleteSuggesterOperationRequest
    {
        Body = new ActionDeleteSuggesterRequest
        {
            DomainName = "some example string",
            SuggesterName = "some example string",
        },
    });
}
catch (ApiException<DeleteSuggesterError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteSuggesterOperationRequest](src/AmazonCloudsearch/Requests/Operations/DeleteSuggesterOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DeleteSuggesterError](src/AmazonCloudsearch/Errors/DeleteSuggesterError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAnalysisSchemes(DescribeAnalysisSchemesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the analysis schemes configured for a domain. An analysis scheme defines language-specific text processing options for a text field. Can be limited to specific analysis schemes by name. By default, shows all analysis schemes and includes any pending changes to the configuration. Set the Deployed option to true to show the active configuration and exclude pending changes. For more information, see Configuring Analysis Schemes in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeAnalysisSchemes(new DescribeAnalysisSchemesOperationRequest
    {
        Body = new ActionDescribeAnalysisSchemesRequest { DomainName = "some example string" },
    });
}
catch (ApiException<DescribeAnalysisSchemesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAnalysisSchemesOperationRequest](src/AmazonCloudsearch/Requests/Operations/DescribeAnalysisSchemesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DescribeAnalysisSchemesError](src/AmazonCloudsearch/Errors/DescribeAnalysisSchemesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAvailabilityOptions(DescribeAvailabilityOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the availability options configured for a domain. By default, shows the configuration with any pending changes. Set the Deployed option to true to show the active configuration and exclude pending changes. For more information, see Configuring Availability Options in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeAvailabilityOptions(new DescribeAvailabilityOptionsOperationRequest
    {
        Body = new ActionDescribeAvailabilityOptionsRequest { DomainName = "some example string" },
    });
}
catch (ApiException<DescribeAvailabilityOptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAvailabilityOptionsOperationRequest](src/AmazonCloudsearch/Requests/Operations/DescribeAvailabilityOptionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DescribeAvailabilityOptionsError](src/AmazonCloudsearch/Errors/DescribeAvailabilityOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeDomainEndpointOptions(DescribeDomainEndpointOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the domain's endpoint options, specifically whether all requests to the domain must arrive over HTTPS. For more information, see Configuring Domain Endpoint Options in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeDomainEndpointOptions(new DescribeDomainEndpointOptionsOperationRequest
    {
        Body = new ActionDescribeDomainEndpointOptionsRequest { DomainName = "some example string" },
    });
}
catch (ApiException<DescribeDomainEndpointOptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeDomainEndpointOptionsOperationRequest](src/AmazonCloudsearch/Requests/Operations/DescribeDomainEndpointOptionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DescribeDomainEndpointOptionsError](src/AmazonCloudsearch/Errors/DescribeDomainEndpointOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeExpressions(DescribeExpressionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the expressions configured for the search domain. Can be limited to specific expressions by name. By default, shows all expressions and includes any pending changes to the configuration. Set the Deployed option to true to show the active configuration and exclude pending changes. For more information, see Configuring Expressions in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeExpressions(new DescribeExpressionsOperationRequest
    {
        Body = new ActionDescribeExpressionsRequest { DomainName = "some example string" },
    });
}
catch (ApiException<DescribeExpressionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeExpressionsOperationRequest](src/AmazonCloudsearch/Requests/Operations/DescribeExpressionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DescribeExpressionsError](src/AmazonCloudsearch/Errors/DescribeExpressionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeScalingParameters(DescribeScalingParametersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the scaling parameters configured for a domain. A domain's scaling parameters specify the desired search instance type and replication count. For more information, see Configuring Scaling Options in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeScalingParameters(new DescribeScalingParametersOperationRequest
    {
        Body = new ActionDescribeScalingParametersRequest { DomainName = "some example string" },
    });
}
catch (ApiException<DescribeScalingParametersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeScalingParametersOperationRequest](src/AmazonCloudsearch/Requests/Operations/DescribeScalingParametersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DescribeScalingParametersError](src/AmazonCloudsearch/Errors/DescribeScalingParametersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeServiceAccessPolicies(DescribeServiceAccessPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets information about the access policies that control access to the domain's document and search endpoints. By default, shows the configuration with any pending changes. Set the Deployed option to true to show the active configuration and exclude pending changes. For more information, see Configuring Access for a Search Domain in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeServiceAccessPolicies(new DescribeServiceAccessPoliciesOperationRequest
    {
        Body = new ActionDescribeServiceAccessPoliciesRequest { DomainName = "some example string" },
    });
}
catch (ApiException<DescribeServiceAccessPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeServiceAccessPoliciesOperationRequest](src/AmazonCloudsearch/Requests/Operations/DescribeServiceAccessPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DescribeServiceAccessPoliciesError](src/AmazonCloudsearch/Errors/DescribeServiceAccessPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeSuggesters(DescribeSuggestersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets the suggesters configured for a domain. A suggester enables you to display possible matches before users finish typing their queries. Can be limited to specific suggesters by name. By default, shows all suggesters and includes any pending changes to the configuration. Set the Deployed option to true to show the active configuration and exclude pending changes. For more information, see Getting Search Suggestions in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DescribeSuggesters(new DescribeSuggestersOperationRequest
    {
        Body = new ActionDescribeSuggestersRequest { DomainName = "some example string" },
    });
}
catch (ApiException<DescribeSuggestersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeSuggestersOperationRequest](src/AmazonCloudsearch/Requests/Operations/DescribeSuggestersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[DescribeSuggestersError](src/AmazonCloudsearch/Errors/DescribeSuggestersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task IndexDocuments2(IndexDocuments2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Tells the search domain to start indexing its documents using the latest indexing options. This operation must be invoked to activate options whose OptionStatus is RequiresIndexDocuments.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.IndexDocuments2(new IndexDocuments2Request
    {
        Body = new ActionIndexDocumentsRequest { DomainName = "some example string" },
    });
}
catch (ApiException<IndexDocuments2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[IndexDocuments2Request](src/AmazonCloudsearch/Requests/Operations/IndexDocuments2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[IndexDocuments2Error](src/AmazonCloudsearch/Errors/IndexDocuments2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListDomainNames(ListDomainNamesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all search domains owned by an account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListDomainNames(new ListDomainNamesRequest { Body = new ActionListDomainNamesRequest() });
}
catch (ApiException<ListDomainNamesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListDomainNamesRequest](src/AmazonCloudsearch/Requests/Operations/ListDomainNamesRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[ListDomainNamesError](src/AmazonCloudsearch/Errors/ListDomainNamesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SearchResponse&gt; Search(SearchRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves a list of documents that match the specified search criteria. How you specify the search criteria depends on which query parser you use. Amazon CloudSearch supports four query parsers: simple: search all text and text-array fields for the specified string. Search for phrases, individual terms, and prefixes. structured: search specific fields, construct compound queries using Boolean operators, and use advanced features such as term boosting and proximity searching. lucene: specify search criteria using the Apache Lucene query parser syntax. dismax: specify search criteria using the simplified subset of the Apache Lucene query parser syntax defined by the DisMax query parser. For more information, see Searching Your Data in the Amazon CloudSearch Developer Guide. The endpoint for submitting Search requests is domain-specific. You submit search requests to a domain's search endpoint. To get the search endpoint for your domain, use the Amazon CloudSearch configuration service DescribeDomains action. A domain's endpoints are also displayed on the domain dashboard in the Amazon CloudSearch console.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.Search(new SearchRequest { Q = "some example string" });
    // TODO: Handle 'response' of type SearchResponse
}
catch (ApiException<SearchError> ex)
{
    if (ex.Error.TryGetSearchException(out var error))
    {
        // TODO: Handle 'error' of type SearchException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchRequest](src/AmazonCloudsearch/Requests/Operations/SearchRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SearchResponse](src/AmazonCloudsearch/Models/SearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[SearchError](src/AmazonCloudsearch/Errors/SearchError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SuggestResponse&gt; Suggest(SuggestRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves autocomplete suggestions for a partial query string. You can use suggestions enable you to display likely matches before users finish typing. In Amazon CloudSearch, suggestions are based on the contents of a particular text field. When you request suggestions, Amazon CloudSearch finds all of the documents whose values in the suggester field start with the specified query string. The beginning of the field must match the query string to be considered a match. For more information about configuring suggesters and retrieving suggestions, see Getting Suggestions in the Amazon CloudSearch Developer Guide. The endpoint for submitting Suggest requests is domain-specific. You submit suggest requests to a domain's search endpoint. To get the search endpoint for your domain, use the Amazon CloudSearch configuration service DescribeDomains action. A domain's endpoints are also displayed on the domain dashboard in the Amazon CloudSearch console.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.Suggest(new SuggestRequest
    {
        Q = "some example string",
        Suggester = "some example string",
    });
    // TODO: Handle 'response' of type SuggestResponse
}
catch (ApiException<SuggestError> ex)
{
    if (ex.Error.TryGetSearchException(out var error))
    {
        // TODO: Handle 'error' of type SearchException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SuggestRequest](src/AmazonCloudsearch/Requests/Operations/SuggestRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SuggestResponse](src/AmazonCloudsearch/Models/SuggestResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[SuggestError](src/AmazonCloudsearch/Errors/SuggestError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAvailabilityOptions(UpdateAvailabilityOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures the availability options for a domain. Enabling the Multi-AZ option expands an Amazon CloudSearch domain to an additional Availability Zone in the same Region to increase fault tolerance in the event of a service disruption. Changes to the Multi-AZ option can take about half an hour to become active. For more information, see Configuring Availability Options in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateAvailabilityOptions(new UpdateAvailabilityOptionsOperationRequest
    {
        Body = new ActionUpdateAvailabilityOptionsRequest { DomainName = "some example string", MultiAz = true },
    });
}
catch (ApiException<UpdateAvailabilityOptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAvailabilityOptionsOperationRequest](src/AmazonCloudsearch/Requests/Operations/UpdateAvailabilityOptionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[UpdateAvailabilityOptionsError](src/AmazonCloudsearch/Errors/UpdateAvailabilityOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateDomainEndpointOptions(UpdateDomainEndpointOptionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates the domain's endpoint options, specifically whether all requests to the domain must arrive over HTTPS. For more information, see Configuring Domain Endpoint Options in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateDomainEndpointOptions(new UpdateDomainEndpointOptionsOperationRequest
    {
        Body = new ActionUpdateDomainEndpointOptionsRequest
        {
            DomainName = "some example string",
            DomainEndpointOptions = new DomainEndpointOptions(),
        },
    });
}
catch (ApiException<UpdateDomainEndpointOptionsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateDomainEndpointOptionsOperationRequest](src/AmazonCloudsearch/Requests/Operations/UpdateDomainEndpointOptionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[UpdateDomainEndpointOptionsError](src/AmazonCloudsearch/Errors/UpdateDomainEndpointOptionsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateScalingParameters(UpdateScalingParametersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures scaling parameters for a domain. A domain's scaling parameters specify the desired search instance type and replication count. Amazon CloudSearch will still automatically scale your domain based on the volume of data and traffic, but not below the desired instance type and replication count. If the Multi-AZ option is enabled, these values control the resources used per Availability Zone. For more information, see Configuring Scaling Options in the Amazon CloudSearch Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateScalingParameters(new UpdateScalingParametersOperationRequest
    {
        Body = new ActionUpdateScalingParametersRequest
        {
            DomainName = "some example string",
            ScalingParameters = new ScalingParameters(),
        },
    });
}
catch (ApiException<UpdateScalingParametersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateScalingParametersOperationRequest](src/AmazonCloudsearch/Requests/Operations/UpdateScalingParametersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[UpdateScalingParametersError](src/AmazonCloudsearch/Errors/UpdateScalingParametersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateServiceAccessPolicies(UpdateServiceAccessPoliciesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Configures the access rules that control access to the domain's document and search endpoints. For more information, see Configuring Access for an Amazon CloudSearch Domain.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.UpdateServiceAccessPolicies(new UpdateServiceAccessPoliciesOperationRequest
    {
        Body = new ActionUpdateServiceAccessPoliciesRequest
        {
            DomainName = "some example string",
            AccessPolicies = "some example string",
        },
    });
}
catch (ApiException<UpdateServiceAccessPoliciesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateServiceAccessPoliciesOperationRequest](src/AmazonCloudsearch/Requests/Operations/UpdateServiceAccessPoliciesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[UpdateServiceAccessPoliciesError](src/AmazonCloudsearch/Errors/UpdateServiceAccessPoliciesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UploadDocumentsResponse&gt; UploadDocuments(UploadDocumentsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Posts a batch of documents to a search domain for indexing. A document batch is a collection of add and delete operations that represent the documents you want to add, update, or delete from your domain. Batches can be described in either JSON or XML. Each item that you want Amazon CloudSearch to return as a search result (such as a product) is represented as a document. Every document has a unique ID and one or more fields that contain the data that you want to search and return in results. Individual documents cannot contain more than 1 MB of data. The entire batch cannot exceed 5 MB. To get the best possible upload performance, group add and delete operations in batches that are close the 5 MB limit. Submitting a large volume of single-document batches can overload a domain's document service. The endpoint for submitting UploadDocuments requests is domain-specific. To get the document endpoint for your domain, use the Amazon CloudSearch configuration service DescribeDomains action. A domain's endpoints are also displayed on the domain dashboard in the Amazon CloudSearch console. For more information about formatting your data for Amazon CloudSearch, see Preparing Your Data in th

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Operations.UploadDocuments(new UploadDocumentsRequest
    {
        ContentType = ContentType.ApplicationJson,
    });
    // TODO: Handle 'response' of type UploadDocumentsResponse
}
catch (ApiException<UploadDocumentsError> ex)
{
    if (ex.Error.TryGetDocumentServiceException(out var error))
    {
        // TODO: Handle 'error' of type DocumentServiceException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UploadDocumentsRequest](src/AmazonCloudsearch/Requests/Operations/UploadDocumentsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UploadDocumentsResponse](src/AmazonCloudsearch/Models/UploadDocumentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonCloudsearch/Core/Exceptions/ApiException.cs)&lt;[UploadDocumentsError](src/AmazonCloudsearch/Errors/UploadDocumentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

