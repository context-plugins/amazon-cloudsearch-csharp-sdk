using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Enum;

namespace AmazonCloudsearch.Models.Enums;

/// <summary>
/// The level of algorithmic stemming to perform: none, minimal, light, or full. The available levels vary depending on the language. For more information, see Language Specific Text Processing Settings in the Amazon CloudSearch Developer Guide
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AlgorithmicStemming>))]
public sealed class AlgorithmicStemming : OpenStringEnum<AlgorithmicStemming>
{
    private AlgorithmicStemming(string value) : base(value)
    {
    }

    public static readonly AlgorithmicStemming None = new("none");

    public static readonly AlgorithmicStemming Minimal = new("minimal");

    public static readonly AlgorithmicStemming Light = new("light");

    public static readonly AlgorithmicStemming Full = new("full");

    public TResult Match<TResult>(Func<TResult> onNone,
        Func<TResult> onMinimal,
        Func<TResult> onLight,
        Func<TResult> onFull,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == Minimal => onMinimal(),
            _ when this == Light => onLight(),
            _ when this == Full => onFull(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onMinimal, Action onLight, Action onFull, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == Minimal) onMinimal();
        else if (this == Light) onLight();
        else if (this == Full) onFull();
        else otherwise(Value);
    }
}
