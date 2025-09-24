using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace Micro.Rest.Api.PersonalMessage.Controllers
{
	public class BaseApiController : ApiController
	{
		internal string MemberExceptionMessage(string errorCode, string errorMessage)
		{
			return $"{errorCode}: {errorMessage}";
		}
	}
}
