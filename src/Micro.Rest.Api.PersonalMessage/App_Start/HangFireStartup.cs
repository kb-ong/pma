using Hangfire;
using Hangfire.SqlServer;
using Micro.Rest.Api.PersonalMessage.Helpers;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Micro.Rest.Api.PersonalMessage.Services;
using Microsoft.Owin;
using Microsoft.Practices.Unity;
using Owin;
using System;
using Hangfire.Dashboard;

[assembly: OwinStartup(typeof(Micro.Rest.Api.PersonalMessage.App_Start.HangFireStartup))]

namespace Micro.Rest.Api.PersonalMessage.App_Start
{
    public partial class HangFireStartup
    {
        private NLog.Logger _hangFireLog = NLog.LogManager.GetLogger("Hangfire_nlogdir");

        public void Configuration(IAppBuilder app)
        {
            try
            {
                if (System.Configuration.ConfigurationManager.AppSettings["InstanceOfHangFire"] == "1")
                {
                    string defaultBrand = System.Configuration.ConfigurationManager.AppSettings["DefaultBrand"].ToString();
                    var container = new UnityContainer();
                    GlobalConfiguration.Configuration.UseActivator(new ContainerJobActivator(container, defaultBrand));
                    
                    if (!string.IsNullOrEmpty(defaultBrand))
                    {
                        GlobalConfiguration.Configuration.UseSqlServerStorage(defaultBrand + "HangFireDBCon", GetSQLServerStorageOptions());

                        app.UseHangfireDashboard("/hangfire", new DashboardOptions
                        {
                            Authorization = new[] { new HFAuthorizationFilter() },
                            IsReadOnlyFunc = (DashboardContext context) => Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["HangFireDashboardReadOnly"])
                        });

                        app.UseHangfireServer(new BackgroundJobServerOptions()
                        {
                            // order defines priority
                            // queue names should be lowercase only
                            Queues = new[] { "default", "pmaqueue" },
                            WorkerCount = 20
                        });
                    }
                }
            }
            catch (Exception e)
            {
                _hangFireLog.Error(e.Message);
                throw e;
            }
        }

        public static SqlServerStorageOptions GetSQLServerStorageOptions()
        {
            var options = new SqlServerStorageOptions
            {
                SchemaName = (System.Configuration.ConfigurationManager.AppSettings["HangfireSchemaName"]).ToString(),
                PrepareSchemaIfNecessary = false,
                CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                SlidingInvisibilityTimeout = TimeSpan.FromMinutes(5),
                QueuePollInterval = TimeSpan.FromSeconds(30),
                UseRecommendedIsolationLevel = true,
                UsePageLocksOnDequeue = true,
                DisableGlobalLocks = true
            };
            return options;
        }

    }

    public class ContainerJobActivator : JobActivator
    {
        private IUnityContainer _container;

        public ContainerJobActivator(IUnityContainer container, string defaultBrand)
        {
            _container = container;
            _container.RegisterType<IPersonalMessageService, PersonalMessageService>();
            _container.RegisterType<IPushNotification, PushNotification>();
            _container.RegisterType<IPushNotification, PushNotification>(new InjectionConstructor(defaultBrand));
        }

        public override object ActivateJob(Type type)
        {
            return _container.Resolve(type);
        }

    }

    public class HFAuthorizationFilter : IDashboardAuthorizationFilter
    {
        public bool Authorize(Hangfire.Dashboard.DashboardContext context)
        {
            return true;
        }
    }
}