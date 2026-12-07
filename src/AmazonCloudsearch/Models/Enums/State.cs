using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Enum;

namespace AmazonCloudsearch.Models.Enums;

/// <summary>
/// The state of processing a change to an option. Possible values: RequiresIndexDocuments: the option's latest value will not be deployed until IndexDocuments has been called and indexing is complete. Processing: the option's latest value is in the process of being activated. Active: the option's latest value is completely deployed. FailedToValidate: the option value is not compatible with the domain's data and cannot be used to index the data. You must either modify the option value or update or remove the incompatible documents.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State RequiresIndexDocuments = new("RequiresIndexDocuments");

    public static readonly State Processing = new("Processing");

    public static readonly State Active = new("Active");

    public static readonly State FailedToValidate = new("FailedToValidate");

    public TResult Match<TResult>(Func<TResult> onRequiresIndexDocuments,
        Func<TResult> onProcessing,
        Func<TResult> onActive,
        Func<TResult> onFailedToValidate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RequiresIndexDocuments => onRequiresIndexDocuments(),
            _ when this == Processing => onProcessing(),
            _ when this == Active => onActive(),
            _ when this == FailedToValidate => onFailedToValidate(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequiresIndexDocuments,
        Action onProcessing,
        Action onActive,
        Action onFailedToValidate,
        Action<string> otherwise)
    {
        if (this == RequiresIndexDocuments) onRequiresIndexDocuments();
        else if (this == Processing) onProcessing();
        else if (this == Active) onActive();
        else if (this == FailedToValidate) onFailedToValidate();
        else otherwise(Value);
    }
}
