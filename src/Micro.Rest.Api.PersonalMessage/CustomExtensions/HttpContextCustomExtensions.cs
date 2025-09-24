using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.CustomExtensions
{
    public static class HttpContextExtensions
    {
        public static string GetTraceId(this HttpContext context)
        {
            return context?.Items["TraceId"] as string ?? Guid.NewGuid().ToString();
        }
    }
}