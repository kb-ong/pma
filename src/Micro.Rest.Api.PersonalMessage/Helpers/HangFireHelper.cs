using Micro.Rest.Api.PersonalMessage.CustomExtensions;
using Micro.Rest.Api.PersonalMessage.Helpers.Interface;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Services;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable;

namespace Micro.Rest.Api.PersonalMessage.Helpers
{
    public class HangFireHelper
    {
        private static Logger _logger = LogManager.GetLogger("PersonalMessageLog");

        private readonly IPersonalMessageService _personalMessageService;
        public HangFireHelper(string buCode) : this(new PersonalMessageService(buCode))
        {
        }

        public HangFireHelper(IPersonalMessageService personalMessageService)
        {
            _personalMessageService = personalMessageService;

        }




    }
}