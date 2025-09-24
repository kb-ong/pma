using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using Common.Helpers;
using Hangfire;
using Micro.Rest.Api.PersonalMessage.Constant;
using Micro.Rest.Api.PersonalMessage.Interfaces;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Services;
using Micro.Rest.Api.PersonalMessage.Utilities;
using Newtonsoft.Json;
using NLog;
using Microsoft.AspNet.SignalR;
using Micro.Rest.Api.PersonalMessage.HangFire;
using static Micro.Rest.Api.PersonalMessage.Models.Enums;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Micro.Rest.Api.PersonalMessage.Helpers
{
    public class PushNotification : IPushNotification
    {
        private Logger NotificationLog = LogManager.GetLogger("PersonalMessageLog");
        private Logger PersonalMessageHydraExternalLog = LogManager.GetLogger("PersonalMessageHydraExternalLog");
        private Logger PartnerServiceNotificationLog = LogManager.GetLogger("PartnerServiceNotificationLog");

        string apiUrl = string.Empty;
        string partnerapiUrl = string.Empty;
        const int BYTE_IN_BINARY = 1048576;

        HttpStatusCode statusCode = new HttpStatusCode();
        string exceptionMessage = string.Empty;

        public const int applicationSiteSportbook = 4;
        public const int applicationSiteSkyNet = 3;
        public const int applicationSiteNative = 2;
        public const int applicationSiteWeb = 1;
        public const int applicationSiteAll = 0;
        private const int OPTION_SEND_TO_ALL = 1;
        private const int PMA_CUSTOM_VAR_PARAM_BONUSID = 1;
        private const int PMA_CUSTOM_VAR_PARAM_PROMOTIONID = 2;
        private readonly int maxRequestLimitInMagebyte;
        private readonly List<string> thirdPartyServices;

        private enum PMADeliveryStateEnum
        {
            Processing = 1,
            Delivered = 2,
            Open = 3,
            Read = 4,
            Fail = 5
        }

        private readonly IPersonalMessageService _personalMessageService;
        private readonly IPersonalMessageHydraExternalService _personalMessageHydraExternalService;
        private readonly PersonalMessageHydraService _personalMessageHydraHydraService;
        private PushServiceSettings _pushServiceSettings;

        public PushNotification()
        {
            string defaultBrand = ConfigurationManager.AppSettings["DefaultBrand"].ToString();
            if (!string.IsNullOrEmpty(defaultBrand))
            {
                _personalMessageService = new PersonalMessageService(defaultBrand);
                _personalMessageHydraExternalService = new PersonalMessageHydraExternalService(defaultBrand);
                _personalMessageHydraHydraService = new PersonalMessageHydraService(defaultBrand);
                _pushServiceSettings = new PushServiceSettings(defaultBrand);
            }
            var maxRequestValue = ConfigurationManager.AppSettings["PMASignalRMaxRequestLimitInMagebyte"];
            maxRequestLimitInMagebyte = string.IsNullOrEmpty(maxRequestValue) ? 2 : Convert.ToInt32(maxRequestValue);
            thirdPartyServices = new List<string>(ConfigurationManager.AppSettings["ThirdPartyAPI"].Split(','));
        }

        public PushNotification(string buCode)
        {
            _personalMessageService = new PersonalMessageService(buCode);
            _personalMessageHydraExternalService = new PersonalMessageHydraExternalService(buCode);
            _personalMessageHydraHydraService = new PersonalMessageHydraService(buCode);
            _pushServiceSettings = new PushServiceSettings(buCode);
            var maxRequestValue = ConfigurationManager.AppSettings["PMASignalRMaxRequestLimitInMagebyte"];
            maxRequestLimitInMagebyte = string.IsNullOrEmpty(maxRequestValue) ? 2 : Convert.ToInt32(maxRequestValue);
            thirdPartyServices = new List<string>(ConfigurationManager.AppSettings["ThirdPartyAPI"].Split(','));
        }

        #region Personal Message & Announcement

        [Hangfire.Queue("pmaqueue")]
        public void PMA_SendingCallWithID(int id, string brandCode, string _request, bool isAnnouncement, Hangfire.Server.PerformContext context, string thirdPartyApi=null, string traceId = null)
        {
            {
                try
                {
                    MappedDiagnosticsLogicalContext.Set("TraceId", string.IsNullOrEmpty(traceId) ? Guid.NewGuid().ToString() : traceId);
                    Stopwatch stopwatch = new Stopwatch();
                    var jobID = context.BackgroundJob.Id;
                    int messageStatus = (int)Enums.MessageStatus.Scheduled;
                    var httpClient = new HttpClientAPI();
                    string signalR = ConfigurationManager.AppSettings[brandCode + "SignalR"];
                    var jsonSerializer = new JavaScriptSerializer()
                    {
                        MaxJsonLength = Int32.MaxValue
                    };

                    MessageObjInbox msg = jsonSerializer.Deserialize<MessageObjInbox>(_request);


                    if (!string.IsNullOrEmpty(signalR))
                    {
                        _personalMessageService.UpdatePMAMessageDelivery(brandCode, id.ToString(), (int)PMADeliveryStateEnum.Processing, isAnnouncement);

                        NotificationLog.Info($"PushNotification |Invoke GetPMOrAnnouncement ");
                        stopwatch.Start();
                        var result = GetPMOrAnnouncement(id, brandCode, _request, isAnnouncement, Convert.ToInt32(jobID));
                        stopwatch.Stop();
                        NotificationLog.Info($"PushNotification |Invoke PMA_SendingCallWithID | MessageId {result?.MessageId}  | Execute time of GetPMOrAnnouncement : {stopwatch.ElapsedMilliseconds} ms");
                        stopwatch.Reset();

                        string apiUrl = string.Empty;

                        apiUrl = signalR + "/api/messages/PMA/PostPersonalMessage?_brand=" + brandCode;

                        bool IsSuccess = CallSignalR(httpClient, apiUrl, result, brandCode);

                        if(IsSuccess)
                        {
                            int sendToOption = msg.SendToOption ?? -1;
                            List<string> listPredefinedMemberCode = msg.Inbox_PredefinedMembers;
                            DateTime expiryDateInUTC = msg.ExpireDate.HasValue ? msg.ExpireDate.Value : DateTime.MaxValue;

                            // 1 - New, 2 - Scheduled, 3 - Active, 4 - Expired, 5 - Deactivated
                            _personalMessageService.UpdatePMAMessageStatus(brandCode, id, 3, "system - hangfire", isAnnouncement);
                            _personalMessageService.UpdatePMAMessageDelivery(brandCode, id.ToString(), (int)PMADeliveryStateEnum.Delivered, isAnnouncement);
                            messageStatus = (int)Enums.MessageStatus.Active;

                            // After sent, queue the message for next expiring task
                            if (expiryDateInUTC != DateTime.MaxValue)
                                QueueExpiringMessageJob(brandCode, id, expiryDateInUTC, isAnnouncement, traceId);
                            else
                                NotificationLog.Info(string.Format("PMA_SendingCallWithID - No expiry date defined for id : {0} , {1} [Data : {2}]", id, brandCode, _request));


                            NotificationLog.Info("PMA_SendingCallWithID JOB RUN SUCCESS - message id : {0} , brandCode : {1} [{2}]", id, brandCode, jsonSerializer.Serialize(_request));

                            if (thirdPartyApi == null || thirdPartyApi == "" ||!thirdPartyServices.Contains(thirdPartyApi.ToUpper()))
                            {
                                //Call "Acknowledgement" API
                                NotificationLog.Info(string.Format("PMA_SendingCallWithID -SALESFORCE ACKNOWLEDGEMENT API is called message id: {0} , brandCode: {1}", id, brandCode));
                                #region 
                                string salesForceAPI = ConfigurationManager.AppSettings[brandCode + "SalesForceAPI"];
                                bool CallSalesForceAPIFlag = ConfigurationManager.AppSettings["CallSalesForceAPIFlag"] != null ? Convert.ToBoolean(ConfigurationManager.AppSettings["CallSalesForceAPIFlag"]) : false;
                                string requestBodyBSF = string.Empty;
                                if (!string.IsNullOrEmpty(salesForceAPI) && (CallSalesForceAPIFlag == true) && msg.CreationChannelID == (int)Enums.CreationChannel.ExternalHydra)
                                {
                                    try
                                    {
                                        SendAcknowledgementRequest sendReq = new SendAcknowledgementRequest
                                        {
                                            Brand = brandCode,
                                            PersonalMessageID = id,
                                            PersonalMessageStatusID = messageStatus,
                                            SalesforceRefID = msg.SalesForceRefID,
                                            ErrorMessage = string.Empty,
                                            TimeStamp = string.Format("{0:yyyy-MM-dd HH:mm:ss}", DateTime.UtcNow)
                                        };
                                        requestBodyBSF = JsonConvert.SerializeObject(sendReq);
                                        var resultBody = CallSendAcknowledgementAPI(brandCode, requestBodyBSF, id, messageStatus, Convert.ToBoolean((int)Enums.SendAcknowledgement.Attempt), salesForceAPI, 1, null);
                                        if (resultBody == 0) //No response
                                        {
                                            //Queue job to retry sending acknowledgement                                      
                                            QueueSendAcknowledgementJob(brandCode, requestBodyBSF, id, messageStatus, Convert.ToBoolean((int)Enums.SendAcknowledgement.Attempt), salesForceAPI);
                                        }
                                        else
                                        {
                                            //Successfully retrieved response from API, Log to table                                    
                                            _personalMessageHydraExternalService.PersonalMessageTransactionUpdateExternalHydra(id, Convert.ToBoolean((int)Enums.SendAcknowledgement.Successful), 1, null);
                                        }


                                    }
                                    catch (Exception ex)
                                    {
                                        //Queue job to retry sending acknowledgement
                                        QueueSendAcknowledgementJob(brandCode, requestBodyBSF, id, messageStatus, Convert.ToBoolean((int)Enums.SendAcknowledgement.Attempt), salesForceAPI);
                                        NotificationLog.ErrorException("PMA_SendingCallWithID - CallSendAcknowledgementAPI - " + brandCode + "  \n||ID : " + id + "  \n||Request : " + _request + "  \n||ErrorMessage : " + ex.Message + "\n||StackTrace : " + ex.ToString(), ex);
                                        _personalMessageService.LogPMASendIssue(brandCode, id, string.Empty, "error",
                                            "PMA_SendingCallWithID - CallSendAcknowledgementAPI - " + brandCode + "  \n||ID : " + id + "  \n||Request : " + _request + "  \n||ErrorMessage : " + ex.Message + "\n||StackTrace : " + ex.ToString(), "system - hangfire", false);
                                    }

                                }
                                #endregion
                            }
                        }
                        else
                        {
                            NotificationLog.Info($"Pma ID : {id} | Pma's Language and Recipient's Language is not same | Start Update to Deactivated");
                            _personalMessageService.UpdatePMAMessageDelivery(brandCode, id.ToString(), (int)PMADeliveryStateEnum.Fail, isAnnouncement);
                            _personalMessageService.UpdatePMAMessageStatus(brandCode, id, 5, "system - hangfire", isAnnouncement);
                            NotificationLog.Info($"Pma ID : {id} | Pma's Language and Recipient's Language is not same | End Update to Deactivated");

                        }

                        MappedDiagnosticsLogicalContext.Remove("TraceId");
                    }
                }
                catch (Exception ex)
                {
                    // PMA-227
                    _personalMessageService.UpdatePMAMessageDelivery(brandCode, id.ToString(), (int)PMADeliveryStateEnum.Fail, isAnnouncement);

                    _personalMessageService.UpdatePMAMessageStatus(brandCode, id, 2, "system - hangfire", isAnnouncement);
                    NotificationLog.ErrorException("PMA_SendingCallWithID - " + brandCode + "  \n||ID : " + id + "  \n||Request : " + _request + "  \n||ErrorMessage : " + ex.Message + "\n||StackTrace : " + ex.ToString(), ex);
                    _personalMessageService.LogPMASendIssue(brandCode, id, string.Empty, "error", string.Format("{0} /n {1} /n [Data : {2}]", ex.Message, ex.ToString(), _request), "system - hangfire", isAnnouncement);
                    throw ex;
                }
            }
        }

        [Hangfire.Queue("pmaqueue")]
        public void PMA_ExpiringMessage(string brandCode, int messageId, bool isAnnouncement, string traceId = null)
        {
            MappedDiagnosticsLogicalContext.Set("TraceId", string.IsNullOrEmpty(traceId) ? Guid.NewGuid().ToString() : traceId);
            // Expiring the personal message/ announcement when the schedule time is reached.
            // 1 - New, 2 - Scheduled, 3 - Active, 4 - Expired, 5 - Deactivated
            _personalMessageService.UpdatePMAMessageStatus(brandCode, messageId, 4, "system - hangfire", isAnnouncement);

            NotificationLog.Info(string.Format("PMA_ExpiringMessage RUN SUCCESS, message ID : {0}, expired date (timestamp) : {1}, brandCode : {2}, isAnnouncement : {3}", messageId, DateTime.UtcNow.ToLongDateString(), brandCode, isAnnouncement.ToString()));

            _personalMessageService.InvokeUpdateTotalSentCount(messageId);
            MappedDiagnosticsLogicalContext.Remove("TraceId");
        }

        [Hangfire.Queue("pmaqueue")]
        public void PMA_SendAcknowledgement(string brandCode, string _request, int messageId, int messageStatus, bool acknowledgement, string salesForceAPI, Hangfire.Server.PerformContext context)
        {
            var ackAttemptCount = context.GetJobParameter<int>("RetryCount");
            var jobID = context.BackgroundJob.Id;
            try
            {
                // Retry "Acknowledgement" API call
                int result = CallSendAcknowledgementAPI(brandCode, _request, messageId, messageStatus, acknowledgement, salesForceAPI, ackAttemptCount, Convert.ToInt32(jobID));
                PersonalMessageHydraExternalLog.Info(string.Format("PMA_ExternalHydra - PMA_SendAcknowledgement message ID : {0}, brandCode : {1}, request: {2} ,  result : {3}", messageId, brandCode, _request, result));
            }
            catch (Exception ex)
            {
                PersonalMessageHydraExternalLog.Error("PMA_SendAcknowledgement - " + brandCode + "  \n||ID : " + messageId + "  \n||Request : " + _request +
                    "  \n||RetryCount : " + ackAttemptCount +
                    "  \n||JobID : " + jobID +
                    "  \n||ErrorMessage : " + ex.Message + "\n||StackTrace : " + ex.ToString(), ex);
                _personalMessageService.LogPMASendIssue(brandCode, messageId, string.Empty, "error", string.Format("{0} /n {1} /n [Data : {2}]", ex.Message, ex.ToString(), _request), "system - hangfire", false);
                throw ex;
            }
        }

        private void QueueExpiringMessageJob(string brandCode, int messageId, DateTime expiryDateInUTC, bool isAnnouncement, string traceId = null)
        {
            string defaultBrand = ConfigurationManager.AppSettings["DefaultBrand"].ToString();

            // Cater for luckystar case (all brands)
            if (string.IsNullOrEmpty(defaultBrand))
            {
                var storage = new Hangfire.SqlServer.SqlServerStorage(ConfigurationManager.ConnectionStrings[brandCode + "HangFireDBCon"].ConnectionString, App_Start.HangFireStartup.GetSQLServerStorageOptions());
                JobStorage.Current = storage;
            }

            var client = new BackgroundJobClient();

            string newJobId = client.Schedule(
                () => PMA_ExpiringMessage(brandCode, messageId, isAnnouncement, traceId),
                        DateTime.SpecifyKind(expiryDateInUTC.AddHours(8), DateTimeKind.Utc));
            _personalMessageService.UpdateExpireJob(brandCode, messageId, Convert.ToInt32(newJobId), "system - hangfire", isAnnouncement);
            NotificationLog.Info(string.Format("PMA queue schedule expire message ID : {0}, expiry date : {1}, brandCode : {2}, isAnnouncement : {3}", messageId, expiryDateInUTC.ToLongDateString(), brandCode, isAnnouncement.ToString()));
        }

        public PersonalMessageHF GetPMOrAnnouncement(int id, string brandCode, string obj, bool isAnnouncement = false, int? jobID = null)
        {
            var jsonSerializer = new JavaScriptSerializer()
            {
                MaxJsonLength = int.MaxValue
            };

            List<MessageDetails> messageDetails = new List<MessageDetails>();
            MessageObjInbox _request = jsonSerializer.Deserialize<MessageObjInbox>(obj.ToString());

            var messageID = Convert.ToInt32(_request.MessageID);
            PersonalMessageReplaceCustomVariableRequest request = new PersonalMessageReplaceCustomVariableRequest();
            request.MemberCode = _request.Inbox_PredefinedMembers;
            request.TemplateID = messageID;

            if (_request.SendToOption == OPTION_SEND_TO_ALL)
            {
                if (brandCode.Equals(Brand.Betway, StringComparison.OrdinalIgnoreCase) || brandCode.Equals(Brand.Fun88, StringComparison.OrdinalIgnoreCase))
                {
                    for (int i = 0; i < _request.Inbox_LanguageCode.Length; i++)
                    {
                        messageDetails.Add(new MessageDetails
                        {
                            Language = Convert.ToInt16(_request.Inbox_LanguageCode[i]),
                            MessageTitle = _request.Inbox_LangTopic[i],
                            MessageContent = _request.Inbox_LangContent[i],
                            MemberCode = null, // send to all option
                            AppTitle = _request.Inbox_LangAppTitle[i],
                            AppContent = _request.Inbox_LangAppContent[i]
                        });
                    }
                }
                else
                {
                    if (brandCode.Equals(Brand.RB88, StringComparison.OrdinalIgnoreCase))
                    {
                        string _UseLanguageCode = _pushServiceSettings.SkyNetLanguageCodes.FirstOrDefault();
                        int idx = _request.Inbox_LanguageCode == null ? 0 : _request.Inbox_LanguageCode.ToList().FindIndex(x => GetLanguageCode(Convert.ToInt16(x)).Equals(_UseLanguageCode, StringComparison.OrdinalIgnoreCase));

                        _request.Title = idx >= 0 ? _request.Inbox_LangTopic.ElementAt(idx).ToString() : _request.Inbox_LangTopic.ElementAt(0).ToString();
                        _request.Content = idx >= 0 ? _request.Inbox_LangContent.ElementAt(idx).ToString() : _request.Inbox_LangContent.ElementAt(0).ToString();
                        _request.AppTitle = idx >= 0 ? _request.Inbox_LangAppTitle.ElementAt(idx).ToString() : _request.Inbox_LangAppTitle.ElementAt(0).ToString();
                        _request.AppContent = idx >= 0 ? _request.Inbox_LangAppContent.ElementAt(idx).ToString() : _request.Inbox_LangAppContent.ElementAt(0).ToString();
                    }

                    messageDetails.Add(new MessageDetails
                    {
                        Language = _request.Inbox_LanguageCode == null || _request.Inbox_LanguageCode.Count() == 0 ? 1 : Convert.ToInt16(_request.Inbox_LanguageCode[0]), // 1= English
                        MessageTitle = _request.Title,
                        MessageContent = _request.Content,
                        MemberCode = null, // send to all option
                        AppTitle = _request.AppTitle,
                        AppContent = _request.AppContent
                    });
                }
            }
            else
            {
                Stopwatch stopwatch = new Stopwatch();
                var customVariableParameters = _personalMessageService.GetMessageVariablesByMessageID(messageID, false);

                if (customVariableParameters.Any(x => x.CustomVariableParameterID == PMA_CUSTOM_VAR_PARAM_BONUSID))
                    request.BonusID = Convert.ToInt32(customVariableParameters.Find(x => x.CustomVariableParameterID == PMA_CUSTOM_VAR_PARAM_BONUSID).Value);

                if (customVariableParameters.Any(x => x.CustomVariableParameterID == PMA_CUSTOM_VAR_PARAM_PROMOTIONID))
                    request.PromotionID = Convert.ToInt32(customVariableParameters.Find(x => x.CustomVariableParameterID == PMA_CUSTOM_VAR_PARAM_PROMOTIONID).Value);

                NotificationLog.Info($"PushNotification |Invoke _personalMessageService.PersonalMessageReplaceCustomVariables");
                stopwatch.Start();
                var personalMessageList = _personalMessageService.PersonalMessageReplaceCustomVariables(request);
                stopwatch.Stop();
                NotificationLog.Info($"PushNotification |Invoke PMA_SendingCallWithID | Total Number of personalMessageList {personalMessageList?.MemberContent.Count}  | Execute time of PersonalMessageReplaceCustomVariables : {stopwatch.ElapsedMilliseconds} ms");
                stopwatch.Reset();

                for (int i = 0; i < personalMessageList.MemberContent.Count(); i++)
                {
                    int language = personalMessageList.MemberContent[i].LanguageId;
                    int idx = _request.Inbox_LanguageCode == null ? 0 : _request.Inbox_LanguageCode.ToList().FindIndex(x => Convert.ToInt16(x) == language);
                    messageDetails.Add(new MessageDetails
                    {
                        Language = language,
                        MessageTitle = idx >= 0 ? _request.Inbox_LangTopic.ElementAt(idx).ToString() : _request.Inbox_LangTopic.ElementAt(0).ToString(),
                        MessageContent = idx >= 0 ? _request.Inbox_LangContent.ElementAt(idx).ToString() : _request.Inbox_LangContent.ElementAt(0).ToString(),
                        MemberCode = personalMessageList.MemberContent[i].MemberCode,
                        AppTitle = idx >= 0 ? _request.Inbox_LangAppTitle.ElementAt(idx).ToString() : _request.Inbox_LangAppTitle.ElementAt(0).ToString(),
                        AppContent = idx >= 0 ? _request.Inbox_LangAppContent.ElementAt(idx).ToString() : _request.Inbox_LangAppContent.ElementAt(0).ToString()
                    });
                }
            }

            return new PersonalMessageHF
            {
                MessageId = id,
                MessageTemplateContent = _request.Content,
                MessageDetails = messageDetails,
                CategoryId = _request.MessageTypeOptionID.Value,
                IsSendToAll = _request.SendToOption == OPTION_SEND_TO_ALL, // 1= SendToAll 
                ApplicableSite = _request.ApplicableSite,
                PushNotificationType = new MessageNotificationType
                {
                    IsNative = (_request.ApplicableSite.Contains(applicationSiteNative.ToString()) && _request.PushNotification.Contains(applicationSiteNative.ToString())),
                    IsWeb = (_request.ApplicableSite.Contains(applicationSiteWeb.ToString()) && _request.PushNotification.Contains(applicationSiteWeb.ToString()))
                },
                IsSkyNet = _request.ApplicableSite.Contains(applicationSiteSkyNet.ToString()) || _request.ApplicableSite.Contains(applicationSiteAll.ToString()),
                JobID = jobID,
                IsSportbook = (_request.ApplicableSite.Contains(applicationSiteSportbook.ToString()) 
                    || _request.ApplicableSite.Contains(applicationSiteAll.ToString()))
                    && _request.PushNotification.Contains(applicationSiteWeb.ToString())
            };

        }

        private void QueueSendAcknowledgementJob(string brandCode, string _request, int messageId, int messageStatus, bool acknowledgement, string salesForceAPI)
        {
            string defaultBrand = ConfigurationManager.AppSettings["DefaultBrand"].ToString();

            // Cater for luckystar case (all brands)
            if (string.IsNullOrEmpty(defaultBrand))
            {
                var storage = new Hangfire.SqlServer.SqlServerStorage(ConfigurationManager.ConnectionStrings[brandCode + "HangFireDBCon"].ConnectionString, Micro.Rest.Api.PersonalMessage.App_Start.HangFireStartup.GetSQLServerStorageOptions());
                JobStorage.Current = storage;
            }

            var client = new BackgroundJobClient();

            string newJobId = client.Schedule(
                () => PMA_SendAcknowledgement(brandCode, _request, messageId, messageStatus, Convert.ToBoolean((int)Enums.SendAcknowledgement.Attempt), salesForceAPI, null),
                      DateTime.SpecifyKind(DateTime.Now.ToUniversalTime(), DateTimeKind.Utc));
            PersonalMessageHydraExternalLog.Info(string.Format("PMA_ExternalHydra - QueueSendAcknowledgementJob message ID : {0}, brandCode : {1}, acknowledgement : {2} , messagestatusID : {3} , request: {4} , salesForceAPI : {5} , new JobID : {6}", messageId, brandCode, acknowledgement, messageStatus, _request, salesForceAPI, newJobId));
        }

        private int CallSendAcknowledgementAPI(string brandCode, string _request, int messageId, int messageStatus, bool acknowledgement, string salesForceAPI, int ackAttemptCount, int? jobID)
        {
            try
            {
                int successStatus = 0;

                PersonalMessageHydraExternalLog.Info(string.Format("PMA_ExternalHydra - CallSendAcknowledgementAPI START message ID : {0}, brandCode : {1}, acknowledgement : {2} , messagestatusID : {3} , request: {4} , salesForceAPI : {5} , new JobID : {6}", messageId, brandCode, acknowledgement, messageStatus, _request, salesForceAPI, jobID));

                //Log attempt to call API
                _personalMessageHydraExternalService.PersonalMessageTransactionUpdateExternalHydra(messageId, acknowledgement, ackAttemptCount, jobID);

                #region  /* Call API */
                HttpClientAPI httpClient = new HttpClientAPI();
                HttpStatusCode StatusCode = new HttpStatusCode();
                string Exceptionmessage;
                #region /* BasicAuth */
                string bsf_username = ConfigurationManager.AppSettings[brandCode + "BSF_PersonalMessagesAcknowledgement_Username"];
                string bsf_password = string.Empty;
                try
                {
                    bsf_password = (ConfigurationManager.AppSettings[brandCode + "BSF_PersonalMessagesAcknowledgement_Password"]).Decrypt();
                }
                catch (Exception ex)
                {
                    PersonalMessageHydraExternalLog.Error(string.Format("PMA_ExternalHydra - CallSendAcknowledgementAPI | Unable to Decrypt BSF Password | message ID : {0}, brandCode : {1}, acknowledgement : {2} , messagestatusID : {3} , request: {4} , salesForceAPI : {5} , new JobID : {6} , error : {7}", messageId, brandCode, acknowledgement, messageStatus, _request, salesForceAPI, jobID, ex.ToString()));
                    throw new ArgumentException("Unable to Decrypt BSF Password", "PMA_ExternalHydra - CallSendAcknowledgementAPI");

                }

                string svcCredentials = Convert.ToBase64String(ASCIIEncoding.ASCII.GetBytes(bsf_username + ":" + bsf_password));
                #endregion

                var Response = httpClient.ProcessRequestBSF(salesForceAPI, _request, svcCredentials, out StatusCode, out Exceptionmessage);

                if (StatusCode != HttpStatusCode.OK)
                {
                    _personalMessageService.LogPMASendIssue(brandCode, messageId, string.Empty, "error", string.Format("PMA_ExternalHydra - CallSendAcknowledgementAPI ERROR messageID : {0} , Error in calling \"{1}\" [StatusCode : {2} , ExceptionMessage : {3} , Response : {4}]", messageId, salesForceAPI, StatusCode, Exceptionmessage, Response), "system - hangfire", false);
                    Exception ex = new Exception(string.Format("PMA_ExternalHydra - CallSendAcknowledgementAPI ERROR messageID : {0} , Error in calling \"{1}\" [StatusCode : {2} , ExceptionMessage : {3} , Response : {4}]", messageId, salesForceAPI, StatusCode, Exceptionmessage, Response));
                    throw ex;
                }

                successStatus = 1;
                PersonalMessageHydraExternalLog.Info(string.Format("PMA_ExternalHydra - CallSendAcknowledgementAPI RUN SUCCESS message ID : {0}, brandCode : {1}, response: {2} , salesForceAPI : {3} , new JobID : {4}", messageId, brandCode, JsonConvert.SerializeObject(Response), salesForceAPI, jobID));
                #endregion

                //Log successful response retrieved from API
                _personalMessageHydraExternalService.PersonalMessageTransactionUpdateExternalHydra(messageId, Convert.ToBoolean((int)Enums.SendAcknowledgement.Successful), ackAttemptCount, jobID);
                return successStatus;
            }
            catch (Exception ex)
            {
                _personalMessageService.LogPMASendIssue(brandCode, messageId, string.Empty, "error", string.Format("PMA_ExternalHydra - CallSendAcknowledgementAPI message ID : {0}, brandCode : {1}, acknowledgement : {2} , messagestatusID : {3} , request: {4} , salesForceAPI : {5} , new JobID : {6} , error : {7}", messageId, brandCode, acknowledgement, messageStatus, _request, salesForceAPI, jobID, ex.ToString()), "system - hangfire", false);
                PersonalMessageHydraExternalLog.Error(string.Format("PMA_ExternalHydra - CallSendAcknowledgementAPI message ID : {0}, brandCode : {1}, acknowledgement : {2} , messagestatusID : {3} , request: {4} , salesForceAPI : {5} , new JobID : {6} , error : {7}", messageId, brandCode, acknowledgement, messageStatus, _request, salesForceAPI, jobID, ex.ToString()));
                throw ex;
            }
        }


        private bool PostPersonalMessage(PersonalMessageHF personalMessage, string brand = "")
        {
            try
            {
                NotificationLog.Info($"SignalR Start PostPersonalMessage | ID: {personalMessage.MessageId}");
                return _personalMessageHydraHydraService.PostPersonalMessageInsertion(personalMessage, brand);
            }
            catch (Exception ex)
            {
                NotificationLog.Error(string.Format("Personal Message Notification Post Error : {0} | MessageID : {1}", ex.ToString(), personalMessage.MessageId));
                _personalMessageHydraHydraService.LogPMASendIssue(brand, personalMessage.MessageId, string.Empty, "error", string.Format("{0} /n {1} /n [Data : {2}]", ex.Message, ex.ToString(), JsonConvert.SerializeObject(personalMessage)), "system - hangfire", false);
                return false;
            }

        }

        private string GetLanguageCode(int LanguageID)
        {
            switch (LanguageID)
            {
                case 1:
                    return "en-us";
                case 2:
                    return "zh-cn";
                case 3:
                    return "vi-vn";
                case 4:
                    return "th-th";
                case 5:
                    return "id-id";
                case 6:
                    return "ko-kr";
                case 7:
                    return "ja-jp";
                default:
                    return "zh-cn";
            }

        }


        private bool CallSignalR(HttpClientAPI httpClient, string apiUrl, PersonalMessageHF result, string brandCode)
        {
            int messageSize = 0;
            int maxRequestLimitInByte = maxRequestLimitInMagebyte * BYTE_IN_BINARY;
            List<MessageDetails> tempMessageDetails = new List<MessageDetails>();
            PersonalMessageHF tempResult = result.ShallowCopy();
            Stopwatch stopwatchForLoop = new Stopwatch();

            var jsonSerializer = new JavaScriptSerializer()
            {
                MaxJsonLength = Int32.MaxValue
            };

            if (result.MessageDetails.Count <= 0)
            {
                NotificationLog.Info(string.Format("PMA_SendingCallWithID result.MessageDetails.Count : 0, message id = {0} ]", result.MessageId));
                return false;
            }

            try
            {
                stopwatchForLoop.Start();
                MessageDetails messageDetail;

                for (int i = 0; i < result.MessageDetails.Count; i ++)
                {
                    messageDetail = result.MessageDetails[i];

                    string MessageDetailsObj = JsonConvert.SerializeObject(messageDetail);
                    int messageTemplateSize = Encoding.Unicode.GetByteCount(MessageDetailsObj);

                    messageSize += messageTemplateSize;

                    if (messageSize <= maxRequestLimitInByte)
                    {
                        tempMessageDetails.Add(messageDetail);

                        if (i < result.MessageDetails.Count - 1)
                        {
                            /*Push notification for final loop even messageSize haven't reach limit*/
                            continue;
                        }
                    }

                    NotificationLog.Info(string.Format("Grand Total Records : {0} | Total of chunk count : {1} | Message Size : {2} byte | Execute time of loop : {3} ms", result.MessageDetails.Count, tempMessageDetails.Count, messageSize, stopwatchForLoop.ElapsedMilliseconds));

                    tempResult.MessageDetails = tempMessageDetails;

                    if (string.IsNullOrEmpty(apiUrl))
                    {
                        bool response = this.PostPersonalMessage(tempResult, brandCode);
                        NotificationLog.Info(string.Format("PMA personal message invoke signalR : {0}  || Response PostPersonalMessage : {1}", apiUrl, response));

                        if (!response)
                        {
                            Exception ex = new Exception("PMA_SendingCallWithID MessageID : Error in PostPersonalMessage. Response : False");
                            throw ex;
                        }
                    }
                    else
                    {
                        string requestBody = jsonSerializer.Serialize(tempResult);

                        var response = httpClient.ProcessRequest(apiUrl, requestBody, out statusCode, out exceptionMessage);

                        NotificationLog.Info(string.Format("PMA personal message invoke signalR : {0} || status code : {1} || End SignalR API Call : {2} ms || message ID : {3}", apiUrl, statusCode, stopwatchForLoop.ElapsedMilliseconds, tempResult.MessageId));

                        if (statusCode != HttpStatusCode.OK)
                        {
                            Exception ex = new Exception(string.Format("CallSignalR | MessageID : {0} , Error in calling \"{1}\" [StatusCode : {2} , ExceptionMessage : {3} ]", result.MessageId, apiUrl, statusCode, exceptionMessage));
                            throw ex;
                        }
                    }

                    messageSize = 0;
                    tempMessageDetails = new List<MessageDetails>();
                    tempMessageDetails.Add(messageDetail);
                    stopwatchForLoop.Restart();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                stopwatchForLoop.Stop();
            }
        }
        #endregion
    }
}