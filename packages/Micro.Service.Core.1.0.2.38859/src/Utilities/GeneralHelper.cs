using System.Collections.Generic;
namespace Micro.Service.Core.Utilities
{
    public class GeneralHelper
    {
        public static bool CompareDictionary<W, T>(Dictionary<W, T> obj, Dictionary<W, T> obj2)
        {
            if (obj.Count != obj2.Count)
                return false;

            foreach (var o in obj)
            {
                if (!obj2.ContainsKey(o.Key) || (obj2.ContainsKey(o.Key) && !o.Value.Equals(obj2[o.Key])))
                    return false;
            }

            return true;
        }
    }
}