using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Models;

public record ActionDeleteExpressionRequest
{
    [JsonPropertyName("Action")]
    public string Action { get; } = "DeleteExpression";

    [JsonPropertyName("Version")]
    public string Version { get; } = "2013-01-01";

    [JsonPropertyName("DomainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Expression to delete.
    /// </summary>
    [JsonPropertyName("ExpressionName")]
    public required string ExpressionName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
