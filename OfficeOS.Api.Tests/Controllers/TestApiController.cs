using OfficeOS.Api.Controllers.Base;
using System.Net;

namespace OfficeOS.Api.Tests.Controllers
{
    internal class TestApiController : ApiControllerBase
    {
        public IPAddress? GetRemoteIpAddress()
            => RemoteIpAddress();

        public string? GetUserAgent()
            => GetUserAgent();

        public CancellationToken GetRequestCancellationToken()
            => RequestCancellationToken;

        public string GetRequestTraceId()
            => RequestTraceId;
    }
}
