using Newtonsoft.Json;
using RestSharp;
using RestSharp.Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;

namespace Micro.Rest.Api.PersonalMessage.Utilities
{
    [Obsolete]
    internal interface IWebRestClient
    {

        [Obsolete]
        R Get<R>(string method, params KeyValuePair<string, string>[] queryParam);
        [Obsolete]
        R Post<T, R>(string method, T postobj, params KeyValuePair<string, string>[] queryStringParam);
        [Obsolete]
        R Put<T, R>(string method, T postobj, params KeyValuePair<string, string>[] queryStringParam);
        [Obsolete]
        R Delete<T, R>(string method, T postobj, params KeyValuePair<string, string>[] queryStringParam);
    }
    public interface ILazyWebRestClient
    {
        JsonRestResult<R> Delete<T, R>(Uri baseurl, string method, T postobj, params KeyValuePair<string, string>[] queryStringParam);
        JsonRestResult<R> Get<R>(Uri baseurl, string method, params KeyValuePair<string, string>[] queryStringParam);
        JsonRestResult<R> Post<T, R>(Uri baseurl, string method, T postobj, params KeyValuePair<string, string>[] queryStringParam);
        JsonRestResult<R> Put<T, R>(Uri baseurl, string method, T postobj, params KeyValuePair<string, string>[] queryStringParam);
    }
    public interface IRestResult<R>
    {
        R Result { get; set; }
    }
    public class JsonRestResult<R> : IRestResult<R>
    {
        public R Result { get; set; }
        public string Message { get; set; }
        public HttpStatusCode Status { get; set; }
    }
    class JsonErrorResult { public string Message { get; set; } }

    public class JsonRestClientWrapper : IWebRestClient, ILazyWebRestClient, IDisposable
    {
        RestClient _client
        {
            set { }
            get
            {
                var client = new RestClient();
                return client;
            }

        }

        RestSharp.RestRequest _req
        {
            set { }
            get
            {
                var req = new RestSharp.RestRequest();
                req.RequestFormat = DataFormat.Json;
                req.JsonSerializer = new NewtonsoftJsonSerializer();
                //req.Timeout = 2400;
                return req;
            }
        }
        static Lazy<ILazyWebRestClient> restObj = new Lazy<ILazyWebRestClient>(() => {
            var rest = new JsonRestClientWrapper();
            return rest;
        });

        public static ILazyWebRestClient Instance { get { return restObj.Value; } }
        private Uri BaseUrl { get; set; }

        [Obsolete]
        public JsonRestClientWrapper(string baseurl)
        {
            if (string.IsNullOrEmpty(baseurl))
                throw new NullReferenceException();
            BaseUrl = new Uri(baseurl);
        }

        public JsonRestClientWrapper()
        {
        }

        [Obsolete]
        public R Delete<T, R>(string method, T postobj, params KeyValuePair<string, string>[] queryStringParam)
        {
            if (string.IsNullOrEmpty(BaseUrl.Host))
                throw new NullReferenceException();

            R response = default(R);
            IRestRequest req = _req;
            IRestClient client = _client;
            client.BaseUrl = BaseUrl;
            req.Resource = method;
            req.AddJsonBody(postobj);

            foreach (var pair in queryStringParam)
            {
                req.AddQueryParameter(pair.Key, pair.Value);
            }

            IRestResponse resp = client.Delete(req);

            if (resp.ErrorException != null)
            {
                throw resp.ErrorException;
            }
            else
            {
                response = JsonConvert.DeserializeObject<R>(resp.Content);
            }

            return response;
        }

        [Obsolete]
        public R Get<R>(string method, params KeyValuePair<string, string>[] queryStringParam)
        {
            if (string.IsNullOrEmpty(BaseUrl.Host))
                throw new NullReferenceException();

            R response = default(R);
            IRestRequest req = _req;
            IRestClient client = _client;
            client.BaseUrl = BaseUrl;
            req.Resource = method;

            foreach (var pair in queryStringParam)
            {
                req.AddQueryParameter(pair.Key, pair.Value);
            }

            IRestResponse resp = client.Get(req);

            if (resp.ErrorException != null)
            {
                throw resp.ErrorException;
            }
            else
            {
                response = JsonConvert.DeserializeObject<R>(resp.Content);
            }

            return response;
        }

        [Obsolete]
        public R Post<T, R>(string method, T postobj, params KeyValuePair<string, string>[] queryStringParam)
        {
            if (string.IsNullOrEmpty(BaseUrl.Host))
                throw new NullReferenceException();

            R response = default(R);
            IRestRequest req = _req;
            IRestClient client = _client;
            client.BaseUrl = BaseUrl;
            req.Resource = method;
            req.AddJsonBody(postobj);

            foreach (var pair in queryStringParam)
            {
                req.AddQueryParameter(pair.Key, pair.Value);
            }

            IRestResponse resp = client.Post(req);

            if (resp.ErrorException != null)
            {
                throw resp.ErrorException;
            }
            else
            {
                response = JsonConvert.DeserializeObject<R>(resp.Content);
            }

            return response;
        }

        [Obsolete]
        public R Put<T, R>(string method, T postobj, params KeyValuePair<string, string>[] queryStringParam)
        {
            if (string.IsNullOrEmpty(BaseUrl.Host))
                throw new NullReferenceException();

            R response = default(R);
            IRestRequest req = _req;
            IRestClient client = _client;
            client.BaseUrl = BaseUrl;
            req.Resource = method;
            req.AddJsonBody(postobj);

            foreach (var pair in queryStringParam)
            {
                req.AddQueryParameter(pair.Key, pair.Value);
            }

            IRestResponse resp = client.Put(req);

            if (resp.ErrorException != null)
            {
                throw resp.ErrorException;
            }
            else
            {
                response = JsonConvert.DeserializeObject<R>(resp.Content);
            }

            return response;
        }

        JsonRestResult<R> ILazyWebRestClient.Delete<T, R>(Uri baseurl, string method, T postobj, params KeyValuePair<string, string>[] queryStringParam)
        {
            if (string.IsNullOrEmpty(baseurl.Host))
                throw new NullReferenceException();

            JsonRestResult<R> response = default(JsonRestResult<R>);
            IRestRequest req = _req;
            IRestClient client = _client;
            client.BaseUrl = baseurl;
            req.Parameters.Clear();
            req.Resource = method;
            req.AddJsonBody(postobj);

            foreach (var pair in queryStringParam)
            {
                req.AddQueryParameter(pair.Key, pair.Value);
            }

            IRestResponse resp = client.Delete(req);

            if (resp.ErrorException != null)
            {
                throw resp.ErrorException;
            }
            else
            {
                response = new JsonRestResult<R>
                {
                    Result = resp.StatusCode == HttpStatusCode.OK ?
                                JsonConvert.DeserializeObject<R>(resp.Content) : default(R),
                    Message = resp.StatusCode != HttpStatusCode.OK ?
                                JsonConvert.DeserializeObject<JsonErrorResult>(resp.Content).Message : "Success",
                    Status = resp.StatusCode
                };
            }

            return response;
        }
        JsonRestResult<R> ILazyWebRestClient.Get<R>(Uri baseurl, string method, params KeyValuePair<string, string>[] queryStringParam)
        {
            if (string.IsNullOrEmpty(baseurl.Host))
                throw new NullReferenceException();

            JsonRestResult<R> response = default(JsonRestResult<R>);
            IRestRequest req = _req;
            IRestClient client = _client;
            client.BaseUrl = baseurl;
            req.Parameters.Clear();
            req.Resource = method;

            foreach (var pair in queryStringParam)
            {
                req.AddQueryParameter(pair.Key, pair.Value);
            }

            IRestResponse resp = client.Get(req);

            if (resp.ErrorException != null)
            {
                throw resp.ErrorException;
            }
            else
            {

                response = new JsonRestResult<R>
                {
                    Result = resp.StatusCode == HttpStatusCode.OK ?
                                JsonConvert.DeserializeObject<R>(resp.Content) : default(R),
                    Message = resp.StatusCode != HttpStatusCode.OK ?
                                JsonConvert.DeserializeObject<JsonErrorResult>(resp.Content).Message : "Success",
                    Status = resp.StatusCode
                };
            }

            return response;
        }
        JsonRestResult<R> ILazyWebRestClient.Post<T, R>(Uri baseurl, string method, T postobj, params KeyValuePair<string, string>[] queryStringParam)
        {
            if (string.IsNullOrEmpty(baseurl.Host))
                throw new NullReferenceException();

            JsonRestResult<R> response = default(JsonRestResult<R>);
            IRestRequest req = _req;
            IRestClient client = _client;
            client.BaseUrl = baseurl;
            req.Parameters.Clear();
            req.Resource = method;
            req.AddJsonBody(postobj);

            foreach (var pair in queryStringParam)
            {
                req.AddQueryParameter(pair.Key, pair.Value);
            }

            IRestResponse resp = client.Post(req);

            if (resp.ErrorException != null)
            {
                throw resp.ErrorException;
            }
            else
            {
                response = new JsonRestResult<R>
                {
                    Result = resp.StatusCode == HttpStatusCode.OK ?
                                JsonConvert.DeserializeObject<R>(resp.Content) : default(R),
                    Message = resp.StatusCode != HttpStatusCode.OK ?
                                JsonConvert.DeserializeObject<JsonErrorResult>(resp.Content).Message : "Success",
                    Status = resp.StatusCode
                };
            }

            return response;
        }
        JsonRestResult<R> ILazyWebRestClient.Put<T, R>(Uri baseurl, string method, T postobj, params KeyValuePair<string, string>[] queryStringParam)
        {
            if (string.IsNullOrEmpty(baseurl.Host))
                throw new NullReferenceException();

            JsonRestResult<R> response = default(JsonRestResult<R>);
            IRestRequest req = _req;
            IRestClient client = _client;
            client.BaseUrl = baseurl;
            req.Parameters.Clear();
            req.Resource = method;
            req.AddJsonBody(postobj);

            foreach (var pair in queryStringParam)
            {
                req.AddQueryParameter(pair.Key, pair.Value);
            }

            IRestResponse resp = client.Put(req);

            if (resp.ErrorException != null)
            {
                throw resp.ErrorException;
            }
            else
            {
                response = new JsonRestResult<R>
                {
                    Result = resp.StatusCode == HttpStatusCode.OK ?
                                 JsonConvert.DeserializeObject<R>(resp.Content) : default(R),
                    Message = resp.StatusCode != HttpStatusCode.OK ?
                                 JsonConvert.DeserializeObject<JsonErrorResult>(resp.Content).Message : "Success",
                    Status = resp.StatusCode
                };
            }

            return response;
        }

        public void Dispose()
        {
            _client = null;
            _req = null;
        }
    }
}