
namespace Micro.Rest.Api.PersonalMessage.Models
{
    ///<Summary>
    /// Personal Message 
    ///</Summary>
    public class PersonalMessageTransactionItem
    {
        public int? TransactionID { get; set; }
        public int MessageID { get; set; }
        public int? UsedTemplateID { get; set; }
        public string Request { get; set; }
        public string MessageJSON { get; set; }
        public string RequesterIP { get; set; }
        public int? MessageActionTypeID { get; set; }
    }
}
