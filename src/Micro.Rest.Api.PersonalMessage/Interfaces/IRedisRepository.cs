using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Rest.Api.PersonalMessage.Interfaces
{
    interface IRedisRepository
    {
        T GetCacheDataFor<T>(string key);
        bool SetUpdateCacheDateFor<T>(string key, T value);
        void RemoveCacheData(string key);
    }
}
