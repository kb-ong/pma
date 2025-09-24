namespace Micro.Rest.Api.PersonalMessage.Services.Response
{
    /// <summary>
    ///     Base class for API Response classes
    /// </summary>
    public class ServiceResponseBase
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public string Message { get; set; }
        public string RawResponse { get; set; }
    }
}