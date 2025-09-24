using Newtonsoft.Json;
using System.Data;
namespace Micro.Rest.Api.PersonalMessage.Models
{
    public class SendPersonalMessageCreationRequestDataBuilder
    {
        public DataTable dtPersonalMessage { get; set; }
        public DataTable dtMemberCode { get; set; }
        public DataTable dtLang { get; set; }
        public bool Result { get; set; }
    }
}
