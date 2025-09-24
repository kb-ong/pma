using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Serialization;

namespace Micro.Rest.Api.PersonalMessage.Models
{
    [XmlRoot(ElementName ="labels")]
    public class LabelsCollection
    {
        //[XmlArray("labels")]
        ////[XmlArrayItem(typeof(Label))]
        //[XmlArrayItem(typeof(Label), ElementName ="label")]
        [XmlElement(ElementName ="label")]
        public List<Label> label { get; set; }

    }
}