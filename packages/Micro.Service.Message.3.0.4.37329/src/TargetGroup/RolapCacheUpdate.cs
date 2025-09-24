using System;

namespace Micro.Service.Message.TargetGroup
{
    public class RolapCacheUpdate: Message
    {
        /// <summary>
        /// time zone UTC +8
        /// </summary>
        public DateTime cubeUpdatedDateTime { get; set; }
        /// <summary>
        /// reffer to business Unit Enums from micro service
        /// </summary>
        public string BusinessUnit { get; set; }

        public RolapDataTypeUpdate RolapDataTypeUpdate { get; set; }
    }
}