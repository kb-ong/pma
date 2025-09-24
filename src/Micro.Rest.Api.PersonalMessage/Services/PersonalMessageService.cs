using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Configuration;
using System.Web.UI.WebControls;
using Micro.Rest.Api.PersonalMessage.Constant;
using Micro.Rest.Api.PersonalMessage.ExternalAPI;
using Micro.Rest.Api.PersonalMessage.Helpers;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Models.MemberNotification;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.Transaction;
using Micro.Rest.Api.PersonalMessage.Repositories;
using MemberProfileContract = Micro.Rest.Client.MemberProfile.v2.Contracts;
using Micro.Service.Core;
using NLog;
using static Micro.Rest.Api.PersonalMessage.Models.Enums;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.PersonalMessageCreation.Hydra;
using PersonalMessageTypeOption = Micro.Rest.Api.PersonalMessage.Models.Enums.PersonalMessageTypeOption;

namespace Micro.Rest.Api.PersonalMessage.Services
{

    /// <summary>
    /// Announcement Service
    /// </summary>
    public class PersonalMessageService : IPersonalMessageService
    {
        #region Properties

        private static Logger _logger = LogManager.GetLogger("PersonalMessageLog");
        private static PersonalMessageRepository _repository;
        private static PersonalMessageHydraRepository _hydraRepository;
        private static HangFireRepository _hangFireRepository;
        private static MemberStatisticsRepository _statisticsRepository;
        private static MemberProfileAPI _memberProfileAPI;
        private readonly string connectionString;
        private readonly string connectionStringLinkedServer;
        private readonly string connectionStringCmsDBP2DB;
        private readonly string connectionStringNotificationDB;
        private readonly string connectionStringNotificationDBSecondary;
        private readonly string connectionStringAnnouncementDB;
        private readonly string connectionStringAnnouncementDBSecondary;
        private readonly string connectionStringHangFireDB;
        private readonly bool isTargetedBrands = false;
        private string businessUnit;

        #endregion

        #region Construct

        /// <summary>
        /// initialize Personal Messaging Service
        /// </summary>
        public PersonalMessageService(string buCode)
        {
            businessUnit = buCode;
            // BusinessUnit.FUN88
            connectionString = ConfigurationManager.ConnectionStrings[buCode + "BackofficeDB"].ConnectionString;
            connectionStringLinkedServer = ConfigurationManager.ConnectionStrings[buCode + "BackofficeDBSecondary"].ConnectionString;
            connectionStringCmsDBP2DB = ConfigurationManager.ConnectionStrings[buCode + "CmsDBP2DB"].ConnectionString;
            connectionStringNotificationDB = ConfigurationManager.ConnectionStrings[buCode + "NotificationDB"].ConnectionString;
            connectionStringNotificationDBSecondary = ConfigurationManager.ConnectionStrings[buCode + "NotificationDBSecondary"].ConnectionString;
            connectionStringAnnouncementDB = ConfigurationManager.ConnectionStrings[buCode + "AnnouncementDB"].ConnectionString;
            connectionStringAnnouncementDBSecondary = ConfigurationManager.ConnectionStrings[buCode + "AnnouncementDBSecondary"].ConnectionString;
            connectionStringHangFireDB = ConfigurationManager.ConnectionStrings[buCode + "HangFireDBCon"].ConnectionString;
            _repository = new PersonalMessageRepository(connectionString, connectionStringLinkedServer, buCode, connectionStringCmsDBP2DB, connectionStringNotificationDB, connectionStringAnnouncementDB, connectionStringAnnouncementDBSecondary, connectionStringNotificationDBSecondary);
            _hydraRepository = new PersonalMessageHydraRepository(connectionString, connectionStringLinkedServer, buCode, connectionStringAnnouncementDB, connectionStringAnnouncementDBSecondary);
            _hangFireRepository = new HangFireRepository(connectionStringHangFireDB, buCode, connectionStringNotificationDB, connectionStringAnnouncementDB, connectionStringAnnouncementDBSecondary);
            _statisticsRepository = new MemberStatisticsRepository(businessUnit, connectionStringLinkedServer, connectionStringAnnouncementDB, connectionStringAnnouncementDBSecondary, connectionStringNotificationDB, connectionStringNotificationDBSecondary);
            string[] enableBrands = ConfigurationManager.AppSettings["BlobStorageEnableBrandConfig"].Split(',');
            _memberProfileAPI = new MemberProfileAPI(ConfigurationManager.AppSettings["MemberProfileAPI"]);
            isTargetedBrands = enableBrands.Any(i => i.Equals(buCode, StringComparison.OrdinalIgnoreCase));
        }


        public List<MessageVariable> GetMessageVariables()
        {
            try
            {
                return _repository.GetMessageVariables();
            }
            catch (Exception exe)
            {
                _logger.Error("Personal Message Service | GetMessageVariables Error :{0}", exe.Message);
                throw;
            }
        }


        public List<BonusDetails> GetBonusDetails(int? bonusId, List<MessageRecipient> recipients)
        {
            return _repository.GetBonusDetails(bonusId, recipients);
        }

        public List<MemberDetails> GetMemberDetailList(IEnumerable<MessageRecipient> memberCodes)
        {
            IEnumerable<MemberProfileContract.MemberDataBatch> memberDatas = _memberProfileAPI.GetListOfMemberDetails(memberCodes.Select(x => x.MemberCode).ToList());
            _logger.Trace("Personal Message Service | GetMemberDetailList | MemberDataList: {0}", memberDatas.Count());
            return memberDatas.Select(data => new MemberDetails
            {
                MembershipID = data.MemberCode,
                MemberCode = data.MemberCode,
                Currency = data.Currency,
                DOB = data.Dob?.DateTime ?? DateTime.MinValue,
                FirstName = data.FirstName,
                LastName = data.LastName,
                RegistrationDate = data.DateRegister.Value.DateTime,
                Country = data?.Nationality,
                RegistrationSite = data.SiteRegistered,
                Email = data.ContactDetails.FirstOrDefault(x => x.IsActive == true && x.IsPrimary == true
                            && x.ContactType.Equals(MemberProfileContract.ContactType.Email.ToString()))?.Contact,
                PhoneNumber = data.ContactDetails.FirstOrDefault(x => x.IsActive == true && x.IsPrimary == true
                            && x.ContactType.Equals(MemberProfileContract.ContactType.Phone.ToString()))?.Contact,
            }).ToList();
        }

        public PromotionItem GetPromotionDetailsById(int? promotionId)
        {
            return _repository.GetPromotionById(promotionId);
        }

        public List<LanguageInfo> GetLanguageInfo()
        {
            return _repository.GetLanguageInfo();
        }
        public List<CustomVariableParameterModel> GetMessageVariablesByMessageID(int messageId, bool isAnnouncement)
        {
            return _hangFireRepository.GetMessageVariablesByMessageID(messageId, false);
        }

        public void InsertIndividualMessageContent<T>(string brandCode, T message, bool isAnnouncement = false)
        {
            _hangFireRepository.InsertIndividualMessageContent(brandCode, message, false);
        }
        public int LogPMASendIssue(string brandCode, int messageID, string memberCode, string errorCode, string errorDescription, string createBy = "", bool isAnnouncement = false)
        {

            return _hangFireRepository.LogPMASendIssue(brandCode, messageID, memberCode, errorCode, errorDescription, createBy, isAnnouncement);
        }
        public int UpdatePMAMessageStatus(string brandCode, int messageID, int messageStatusID, string modifiedBy = "", bool isAnnouncement = false)
        {
            return _hangFireRepository.UpdatePMAMessageStatus(brandCode, messageID, messageStatusID, modifiedBy, false);
        }
        public void UpdatePMAMessageDelivery(string brand, string messageId, int deliveryState, bool isAnnouncement)
        {
            _hangFireRepository.UpdatePMAMessageDelivery(brand, messageId, deliveryState, false);
        }
        public void UpdateExpireJob(string brandCode, int messageID, int jobID, string modifiedBy = "", bool isAnnouncement = false)
        {
            _hangFireRepository.PMA_UpdateExpireJob(brandCode, messageID, jobID, modifiedBy = "", isAnnouncement);
        }



        /// <summary>
        /// Returns the entire list of Personal Message Template.
        /// </summary>
        /// <returns>List of Personal Message Template </returns>
        public PersonalMessageTemplateResponse PersonalMessageTemplateListing(PersonalMessageTemplateRequest _request)
        {
            try
            {
                _logger.Trace("Personal Message Service | PersonalMessageTemplateListing | " +
                                "MessageTemplateID :{0} | MessageTypeID :{1} |  MessageOptionTypeID :{2} | MessageStatusID :{3} | UpdatedDateFrom :{4} | UpdatedDateTo :{5} |" +
                                "PageSize :{6} | PageIndex:{7} ",
                                StringHelper.GetString(_request.MessageID), StringHelper.GetString(_request.MessageTypeID), StringHelper.GetString(_request.MessageTypeOptionID), StringHelper.GetString(_request.MessageStatusID), _request.UpdatedDateFrom != null ? Convert.ToDateTime(_request.UpdatedDateFrom).ToString("dd/MM/yyyy") : string.Empty,
                                _request.UpdatedDateTo != null ? Convert.ToDateTime(_request.UpdatedDateTo).ToString("dd/MM/yyyy") : string.Empty,
                                StringHelper.GetString(_request.PageSize), StringHelper.GetString(_request.PageIndex));
                return _repository.PersonalMessageTemplateListing(_request);
            }
            catch (Exception ex)
            {
                _logger.Error("Personal Message Service | PersonalMessageTemplateListing | " +
                                "MessageTemplateID :{0} | MessageTypeID :{1} |  MessageOptionTypeID :{2} | MessageStatusID :{3} | UpdatedDateFrom :{4} | UpdatedDateTo :{5} |" +
                                "PageSize :{6} | PageIndex:{7} | Error : {8}",
                                StringHelper.GetString(_request.MessageID), StringHelper.GetString(_request.MessageTypeID), StringHelper.GetString(_request.MessageTypeOptionID), StringHelper.GetString(_request.MessageStatusID), _request.UpdatedDateFrom != null ? Convert.ToDateTime(_request.UpdatedDateFrom).ToString("dd/MM/yyyy") : string.Empty,
                                _request.UpdatedDateTo != null ? Convert.ToDateTime(_request.UpdatedDateTo).ToString("dd/MM/yyyy") : string.Empty,
                                StringHelper.GetString(_request.PageSize), StringHelper.GetString(_request.PageIndex), ex.Message.ToString());
                throw;
            }
        }

        /// <summary>
        /// Returns the entire list of Personal Message.
        /// </summary>
        /// <returns>List of Personal Message </returns>
        public PersonalMessageResponse PersonalMessageListing(PersonalMessageRequest _request)
        {
            try
            {
                _logger.Trace("Personal Message Service | PersonalMessageListing | " +
                                "MessageID :{0} | MessageTypeID :{1} |  MessageOptionTypeID :{2} | MessageStatusID :{3} | UpdatedDateFrom :{4} | UpdatedDateTo :{5} |" +
                                "PageSize :{6} | PageIndex:{7}",
                                StringHelper.GetString(_request.MessageID), StringHelper.GetString(_request.MessageTypeID), StringHelper.GetString(_request.MessageTypeOptionID), StringHelper.GetString(_request.MessageStatusID), _request.UpdatedDateFrom != null ? Convert.ToDateTime(_request.UpdatedDateFrom).ToString("dd/MM/yyyy") : string.Empty,
                                _request.UpdatedDateTo != null ? Convert.ToDateTime(_request.UpdatedDateTo).ToString("dd/MM/yyyy") : string.Empty,
                                StringHelper.GetString(_request.PageSize), StringHelper.GetString(_request.PageIndex));

                var response = _repository.PersonalMessageListing(_request);

                // Map enum IDs to enum values
                Dictionary<int, PushNotificationEnum> idToEnumMapping = new Dictionary<int, PushNotificationEnum>
                {
                { 1, PushNotificationEnum.Web },
                { 2, PushNotificationEnum.Native }           
                 // Add more mappings as needed
                };

                foreach (var message in response.PersonalMessageList)
                {
                    if (!String.IsNullOrWhiteSpace(message.PushNotification))
                    {
                        string[] notificationIds = message.PushNotification.Split(',');

                        List<string> notificationNames = new List<string>();

                        foreach (string notificationId in notificationIds)
                        {
                            if (int.TryParse(notificationId, out int id))
                            {
                                if (idToEnumMapping.TryGetValue(id, out PushNotificationEnum enumValue))
                                {
                                    notificationNames.Add(Enum.GetName(typeof(PushNotificationEnum), enumValue));
                                }
                            }
                        }

                        message.PushNotificationName = string.Join(", ", notificationNames).TrimEnd(',', ' ');
                    }
                }
                return response;

            }
            catch (Exception ex)
            {
                _logger.Error("Personal Message Service | PersonalMessageTemplateListing | " +
                                "MessageID :{0} | MessageTypeID :{1} |  MessageOptionTypeID :{2} | MessageStatusID :{3} | UpdatedDateFrom :{4} | UpdatedDateTo :{5} |" +
                                "PageSize :{6} | PageIndex:{7} | Error : {8}",
                                StringHelper.GetString(_request.MessageID), StringHelper.GetString(_request.MessageTypeID), StringHelper.GetString(_request.MessageTypeOptionID), StringHelper.GetString(_request.MessageStatusID), _request.UpdatedDateFrom != null ? Convert.ToDateTime(_request.UpdatedDateFrom).ToString("dd/MM/yyyy") : string.Empty,
                                _request.UpdatedDateTo != null ? Convert.ToDateTime(_request.UpdatedDateTo).ToString("dd/MM/yyyy") : string.Empty,
                                StringHelper.GetString(_request.PageSize), StringHelper.GetString(_request.PageIndex), ex.Message.ToString());
                throw;
            }
        }

        /// <summary>
        /// Inserts Personal Message using Template ID 
        /// </summary>
        /// <returns>TransactionID, MessageID, Result flag </returns>
        public PersonalMessageCreationResponse PersonalMessageUsingTemplate(PersonalMessageCreationRequest _request)
        {
            try
            {
                _logger.Trace("Personal Message Service | PersonalMessageUsingTemplate | " +
                                "TemplateID :{0} | MemberCode :{1} |  SendOn :{2} | ExpireOn :{3} | BonusID :{4} |" +
                                "PromotionID :{5}",
                                StringHelper.GetString(_request.TemplateID), ((_request.MemberCode != null && _request.MemberCode.Count() > 0) ? String.Join(",", _request.MemberCode) : string.Empty),
                                 StringHelper.GetLogNullableDate(_request.SendOn), StringHelper.GetLogNullableDate(_request.ExpireOn),
                                _request.CustomVariableInput != null ? StringHelper.GetString(_request.CustomVariableInput.BonusID) : string.Empty,
                                _request.CustomVariableInput != null ? StringHelper.GetString(_request.CustomVariableInput.PromotionID) : string.Empty);

                var resp = _repository.PersonalMessageUsingTemplate(_request);

                if (resp != null && string.IsNullOrEmpty(resp.ErrorMessage) && resp.MessageID != 0)
                {
                    var result = new PersonalMessageHydraService(businessUnit).LocateMessageJob(resp.MessageID, businessUnit, false);
                }

                return resp;
            }
            catch (Exception ex)
            {
                _logger.Error("Personal Message Service | PersonalMessageUsingTemplate | " +
                                "TemplateID :{0} | MemberCode :{1} |  SendOn :{2} | ExpireOn :{3} | BonusID :{4} |" +
                                "PromotionID :{5} | Error: {6}",
                                StringHelper.GetString(_request.TemplateID), ((_request.MemberCode != null && _request.MemberCode.Count() > 0) ? String.Join(",", _request.MemberCode) : string.Empty),
                                 StringHelper.GetLogNullableDate(_request.SendOn), StringHelper.GetLogNullableDate(_request.ExpireOn),
                                _request.CustomVariableInput != null ? StringHelper.GetString(_request.CustomVariableInput.BonusID) : string.Empty,
                                _request.CustomVariableInput != null ? StringHelper.GetString(_request.CustomVariableInput.PromotionID) : string.Empty,
                                ex.Message.ToString()
                                );
                throw;
            }
        }


        /// <summary>
        /// Retrieves Personal Message Content/Delivery State
        /// </summary>
        /// <returns>Personal Message Content/Delivery State </returns>
        public PersonalMessageTransactionResponse PersonalMessageTransaction(PersonalMessageTransactionRequest _request)
        {
            try
            {
                _logger.Trace("Personal Message Service | PersonalMessageTransaction | " +
                                "MessageID :{0} | MemberCode :{1} |  PageSize :{2} | PageIndex :{3}",
                                StringHelper.GetString(_request.MessageID), ((_request.MemberCode != null && _request.MemberCode.Count() > 0) ? String.Join(",", _request.MemberCode) : string.Empty),
                                 StringHelper.GetInt(_request.PageSize), StringHelper.GetInt(_request.PageIndex));

                if (isTargetedBrands)
                {
                    return _repository.PersonalMessageTransactionForBlobStorage(_request);
                }
                return _repository.PersonalMessageTransaction(_request);
            }
            catch (Exception ex)
            {

                _logger.Error("Personal Message Service | PersonalMessageTransaction | " +
                        "MessageID :{0} | MemberCode :{1} |  PageSize :{2} | PageIndex :{3} | Error :{4}",
                        StringHelper.GetString(_request.MessageID), ((_request.MemberCode != null && _request.MemberCode.Count() > 0) ? String.Join(",", _request.MemberCode) : string.Empty),
                         StringHelper.GetInt(_request.PageSize), StringHelper.GetInt(_request.PageIndex), ex.Message.ToString());
                throw;
            }
        }

        /// <summary>
        /// Retrieves Personal Message By Message ID
        /// </summary>
        /// <returns>Personal Message</returns>
        public PersonalMessageRecordResponse PersonalMessageRecordListing(PersonalMessageRecordRequest _request)
        {
            try
            {
                _logger.Trace("Personal Message Service | PersonalMessageRecordListing | " +
                                "MessageID :{0}",
                                StringHelper.GetString(_request.MessageID));

                return _repository.PersonalMessageRecordListing(_request);
            }
            catch (Exception ex)
            {

                _logger.Error("Personal Message Service | PersonalMessageRecordListing | " +
                        "MessageID :{0} | Error :{1}",
                        StringHelper.GetString(_request.MessageID), ex.Message.ToString());
                throw;
            }
        }


        /// <summary>
        /// Replaces custom variables with values in given template
        /// </summary>
        /// <returns>Personal Message </returns>
        public PersonalMessageReplaceCustomVariableResponse PersonalMessageReplaceCustomVariables(PersonalMessageReplaceCustomVariableRequest _request)
        {
            try
            {
                _logger.Trace("Personal Message Service | PersonalMessageReplaceCustomVariables | " +
                                "MemberCode :{0} |  TemplateID :{1} | BonusID :{2} | PromotionID :{3}",
                                ((_request.MemberCode != null && _request.MemberCode.Count() > 0) ? String.Join(",", _request.MemberCode) : string.Empty),
                                 StringHelper.GetString(_request.TemplateID), StringHelper.GetString(_request.BonusID),
                                 StringHelper.GetString(_request.PromotionID));

                return _repository.PersonalMessageReplaceCustomVariables(_request);
            }
            catch (Exception ex)
            {

                _logger.Error("Personal Message Service | PersonalMessageReplaceCustomVariables | " +
                         "MemberCode :{0} |  TemplateID :{1} | BonusID :{2} | PromotionID :{3} | Error :{4}",
                     ((_request.MemberCode != null && _request.MemberCode.Count() > 0) ? String.Join(",", _request.MemberCode) : string.Empty),
                                 StringHelper.GetString(_request.TemplateID), StringHelper.GetString(_request.BonusID),
                                 StringHelper.GetString(_request.PromotionID), ex.Message.ToString());
                throw;
            }
        }


        /// <summary>
        /// Retrieves list of personal messages for a given member code
        /// </summary>
        /// <returns>List of Personal Message </returns>
        public InboxMessagesResponse InboxMessages(BusinessUnit businessUnit, InboxMessagesRequest _request, string platform, string culture)
        {
            try
            {
                _logger.Trace("Personal Message Service | InboxMessages | " +
                                "MemberCode :{0} | MessageTypeID :{1} |  MessageOptionTypeID :{2} | " +
                                "PageSize :{3} | PageIndex:{4}",
                                StringHelper.GetString(_request.MemberCode), StringHelper.GetString(_request.MessageTypeID), StringHelper.GetString(_request.MessageTypeOptionID),
                                StringHelper.GetString(_request.PageSize), StringHelper.GetString(_request.PageIndex));

                return _repository.InboxMessages(businessUnit, _request, platform, culture);
            }
            catch (Exception ex)
            {
                _logger.Error("Personal Message Service | InboxMessages | " +
                                  "MemberCode :{0} | MessageTypeID :{1} |  MessageOptionTypeID :{2} | " +
                                  "PageSize :{3} | PageIndex:{4} | Error: {5}",
                StringHelper.GetString(_request.MemberCode), StringHelper.GetString(_request.MessageTypeID), StringHelper.GetString(_request.MessageTypeOptionID),
                                StringHelper.GetString(_request.PageSize), StringHelper.GetString(_request.PageIndex), ex.Message.ToString());
                throw;
            }
        }

        /// <summary>
        /// Retrieves the complete message detail (with custom variable replaced) for a single personal message when user clicks on the view details function -- made available for BFF API
        /// </summary>
        /// <returns>List of Personal Message </returns>
        public InboxMessagesIndividualDetailResponse InboxMessageIndividualDetail(InboxMessagesIndividualDetailRequest _request)
        {
            try
            {
                _logger.Trace("Personal Message Service | InboxMessageIndividualDetail | " +
                                "MessageID :{0} | MemberCode:{1} |  LanguageID :{2}",
                                StringHelper.GetString(_request.MessageID), StringHelper.GetString(_request.MemberCode), StringHelper.GetString(_request.LanguageID));

                return _repository.InboxMessageIndividualDetail(_request);
            }
            catch (Exception ex)
            {
                _logger.Trace("Personal Message Service | InboxMessageIndividualDetail | " +
                                "MessageID :{0} | MemberCode:{1} |  LanguageID :{2} | Error :{3}",
                                StringHelper.GetString(_request.MessageID), StringHelper.GetString(_request.MemberCode), StringHelper.GetString(_request.LanguageID), ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Update the personal message activity – read, open -- made available for BFF
        /// </summary>
        /// <returns>InboxMessageUpdateResponse<see cref="InboxMessageUpdateResponse"/></returns>
        public InboxMessageUpdateResponse ActionOnInboxMessage(InboxMessageUpdateRequest _request)
        {
            try
            {
                _logger.Trace("Personal Message Service | ActionOnInboxMessage | " +
                                  "MemberCode :{0} |  ActionBy :{1} | Timestamp :{2}",
                                  _request.MemberCode, _request.ActionBy, StringHelper.GetLogNullableDate(_request.Timestamp)
                                  );
                return _repository.ActionOnInboxMessage(_request);
            }
            catch (Exception ex)
            {
                _logger.Error("Personal Message Service | PersonalMessageUsingTemplate | " +
                                "MemberCode :{0} |  ActionBy :{1} | Timestamp :{2} | Error:{3}",
                                _request.MemberCode, _request.ActionBy, StringHelper.GetLogNullableDate(_request.Timestamp), ex.Message.ToString()
                                );
                throw;
            }
        }

        public List<CustomVariableParameterModel> GetCustomVariableParametersByMessageID(int messageID, bool isAnnouncement = false)
        {
            return _hydraRepository.GetMessageVariablesByMessageID(messageID, isAnnouncement);
        }


        /// <summary>
        /// Retrieves message type options -- made available for Frontmember and Hydra BackOffice
        /// </summary>
        /// <returns>List of Personal Message type options </returns>
        public PersonalMessageTypeOptionResponse PersonalMessageTypeOptionList(int messageTypeID = 0)
        {
            try
            {
                _logger.Trace("Personal Message Service | PersonalMessageTypeOptionList | " +
                                "MessageTypeID :{0}",
                                StringHelper.GetString(messageTypeID));

                return _repository.PersonalMessageTypeOption(messageTypeID);
            }
            catch (Exception ex)
            {
                _logger.Trace("Personal Message Service | InboxMessageIndividualDetail | " +
                                "MessageTypeID :{0} | Error :{1}",
                                StringHelper.GetString(messageTypeID), ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Retrieves member/statistics
        /// </summary>
        /// <returns>List of Personal Message </returns>
        public MemberStatisticsResponse Statistics(MemberStatisticsKey _key, MemberStatisticsRequest _request)
        {
            try
            {
                _logger.Trace("Personal Message Service | Statistics | " +
                                "Key: {0} | Platform :{1} | MemberCode:{2} |  Culture :{3}",
                                StringHelper.GetString(_key), StringHelper.GetString(_request.Platform), StringHelper.GetString(_request.MemberCode), StringHelper.GetString(_request.Culture));

                var unreadCount = 0;
                var isSuccess = false;
                switch (_key)
                {
                    case MemberStatisticsKey.UnreadPersonalMessageAnnouncementCounts:
                        unreadCount = _statisticsRepository.GetUnreadMessageCountByMessageType((int)Constant.MessageType.PersonalMessageAnnouncement, _request.MemberCode, _request.Culture, string.Format(_request.Platform.ToString()));
                        isSuccess = true;
                        break;
                    case MemberStatisticsKey.UnreadTransactionCounts:
                        unreadCount = _statisticsRepository.GetTransactionCountByMember(_request.MemberCode);
                        isSuccess = true;
                        break;
                    default:
                        break;
                }

                return new MemberStatisticsResponse
                {
                    IsSuccess = isSuccess,
                    Statistics = unreadCount
                };

            }
            catch (Exception ex)
            {
                _logger.Trace("Personal Message Service | Statistics | " +
                                "Platform :{0} | MemberCode:{1} |  Language :{2} | Error :{3}",
                                StringHelper.GetString(_request.Platform), StringHelper.GetString(_request.MemberCode), StringHelper.GetString(_request.Culture), ex.Message);
                return new MemberStatisticsResponse
                {
                    IsSuccess = false,
                    Statistics = 0,
                    ErrorMessage = ex.StackTrace
                };
            }
        }


        public bool InvokeUpdateTotalSentCount(int messageId)
        {
            try
            {
                _logger.Trace("Personal Message Service | InvokeUpdateTotalSentCount | Message Id : {0}", messageId);
                var result = _hydraRepository.RetrievePersonalMessageById(messageId);
                int grandTotal = 0;


                if (result.MessageItem.SendToOption == 1)
                {
                    List<TotalMemberCount> totalRecords = _hydraRepository.GetMembersTotalSentCount(_repository.MessageCountDetailsDataTableBuilder(result));
                    grandTotal = totalRecords.FirstOrDefault().English + totalRecords.FirstOrDefault().Chinese +
                                    totalRecords.FirstOrDefault().Thailand + totalRecords.FirstOrDefault().Vietnam +
                                    totalRecords.FirstOrDefault().Indonesian;
                }
                else
                {
                    grandTotal = result.MemberCodes.Count();
                }

                return _repository.UpdateExpireAndDeactivedTotalSentCount(messageId, grandTotal);
            }
            catch (Exception ex)
            {
                _logger.Error("Personal Message Service | InvokeUpdateTotalSentCount | Message Id : {0} | Error:{1}", messageId, ex.Message.ToString());
                throw;
            }
        }

        /// <summary>
        /// Get Unread Notification Count
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Unread notification count</returns>
        public async Task<int> GetUnreadNotificationCountAsync(string membercode)
        {
            if (string.IsNullOrWhiteSpace(membercode)) throw new ArgumentException(nameof(membercode));

            return await _repository.GetUnreadNotificationCountAsync(membercode);
        }

        /// <summary>
        /// Get All Member Private Notifications
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <param name="days">Days Enum: All = 0,ThisMonth = 1,PastWeek = 2</param>
        /// <returns>List of member notification</returns>
        public async Task<IEnumerable<MemberNotification>> GetAllMemberPrivateNotificationsAsync(string membercode, NotificationEnum days)
        {
            if (string.IsNullOrWhiteSpace(membercode)) throw new ArgumentException(nameof(membercode));
            if (!Enum.IsDefined(typeof(NotificationEnum), days)) throw new ArgumentException(nameof(membercode));
            switch (days)
            {
                case NotificationEnum.All:
                    return await _repository.GetAllMemberPrivateNotificationsByAllAsync(membercode);
                case NotificationEnum.PastWeek:
                    return await _repository.GetAllMemberPrivateNotificationsByPastWeekAsync(membercode);
                case NotificationEnum.ThisMonth:
                    return await _repository.GetAllMemberPrivateNotificationsByThisMonthAsync(membercode);
                default:
                    return new List<MemberNotification>();
            }
        }

        /// <summary>
        /// Get Last Read Datetime By Member
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Last Read Datetime By Member</returns>
        public async Task<DateTime?> GetLastReadByMemberAsync(string membercode)
        {
            if (string.IsNullOrWhiteSpace(membercode)) throw new ArgumentException(nameof(membercode));
            return await _repository.GetLastReadByMemberAsync(membercode);
        }

        /// <summary>
        /// Set Member Notification To Read
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Number of affected rows</returns>
        public async Task<int> SetNotificationToReadAsync(string membercode)
        {
            if (string.IsNullOrWhiteSpace(membercode)) throw new ArgumentException(nameof(membercode));
            return await _repository.SetNotificationToReadAsync(membercode);
        }

        /// <summary>
        /// Get Language ID
        /// </summary>
        /// <param name="culture">Culture code</param>
        /// <returns>Language ID</returns>
        public async Task<int> GetLanguageIDAsync(string culture)
        {
            if (string.IsNullOrWhiteSpace(culture)) throw new ArgumentException(nameof(culture));
            return await Task.Run(() => _repository.GetLanguageID(culture));
        }

        /// <summary>
        /// Get Transaction Count By Member
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Transaction Count By Member</returns>
        public async Task<int> GetTransactionCountByMemberAsync(string membercode)
        {
            if (string.IsNullOrWhiteSpace(membercode)) throw new ArgumentException(nameof(membercode));
            return await _statisticsRepository.GetTransactionCountByMemberAsync(membercode);
        }

        /// <summary>
        /// Get Member Transaction Count By OptionType 
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Transaction Count By Member</returns>
        public async Task<PersonalMessageTransactionCount> GetTransactionCountByMemberAndOptionTypeAsync(string membercode, List<PersonalMessageTypeOption> messageTypeIDs)
        {
            if (string.IsNullOrWhiteSpace(membercode)) throw new ArgumentException(nameof(membercode));

            if (!messageTypeIDs.Any())
                messageTypeIDs.Add(PersonalMessageTypeOption.All);
            else
                messageTypeIDs.RemoveAll(x => x == PersonalMessageTypeOption.All);       //If the param is not in enum, it default will set to All

            PersonalMessageTransactionCount pmtc = await _statisticsRepository.GetTransactionCountByMemberAndOptionTypeAsync(membercode);

            if (messageTypeIDs.Contains(PersonalMessageTypeOption.All))
            {
                List<PersonalMessageTypeOption> listAllMessageType = new List<PersonalMessageTypeOption>() { PersonalMessageTypeOption.Deposit, PersonalMessageTypeOption.Transfer, PersonalMessageTypeOption.Withdrawal, PersonalMessageTypeOption.Bonus };

                foreach (var messageTypeID in listAllMessageType)
                {
                    if (!pmtc.Data.Any(x => x.OptionID == (int)messageTypeID))
                        pmtc.Data.Add(new PersonalMessageTransactionCountByOptionType
                        {
                            Name = messageTypeID.ToString(),
                            OptionID = (int)messageTypeID,
                            Count = 0
                        });
                }
            }
            else
            {
                pmtc.Data = pmtc.Data.Where(x => messageTypeIDs.Contains((PersonalMessageTypeOption)x.OptionID)).ToList();
                if (pmtc.Data.Count < messageTypeIDs.Count)
                {
                    foreach (var messageTypeID in messageTypeIDs)
                    {
                        if (!pmtc.Data.Any(x => x.OptionID == (int)messageTypeID))
                            pmtc.Data.Add(new PersonalMessageTransactionCountByOptionType
                            {
                                Name = messageTypeID.ToString(),
                                OptionID = (int)messageTypeID,
                                Count = 0
                            });
                    }
                }
            }

            pmtc.TotalCount = pmtc.Data.Sum(x => x.Count);

            return pmtc;
        }

        /// <summary>
        /// Get Unread Message Count By Message Type
        /// </summary>
        /// <param name="transactionType">TransactionType</param>
        /// <param name="membercode">Membercode</param>
        /// <param name="languageID">LanguageID</param>
        /// <param name="platformID">PlatformID</param>
        /// <returns>Unread Message Count By Message Type</returns>
        public async Task<int> GetUnreadMessageCountByMessageTypeAsync(int transactionType, string membercode, int languageID, string platformID)
        {
            return await _statisticsRepository.GetUnreadMessageCountByMessageTypeAsync(transactionType, membercode, languageID, platformID);
        }

        /// <summary>
        /// Get Unread Message Id
        /// </summary>
        /// <param name="transactionType">TransactionType</param>
        /// <param name="membercode">Membercode</param>
        /// <returns>Unread Message Id</returns>
        public async Task<UnreadItems> GetUnreadMessageIdAsync(int transactionType, string membercode)
        {
            if (string.IsNullOrWhiteSpace(membercode)) throw new ArgumentException(nameof(membercode));
            return await _statisticsRepository.GetUnreadMessageIdAsync(transactionType, membercode);
        }
        public PersonalMessageDropDownVM PersonalMessageDropdownList()
        {
            try
            {
                List<Message_Status> msgStatus = new List<Message_Status>();
                List<NewsApplicableSite> applicableSites = new List<NewsApplicableSite>();
                List<MessageTypeOption> msgType = new List<MessageTypeOption>();
                List<MessageDeliveryState> msgDeliveryStatus = new List<MessageDeliveryState>();
                List<PushNotificationSite> pshNotificationSite = new List<PushNotificationSite>();

                foreach (MessageStatus status in Enum.GetValues(typeof(MessageStatus)))
                {
                    msgStatus.Add(new Message_Status { id = (int)status, name = status.ToString() });
                }

                foreach (ApplicableSite status in Enum.GetValues(typeof(ApplicableSite)))
                {
                    string displayName;

                    switch (status)
                    {
                        case ApplicableSite.Sportbook_2_0:
                            displayName = ApplicableSite.Sportbook_2_0.GetDescription();
                            break;
                        // Add other cases for different enum values if needed 
                        default:
                            displayName = status.ToString();
                            break;
                    }
                    applicableSites.Add(new NewsApplicableSite { id = (int)status, name = displayName });
                }

                foreach (PushNotificationEnum status in Enum.GetValues(typeof(PushNotificationEnum)))
                {
                    pshNotificationSite.Add(new PushNotificationSite { id = (int)status, name = status.ToString() });
                }

                foreach (PersonalMessageTypeOptionLookup status in Enum.GetValues(typeof(PersonalMessageTypeOptionLookup)))
                {
                    msgType.Add(new MessageTypeOption { id = (int)status, name = status.ToString() });
                }

                foreach (PMADeliveryStateEnum status in Enum.GetValues(typeof(PMADeliveryStateEnum)))
                {
                    if (status == PMADeliveryStateEnum.Processing || status == PMADeliveryStateEnum.Delivered)
                    {
                        msgDeliveryStatus.Add(new MessageDeliveryState { id = (int)status, name = status.ToString() });
                    }
                }

                var PersonalMessageDropDownVM = new PersonalMessageDropDownVM
                {
                    messageStatus = msgStatus,
                    applicableSites = applicableSites,
                    messageTypeOptions = msgType,
                    messageDeliveryStates = msgDeliveryStatus,
                    pushNotificationSites = pshNotificationSite
                };
                return PersonalMessageDropDownVM;
            }
            catch (Exception ex)
            {

                throw;
            }
        }
        #region //DEBUGGING PURPOSE

        /// <summary>
        /// Inserts Personal Message using Template ID 
        /// </summary>
        /// <returns>TransactionID, MessageID, Result flag </returns>
        public PersonalMessageCreationResponse PersonalMessageUsingTemplateSkipHF(PersonalMessageCreationRequest _request, bool SkipHF = false)
        {
            try
            {
                _logger.Trace("Personal Message Service | PersonalMessageUsingTemplate | " +
                                "TemplateID :{0} | MemberCode :{1} |  SendOn :{2} | ExpireOn :{3} | BonusID :{4} |" +
                                "PromotionID :{5}",
                                StringHelper.GetString(_request.TemplateID), ((_request.MemberCode != null && _request.MemberCode.Count() > 0) ? String.Join(",", _request.MemberCode) : string.Empty),
                                 StringHelper.GetLogNullableDate(_request.SendOn), StringHelper.GetLogNullableDate(_request.ExpireOn),
                                _request.CustomVariableInput != null ? StringHelper.GetString(_request.CustomVariableInput.BonusID) : string.Empty,
                                _request.CustomVariableInput != null ? StringHelper.GetString(_request.CustomVariableInput.PromotionID) : string.Empty);

                return _repository.PersonalMessageUsingTemplateSkipHF(_request, SkipHF);
            }
            catch (Exception ex)
            {
                _logger.Error("Personal Message Service | PersonalMessageUsingTemplate | " +
                                "TemplateID :{0} | MemberCode :{1} |  SendOn :{2} | ExpireOn :{3} | BonusID :{4} |" +
                                "PromotionID :{5} | Error: {6}",
                                StringHelper.GetString(_request.TemplateID), ((_request.MemberCode != null && _request.MemberCode.Count() > 0) ? String.Join(",", _request.MemberCode) : string.Empty),
                                 StringHelper.GetLogNullableDate(_request.SendOn), StringHelper.GetLogNullableDate(_request.ExpireOn),
                                _request.CustomVariableInput != null ? StringHelper.GetString(_request.CustomVariableInput.BonusID) : string.Empty,
                                _request.CustomVariableInput != null ? StringHelper.GetString(_request.CustomVariableInput.PromotionID) : string.Empty,
                                ex.Message.ToString()
                                );
                throw;
            }
        }

        #endregion
    }
}
#endregion