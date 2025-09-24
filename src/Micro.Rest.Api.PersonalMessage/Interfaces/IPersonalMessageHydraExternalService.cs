namespace Micro.Rest.Api.PersonalMessage.Interfaces
{
    public interface IPersonalMessageHydraExternalService
    {
        int PersonalMessageTransactionUpdateExternalHydra(int messageID, bool acknowledgement, int ackAttemptCount, int? jobID);
    }
}