using System.Net.Http;

namespace AmazonCloudsearch.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
