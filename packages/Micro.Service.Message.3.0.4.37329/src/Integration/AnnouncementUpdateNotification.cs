using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.Integration
{
    public class AnnouncementUpdateNotification
    {
        public string[] memberCode { get; set; }
        public int announcementID { get; set; }
        public string[] tittle { get; set; }
        public string[] content { get; set; }
        public string language { get; set; }
        public string applicableSite { get; set; }
    }
}
