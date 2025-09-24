using Common.Helpers;
using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Reflection;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.App_Code
{
    public class ConnectionManager
    {
        public ConnectionManager()
        {
        }

        public static void ResolveConnection()
        {
            Logger _logger = LogManager.GetLogger("DefaultTrace");
            var writable = typeof(ConfigurationElement).GetField("_bReadOnly", BindingFlags.Instance | BindingFlags.NonPublic);

            foreach (ConnectionStringSettings css in ConfigurationManager.ConnectionStrings)
            {
                try
                {
                    writable.SetValue(css, false);
                    css.ConnectionString = css.ConnectionString.Decrypt();
                }
                catch (Exception ex)
                {
                    _logger.Error(ex);
                }
            } 
        }
    }
}