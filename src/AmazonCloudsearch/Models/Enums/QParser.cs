using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Enum;

namespace AmazonCloudsearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<QParser>))]
public sealed class QParser : OpenStringEnum<QParser>
{
    private QParser(string value) : base(value)
    {
    }

    public static readonly QParser Simple = new("simple");

    public static readonly QParser Structured = new("structured");

    public static readonly QParser Lucene = new("lucene");

    public static readonly QParser Dismax = new("dismax");

    public TResult Match<TResult>(Func<TResult> onSimple,
        Func<TResult> onStructured,
        Func<TResult> onLucene,
        Func<TResult> onDismax,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Simple => onSimple(),
            _ when this == Structured => onStructured(),
            _ when this == Lucene => onLucene(),
            _ when this == Dismax => onDismax(),
            _ => otherwise(Value)
        };

    public void Match(Action onSimple, Action onStructured, Action onLucene, Action onDismax, Action<string> otherwise)
    {
        if (this == Simple) onSimple();
        else if (this == Structured) onStructured();
        else if (this == Lucene) onLucene();
        else if (this == Dismax) onDismax();
        else otherwise(Value);
    }
}
