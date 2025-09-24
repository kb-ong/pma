using System.IO;
using Newtonsoft.Json;
using RestSharp.Serializers;
using JsonSerializer = Newtonsoft.Json.JsonSerializer;

namespace Micro.Rest.Api.PersonalMessage.UI.Services.Parser
{
    /// <summary>
    ///     Summary description for JsonNetSerializer
    /// </summary>
    public class JsonNetSerializer : ISerializer
    {
        private readonly DateFormatHandling DateFormatHandling;
        private JsonSerializer Serializer;

        public JsonNetSerializer()
        {
            ContentType = "application/json";
            Serializer = new JsonSerializer
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore
            };
        }

        public JsonNetSerializer(DateFormatHandling dateFormatHandling)
        {
            SetDefaultValue();
            DateFormatHandling = dateFormatHandling;
        }

        public JsonNetSerializer(JsonSerializer serializer)
        {
            ContentType = "application/json";
            Serializer = serializer;
        }

        public string Serialize(object obj)
        {
            using (var stringWriter = new StringWriter())
            {
                using (var jsonTextWriter = new JsonTextWriter(stringWriter))
                {
                    jsonTextWriter.Formatting = Formatting.Indented;
                    jsonTextWriter.DateFormatHandling = DateFormatHandling.MicrosoftDateFormat;
                    jsonTextWriter.QuoteChar = '"';
                    Serializer.Serialize(jsonTextWriter, obj);
                    return stringWriter.ToString();
                }
            }
        }

        public string RootElement { get; set; }
        public string Namespace { get; set; }
        public string DateFormat { get; set; }
        public string ContentType { get; set; }

        private void SetDefaultValue()
        {
            ContentType = "application/json";
            Serializer = new JsonSerializer
            {
                MissingMemberHandling = MissingMemberHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore
            };
        }
    }
}