using NLog;
using Swashbuckle.Swagger.Annotations;
using System.Web.Http;
using System.Net;
using Micro.Rest.Api.Hydra.Models.MaintenancePlatformModels;
using System.Collections.Generic;
using Micro.Rest.Api.Hydra.Interfaces;
using Micro.Rest.Api.Hydra.Services;

namespace Micro.Rest.Api.Hydra.Controllers
{
    public class MaintenancePlatformController : ApiController
    {
        private static Logger _logger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// Get POST Sms from Front End
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("MaintenancePlatform/Get")]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(List<MaintenancePlatformSetting>))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(System.Exception))]
        public IHttpActionResult GetMaintenancePlatformSetting([FromUri] string buCode)
        {
            try
            {
                IMaintenancePlatformService mps = new MaintenancePlatformService(buCode);
                var response = mps.GetMaintenancePlatformSetting();
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                _logger.Error(ex, ex.Message);
                return InternalServerError(ex);
            }
        }

    }
}