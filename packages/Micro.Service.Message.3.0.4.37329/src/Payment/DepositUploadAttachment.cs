namespace Micro.Service.Message.Payment
{
    public class DepositUploadAttachment : Message
    {
        public string MemberCode { get; set; }
        public string DepositID { get; set; }
        public string FileName { get; set; }
        public string UploadedAt { get; set; }
    }
}
