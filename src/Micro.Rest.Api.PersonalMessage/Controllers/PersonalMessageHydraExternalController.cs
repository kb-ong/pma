using System;
using System.Collections.Generic;
using System.Configuration;
using System.Net;
using System.Web.Http;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Services;
using Micro.Service.Core;
using Newtonsoft.Json;
using NLog;
using Swashbuckle.Swagger.Annotations;

namespace Micro.Rest.Api.PersonalMessage.Controllers
{
    public class PersonalMessageHydraExternalController : BaseApiController
    {
        private static Logger _logger = LogManager.GetLogger("PersonalMessageHydraExternalLog");

        /// <summary>
        /// Directly send a message creation request with full complete HTML content
        /// </summary>
        /// <returns>SendPersonalMessageCreationResponse <see cref="SendPersonalMessageCreationResponse"/></returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(SendPersonalMessageCreationResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult SendPersonalMessage([FromUri] BusinessUnit businessUnit, [FromBody] SendPersonalMessageCreationRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            try
            {
                List<string> errorMessageList = new List<string>();
                int sendNowBuffer = string.IsNullOrEmpty(ConfigurationManager.AppSettings["timeSendNowBuffer"]) ? 60 : Convert.ToInt32(ConfigurationManager.AppSettings["timeSendNowBuffer"]);

                var service = new PersonalMessageHydraExternalService(businessUnit.ToString());
                //after 60 sec from now

                foreach (SendPersonalMessage item in request.SendPersonalMessages)
                {
                    if(item.SendDate <= DateTime.UtcNow.AddSeconds(sendNowBuffer))
                    {
                        item.SendDate = item.SendDate.AddSeconds(sendNowBuffer);
                    }

                    errorMessageList.AddRange(item.CustomValidation());
                }

                if (errorMessageList.Count > 0)
                {
                    return Content(HttpStatusCode.BadRequest, errorMessageList);
                }

                var response = service.SendPersonalMessage(request);

                if (!string.IsNullOrEmpty(response.ErrorMessage))
                    return Content(HttpStatusCode.InternalServerError, response.ErrorMessage);
                else
                    return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Retrieve message job run status
        /// </summary>
        /// <returns>GetSendPersonalMessageStatusResponse <see cref="GetSendPersonalMessageStatusResponse"/></returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(GetSendPersonalMessageStatusResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult GetSendPersonalMessageStatus([FromUri] BusinessUnit businessUnit, [FromBody] GetSendPersonalMessageStatusRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            try
            {
                var service = new PersonalMessageHydraExternalService(businessUnit.ToString());
                var response = service.GetSendPersonalMessageStatus(request);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Revive the Personal Message for reprocessing.
        /// </summary>
        /// <returns>Boolean result</returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(bool))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult RevivePersonalMessage([FromUri] BusinessUnit businessUnit, [FromUri] int? messageID)
        {
            if (!messageID.HasValue) throw new ArgumentNullException(nameof(messageID));
            try
            {
                PersonalMessageHydraService _hydraService = new PersonalMessageHydraService(businessUnit.ToString());
                bool checkedHangfire = _hydraService.GetHangfireExpireJobByMessageId(messageID.Value, businessUnit.ToString());
                bool response = _hydraService.LocateMessageJob(messageID.Value, businessUnit.ToString());
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }
    }
}