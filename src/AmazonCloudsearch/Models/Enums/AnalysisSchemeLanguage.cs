using System;
using System.Text.Json.Serialization;
using AmazonCloudsearch.Core.Enum;

namespace AmazonCloudsearch.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AnalysisSchemeLanguage>))]
public sealed class AnalysisSchemeLanguage : OpenStringEnum<AnalysisSchemeLanguage>
{
    private AnalysisSchemeLanguage(string value) : base(value)
    {
    }

    public static readonly AnalysisSchemeLanguage Ar = new("ar");

    public static readonly AnalysisSchemeLanguage Bg = new("bg");

    public static readonly AnalysisSchemeLanguage Ca = new("ca");

    public static readonly AnalysisSchemeLanguage Cs = new("cs");

    public static readonly AnalysisSchemeLanguage Da = new("da");

    public static readonly AnalysisSchemeLanguage De = new("de");

    public static readonly AnalysisSchemeLanguage El = new("el");

    public static readonly AnalysisSchemeLanguage En = new("en");

    public static readonly AnalysisSchemeLanguage Es = new("es");

    public static readonly AnalysisSchemeLanguage Eu = new("eu");

    public static readonly AnalysisSchemeLanguage Fa = new("fa");

    public static readonly AnalysisSchemeLanguage Fi = new("fi");

    public static readonly AnalysisSchemeLanguage Fr = new("fr");

    public static readonly AnalysisSchemeLanguage Ga = new("ga");

    public static readonly AnalysisSchemeLanguage Gl = new("gl");

    public static readonly AnalysisSchemeLanguage He = new("he");

    public static readonly AnalysisSchemeLanguage Hi = new("hi");

    public static readonly AnalysisSchemeLanguage Hu = new("hu");

    public static readonly AnalysisSchemeLanguage Hy = new("hy");

    public static readonly AnalysisSchemeLanguage Id = new("id");

    public static readonly AnalysisSchemeLanguage It = new("it");

    public static readonly AnalysisSchemeLanguage Ja = new("ja");

    public static readonly AnalysisSchemeLanguage Ko = new("ko");

    public static readonly AnalysisSchemeLanguage Lv = new("lv");

    public static readonly AnalysisSchemeLanguage Mul = new("mul");

    public static readonly AnalysisSchemeLanguage Nl = new("nl");

    public static readonly AnalysisSchemeLanguage No = new("no");

    public static readonly AnalysisSchemeLanguage Pt = new("pt");

    public static readonly AnalysisSchemeLanguage Ro = new("ro");

    public static readonly AnalysisSchemeLanguage Ru = new("ru");

    public static readonly AnalysisSchemeLanguage Sv = new("sv");

    public static readonly AnalysisSchemeLanguage Th = new("th");

    public static readonly AnalysisSchemeLanguage Tr = new("tr");

    public static readonly AnalysisSchemeLanguage ZhHans = new("zh-Hans");

    public static readonly AnalysisSchemeLanguage ZhHant = new("zh-Hant");

    public TResult Match<TResult>(Func<TResult> onAr,
        Func<TResult> onBg,
        Func<TResult> onCa,
        Func<TResult> onCs,
        Func<TResult> onDa,
        Func<TResult> onDe,
        Func<TResult> onEl,
        Func<TResult> onEn,
        Func<TResult> onEs,
        Func<TResult> onEu,
        Func<TResult> onFa,
        Func<TResult> onFi,
        Func<TResult> onFr,
        Func<TResult> onGa,
        Func<TResult> onGl,
        Func<TResult> onHe,
        Func<TResult> onHi,
        Func<TResult> onHu,
        Func<TResult> onHy,
        Func<TResult> onId,
        Func<TResult> onIt,
        Func<TResult> onJa,
        Func<TResult> onKo,
        Func<TResult> onLv,
        Func<TResult> onMul,
        Func<TResult> onNl,
        Func<TResult> onNo,
        Func<TResult> onPt,
        Func<TResult> onRo,
        Func<TResult> onRu,
        Func<TResult> onSv,
        Func<TResult> onTh,
        Func<TResult> onTr,
        Func<TResult> onZhHans,
        Func<TResult> onZhHant,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ar => onAr(),
            _ when this == Bg => onBg(),
            _ when this == Ca => onCa(),
            _ when this == Cs => onCs(),
            _ when this == Da => onDa(),
            _ when this == De => onDe(),
            _ when this == El => onEl(),
            _ when this == En => onEn(),
            _ when this == Es => onEs(),
            _ when this == Eu => onEu(),
            _ when this == Fa => onFa(),
            _ when this == Fi => onFi(),
            _ when this == Fr => onFr(),
            _ when this == Ga => onGa(),
            _ when this == Gl => onGl(),
            _ when this == He => onHe(),
            _ when this == Hi => onHi(),
            _ when this == Hu => onHu(),
            _ when this == Hy => onHy(),
            _ when this == Id => onId(),
            _ when this == It => onIt(),
            _ when this == Ja => onJa(),
            _ when this == Ko => onKo(),
            _ when this == Lv => onLv(),
            _ when this == Mul => onMul(),
            _ when this == Nl => onNl(),
            _ when this == No => onNo(),
            _ when this == Pt => onPt(),
            _ when this == Ro => onRo(),
            _ when this == Ru => onRu(),
            _ when this == Sv => onSv(),
            _ when this == Th => onTh(),
            _ when this == Tr => onTr(),
            _ when this == ZhHans => onZhHans(),
            _ when this == ZhHant => onZhHant(),
            _ => otherwise(Value)
        };

    public void Match(Action onAr,
        Action onBg,
        Action onCa,
        Action onCs,
        Action onDa,
        Action onDe,
        Action onEl,
        Action onEn,
        Action onEs,
        Action onEu,
        Action onFa,
        Action onFi,
        Action onFr,
        Action onGa,
        Action onGl,
        Action onHe,
        Action onHi,
        Action onHu,
        Action onHy,
        Action onId,
        Action onIt,
        Action onJa,
        Action onKo,
        Action onLv,
        Action onMul,
        Action onNl,
        Action onNo,
        Action onPt,
        Action onRo,
        Action onRu,
        Action onSv,
        Action onTh,
        Action onTr,
        Action onZhHans,
        Action onZhHant,
        Action<string> otherwise)
    {
        if (this == Ar) onAr();
        else if (this == Bg) onBg();
        else if (this == Ca) onCa();
        else if (this == Cs) onCs();
        else if (this == Da) onDa();
        else if (this == De) onDe();
        else if (this == El) onEl();
        else if (this == En) onEn();
        else if (this == Es) onEs();
        else if (this == Eu) onEu();
        else if (this == Fa) onFa();
        else if (this == Fi) onFi();
        else if (this == Fr) onFr();
        else if (this == Ga) onGa();
        else if (this == Gl) onGl();
        else if (this == He) onHe();
        else if (this == Hi) onHi();
        else if (this == Hu) onHu();
        else if (this == Hy) onHy();
        else if (this == Id) onId();
        else if (this == It) onIt();
        else if (this == Ja) onJa();
        else if (this == Ko) onKo();
        else if (this == Lv) onLv();
        else if (this == Mul) onMul();
        else if (this == Nl) onNl();
        else if (this == No) onNo();
        else if (this == Pt) onPt();
        else if (this == Ro) onRo();
        else if (this == Ru) onRu();
        else if (this == Sv) onSv();
        else if (this == Th) onTh();
        else if (this == Tr) onTr();
        else if (this == ZhHans) onZhHans();
        else if (this == ZhHant) onZhHant();
        else otherwise(Value);
    }
}
