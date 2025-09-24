using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using System.Web.Http;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Models.MemberNotification;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.Transaction;
using Micro.Rest.Api.PersonalMessage.Services;
using Micro.Service.Core;
using NLog;
using Swashbuckle.Swagger.Annotations;
using static Micro.Rest.Api.PersonalMessage.Models.Enums;
using PersonalMessageTypeOption = Micro.Rest.Api.PersonalMessage.Models.Enums.PersonalMessageTypeOption;

namespace Micro.Rest.Api.PersonalMessage.Controllers
{
    public class PersonalMessageController : BaseApiController
    {
        #region Properties

        private static Logger _logger = LogManager.GetLogger("PersonalMessageLog");

        #endregion


        #region Methods (Public)
        /// <summary>
        /// Returns list of Personal Message Template
        /// </summary>
        /// <returns>PersonalMessageTemplateResponse <see cref="PersonalMessageTemplateResponse"/></returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PersonalMessageTemplateResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult PersonalMessageTemplateListing([FromUri] BusinessUnit businessUnit, [FromUri] PersonalMessageTemplateRequest _request)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                PersonalMessageTemplateResponse _response = _service.PersonalMessageTemplateListing(_request);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Returns list of Personal Message 
        /// </summary>
        /// <returns>PersonalMessageResponse <see cref="PersonalMessageResponse"/></returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PersonalMessageResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult PersonalMessageListing([FromUri] BusinessUnit businessUnit, [FromBody] PersonalMessageRequest _request)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                PersonalMessageResponse _response = _service.PersonalMessageListing(_request);
                return Ok(_response);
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
        public IHttpActionResult PersonalMessageUsingTemplate([FromUri] BusinessUnit businessUnit, [FromBody] PersonalMessageCreationRequest _request)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                PersonalMessageCreationResponse _response = _service.PersonalMessageUsingTemplate(_request);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }



        /// <summary>
        /// Retrieves Personal Message Content/Delivery State
        /// </summary>
        /// <returns>PersonalMessageTransactionResponse <see cref="PersonalMessageTransactionResponse"/></returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PersonalMessageTransactionResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public IHttpActionResult PersonalMessageTransaction([FromUri] BusinessUnit businessUnit, [FromBody] PersonalMessageTransactionRequest _request)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                PersonalMessageTransactionResponse _response = _service.PersonalMessageTransaction(_request);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Get Unread Notification Count
        /// </summary>
        /// <param name="businessUnit">BusinessUnit</param>
        /// <param name="membercode">Membercode</param>
        /// <returns>Unread notification count</returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(int))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public async Task<IHttpActionResult> GetUnreadNotificationCountAsync([FromUri] BusinessUnit businessUnit, [FromUri] string membercode)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(Convert.ToString(businessUnit));
                int response = await _service.GetUnreadNotificationCountAsync(membercode);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Get All Member Private Notifications
        /// </summary>
        /// <param name="businessUnit">BusinessUnit</param>
        /// <param name="membercode">Membercode</param>
        /// <param name="days">Days Enum: All = 0,ThisMonth = 1,PastWeek = 2</param>
        /// <returns>List of member notification</returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(IEnumerable<MemberNotification>))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public async Task<IHttpActionResult> GetAllMemberPrivateNotificationsAsync([FromUri] BusinessUnit businessUnit,
            [FromUri] string membercode,
            [FromUri] NotificationEnum days)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(Convert.ToString(businessUnit));
                IEnumerable<MemberNotification> response = await _service.GetAllMemberPrivateNotificationsAsync(membercode, days);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Get Last Read Datetime By Member
        /// </summary>
        /// <param name="businessUnit">BusinessUnit</param>
        /// <param name="membercode">Membercode</param>
        /// <returns>Last Read Datetime By Member</returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(DateTime?))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public async Task<IHttpActionResult> GetLastReadByMemberAsync([FromUri] BusinessUnit businessUnit, [FromUri] string membercode)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(Convert.ToString(businessUnit));
                DateTime? response = await _service.GetLastReadByMemberAsync(membercode);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Set Member Notification To Read
        /// </summary>
        /// <param name="businessUnit">BusinessUnit</param>
        /// <param name="membercode">Membercode</param>
        /// <returns>Number of affected rows</returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(int))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public async Task<IHttpActionResult> SetNotificationToReadAsync([FromUri] BusinessUnit businessUnit, [FromUri] string membercode)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(Convert.ToString(businessUnit));
                int response = await _service.SetNotificationToReadAsync(membercode);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Get Language ID
        /// </summary>
        /// <param name="businessUnit">BusinessUnit</param>
        /// <param name="culture">Culture code</param>
        /// <returns>Language ID</returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(int))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public async Task<IHttpActionResult> GetLanguageIDAsync([FromUri] BusinessUnit businessUnit, [FromUri] string culture)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(Convert.ToString(businessUnit));
                int response = await _service.GetLanguageIDAsync(culture);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Get Transaction Count By Member
        /// </summary>
        /// <param name="businessUnit">BusinessUnit</param>
        /// <param name="membercode">Membercode</param>
        /// <returns>Transaction Count By Member</returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(int))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public async Task<IHttpActionResult> GetTransactionCountByMemberAsync([FromUri] BusinessUnit businessUnit, [FromUri] string membercode)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(Convert.ToString(businessUnit));
                int response = await _service.GetTransactionCountByMemberAsync(membercode);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Get Member Transaction Count By OptionType 
        /// </summary>
        /// <param name="businessUnit">BusinessUnit</param>
        /// <param name="membercode">Membercode</param>
        /// <returns>Transaction Count By Member</returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(int))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public async Task<IHttpActionResult> GetTransactionCountByMemberAndOptionTypeAsync([FromUri] BusinessUnit businessUnit, [FromUri] string membercode, [FromUri] List<PersonalMessageTypeOption> messageTypeIDs)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(Convert.ToString(businessUnit));
                PersonalMessageTransactionCount response = await _service.GetTransactionCountByMemberAndOptionTypeAsync(membercode, messageTypeIDs);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }


        /// <summary>
        /// Get Unread Message Count By Message Type
        /// </summary>
        /// <param name="businessUnit">BusinessUnit</param>
        /// <param name="transactionType">TransactionType</param>
        /// <param name="membercode">Membercode</param>
        /// <param name="languageID">LanguageID</param>
        /// <param name="platformID">PlatformID</param>
        /// <returns>Unread Message Count By Message Type</returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(int))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public async Task<IHttpActionResult> GetUnreadMessageCountByMessageTypeAsync([FromUri] BusinessUnit businessUnit, [FromUri] int transactionType,
            [FromUri] string membercode, int languageID, [FromUri] string platformID)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(Convert.ToString(businessUnit));
                int response = await _service.GetUnreadMessageCountByMessageTypeAsync(transactionType, membercode, languageID, platformID);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }

        /// <summary>
        /// Get Unread Message Id
        /// </summary>
        /// <param name="businessUnit">BusinessUnit</param>
        /// <param name="transactionType">TransactionType</param>
        /// <param name="membercode">Membercode</param>
        /// <returns>Unread Message Id</returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(UnreadItems))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        public async Task<IHttpActionResult> GetUnreadMessageIdAsync([FromUri] BusinessUnit businessUnit, [FromUri] int transactionType, [FromUri] string membercode)
        {
            try
            {
                PersonalMessageService _service = new PersonalMessageService(Convert.ToString(businessUnit));
                UnreadItems response = await _service.GetUnreadMessageIdAsync(transactionType, membercode);
                return Ok(response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }
        #endregion
    }
}
