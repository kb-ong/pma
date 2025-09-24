using System.Net;
using Micro.Rest.Api.PersonalMessage.UI.Services.Parser;
using RestSharp;

namespace Micro.Rest.Api.PersonalMessage.UI.Services.Consumer
{
    /// <summary>
    ///     Summary description for IServiceClient
    /// </summary>
    public interface IServiceClient<in TRequest, out TResponse>
    {
        TResponse CallService(TRequest requestObject, DataFormat contentType = DataFormat.Json,
            string url = null,
            WebHeaderCollection headers = null, JsonNetSerializer serializer = null);
    }
}