using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Micro.Service.Core.Utilities;
using StackExchange.Redis;
using Newtonsoft.Json;
using NLog;

namespace Micro.Service.Core
{
    public class RedisCacheService
    {
        private static Lazy<ConnectionMultiplexer> lazyConnection;
        private static string redisConnection;
        private static Logger _logger = LogManager.GetCurrentClassLogger();
        /// <summary>
        /// connect to Redis
        /// </summary>
        /// <param name="redicConnection">ALL, FUN88, TLC, RB88, Spin8, BETWAY</param>
        public RedisCacheService(string redicConnectionId)
        {
            redisConnection = redicConnectionId;
        }

        public static ConnectionMultiplexer Connection
        {
            get
            {
                if (lazyConnection == null)
                {
                    lazyConnection = new Lazy<ConnectionMultiplexer>(() =>
                    {
                        RedisConns redisConns = GetConfiguration();
                        var redisHost = redisConns.RedisConn.FirstOrDefault(x => x.id.Equals(redisConnection, StringComparison.InvariantCultureIgnoreCase));
                        if (redisHost == null)
                        {
                            throw new ArgumentNullException(nameof(redisHost));
                        }
                        return ConnectionMultiplexer.Connect(redisHost.host);
                    });
                }

                return lazyConnection.Value;
            }
        }

        private static RedisConns GetConfiguration()
        {
            return XmlConfigHelper.GetXMLConfigurationObject<RedisConns>();
        }


        public static T GetCache<T>(string key)
        {
            try
            {
                var db = Connection.GetDatabase();
                var data = db.StringGet(key);
                if (data.IsNull)
                    return default(T);

                return JsonConvert.DeserializeObject<T>(data);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return default(T);
            }
        }

        public static T GetCacheDataFor<T>(string key, Func<T> getMethod)
        {
            try
            {
                var db = Connection.GetDatabase();
                var cachedData = db.StringGet(key);
                if (cachedData.IsNull)
                {
                    cachedData = JsonConvert.SerializeObject(getMethod());
                    db.StringSet(key, cachedData);
                }
                return JsonConvert.DeserializeObject<T>(cachedData);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return default(T);
            }
        }

        public static bool SetCache(string key, string value)
        {
            try
            {
                var db = Connection.GetDatabase();
                return db.StringSet(key, value);
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return false;
            }
        }

        public static bool RemoveCache(string key)
        {
            try
            {
                var db = Connection.GetDatabase();
                var cacheData = db.StringGet(key);
                if (!cacheData.IsNull)
                {
                     db.KeyDelete(key);
                }
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex);
                return false;
            }
        }

        public static bool InsertCacheIfNotExist(string key, string value, int expiryMinutes = 180)
        {
            var db = Connection.GetDatabase();
            var trans = db.CreateTransaction();
            trans.AddCondition(Condition.KeyNotExists(key));
            trans.StringSetAsync(key, value, expiry: TimeSpan.FromMinutes(expiryMinutes));
            return trans.Execute();
        }

        public void Dispose()
        {
            if (Connection != null)
                Connection.Dispose();
            lazyConnection = null;
        }
    }
}
