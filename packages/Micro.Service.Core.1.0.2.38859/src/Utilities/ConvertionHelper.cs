using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core.Utilities
{
    public class ConvertionHelper
    {
        /// <summary>
        /// Business code convertion
        /// </summary>
        /// <param name="buCode">TLC88</param>
        /// <returns>TLC</returns>
        public static string BUCodeConvertion(string buCode)
        {
            if (buCode.Equals("TLC88", StringComparison.InvariantCultureIgnoreCase))
                return "TLC";

            return buCode;
        }
    }
}
