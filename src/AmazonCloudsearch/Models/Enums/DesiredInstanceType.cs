using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Enum;

namespace AmazonCloudsearch.Models.Enums;

/// <summary>
/// The instance type that you want to preconfigure for your domain. For example, search.m1.small.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DesiredInstanceType>))]
public sealed class DesiredInstanceType : OpenStringEnum<DesiredInstanceType>
{
    private DesiredInstanceType(string value) : base(value)
    {
    }

    public static readonly DesiredInstanceType SearchM1Small = new("search.m1.small");

    public static readonly DesiredInstanceType SearchM1Large = new("search.m1.large");

    public static readonly DesiredInstanceType SearchM2Xlarge = new("search.m2.xlarge");

    public static readonly DesiredInstanceType SearchM22Xlarge = new("search.m2.2xlarge");

    public static readonly DesiredInstanceType SearchM3Medium = new("search.m3.medium");

    public static readonly DesiredInstanceType SearchM3Large = new("search.m3.large");

    public static readonly DesiredInstanceType SearchM3Xlarge = new("search.m3.xlarge");

    public static readonly DesiredInstanceType SearchM32Xlarge = new("search.m3.2xlarge");

    public static readonly DesiredInstanceType SearchSmall = new("search.small");

    public static readonly DesiredInstanceType SearchMedium = new("search.medium");

    public static readonly DesiredInstanceType SearchLarge = new("search.large");

    public static readonly DesiredInstanceType SearchXlarge = new("search.xlarge");

    public static readonly DesiredInstanceType Search2Xlarge = new("search.2xlarge");

    public static readonly DesiredInstanceType SearchPreviousgenerationSmall = new("search.previousgeneration.small");

    public static readonly DesiredInstanceType SearchPreviousgenerationLarge = new("search.previousgeneration.large");

    public static readonly DesiredInstanceType SearchPreviousgenerationXlarge = new("search.previousgeneration.xlarge");

    public static readonly DesiredInstanceType SearchPreviousgeneration2Xlarge = new(
        "search.previousgeneration.2xlarge");

    public TResult Match<TResult>(Func<TResult> onSearchM1Small,
        Func<TResult> onSearchM1Large,
        Func<TResult> onSearchM2Xlarge,
        Func<TResult> onSearchM22Xlarge,
        Func<TResult> onSearchM3Medium,
        Func<TResult> onSearchM3Large,
        Func<TResult> onSearchM3Xlarge,
        Func<TResult> onSearchM32Xlarge,
        Func<TResult> onSearchSmall,
        Func<TResult> onSearchMedium,
        Func<TResult> onSearchLarge,
        Func<TResult> onSearchXlarge,
        Func<TResult> onSearch2Xlarge,
        Func<TResult> onSearchPreviousgenerationSmall,
        Func<TResult> onSearchPreviousgenerationLarge,
        Func<TResult> onSearchPreviousgenerationXlarge,
        Func<TResult> onSearchPreviousgeneration2Xlarge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SearchM1Small => onSearchM1Small(),
            _ when this == SearchM1Large => onSearchM1Large(),
            _ when this == SearchM2Xlarge => onSearchM2Xlarge(),
            _ when this == SearchM22Xlarge => onSearchM22Xlarge(),
            _ when this == SearchM3Medium => onSearchM3Medium(),
            _ when this == SearchM3Large => onSearchM3Large(),
            _ when this == SearchM3Xlarge => onSearchM3Xlarge(),
            _ when this == SearchM32Xlarge => onSearchM32Xlarge(),
            _ when this == SearchSmall => onSearchSmall(),
            _ when this == SearchMedium => onSearchMedium(),
            _ when this == SearchLarge => onSearchLarge(),
            _ when this == SearchXlarge => onSearchXlarge(),
            _ when this == Search2Xlarge => onSearch2Xlarge(),
            _ when this == SearchPreviousgenerationSmall => onSearchPreviousgenerationSmall(),
            _ when this == SearchPreviousgenerationLarge => onSearchPreviousgenerationLarge(),
            _ when this == SearchPreviousgenerationXlarge => onSearchPreviousgenerationXlarge(),
            _ when this == SearchPreviousgeneration2Xlarge => onSearchPreviousgeneration2Xlarge(),
            _ => otherwise(Value)
        };

    public void Match(Action onSearchM1Small,
        Action onSearchM1Large,
        Action onSearchM2Xlarge,
        Action onSearchM22Xlarge,
        Action onSearchM3Medium,
        Action onSearchM3Large,
        Action onSearchM3Xlarge,
        Action onSearchM32Xlarge,
        Action onSearchSmall,
        Action onSearchMedium,
        Action onSearchLarge,
        Action onSearchXlarge,
        Action onSearch2Xlarge,
        Action onSearchPreviousgenerationSmall,
        Action onSearchPreviousgenerationLarge,
        Action onSearchPreviousgenerationXlarge,
        Action onSearchPreviousgeneration2Xlarge,
        Action<string> otherwise)
    {
        if (this == SearchM1Small) onSearchM1Small();
        else if (this == SearchM1Large) onSearchM1Large();
        else if (this == SearchM2Xlarge) onSearchM2Xlarge();
        else if (this == SearchM22Xlarge) onSearchM22Xlarge();
        else if (this == SearchM3Medium) onSearchM3Medium();
        else if (this == SearchM3Large) onSearchM3Large();
        else if (this == SearchM3Xlarge) onSearchM3Xlarge();
        else if (this == SearchM32Xlarge) onSearchM32Xlarge();
        else if (this == SearchSmall) onSearchSmall();
        else if (this == SearchMedium) onSearchMedium();
        else if (this == SearchLarge) onSearchLarge();
        else if (this == SearchXlarge) onSearchXlarge();
        else if (this == Search2Xlarge) onSearch2Xlarge();
        else if (this == SearchPreviousgenerationSmall) onSearchPreviousgenerationSmall();
        else if (this == SearchPreviousgenerationLarge) onSearchPreviousgenerationLarge();
        else if (this == SearchPreviousgenerationXlarge) onSearchPreviousgenerationXlarge();
        else if (this == SearchPreviousgeneration2Xlarge) onSearchPreviousgeneration2Xlarge();
        else otherwise(Value);
    }
}
