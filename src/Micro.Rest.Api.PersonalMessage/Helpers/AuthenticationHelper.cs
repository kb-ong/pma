using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;

namespace Micro.Rest.Api.PersonalMessage.Controllers
{
    internal static class AuthenticationHelper
    {
        internal static string GetTokenOrThrow(this HttpRequestMessage request)
        {
            IEnumerable<string> token;
            if(request.Headers.TryGetValues("token", out token))
                return token.Single();
            else
                request.ThrowAuthenticationTokenIsMissing();
            return null;
        }

        private static void ThrowAuthenticationTokenIsMissing(this HttpRequestMessage request)
        {
            request.ThrowException(HttpStatusCode.BadRequest, "Authentication Token is missing.");
        }

        internal static string GetToken(this HttpRequestMessage request)
        {
            IEnumerable<string> token;
            if (request.Headers.TryGetValues("token", out token))
                return token.Single();
            return null;
        }

        internal static void ThrowNotAuthorizedException(this HttpRequestMessage request)
        {
            request.ThrowException(HttpStatusCode.Unauthorized, "Authentication Token is expired or not valid.");
        }

    }
}