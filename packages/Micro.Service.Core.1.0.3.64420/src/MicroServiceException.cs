using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core
{
    public class MicroServiceException : Exception
    {
        public string Service { get; set; }

        public MicroServiceException(string message, string service)
            : base(message)
        {
            Service = service;
        }
    }
}
