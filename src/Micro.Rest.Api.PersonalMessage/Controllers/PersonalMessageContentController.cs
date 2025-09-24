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



namespace Micro.Rest.Api.PersonalMessage.Controllers
{
    public class PersonalMessageContentController : BaseApiController
    {
        #region Properties

        private static Logger _logger = LogManager.GetLogger("PersonalMessageLog");

        #endregion


        #region Methods (Public)
        /// <summary>
        /// Retrieves Personal Message By Message ID -- made available for HangFire
        /// </summary>
        /// <returns>Personal Message <see cref="PersonalMessageRecordResponse"/></returns>
        [HttpGet]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PersonalMessageRecordResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        //[Route("PersonalMessageForBackEnd/PersonalMessageRecordListing")]
        public IHttpActionResult PersonalMessageRecordListing([FromUri] BusinessUnit businessUnit, [FromUri] PersonalMessageRecordRequest _request)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                PersonalMessageRecordResponse _response = _service.PersonalMessageRecordListing(_request);
                return Ok(_response);
            }
            catch (Exception exe)
            {
                return InternalServerError(exe);
            }
        }


        /// <summary>
        /// Generates content for selected Member Codes -- made available for HangFire
        /// </summary>
        /// <returns>Personal Message <see cref="PersonalMessageReplaceCustomVariableResponse"/></returns>
        [HttpPost]
        [SwaggerResponse(HttpStatusCode.OK, "Success", typeof(PersonalMessageReplaceCustomVariableResponse))]
        [SwaggerResponse(HttpStatusCode.BadRequest, "Bad Request")]
        [SwaggerResponse(HttpStatusCode.InternalServerError, "Internal Server Error", typeof(Exception))]
        //[Route("PersonalMessageForBackEnd/PersonalMessageRecordListing")]
        public IHttpActionResult PersonalMessageReplaceCustomVariables([FromUri] BusinessUnit businessUnit, [FromBody] PersonalMessageReplaceCustomVariableRequest _request)
        {
            if (_request == null) throw new ArgumentNullException(nameof(_request));
            try
            {
                PersonalMessageService _service = new PersonalMessageService(businessUnit.ToString());
                PersonalMessageReplaceCustomVariableResponse _response = _service.PersonalMessageReplaceCustomVariables(_request);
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
