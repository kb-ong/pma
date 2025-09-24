using RestSharp;

namespace Micro.Rest.Api.PersonalMessage.UI.Models.Request
{
    /// <summary>
    ///     Base class for API Request classes
    /// </summary>
    public class ServiceRequestBase
    {
        // NOOP 
        public Method HttpMethod = Method.POST;
        // NOOP 
        public bool DeserializeResponse = true;
    }
}