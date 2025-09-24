using System.Net.Http.Headers;
using System.Web.Http;
using Micro.Rest.Api.PersonalMessage.App_Start;
using Microsoft.Practices.Unity;

namespace Micro.Rest.Api.PersonalMessage
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services
            var container = new UnityContainer();

            config.DependencyResolver = new UnityResolver(container);

            // Web API Trace Id
            config.Filters.Add(new TraceIdMiddleware());

            // Web API routes
            config.MapHttpAttributeRoutes();

            config.Routes.MapHttpRoute(
                name: "DefaultApi",
                routeTemplate: "{controller}/{action}/{id}",
                defaults: new { id = RouteParameter.Optional }
            );
            
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/html"));
            config.Formatters.JsonFormatter.SupportedMediaTypes.Add(new MediaTypeHeaderValue("text/plain"));
        }
    }
}
