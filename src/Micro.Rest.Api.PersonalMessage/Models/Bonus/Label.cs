using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    [Serializable()]
    public class Label
    {
        [XmlAttribute("lang")]
        public string LanguageCode { get; set; }
        [XmlText]
        public string LangBonusTitle { get; set; }
    }


}