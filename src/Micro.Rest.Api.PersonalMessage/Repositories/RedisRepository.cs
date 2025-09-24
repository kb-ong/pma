using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StackExchange.Redis;
using Newtonsoft.Json;
using NLog;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using System.Configuration;

namespace Micro.Rest.Api.PersonalMessage.Repositories
{
    public class RedisRepository : IRedisRepository
    {
        private static string redisHostList;
        private static readonly Logger _logger = LogManager.GetCurrentClassLogger();
        private static int redisConnectTimeout = Convert.ToInt32(ConfigurationManager.AppSettings["redisConnectTimeout"]);
        private static int redisSyncTimeout = Convert.ToInt32(ConfigurationManager.AppSettings["redisSyncTimeout"]);
        private static readonly int redisCacheKeyTimeoutInMinutes = Convert.ToInt32(ConfigurationManager.AppSettings["RedisCacheKeyTimeoutInMinutes"]);

        public RedisRepository(string buCode)
        {
            redisHostList = ConfigurationManager.AppSettings[buCode.ToUpper() + "RedisHost"];
        }

        private static Lazy<ConfigurationOptions> configOptions = new Lazy<ConfigurationOptions>(() =>
        {
            _logger.Info("Connecting to redis: " + redisHostList);

            var configOptions = new ConfigurationOptions();
            string[] redisHostNames = redisHostList.Split(',');
            foreach (string redisHostName in redisHostNames)
            {
                configOptions.EndPoints.Add(redisHostName);
            }
            configOptions.ClientName = "SafeRedisConnection";
            configOptions.ConnectTimeout = 100000;
            configOptions.SyncTimeout = 100000;
            configOptions.AbortOnConnectFail = false;

            return configOptions;
        });

        private static Lazy<ConnectionMultiplexer> conn
            = new Lazy<ConnectionMultiplexer>(
                () => ConnectionMultiplexer.Connect(configOptions.Value));

        private static ConnectionMultiplexer redis
        {
            get
            {
                return conn.Value;
            }
        }

        public T GetCacheDataFor<T>(string key)
        {
            try
            {
                var db = redis.GetDatabase();
                var cachedData = db.StringGet(key);
                if (cachedData.IsNull)
                {
                    return default(T);
                }
                else
                {
                    return JsonConvert.DeserializeObject<T>(cachedData);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
                return default(T);
            }
        }

        public void RemoveCacheData(string key)
        {
            try
            {
                var db = redis.GetDatabase();
                var cachedData = db.StringGet(key);
                if (!cachedData.IsNull)
                {
                    db.KeyDelete(key);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
            }
        }

        public bool SetUpdateCacheDateFor<T>(string key, T value)
        {
            var db = redis.GetDatabase();
            var cachedData = db.StringGet(key);
            if (!cachedData.IsNull)
            {
                db.KeyDelete(key);
            }
            return db.StringSet(key, JsonConvert.SerializeObject(value), expiry: TimeSpan.FromMinutes(redisCacheKeyTimeoutInMinutes));
        }
    }
}
