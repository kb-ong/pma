using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable
{
    public class CustomVariableParameterModel
    {
        public int MessageID { get; set; }
        public int CustomVariableParameterID { get; set; }
        public string CustomVariableParameterName { get; set; }
        public string Value { get; set; }
    }
}