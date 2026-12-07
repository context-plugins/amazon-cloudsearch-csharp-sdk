using System.Threading;
using System.Threading.Tasks;
using AmazonCloudsearch.Core.Models;

namespace AmazonCloudsearch.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
