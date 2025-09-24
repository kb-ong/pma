using System.Net;
using System.IO;
using RestSharp;
using Newtonsoft.Json;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.CustomExtensions;

namespace Micro.Rest.Api.PersonalMessage.Utilities
{
    public class HttpClientAPI
    {

        public string ProcessRequest(string apiUrl, string requestbody, out HttpStatusCode HttpStatus, out string WebExceptionmessage, bool IsCompressContent = false)
        {
            WebExceptionmessage = null;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            byte[] bytes;
            bytes = System.Text.Encoding.UTF8.GetBytes(requestbody);
            request.ContentType = "application/json";
            request.ContentLength = bytes.Length;
            request.Method = "POST";

            if (IsCompressContent)
            {
                bytes = CompressionHelper.Compress(bytes);
                request.Headers["Content-encoding"] = "gzip";
                request.ContentLength = bytes.Length;
            }

            Stream requestStream = request.GetRequestStream();
            requestStream.Write(bytes, 0, bytes.Length);
            requestStream.Close();
            HttpWebResponse response;
            try
            {
                response = (HttpWebResponse)request.GetResponse();
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Stream responseStream = response.GetResponseStream();
                    string responseString = new StreamReader(responseStream).ReadToEnd();
                    HttpStatus = response.StatusCode;
                    return responseString;
                }
            }
            catch (WebException ex)
            {
                WebExceptionmessage = ex.Message;
                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    var exceptionresponse = ex.Response as HttpWebResponse;
                    if (exceptionresponse != null)
                    {
                        HttpStatus = exceptionresponse.StatusCode;
                        return new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                    }

                }
            }
            HttpStatus = HttpStatusCode.InternalServerError;
            return null;
        }

        public string ProcessRequest(string apiUrl, string requestbody, bool IsCompressContent = false)
        {
            var personalMessageSignalrResponse = new PersonalMessageSignalrResponse();
            string signalrResponse = string.Empty;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(apiUrl);
            byte[] bytes;
            bytes = System.Text.Encoding.UTF8.GetBytes(requestbody);
            request.ContentType = "application/json";
            request.ContentLength = bytes.Length;
            request.Method = "POST";

            if (IsCompressContent)
            {
                bytes = CompressionHelper.Compress(bytes);
                request.Headers["Content-encoding"] = "gzip";
                request.ContentLength = bytes.Length;
            }

            Stream requestStream = request.GetRequestStream();
            requestStream.Write(bytes, 0, bytes.Length);
            requestStream.Close();
            HttpWebResponse response;
            try
            {
                response = (HttpWebResponse)request.GetResponse();
                if (response.StatusCode == HttpStatusCode.OK)
                {
                    Stream responseStream = response.GetResponseStream();
                    string responseString = new StreamReader(responseStream).ReadToEnd();
                    personalMessageSignalrResponse.ResponseString = responseString;
                    personalMessageSignalrResponse.StatusCode = response.StatusCode;

                    signalrResponse = JsonConvert.SerializeObject(personalMessageSignalrResponse);
                    return signalrResponse;
                }
            }
            catch (WebException ex)
            {
                personalMessageSignalrResponse.ExpectionMessage = ex.Message;
                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    var exceptionresponse = ex.Response as HttpWebResponse;
                    if (exceptionresponse != null)
                    {
                        personalMessageSignalrResponse.StatusCode = exceptionresponse.StatusCode;
                        personalMessageSignalrResponse.ResponseString = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                        signalrResponse = JsonConvert.SerializeObject(personalMessageSignalrResponse);
                        return signalrResponse;
                    }
                }
            }
            personalMessageSignalrResponse.StatusCode = HttpStatusCode.InternalServerError;
            signalrResponse = JsonConvert.SerializeObject(personalMessageSignalrResponse);
            return signalrResponse;
        }

        public string ProcessRequestBSF(string apiUrl, string requestbody, string requestheader, out HttpStatusCode HttpStatus, out string WebExceptionmessage)
        {
            WebExceptionmessage = null;
            var client = new RestClient(apiUrl);
            client.Timeout = -1;
            var request = new RestRequest(Method.PUT);
            request.AddHeader("Authorization", "Basic " + requestheader);
            request.AddHeader("Content-Type", "application/json");
            request.AddParameter("application/json", requestbody, ParameterType.RequestBody);
            try
            {
                IRestResponse response = client.Execute(request);
                HttpStatus = response.StatusCode;
                if (!string.IsNullOrEmpty(response.Content))
                {
                    var responseContent = JsonConvert.DeserializeObject<SendAcknowledgementResponse>(response.Content);
                    WebExceptionmessage = responseContent.message;
                }
                else
                {
                    WebExceptionmessage = response.ErrorMessage;
                }
                return response.Content;

            }
            catch (WebException ex)
            {
                WebExceptionmessage = ex.Message;
                if (ex.Status == WebExceptionStatus.ProtocolError)
                {
                    var exceptionresponse = ex.Response as HttpWebResponse;
                    if (exceptionresponse != null)
                    {
                        HttpStatus = exceptionresponse.StatusCode;
                        return new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                    }

                }
            }
            HttpStatus = HttpStatusCode.InternalServerError;
            return null;
        }
    }
}