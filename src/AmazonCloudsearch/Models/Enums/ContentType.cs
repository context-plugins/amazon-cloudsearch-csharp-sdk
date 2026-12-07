using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Enum;

namespace AmazonCloudsearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ContentType>))]
public sealed class ContentType : OpenStringEnum<ContentType>
{
    private ContentType(string value) : base(value)
    {
    }

    public static readonly ContentType ApplicationJson = new("application/json");

    public static readonly ContentType ApplicationXml = new("application/xml");

    public TResult Match<TResult>(Func<TResult> onApplicationJson,
        Func<TResult> onApplicationXml,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ApplicationJson => onApplicationJson(),
            _ when this == ApplicationXml => onApplicationXml(),
            _ => otherwise(Value)
        };

    public void Match(Action onApplicationJson, Action onApplicationXml, Action<string> otherwise)
    {
        if (this == ApplicationJson) onApplicationJson();
        else if (this == ApplicationXml) onApplicationXml();
        else otherwise(Value);
    }
}
