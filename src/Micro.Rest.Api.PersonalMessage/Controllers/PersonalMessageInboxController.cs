using System;
using Micro.Service.Core.Utilities;
using Micro.Rest.Api.PersonalMessage.Models;
using System.Net;
using Micro.Service.Core;
using System.Web.Http;
using NLog;
using System.Data.SqlClient;
using Swashbuckle.Swagger.Annotations;
using Micro.Rest.Api.PersonalMessage.Services;
using System.Collections.Generic;
using System.Web.Http.ModelBinding;
using System.Web.Http.Controllers;
using System.Linq;
using Micro.Rest.Api.PersonalMessage.Constant;

namespace Micro.Rest.Api.PersonalMessage.Controllers
{
    public class PersonalMessageInboxController : BaseApiController
    {
        #region Properties

        private static Logger _logger = LogManager.GetLogger("PersonalMessageLog");

        #endregion


        #region Methods (Public)
        /// <summary>
        /// Retrieves list of messages for a given member code. -- made available for BFF API
        /// </summary>
        /// <remarks>
        ///     *MessageTypeOptionID - for all brands use except Betway.<br/>
        ///     *MessageTypeOptionIDList - only for Betway use, other brands please use MessageTypeOptionID.
        /// </remarks>
        /// <returns>InboxMessagesResponse <see cref="InboxMessagesResponse"/></returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(InboxMessagesResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult InboxMessages([FromUri] BusinessUnit businessUnit, [FromUri] InboxMessagesRequest _request, [FromUri] string platform = null, [FromUri] string culture=null)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                InboxMessagesResponse _response = _service.InboxMessages(businessUnit, _request, platform, culture);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }



        /// <summary>
        ///Retrieves the message detail -- made available for BFF API
        /// </summary>
        /// <returns>InboxMessagesIndividualDetailResponse <see cref="InboxMessagesIndividualDetailResponse"/></returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(InboxMessagesIndividualDetailResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult InboxMessageIndividualDetail([FromUri] BusinessUnit businessUnit, [FromUri] InboxMessagesIndividualDetailRequest _request)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                InboxMessagesIndividualDetailResponse _response = _service.InboxMessageIndividualDetail(_request);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }



        /// <summary>
        /// Update the personal message activity – read, open -- made available for BFF API
        /// </summary>
        /// <returns>InboxMessageUpdateResponse<see cref="InboxMessageUpdateResponse"/></returns>
        [HttpPatch]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(InboxMessageUpdateResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult ActionOnInboxMessage([FromUri] BusinessUnit businessUnit, [FromBody] InboxMessageUpdateRequest _request)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                InboxMessageUpdateResponse _response = _service.ActionOnInboxMessage(_request);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        ///Retrieves message type options -- made available for Frontmember and Hydra BackOffice
        /// </summary>
        /// <returns>InboxMessagesIndividualDetailResponse <see cref="PersonalMessageTypeOptionResponse"/></returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PersonalMessageTypeOptionResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult PersonalMessageTypeOptionList([FromUri] BusinessUnit businessUnit, [FromUri] int messageTypeID = 0)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                PersonalMessageTypeOptionResponse _response = _service.PersonalMessageTypeOptionList(messageTypeID);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        ///Retrieves the member's statistics for Betway 
        /// </summary>
        /// <returns>MemberStatisticsResponse <see cref="MemberStatisticsResponse"/></returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(MemberStatisticsResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult Statistics([FromUri] BusinessUnit businessUnit, [FromUri] MemberStatisticsKey key, [FromUri] MemberStatisticsRequest _request)
        {
          try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                MemberStatisticsResponse _response = _service.Statistics(key, _request);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        #endregion
    }
}
