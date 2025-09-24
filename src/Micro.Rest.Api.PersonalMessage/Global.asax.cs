using Micro.Rest.Api.PersonalMessage.App_Code;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Routing;

namespace Micro.Rest.Api.PersonalMessage
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            ConnectionManager.ResolveConnection();
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}
