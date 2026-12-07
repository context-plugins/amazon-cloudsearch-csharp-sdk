using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Enum;

namespace AmazonCloudsearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<IndexFieldType>))]
public sealed class IndexFieldType : OpenStringEnum<IndexFieldType>
{
    private IndexFieldType(string value) : base(value)
    {
    }

    public static readonly IndexFieldType Int = new("int");

    public static readonly IndexFieldType Double = new("double");

    public static readonly IndexFieldType Literal = new("literal");

    public static readonly IndexFieldType Text = new("text");

    public static readonly IndexFieldType Date = new("date");

    public static readonly IndexFieldType Latlon = new("latlon");

    public static readonly IndexFieldType IntArray = new("int-array");

    public static readonly IndexFieldType DoubleArray = new("double-array");

    public static readonly IndexFieldType LiteralArray = new("literal-array");

    public static readonly IndexFieldType TextArray = new("text-array");

    public static readonly IndexFieldType DateArray = new("date-array");

    public TResult Match<TResult>(Func<TResult> onInt,
        Func<TResult> onDouble,
        Func<TResult> onLiteral,
        Func<TResult> onText,
        Func<TResult> onDate,
        Func<TResult> onLatlon,
        Func<TResult> onIntArray,
        Func<TResult> onDoubleArray,
        Func<TResult> onLiteralArray,
        Func<TResult> onTextArray,
        Func<TResult> onDateArray,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Int => onInt(),
            _ when this == Double => onDouble(),
            _ when this == Literal => onLiteral(),
            _ when this == Text => onText(),
            _ when this == Date => onDate(),
            _ when this == Latlon => onLatlon(),
            _ when this == IntArray => onIntArray(),
            _ when this == DoubleArray => onDoubleArray(),
            _ when this == LiteralArray => onLiteralArray(),
            _ when this == TextArray => onTextArray(),
            _ when this == DateArray => onDateArray(),
            _ => otherwise(Value)
        };

    public void Match(Action onInt,
        Action onDouble,
        Action onLiteral,
        Action onText,
        Action onDate,
        Action onLatlon,
        Action onIntArray,
        Action onDoubleArray,
        Action onLiteralArray,
        Action onTextArray,
        Action onDateArray,
        Action<string> otherwise)
    {
        if (this == Int) onInt();
        else if (this == Double) onDouble();
        else if (this == Literal) onLiteral();
        else if (this == Text) onText();
        else if (this == Date) onDate();
        else if (this == Latlon) onLatlon();
        else if (this == IntArray) onIntArray();
        else if (this == DoubleArray) onDoubleArray();
        else if (this == LiteralArray) onLiteralArray();
        else if (this == TextArray) onTextArray();
        else if (this == DateArray) onDateArray();
        else otherwise(Value);
    }
}
