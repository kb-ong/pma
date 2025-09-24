using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using Hangfire;
using Micro.Rest.Api.PersonalMessage.CustomExtensions;
using Micro.Rest.Api.PersonalMessage.ExternalAPI;
using Micro.Rest.Api.PersonalMessage.Helpers;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Repositories;
using Newtonsoft.Json;
using NLog;
using static Micro.Rest.Api.PersonalMessage.Models.Enums;
using MemberProfileContract = Micro.Rest.Client.MemberProfile.v2.Contracts;
using Micro.Rest.Api.PersonalMessage.CustomExtensions;

namespace Micro.Rest.Api.PersonalMessage.Services
{
    public class PersonalMessageHydraService
    {
        #region Properties
        private static Logger _logger = LogManager.GetLogger("PersonalMessageHydraLog");
        private static PersonalMessageRepository _repository;
        private static PersonalMessageHydraRepository _hydraRepository;
        private static HangFireRepository _hangFireRepository;
        private static AzureHelper _azureHelper;
        private readonly IMemberProfileAPI _memberProfileAPI;
        private readonly string connectionString;
        private readonly string connectionStringLinkedServer;
        private readonly string _BUCode;
        private readonly string connectionStringCmsDBP2DB;
        private readonly string connectionStringNotificationDB;
        private readonly string connectionStringNotificationDBSecondary;
        private readonly string connectionStringAnnouncementDB;
        private readonly string connectionStringAnnouncementDBSecondary;
        private readonly string connectionStringHangFireDB;
        private readonly string _blobContainerPersonalMesssage;
        private readonly string _blobContainerPersonalMesssageLang;
        private readonly IPersonalMessageService _personalMessageService;
        private readonly bool isTargetedBrands = false;

        #endregion

        public PersonalMessageHydraService(string buCode)
        {
            _BUCode = buCode;
            connectionString = ConfigurationManager.ConnectionStrings[buCode + "BackofficeDB"].ConnectionString;
            connectionStringLinkedServer = ConfigurationManager.ConnectionStrings[buCode + "BackofficeDBSecondary"].ConnectionString;
            connectionStringCmsDBP2DB = ConfigurationManager.ConnectionStrings[buCode + "CmsDBP2DB"].ConnectionString;
            connectionStringNotificationDB = ConfigurationManager.ConnectionStrings[buCode + "NotificationDB"].ConnectionString;
            connectionStringNotificationDBSecondary = ConfigurationManager.ConnectionStrings[buCode + "NotificationDBSecondary"].ConnectionString;
            connectionStringAnnouncementDB = ConfigurationManager.ConnectionStrings[buCode + "AnnouncementDB"].ConnectionString;
            connectionStringAnnouncementDBSecondary = ConfigurationManager.ConnectionStrings[buCode + "AnnouncementDBSecondary"].ConnectionString;
            connectionStringHangFireDB = ConfigurationManager.ConnectionStrings[buCode + "HangFireDBCon"].ConnectionString;
            _blobContainerPersonalMesssage = ConfigurationManager.AppSettings[buCode.ToUpper() + "AzureBlobContainer_tblPersonalMessage"];
            _blobContainerPersonalMesssageLang = ConfigurationManager.AppSettings[buCode.ToUpper() + "AzureBlobContainer_tblPersonalMessageLang"];
            _memberProfileAPI = new MemberProfileAPI(ConfigurationManager.AppSettings["MemberProfileAPI"]);
            string [] enableBrands = ConfigurationManager.AppSettings["BlobStorageEnableBrandConfig"].Split(',');
            isTargetedBrands = enableBrands.Any(i => i.Equals(_BUCode, StringComparison.OrdinalIgnoreCase));

            _hydraRepository = new PersonalMessageHydraRepository(connectionString, connectionStringLinkedServer, buCode, connectionStringAnnouncementDB, connectionStringAnnouncementDBSecondary);
            _repository = new PersonalMessageRepository(connectionString, connectionStringLinkedServer, buCode, connectionStringCmsDBP2DB, connectionStringNotificationDB, connectionStringAnnouncementDB, connectionStringAnnouncementDBSecondary, connectionStringNotificationDBSecondary);
            _hangFireRepository = new HangFireRepository(connectionStringHangFireDB, buCode, connectionStringNotificationDB, connectionStringAnnouncementDB, connectionStringAnnouncementDBSecondary);
            _personalMessageService = new PersonalMessageService(_BUCode);
            _azureHelper = new AzureHelper(buCode);
        }

        internal PMHydraCreationResponse CreatePersonalMessageHydra(PMHydraCreationRequest request)
        {
            int tempMessageId = 0;
            try
            {
                PMHydraCreationResponse response = _hydraRepository.CreatePersonalMessageHydra(request);
                _logger.Trace($"Personal Message Hydra Service | MessageID {response.MessageId} | Creation | {JsonConvert.SerializeObject(request)} |");
                if (response != null && response.MessageId > 0)
                {
                    tempMessageId = response.MessageId;

                    if (isTargetedBrands)
                        UploadCreationMessageContentToBlobStorage(request, response);

                    //Push to HangFire
                    if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["DefaultBrand"].ToString()) && string.IsNullOrEmpty(response.ErrorMessage))
                    {
                        if (request.MessageItem.DocumentTypeId != null && request.MessageItem.DocumentTypeId == ((int)Enums.DocumentTypeID.Message))
                            LocateMessageJob(response.MessageId, _BUCode, false, request);
                    }
                }
                return response;
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | Creation | error message: {ex.Message} | Stack Trace{ex.StackTrace} | Request: {JsonConvert.SerializeObject(request)}");
                _hydraRepository.SoftDeletePersonalMessageById(tempMessageId, "system");
                throw ex;
            }
        }

        internal PMHydraUpdateResponse UpdatePersonalMessageHydra(PMHydraUpdateRequest request)
        {
            try
            {
                _logger.Trace($"Personal Message Hydra Service | UpdatePersonalMessageHydra | Request :{JsonConvert.SerializeObject(request)}");
              
                PersonalMessageTransactionTrailInsertion(request, action: "Before");

                PMHydraUpdateResponse response = _hydraRepository.UpdatePersonalMessageHydra(request);

                PersonalMessageTransactionTrailInsertion(request, action: "After");

                if (isTargetedBrands && request != null && response != null && response.Result)
                {
                    UploadUpdatedMessageContentToBlobStorage(request, response);
                }

                //Push to HangFire
                if (!string.IsNullOrEmpty(ConfigurationManager.AppSettings["DefaultBrand"].ToString()))
                {
                    if (request.MessageItem.DocumentTypeId != null && request.MessageItem.DocumentTypeId == ((int)Enums.DocumentTypeID.Message))
                    {
                        if (request.EditMessageJobFlag)
                            EditMessageJob(Convert.ToInt32(request.MessageItem.MessageID), _BUCode, false);
                        else if (request.EditExpiryMessageJobFlag)
                            EditExpireMessageJob(Convert.ToInt32(request.MessageItem.MessageID), _BUCode, false);
                    }
                }

                return response;

            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | UpdatePersonalMessageHydra | error message: {ex.Message} | Stack Trace{ex.StackTrace} | Request: {JsonConvert.SerializeObject(request)}");
                throw ex;
            }
        }

        internal bool DeletePersonalMessageById(int messageId, string userName)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra Service | DeletePersonalMessageById | MessageID : {0}", messageId));
                bool isSuccess = _hydraRepository.DeletePersonalMessageById(messageId, userName);

                if (isSuccess)
                {
                    DeactivateHangfireJobIdByMessageId(_BUCode, messageId);
                    DeactivateHangfireExpiryJobIdByMessageId(_BUCode, messageId);
                    _logger.Trace(String.Format("Personal Message Hydra Service | InvokeUpdateTotalSentCount | MessageID : {0}", messageId));
                    return _personalMessageService.InvokeUpdateTotalSentCount(messageId);
                }

                return isSuccess;
            }
            catch (Exception ex)
            {
                _logger.Error(String.Format("Personal Message Hydra Service | DeletePersonalMessageById | error message: {0} | Stack Trace{1} | Message ID : {2}", ex.Message, ex.StackTrace, messageId));

                throw ex;
            }
        }

        internal PMHydraRetrievalResponse RetrievePersonalMessageById(int messageId)
        {
            try
            {
                PMHydraRetrievalResponse response = _hydraRepository.RetrievePersonalMessageById(messageId);
                _logger.Trace($"Personal Message Hydra Service | RetrievePersonalMessageById | Response : {JsonConvert.SerializeObject(response)}");

                if (isTargetedBrands && response != null)
                {
                    GetMessageContentFromAzureBlobStorage(messageId, response);
                }

                return response;
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | RetrievePersonalMessageById | error message: {ex.Message} | Stack Trace{ex.StackTrace} | MessageID : {messageId}");
                throw ex;
            }
        }

        internal PMHydraRetrievalListResponse RetrievePersonalMessageList(PMHydraListRequest request)
        {
            try
            {
                _logger.Trace($"Personal Message Hydra Service | RetrievePersonalMessageList | Request {JsonConvert.SerializeObject(request)}");
                return _hydraRepository.RetrievePersonalMessageList(request);

            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | RetrievePersonalMessageList | error message: {ex.Message} | Stack Trace{ex.StackTrace}");
                throw ex;
            }
        }

        internal List<PredefinedMembersList> MemberValidation(PersonalMessagePredefinedMembers predefindmember)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra Service | RetrievePersonalMessageList "));

                IEnumerable<MemberProfileContract.MemberDataBatch> memberDatas = _memberProfileAPI.GetListOfMemberDetails(predefindmember.predefindMember, true);

                return memberDatas.Select(x => new PredefinedMembersList
                {
                    MemberCode = x.MemberCode,
                    CurrencyCode = x.Currency,
                    Validity = string.IsNullOrEmpty(x.Currency) ? "Invalid" : "Valid"
                }).ToList();
            }
            catch (Exception exe)
            {
                _logger.Error("Personal Message Hydra Service | MemberValidation | AnnouncementPredefinedMembers :" + predefindmember + " | Error Message: " + exe.Message);
                throw;
            }
        }

        internal bool LocateMessageJob(int messageID, string businessUnit, bool isAnnouncement = false, PMHydraCreationRequest request = null, string thirdPartyApi = null)
        {
            try
            {
                object messageObj = new object();

                int newPushID = _hangFireRepository.PMA_InsertNewPustNotificationMessageIntoQueue(messageID, businessUnit, isAnnouncement);
                DateTime sendDate = DateTime.MaxValue;
                PersonalMessageRecordResponse personalMessageResponse = new PersonalMessageRecordResponse();
                /**/
                if (request == null)
                {
                    personalMessageResponse = _repository.PersonalMessageRecordListing(new PersonalMessageRecordRequest { MessageID = messageID });
                }
                else
                {
                    request.MessageID = messageID;
                    personalMessageResponse = new PersonalMessageRecordResponse(request);
                }

                messageObj = _hangFireRepository.MapToPMViewModel(personalMessageResponse.PersonalMessage, personalMessageResponse.PersonaMessageLangList);
                sendDate = ((MessageObjInbox)messageObj).SendOn.HasValue ? ((MessageObjInbox)messageObj).SendOn.Value : DateTime.Now.AddSeconds(10); // If null, set to now

                if (request != null && personalMessageResponse.PersonalMessage != null && personalMessageResponse.PersonalMessage.SendOnOption == (int)Enums.SendOnOption.Now)
                {
                    _logger.Error(string.Format("Personal Message Hydra Service | LocateMessageJob | messageID : {0} | Send Date : {1}", messageID, sendDate));
                    int sendNowBuffer = string.IsNullOrEmpty(ConfigurationManager.AppSettings["timeSendNowBuffer"]) ? 60 : Convert.ToInt32(ConfigurationManager.AppSettings["timeSendNowBuffer"]);
                    sendDate = sendDate.AddSeconds(sendNowBuffer);
                    _logger.Error(string.Format("Personal Message Hydra Service | LocateMessageJob | messageID : {0} | Send Date (Buffer) : {1}", messageID, sendDate));
                }

                string defaultBrand = ConfigurationManager.AppSettings["DefaultBrand"].ToString();

                // Cater for luckystar case (all brands)
                if (string.IsNullOrEmpty(defaultBrand))
                {
                    var storage = new Hangfire.SqlServer.SqlServerStorage(ConfigurationManager.ConnectionStrings[businessUnit + "HangFireDBCon"].ConnectionString, App_Start.HangFireStartup.GetSQLServerStorageOptions());
                    JobStorage.Current = storage;
                }

                var client = new BackgroundJobClient();
                PushNotification notification = new PushNotification(businessUnit);

                var jsonSerializer = new JavaScriptSerializer()
                {
                    MaxJsonLength = int.MaxValue
                };
                string requestSerialized = jsonSerializer.Serialize(messageObj);

                // 1 - New, 2 - Scheduled, 3 - Active, 4 - Expired, 5 - Deactivated
                _hangFireRepository.UpdatePMAMessageStatus(businessUnit, messageID, (int)MessageStatus.Scheduled, "system - hangfire", isAnnouncement);

                var jobID = client.Schedule(
                   () => notification.PMA_SendingCallWithID(messageID, businessUnit, requestSerialized, isAnnouncement, null, thirdPartyApi, HttpContext.Current.GetTraceId()),
                             DateTime.SpecifyKind(sendDate, DateTimeKind.Utc));

                _hangFireRepository.PMA_UpdateNewsPushNotificationMessageJobIdInQueue(newPushID, messageID, Convert.ToInt32(jobID), isAnnouncement);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Service | LocateMessageJob | businessUnit : {0} | messageID : {1} | error message: {2} | Stack Trace{3} ", _BUCode, messageID, ex.Message, ex.StackTrace));
                _hangFireRepository.LogPMASendIssue(businessUnit, messageID, string.Empty, "error", string.Format("{0} /n {1}", ex.Message, ex.StackTrace.ToString()), "system - hangfire", isAnnouncement);
                throw ex;
            }
        }

        internal bool EditMessageJob(int messageID, string businessUnit, bool isAnnouncement = false)
        {
            try
            {
                object messageObj = new object();

                var jobDelete = _hangFireRepository.PMA_GetHangFireJobByMessageId(messageID, businessUnit, isAnnouncement);
                if (jobDelete != null && jobDelete.JobId > 0)
                {
                    var result = BackgroundJob.Delete(jobDelete.JobId.ToString());
                }

                try
                {
                    var jobExpire = _hangFireRepository.PMA_GetHangFireExpireJobByMessageId(messageID, businessUnit, isAnnouncement);
                    if (jobExpire != null && jobExpire.JobId > 0)
                    {
                        var result = BackgroundJob.Delete(jobExpire.JobId.ToString());
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(String.Format("Personal Message Hydra Service | EditMessageJob | businessUnit : {0} | messageID : {1} | error message: {2} | Stack Trace{3} ", _BUCode, messageID, ex.Message, ex.StackTrace));
                    _hangFireRepository.LogPMASendIssue(businessUnit, messageID, string.Empty, "error", string.Format("{0} /n {1}", ex.Message, ex.StackTrace), "system - hangfire", isAnnouncement);
                }

                DateTime sendDate = DateTime.MaxValue;


                var personalMessageResponse = _repository.PersonalMessageRecordListing(new PersonalMessageRecordRequest { MessageID = messageID });
                messageObj = _hangFireRepository.MapToPMViewModel(personalMessageResponse.PersonalMessage, personalMessageResponse.PersonaMessageLangList);
                sendDate = ((MessageObjInbox)messageObj).SendOn.HasValue ? ((MessageObjInbox)messageObj).SendOn.Value : DateTime.Now.AddSeconds(10); // If null, set to now


                int newPushid = _hangFireRepository.PMA_InsertNewPustNotificationMessageIntoQueue(messageID, businessUnit, isAnnouncement);

                var client = new BackgroundJobClient();
                PushNotification notification = new PushNotification(_BUCode);
                var jsonSerializer = new JavaScriptSerializer()
                {
                    MaxJsonLength = Int32.MaxValue
                };
                string requestSerialized = jsonSerializer.Serialize(messageObj);

                string defaultBrand = System.Configuration.ConfigurationManager.AppSettings["DefaultBrand"].ToString();

                // Cater for luckystar case (all brands)
                if (string.IsNullOrEmpty(defaultBrand))
                {
                    var storage = new Hangfire.SqlServer.SqlServerStorage(ConfigurationManager.ConnectionStrings[businessUnit + "HangFireDBCon"].ConnectionString, Micro.Rest.Api.PersonalMessage.App_Start.HangFireStartup.GetSQLServerStorageOptions());
                    JobStorage.Current = storage;
                }

                // 1 - New, 2 - Scheduled, 3 - Active, 4 - Expired, 5 - Deactivated
                _hangFireRepository.UpdatePMAMessageStatus(businessUnit, messageID, 2, "system - hangfire", isAnnouncement);

                // Rescheduled a new job after editing
                string newJobId = client.Schedule(
                      () => notification.PMA_SendingCallWithID(messageID, businessUnit, requestSerialized, isAnnouncement, null, null, HttpContext.Current.GetTraceId()),
                              DateTime.SpecifyKind(sendDate, DateTimeKind.Utc));

                _hangFireRepository.PMA_UpdateNewsPushNotificationMessageJobIdInQueue(newPushid, messageID, Convert.ToInt32(newJobId), isAnnouncement);

                // 1 - New, 2 - Scheduled, 3 - Active, 4 - Expired, 5 - Deactivated
                _hangFireRepository.UpdatePMAMessageStatus(businessUnit, messageID, 2, "system - hangfire", isAnnouncement);

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(String.Format("Personal Message Hydra Service | EditMessageJob | businessUnit : {0} | messageID : {1} | error message: {2} | Stack Trace{3} ", _BUCode, messageID, ex.Message, ex.StackTrace));
                _hangFireRepository.LogPMASendIssue(businessUnit, messageID, string.Empty, "error", string.Format("{0} /n {1}", ex.Message, ex.StackTrace), "system - hangfire", isAnnouncement);
                throw ex;
            }
        }

        internal bool EditExpireMessageJob(int messageID, string businessUnit, bool isAnnouncement = false)
        {
            try
            {
                object messageObj = new object();

                try
                {
                    var jobExpire = _hangFireRepository.PMA_GetHangFireExpireJobByMessageId(messageID, businessUnit, isAnnouncement);
                    if (jobExpire != null && jobExpire.JobId > 0)
                    {
                        var result = BackgroundJob.Delete(jobExpire.JobId.ToString());
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(String.Format("Personal Message Hydra Service | EditExpireMessageJob | Failed to delete expired job | businessUnit : {0} | messageID : {1} | error message: {2} | Stack Trace{3} ", _BUCode, messageID, ex.Message, ex.StackTrace));
                    _hangFireRepository.LogPMASendIssue(businessUnit, messageID, string.Empty, "error", string.Format("{0} /n {1}", ex.Message, ex.StackTrace), "system - hangfire", isAnnouncement);
                }

                DateTime expiryDateInUTC = DateTime.MaxValue;

                var personalMessageResponse = _repository.PersonalMessageRecordListing(new PersonalMessageRecordRequest { MessageID = messageID });
                messageObj = _hangFireRepository.MapToPMViewModel(personalMessageResponse.PersonalMessage, personalMessageResponse.PersonaMessageLangList);
                expiryDateInUTC = ((MessageObjInbox)messageObj).ExpireDate.HasValue ? ((MessageObjInbox)messageObj).ExpireDate.Value : DateTime.MaxValue;

                var client = new BackgroundJobClient();
                PushNotification notification = new PushNotification(businessUnit);
                var jsonSerializer = new JavaScriptSerializer()
                {
                    MaxJsonLength = Int32.MaxValue
                };
                string requestSerialized = jsonSerializer.Serialize(messageObj);

                string defaultBrand = System.Configuration.ConfigurationManager.AppSettings["DefaultBrand"].ToString();

                // Cater for luckystar case (all brands)
                if (string.IsNullOrEmpty(defaultBrand))
                {
                    var storage = new Hangfire.SqlServer.SqlServerStorage(ConfigurationManager.ConnectionStrings[businessUnit + "HangFireDBCon"].ConnectionString, Micro.Rest.Api.PersonalMessage.App_Start.HangFireStartup.GetSQLServerStorageOptions());
                    JobStorage.Current = storage;
                }

                string newJobId = string.Empty;

                if (expiryDateInUTC != DateTime.MaxValue)
                {
                    newJobId = client.Schedule(() => notification.PMA_ExpiringMessage(businessUnit, messageID, isAnnouncement, HttpContext.Current.GetTraceId()),
                                DateTime.SpecifyKind(expiryDateInUTC, DateTimeKind.Utc));
                    _hangFireRepository.PMA_UpdateExpireJob(businessUnit, messageID, Convert.ToInt32(newJobId), "system - hangfire", isAnnouncement);
                }
                else
                    _logger.Info(string.Format("Personal Message Hydra Service | EditExpireMessageJob | No expiry date defined for id : {0} , {1} [Data : {2}]", messageID, businessUnit, requestSerialized));

                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(String.Format("Personal Message Hydra Service | EditExpireMessageJob | businessUnit : {0} | messageID : {1} | error message: {2} | Stack Trace{3} ", _BUCode, messageID, ex.Message, ex.StackTrace));
                _hangFireRepository.LogPMASendIssue(businessUnit, messageID, string.Empty, "error", string.Format("{0} /n {1}", ex.Message, ex.StackTrace), "system - hangfire", isAnnouncement);
                throw ex;
            }
        }

        internal bool PostPersonalMessageInsertion(PersonalMessageHF personalMessage, string brand = "")
        {
            return _hangFireRepository.PostPersonalMessageInsertion(personalMessage, brand);
        }

        internal int LogPMASendIssue(string brandCode, int messageID, string memberCode, string errorCode, string errorDescription, string createBy = "", bool isAnnouncement = false)
        {
            return _hangFireRepository.LogPMASendIssue(brandCode, messageID, memberCode, errorCode, errorDescription, createBy, isAnnouncement);
        }

        internal List<PMHydraHistoryResponse> GetAllPersonalMessageByMemberCode(string memberCode, string Language, string title, int type, DateTime? updatedFrom, DateTime? updatedTo)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra Service | GetAllPersonalMessageByMemberCode | Member Code {0} , Language {1} , Title {2}, Type {3}, Updated From {4}, updatedTo {5}", memberCode, Language, title, type, updatedFrom, updatedTo));
                return _hydraRepository.GetAllPersonalMessageByMemberCode(memberCode, Language, title, type, updatedFrom, updatedTo);

            }
            catch (Exception ex)
            {
                _logger.Error("Personal Message Hydra Service | GetAllPersonalMessageByMemberCode | Brand : {0} | memberCode : {1} | Language : {2} | title : {3} | type : {4} | updatedFrom : {5} | updatedTo : {6} | Get All Announcement By MemberCode Error : {5} ", _BUCode, memberCode, Language, title, type, updatedFrom, updatedTo, ex.Message);
                throw ex;
            }
        }

        internal bool GetHangfireExpireJobByMessageId(int messageID, string businessUnit, bool isAnnouncement = false)
        {
            try
            {
                dynamic jobExpire = _hangFireRepository.PMA_GetHangFireExpireJobByMessageId(messageID, businessUnit, isAnnouncement);
                if (jobExpire != null && jobExpire.JobId > 0)
                {
                    bool result = BackgroundJob.Delete(jobExpire.JobId.ToString());
                    return result;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(String.Format("Personal Message Hydra Service | GetHangfireExpireJobByMessageId | businessUnit : {0} | messageID : {1} | error message: {2} | Stack Trace{3} ", _BUCode, messageID, ex.Message, ex.StackTrace));
                _hangFireRepository.LogPMASendIssue(businessUnit, messageID, string.Empty, "error", string.Format("{0} /n {1}", ex.Message, ex.StackTrace), "system - hangfire", isAnnouncement);
                return false;
            }
        }

        public void DeactivateHangfireJobIdByMessageId(string buCode, int messageId)
        {
            try
            {
                int jobId = _hangFireRepository.GetHangFireJobIdByMessageId(buCode, messageId);
                if (jobId != 0)
                {
                    BackgroundJob.Delete(jobId.ToString());
                    _logger.Error("Personal Message Hydra Service | DeactivateHangfireJobIdByMessageId | Brand : {0} | Personal Message ID : {1} | jobId : {2}  | Successful Deleted", buCode, messageId, jobId);
                }
            }
            catch (Exception exe)
            {
                _logger.Error("Personal Message Hydra Service | DeactivateHangfireJobIdByMessageId | Brand : {0} | Personal Message ID : {1} | Get Hang Fire JobId By Announcement Id Error : {2} ", buCode, messageId, exe.Message);
                throw;
            }
        }

        public void DeactivateHangfireExpiryJobIdByMessageId(string buCode, int messageId)
        {
            try
            {
                int jobId = _hangFireRepository.GetHangFireExpiryJobIdByMessageId(buCode, messageId);
                if (jobId != 0)
                {
                    BackgroundJob.Delete(jobId.ToString());
                    _logger.Error("Personal Message Hydra Service | DeactivateHangfireExpiryJobIdByMessageId | Brand : {0} | Personal Message ID : {1} | jobId : {2}  | Successful Deleted", buCode, messageId, jobId);
                }
            }
            catch (Exception exe)
            {
                _logger.Error("Personal Message Hydra Service | DeactivateHangfireExpiryJobIdByMessageId | Brand : {0} | Personal Message ID : {1} | Get Hang Fire JobId By Announcement Id Error : {2} ", buCode, messageId, exe.Message);
                throw;
            }
        }

        /// <summary>
        /// Insert to PersonalMessageTransactionInsertion table for trace
        /// </summary>
        /// <param name="request"></param>
        /// <param name="action"></param>
        private void PersonalMessageTransactionTrailInsertion(PMHydraUpdateRequest request, string action)
        {
            try
            {
                int messageID = StringHelper.GetInt(request.MessageItem.MessageID);
                PersonalMessageCreationRequest pmCreationRequest = new PersonalMessageCreationRequest
                {
                    TemplateID = messageID
                };
                PersonalMessageTransactionItem transactionData = _repository.DBListMessage(pmCreationRequest, messageID);
                int transactionID = _repository.DBPersonalMessageTransactionInsertion(transactionData);
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | PersonalMessageTransactionTrailInsertion | Transaction Logging {action} Update " +
                                $"| MessageID :{StringHelper.GetString(request.MessageItem.MessageID)} " +
                                $"| Error : {ex.ToString()} | Request: {JsonConvert.SerializeObject(request)} ");
            }
        }

        /// <summary>
        ///  Upload Creation Message Content To Blob Storage
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isSuccess"></param>
        /// <param name="response"></param>
        /// <returns></returns>
        private void UploadCreationMessageContentToBlobStorage(PMHydraCreationRequest request, PMHydraCreationResponse response)
        {
            try
            {
                bool isSuccess = false;

                if (!string.IsNullOrEmpty(request.MessageItem.Content))
                {
                    isSuccess = _azureHelper.UploadFileToStorage(request.MessageItem.Content
                                , _azureHelper.GetBlobFolderPathOfContent(response.MessageId, DateTime.UtcNow.ToString("yyyyMMdd"))
                                , _blobContainerPersonalMesssage).Result;
                }

                if (!string.IsNullOrEmpty(request.MessageItem.AppContent))
                {
                    isSuccess = _azureHelper.UploadFileToStorage(request.MessageItem.AppContent
                                , _azureHelper.GetBlobFolderPathOfAppContent(response.MessageId, DateTime.UtcNow.ToString("yyyyMMdd"))
                                , _blobContainerPersonalMesssage).Result;
                }

                if (request.MessageContentLang.Count > 0 && response.PMHydraMessageContentLang?.Count > 0)
                {
                    response.PMHydraMessageContentLang.ForEach(item =>
                    {
                        HydraMessageContentLang requestMessageContentLang = request.MessageContentLang.FirstOrDefault(i => i.LanguageCode == item.LanguageId);

                        if (!string.IsNullOrEmpty(requestMessageContentLang?.Content))
                        {
                            isSuccess = _azureHelper.UploadFileToStorage(requestMessageContentLang.Content
                                        , _azureHelper.GetBlobFolderPathOfContent(item.MessageContentLangId, DateTime.UtcNow.ToString("yyyyMMdd"))
                                        , _blobContainerPersonalMesssageLang).Result;
                        }

                        if (!string.IsNullOrEmpty(requestMessageContentLang?.AppContent))
                        {
                            isSuccess = _azureHelper.UploadFileToStorage(requestMessageContentLang.AppContent
                                        , _azureHelper.GetBlobFolderPathOfAppContent(item.MessageContentLangId, DateTime.UtcNow.ToString("yyyyMMdd"))
                                        , _blobContainerPersonalMesssageLang).Result;
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | UploadCreationMessageContentToBlobStorage | error message: {ex.Message} | Stack Trace{ex.StackTrace} | Request: {JsonConvert.SerializeObject(request)}");
                throw ex;
            }
        }

        /// <summary>
        /// Upload Updated Message Content To Blob Storage
        /// </summary>
        /// <param name="request"></param>
        /// <param name="isSuccess"></param>
        /// <param name="response"></param>
        private void UploadUpdatedMessageContentToBlobStorage(PMHydraUpdateRequest request, PMHydraUpdateResponse response)
        {
            try
            {
                bool isSuccess = false;

                if (!string.IsNullOrEmpty(request.MessageItem.Content))
                {
                    isSuccess = _azureHelper.UploadFileToStorage(request.MessageItem.Content
                                   , _azureHelper.GetBlobFolderPathOfContent(request.MessageItem.MessageID ?? 0, request.MessageItem.CreationDate.ToString("yyyyMMdd"))
                                   , _blobContainerPersonalMesssage).Result;
                }

                if (!string.IsNullOrEmpty(request.MessageItem.AppContent))
                {
                    isSuccess = _azureHelper.UploadFileToStorage(request.MessageItem.AppContent
                                   , _azureHelper.GetBlobFolderPathOfAppContent(request.MessageItem.MessageID ?? 0, request.MessageItem.CreationDate.ToString("yyyyMMdd"))
                                   , _blobContainerPersonalMesssage).Result;
                }

                if (request.MessageContentLang.Count > 0 && response.PMHydraMessageContentLang?.Count > 0)
                {
                    response.PMHydraMessageContentLang.ForEach(item =>
                    {
                        var requestMessageContentLang = request.MessageContentLang.FirstOrDefault(i => i.LanguageCode == item.LanguageId);

                        if (!string.IsNullOrEmpty(requestMessageContentLang?.Content))
                        {
                            isSuccess = _azureHelper.UploadFileToStorage(requestMessageContentLang.Content
                                           , _azureHelper.GetBlobFolderPathOfContent(item.MessageContentLangId, request.MessageItem.CreationDate.ToString("yyyyMMdd"))
                                           , _blobContainerPersonalMesssageLang).Result;
                        }

                        if (!string.IsNullOrEmpty(requestMessageContentLang?.AppContent))
                        {
                            isSuccess = _azureHelper.UploadFileToStorage(requestMessageContentLang.AppContent
                                           , _azureHelper.GetBlobFolderPathOfAppContent(item.MessageContentLangId, request.MessageItem.CreationDate.ToString("yyyyMMdd"))
                                           , _blobContainerPersonalMesssageLang).Result;
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | UploadUpdatedMessageContentToBlobStorage | error message: {ex.Message} | Stack Trace{ex.ToString()} | Request: {JsonConvert.SerializeObject(request)}");
                throw ex;
            }
        }

        /// <summary>
        /// Get Message Content From Azure Blob Storage
        /// </summary>
        /// <param name="messageId"></param>
        /// <param name="response"></param>
        private void GetMessageContentFromAzureBlobStorage(int messageId, PMHydraRetrievalResponse response)
        {
            try
            {
                if (response.MessageItem != null)
                {
                    response.MessageItem.Content = _azureHelper.DownloadFileFromStorage(_azureHelper.GetBlobFolderPathOfContent(messageId
                                                    , response.MessageItem.CreationDate.ToString("yyyyMMdd"))
                                                    , _blobContainerPersonalMesssage).Result;

                    response.MessageItem.AppContent = _azureHelper.DownloadFileFromStorage(_azureHelper.GetBlobFolderPathOfAppContent(messageId
                                                        , response.MessageItem.CreationDate.ToString("yyyyMMdd"))
                                                        , _blobContainerPersonalMesssage).Result;
                }

                if (response.MessageContentLang?.Count > 0)
                {
                    response.MessageContentLang.ForEach(item =>
                    {
                        item.Content = _azureHelper.DownloadFileFromStorage(_azureHelper.GetBlobFolderPathOfContent(item.MessageContentLangId, response.MessageItem.CreationDate.ToString("yyyyMMdd"))
                                        , _blobContainerPersonalMesssageLang).Result;

                        item.AppContent = _azureHelper.DownloadFileFromStorage(_azureHelper.GetBlobFolderPathOfAppContent(item.MessageContentLangId, response.MessageItem.CreationDate.ToString("yyyyMMdd"))
                                            , _blobContainerPersonalMesssageLang).Result;
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | GetMessageContentFromAzureBlobStorage | MessageId: {messageId} | error message: {ex.Message} | Stack Trace{ex.ToString()}");
                throw ex;
            }
        }
    }
}