using AmazonCloudsearch.Core;
using AmazonCloudsearch.Core.Authentication;
using AmazonCloudsearch.Core.Authentication.ApiKey;

namespace AmazonCloudsearch;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonCloudsearchClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_CLOUDSEARCH_SIGV4"));
    }
}
