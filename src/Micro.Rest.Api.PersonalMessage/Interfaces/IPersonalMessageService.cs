using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Models.MemberNotification;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable;

namespace Micro.Rest.Api.PersonalMessage.Interfaces
{
    public interface IPersonalMessageService
    {
        List<MessageVariable> GetMessageVariables();
        List<MemberDetails> GetMemberDetailList(IEnumerable<MessageRecipient> memberCodes);
        List<BonusDetails> GetBonusDetails(int? bonusId, List<MessageRecipient> memberCodes);
        PromotionItem GetPromotionDetailsById(int? promotionId);
        List<LanguageInfo> GetLanguageInfo();
        List<CustomVariableParameterModel> GetMessageVariablesByMessageID(int messageId, bool isAnnouncement);
        PersonalMessageReplaceCustomVariableResponse PersonalMessageReplaceCustomVariables(PersonalMessageReplaceCustomVariableRequest _request);
        PersonalMessageRecordResponse PersonalMessageRecordListing(PersonalMessageRecordRequest _request);
        void InsertIndividualMessageContent<T>(string brandCode, T message, bool isAnnouncement = false);
        int LogPMASendIssue(string brandCode, int messageID, string memberCode, string errorCode, string errorDescription, string createBy = "", bool isAnnouncement = false);
        int UpdatePMAMessageStatus(string brandCode, int messageID, int messageStatusID, string modifiedBy = "", bool isAnnouncement = false);
        void UpdatePMAMessageDelivery(string brand, string messageId, int deliveryState, bool isAnnouncement);
        void UpdateExpireJob(string brandCode, int messageID, int jobID, string modifiedBy = "", bool isAnnouncement = false);
        bool InvokeUpdateTotalSentCount(int messageId);
        Task<int> GetUnreadNotificationCountAsync(string membercode);
        Task<IEnumerable<MemberNotification>> GetAllMemberPrivateNotificationsAsync(string membercode, Enums.NotificationEnum days);
        Task<DateTime?> GetLastReadByMemberAsync(string membercode);
        Task<int> SetNotificationToReadAsync(string membercode);
        Task<int> GetLanguageIDAsync(string culture);
        Task<int> GetTransactionCountByMemberAsync(string membercode);
        Task<int> GetUnreadMessageCountByMessageTypeAsync(int transactionType, string membercode, int languageID, string platformID);
        Task<UnreadItems> GetUnreadMessageIdAsync(int transactionType, string membercode);
    }
}
