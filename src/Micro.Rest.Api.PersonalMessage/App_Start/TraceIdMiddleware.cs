using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Micro.Rest.Api.PersonalMessage.App_Start
{
    public class TraceIdMiddleware : ActionFilterAttribute
    {
        private static readonly ILogger logger = LogManager.GetCurrentClassLogger();

        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            var traceId = actionContext.Request.Headers.Contains("X-Trace-ID")
                ? actionContext.Request.Headers.GetValues("X-Trace-ID").First()
                : Guid.NewGuid().ToString(); // Generate a new TraceId if it's missing

            GlobalDiagnosticsContext.Set("TraceId", traceId);

            HttpContext.Current.Items["TraceId"] = traceId;

            base.OnActionExecuting(actionContext);
        }
    }
}