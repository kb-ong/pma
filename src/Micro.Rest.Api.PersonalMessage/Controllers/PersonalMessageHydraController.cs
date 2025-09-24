using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Services;
using Micro.Service.Core;
using Swashbuckle.Swagger.Annotations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable;
using Micro.Rest.Api.PersonalMessage.Constant;
using static Micro.Rest.Api.PersonalMessage.Models.Enums;
using System.Configuration;
using NLog;
using Microsoft.Extensions.FileProviders;

namespace Micro.Rest.Api.PersonalMessage.Controllers
{
    public class PersonalMessageHydraController : BaseApiController
    {
        private static Logger _logger = LogManager.GetLogger("PersonalMessageHydraLog");

        /// <summary>
        /// Inserts new record of Personal Message message or template
        /// </summary>
        /// <returns>PersonalMessageCreationResponse<see cref="PMHydraCreationResponse"/></returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PMHydraCreationResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult CreatePersonalMessageHydra([FromUri] BusinessUnit businessUnit, [FromBody] PMHydraCreationRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            try
            {
                int sendNowBuffer = string.IsNullOrEmpty(ConfigurationManager.AppSettings["timeSendNowBuffer"]) ? 60 : Convert.ToInt32(ConfigurationManager.AppSettings["timeSendNowBuffer"]);

                var service = new PersonalMessageHydraService(businessUnit.ToString());

                //after 60 sec from now
                if (request.MessageItem.SendOnOption == (int)SendOnOption.Now && request.MessageItem.SendOn.HasValue)
                {
                    _logger.Trace(string.Format("CreatePersonalMessageHydra | Title : {0} | App title : {1} | Send date : {2} ",request.MessageItem.Title, request.MessageItem.AppTitle, request.MessageItem.SendOn.Value));
                    request.MessageItem.SendOn = request.MessageItem.SendOn.Value.AddSeconds(sendNowBuffer);
                    _logger.Trace(string.Format("CreatePersonalMessageHydra | Title : {0} | App title : {1} | After add sendNowBuffer - send date : {2} ", request.MessageItem.Title, request.MessageItem.AppTitle, request.MessageItem.SendOn.Value));
                }

                var response = service.CreatePersonalMessageHydra(request);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(DeleteHydraResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult DeletePersonalMessage([FromUri] BusinessUnit businessUnit, [FromBody] HydraRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            try
            {
                var service = new PersonalMessageHydraService(businessUnit.ToString());
                var success = service.DeletePersonalMessageById(request.MessageId, request.UserName);
                var response = new DeleteHydraResponse { IsSuccess =success };

                return Ok(response);
            }
            catch (Exception exe)
            {

                return InternalServerError(exe);
            }

        }

        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PMHydraRetrievalResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult RetrievePersonalMessageById([FromUri] BusinessUnit businessUnit, [FromBody] HydraRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            try
            {
                var service = new PersonalMessageHydraService(businessUnit.ToString());
                var response = service.RetrievePersonalMessageById(request.MessageId);

                return Ok(response);

            }
            catch (Exception exe)
            {

                return InternalServerError(exe);
            }

        }

        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PMHydraRetrievalListResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult RetrievePersonalMessageList([FromUri] BusinessUnit businessUnit, [FromBody] PMHydraListRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            try
            {
                var service = new PersonalMessageHydraService(businessUnit.ToString());
                var response = service.RetrievePersonalMessageList(request);

                return Ok(response);

            }
            catch (Exception exe)
            {

                return InternalServerError(exe);
            }

        }


        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PMHydraUpdateResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult UpdatePersonalMessageHydra([FromUri] BusinessUnit businessUnit, [FromBody] PMHydraUpdateRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            try
            {
                var service = new PersonalMessageHydraService(businessUnit.ToString());
                var response = service.UpdatePersonalMessageHydra(request);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        [HttpGet]
        public List<CustomVariableParameterModel> GetCustomVariableParametersByMessageID([FromUri] BusinessUnit businessUnit, [FromUri] int messageID, [FromUri] bool isAnnouncement)
        {
            return new PersonalMessageService(businessUnit.ToString()).GetCustomVariableParametersByMessageID(messageID, isAnnouncement);
        }

        /// <summary>
        /// Validate member.
        /// </summary>
        /// <param name="businessUnit">The business unit.</param>
        /// <param name="predefindmember">Predefined members of an announcement.</param>
        /// <returns></returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(List<PredefinedMembersList>))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult MemberValidation([FromUri] BusinessUnit businessUnit, [FromBody] PersonalMessagePredefinedMembers predefindmember)
        {
            try
            {
                var service = new PersonalMessageHydraService(businessUnit.ToString());
                var result = service.MemberValidation(predefindmember);
                return Ok(result);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Inserts new record of Personal Message using given Template ID
        /// </summary>
        /// <returns>PersonalMessageCreationResponse<see cref="PersonalMessageCreationResponse"/></returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PersonalMessageCreationResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult SkipHF([FromUri] BusinessUnit businessUnit, [FromBody] PersonalMessageCreationRequest _request, [FromUri] bool SkipHF = false)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                PersonalMessageCreationResponse _response = _service.PersonalMessageUsingTemplateSkipHF(_request,SkipHF);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(List<PMHydraHistoryResponse>))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult GetAllPersonalMessageByMemberCode([FromUri] BusinessUnit businessUnit, [FromBody] PMHydraHistoryRequest criteria)
        {
            if (criteria == null) throw new ArgumentNullException(nameof(criteria));
            try
            {
                var service = new PersonalMessageHydraService(businessUnit.ToString());
                var response = service.GetAllPersonalMessageByMemberCode(criteria.MemberCode, criteria.Language, criteria.Title, criteria.Type, criteria.UpdatedFrom, criteria.UpdatedTo);

                return Ok(response);

            }
            catch (Exception exe)
            {

                return InternalServerError(exe);
            }

        }
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PersonalMessageDropDownVM))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult PersonalMessageDropDownList([FromUri] BusinessUnit businessUnit)
        {                   
            try
            {
                if (businessUnit!=BusinessUnit.FUN88)
                {
                    throw new InvalidOperationException("Invalid business unit. Expected FUN88.");
                }

            PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
            PersonalMessageDropDownVM response = _service.PersonalMessageDropdownList();

            return Ok(response);

            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }                    
        }
    }
}
