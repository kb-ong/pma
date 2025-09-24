using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Message.TargetGroup
{
    /// <summary>
    /// It used for cache Update For OLAP Data 
    /// </summary>
    public class TargetGroupCacheUpdate : Message
    {
        public DateTime cubeUpdatedDateTime { get; set; }
    }
}
