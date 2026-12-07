using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Enum;

namespace AmazonCloudsearch.Models.Enums;

/// <summary>
/// The minimum required TLS version
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TlsSecurityPolicy>))]
public sealed class TlsSecurityPolicy : OpenStringEnum<TlsSecurityPolicy>
{
    private TlsSecurityPolicy(string value) : base(value)
    {
    }

    public static readonly TlsSecurityPolicy PolicyMinTls10201907 = new("Policy-Min-TLS-1-0-2019-07");

    public static readonly TlsSecurityPolicy PolicyMinTls12201907 = new("Policy-Min-TLS-1-2-2019-07");

    public TResult Match<TResult>(Func<TResult> onPolicyMinTls10201907,
        Func<TResult> onPolicyMinTls12201907,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PolicyMinTls10201907 => onPolicyMinTls10201907(),
            _ when this == PolicyMinTls12201907 => onPolicyMinTls12201907(),
            _ => otherwise(Value)
        };

    public void Match(Action onPolicyMinTls10201907, Action onPolicyMinTls12201907, Action<string> otherwise)
    {
        if (this == PolicyMinTls10201907) onPolicyMinTls10201907();
        else if (this == PolicyMinTls12201907) onPolicyMinTls12201907();
        else otherwise(Value);
    }
}
