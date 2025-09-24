
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class IndividualRecipientMessage
    {
        public string MemberCode { get; set; }
        public string Content { get; set; }
        public string AppContent { get; set; }
        public int? DeliveryStateID { get; set; }
        public string DeliveryStateName { get; set; }
    }
}
