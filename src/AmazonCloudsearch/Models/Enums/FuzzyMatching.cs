using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Enum;

namespace AmazonCloudsearch.Models.Enums;

/// <summary>
/// The level of fuzziness allowed when suggesting matches for a string: none, low, or high. With none, the specified string is treated as an exact prefix. With low, suggestions must differ from the specified string by no more than one character. With high, suggestions can differ by up to two characters. The default is none.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FuzzyMatching>))]
public sealed class FuzzyMatching : OpenStringEnum<FuzzyMatching>
{
    private FuzzyMatching(string value) : base(value)
    {
    }

    public static readonly FuzzyMatching None = new("none");

    public static readonly FuzzyMatching Low = new("low");

    public static readonly FuzzyMatching High = new("high");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onLow,
        Func<TResult> onHigh,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Low => onLow(),
            _ when this == High => onHigh(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onLow, Action onHigh, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Low) onLow();
        else if (this == High) onHigh();
        else otherwise(Value);
    }
}
