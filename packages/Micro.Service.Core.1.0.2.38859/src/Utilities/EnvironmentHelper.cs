using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core.Utilities
{
    public class EnvironmentHelper
    {
        public static bool IsDevelopment()
        {
            //If no configuration
            if (string.IsNullOrEmpty(Constant.IS_DEVELOPMENT))
                return true;

            return bool.Parse(Constant.IS_DEVELOPMENT);
        }
    }
}
