using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Micro.Rest.Api.PersonalMessage.Controllers
{
    internal static class ExceptionsHelper
    {
        internal static void ThrowArgumentException(this HttpRequestMessage request, string argument)
        {
            ThrowException(request, HttpStatusCode.BadRequest, "{argument} is missing or wrong, and it's correctness required to process your call.");
        }

        internal static void ThrowNotFoundException(this HttpRequestMessage request, string argument)
        {
            ThrowException(request, HttpStatusCode.NotFound, "{argument} not found.");
        }

        internal static void ThrowInternalServerErrorException(this HttpRequestMessage request)
        {
            ThrowException(request, HttpStatusCode.InternalServerError, "an internal error has occurred in the back-end, please try again later.");
        }

        internal static void ThrowException(this HttpRequestMessage request, HttpStatusCode code, string message)
        {
            throw new HttpResponseException(request.CreateErrorResponse(code, message));
        }

        internal static void ThrowForbiddenException(this HttpRequestMessage request)
        {
            ThrowException(request, HttpStatusCode.Forbidden, "You're not authorized to perform this action.");
        }

        internal static void ThrowExceedAvailablePointsException(this HttpRequestMessage request)
        {
            ThrowException(request, HttpStatusCode.PreconditionFailed, "the transaction Exceeds available points.");
        }
    }
}