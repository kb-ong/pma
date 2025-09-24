using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using Dapper;
using Micro.Rest.Api.PersonalMessage.Helpers;
using Micro.Rest.Api.PersonalMessage.Models;
using Newtonsoft.Json;
using NLog;

namespace Micro.Rest.Api.PersonalMessage.Repositories
{
    public class PersonalMessageHydraExternalRepository
    {
        private static Logger _logger = LogManager.GetLogger("PersonalMessageHydraExternalLog");
        private static AzureHelper _azureHelper;
        private readonly string _DBAnnouncementConnection;
        private readonly string _DBAnnouncementSecondaryConnection;
        private readonly string _BuCode;
        private static int _DefaultMessageLimit = ConfigurationManager.AppSettings["NUM_PERSONAL_MESSAGE"] != null ? Convert.ToInt32(ConfigurationManager.AppSettings["NUM_PERSONAL_MESSAGE"].ToString()) : 10;
        private static int _DefaultMemberCodeLimit = ConfigurationManager.AppSettings["NUM_MEMBER_CODE_AS_RECIPIENT"] != null ? Convert.ToInt32(ConfigurationManager.AppSettings["NUM_MEMBER_CODE_AS_RECIPIENT"].ToString()) : 10;
        private readonly bool isTargetedBrands = false;
        private readonly string _blobContainerPersonalMesssage;
        private readonly string _blobContainerPersonalMesssageLang;

        public PersonalMessageHydraExternalRepository(string buCode, string announcementConnection, string announcementSecondaryConnection)
        {
            _BuCode = buCode;
            _DBAnnouncementConnection = announcementConnection;
            _DBAnnouncementSecondaryConnection = announcementSecondaryConnection;
            _azureHelper = new AzureHelper(buCode);
            string[] enableBrands = ConfigurationManager.AppSettings["BlobStorageEnableBrandConfig"].Split(',');
            isTargetedBrands = enableBrands.Any(i => i.Equals(buCode, StringComparison.OrdinalIgnoreCase));
            _blobContainerPersonalMesssage = ConfigurationManager.AppSettings[buCode.ToUpper() + "AzureBlobContainer_tblPersonalMessage"];
            _blobContainerPersonalMesssageLang = ConfigurationManager.AppSettings[buCode.ToUpper() + "AzureBlobContainer_tblPersonalMessageLang"];
        }

        internal SendPersonalMessageCreationResponse SendPersonalMessage(SendPersonalMessageCreationRequest request, int externalhydraLogRequestID = 0)
        {
            _logger.Trace(String.Format("Personal Message Hydra External Repository | Function Name: SendPersonalMessage | request : {0} | externalhydraLogRequestID : {1}", JsonConvert.SerializeObject(request), externalhydraLogRequestID.ToString()));

            SendPersonalMessageCreationResponse response = new SendPersonalMessageCreationResponse();
            List<SendPersonalMessagesRes> list = new List<SendPersonalMessagesRes>();
            try
            {

                if (request.SendPersonalMessages != null && request.SendPersonalMessages.Any() && request.SendPersonalMessages.Count() > _DefaultMessageLimit)
                {
                    throw new ArgumentException("Message Limit exceeded. Limit = " + _DefaultMessageLimit.ToString() + ".", "SendPersonalMessage");
                }

                if (request.SendPersonalMessages != null && request.SendPersonalMessages.Any())
                {

                    foreach (var record in request.SendPersonalMessages)
                    {
                        if (record.SendTo != null && record.SendTo.Any() && record.SendTo.Count() > _DefaultMemberCodeLimit)
                            throw new ArgumentException("Member code limit exceeded. Limit = " + _DefaultMemberCodeLimit.ToString() + ".", "SendPersonalMessage");
                    }

                }

                if (isTargetedBrands)
                {
                    SendPersonalMessagesDBResponse result = PersonalMessageCreationToCaterAzureBlob(request, externalhydraLogRequestID);
                    list = result.SendPersonalMessagesRes;
                    UploadCreationMessageContentToBlobStorage(request.SendPersonalMessages, result);
                }
                else
                {
                    list = PersonalMessageCreation(request, externalhydraLogRequestID);
                }

                response.SendPersonalMessagesRes = list;
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra External Repository | Function Name: SendPersonalMessage Error: {0} | request : {1} | Error message: {2}, Stack Trace {3} ", ex, JsonConvert.SerializeObject(request), ex.Message, ex.StackTrace.ToString()));

                response = new SendPersonalMessageCreationResponse
                {
                    SendPersonalMessagesRes = list,
                    ErrorMessage = ex.Message
                };
            }

            return response;
        }

        internal GetSendPersonalMessageStatusResponse GetSendPersonalMessageStatus(GetSendPersonalMessageStatusRequest request)
        {
            GetSendPersonalMessageStatusResponse response = new GetSendPersonalMessageStatusResponse();
            List<PersonalMessageStatus> list = new List<PersonalMessageStatus>();
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra External Repository | Function Name: GetSendPersonalMessageStatus | request : {0}", JsonConvert.SerializeObject(request)));

                if (request.PersonalMessagesReq != null && request.PersonalMessagesReq.Any() && request.PersonalMessagesReq.Count() > _DefaultMessageLimit)
                {
                    throw new System.ArgumentException("Message Limit exceeded. Limit = " + _DefaultMessageLimit.ToString() + ".", "GetSendPersonalMessageStatus");
                }

                list = GetPersonalMessageStatus(request);
                response.PersonalMessageStatus = list;

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | GetSendPersonalMessageStatus Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));

                response = new GetSendPersonalMessageStatusResponse
                {
                    PersonalMessageStatus = list,
                    ErrorMessage = ex.ToString()
                };
            }

            return response;
        }

        public int? PersonalMessageTransactionInsertionExternalHydraLog(string jsonDataResponse = "", int? transactionID = null)
        {
            int? externalHydraLogID = 0;
            try
            {
                var list = new List<SendPersonalMessagesRes>();
                _logger.Trace(String.Format("Personal Message Hydra External Repository | Function Name: PersonalMessageTransactionInsertionExternalHydra | JsonData : {0} | transactionID : {1} ", jsonDataResponse, transactionID == null ? string.Empty : transactionID.ToString()));
                using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
                {
                    string storedProcedureQuery = "sp_PersonalMessageTransactionInsertion_HydraExternalLog";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        TypeID = (int)Enums.ExternalHydraLogType.Normal,
                        JsonData = jsonDataResponse,
                        ContextRefID = transactionID
                    });
                    param.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    param.Add("@TransactionID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    connection.ExecuteScalar(storedProcedureQuery, param, commandType: CommandType.StoredProcedure);
                    var successstatus = param.Get<int?>("@SuccessStatus");
                    externalHydraLogID = param.Get<int?>("@TransactionID");

                }

                return externalHydraLogID;

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | PersonalMessageTransactionInsertionExternalHydra Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }

        public int PersonalMessageTransactionUpdateExternalHydra(int messageID, bool acknowledgement, int ackAttemptCount, int? jobID)
        {
            int successStatus = 0;
            try
            {
                var list = new List<SendPersonalMessagesRes>();
                _logger.Trace(String.Format("Personal Message Hydra External Repository | Function Name: PersonalMessageTransactionUpdateExternalHydra | MessageID {0} | Acknowledgement {1} | JobID {2}", messageID, acknowledgement, jobID));
                using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
                {
                    string storedProcedureQuery = "sp_PersonalMessageTransactionUpdate_HydraExternal";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        MessageID = messageID,
                        Acknowledgement = acknowledgement,
                        AckAttemptCount = ackAttemptCount,
                        JobID = jobID
                    });
                    param.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    connection.ExecuteScalar(storedProcedureQuery, param, commandType: CommandType.StoredProcedure);
                    successStatus = param.Get<int>("@SuccessStatus");
                }

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | PersonalMessageTransactionUpdateExternalHydra Error: {0} | MessageID {1} | Acknowledgement {2} | JobID {3} | Error message: {4}, Stack Trace {5} ", ex, messageID, acknowledgement, jobID, ex.Message, ex.StackTrace.ToString()));
            }

            return successStatus;
        }

        #region Private methods

        private List<SendPersonalMessagesRes> PersonalMessageCreation(SendPersonalMessageCreationRequest request, int externalhydraLogRequestID = 0)
        {
            try
            {
                var list = new List<SendPersonalMessagesRes>();
                _logger.Trace(String.Format("Personal Message Hydra External Repository | Function Name: PersonalMessageCreation | request : {0} |  externalhydraLogRequestID : {1}", JsonConvert.SerializeObject(request), externalhydraLogRequestID.ToString()));

                var dtAll = SendPersonalMessageCreationRequestDataBuilder(request);
                using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
                {
                    string storedProcedureQuery = "sp_PersonalMessageNewInsert_HydraExternal";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        MemberCodeTable = dtAll.dtMemberCode,
                        PersonalMessageTable = dtAll.dtPersonalMessage,
                        ContentLanguageOptionTable = dtAll.dtLang,
                        ExternalHydraLogID = externalhydraLogRequestID
                    });
                    param.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    list = connection.Query<SendPersonalMessagesRes>(storedProcedureQuery, param, commandType: CommandType.StoredProcedure).ToList();
                    var successstatus = param.Get<int>("@SuccessStatus");
                }

                return list;

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra External Repository | PersonalMessageCreation Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }

        /// <summary>
        ///  This function is to cater personal message creation for azure blob purpose
        /// </summary>
        /// <param name="request"></param>
        /// <param name="externalhydraLogRequestID"></param>
        /// <returns> it will return SendPersonalMessagesDBResponse </returns>
        private SendPersonalMessagesDBResponse PersonalMessageCreationToCaterAzureBlob(SendPersonalMessageCreationRequest request, int externalhydraLogRequestID = 0)
        {
            try
            {
                SendPersonalMessagesDBResponse sendPersonalMessagesDBResponse;
                _logger.Trace(String.Format("Personal Message Hydra External Repository | Function Name: PersonalMessageCreationForAzureBlob | request : {0} |  externalhydraLogRequestID : {1}", JsonConvert.SerializeObject(request), externalhydraLogRequestID.ToString()));

                var dtAll = SendPersonalMessageCreationRequestDataBuilder(request);
                using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
                {
                    string storedProcedureQuery = "sp_PersonalMessageNewInsert_HydraExternal_V1";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        MemberCodeTable = dtAll.dtMemberCode,
                        PersonalMessageTable = dtAll.dtPersonalMessage,
                        ContentLanguageOptionTable = dtAll.dtLang,
                        ExternalHydraLogID = externalhydraLogRequestID
                    });
                    param.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    var result = connection.QueryMultiple(storedProcedureQuery, param, commandType: CommandType.StoredProcedure);
                    var successstatus = param.Get<int?>("@SuccessStatus");

                    sendPersonalMessagesDBResponse = new SendPersonalMessagesDBResponse
                    {
                        SendPersonalMessagesRes = result.Read<SendPersonalMessagesRes>().ToList(),
                        PMHydraExternalMessageContentLangs = result.Read<PMHydraExternalMessageContentLang>().ToList()
                    };
                }

                return sendPersonalMessagesDBResponse;

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra External Repository | PersonalMessageCreationForAzureBlob Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }

        private SendPersonalMessageCreationRequestDataBuilder SendPersonalMessageCreationRequestDataBuilder(SendPersonalMessageCreationRequest request)
        {

            try
            {
                //tblPersonalMessage
                var dtAll = new SendPersonalMessageCreationRequestDataBuilder { dtPersonalMessage = new DataTable(), dtMemberCode = new DataTable(), dtLang = new DataTable() };
                DataTable dtPersonalMessage = new DataTable();
                dtPersonalMessage.Columns.Add("ID", typeof(int));
                dtPersonalMessage.Columns.Add("LanguageCode", typeof(int));
                dtPersonalMessage.Columns.Add("ApplicableSite", typeof(string));
                dtPersonalMessage.Columns.Add("PushNotification", typeof(string));
                dtPersonalMessage.Columns.Add("MessageTypeID", typeof(int));
                dtPersonalMessage.Columns.Add("MessageTypeOptionID", typeof(int));
                dtPersonalMessage.Columns.Add("Title", typeof(string));
                dtPersonalMessage.Columns.Add("Content", typeof(string));
                dtPersonalMessage.Columns.Add("AppTitle", typeof(string));
                dtPersonalMessage.Columns.Add("AppContent", typeof(string));
                dtPersonalMessage.Columns.Add("ApplyAppLinkURL", typeof(bool));
                dtPersonalMessage.Columns.Add("AppLinkURL", typeof(string));
                dtPersonalMessage.Columns.Add("SendDate", typeof(DateTime));
                dtPersonalMessage.Columns.Add("ExpireDate", typeof(DateTime));
                dtPersonalMessage.Columns.Add("SalesForceRefID", typeof(string));
                dtPersonalMessage.Columns.Add("BonusID", typeof(int));
                dtPersonalMessage.Columns.Add("PromotionID", typeof(int));
                dtPersonalMessage.Columns.Add("JourneyID", typeof(string));
                dtPersonalMessage.Columns.Add("JourneyName", typeof(string));
                dtPersonalMessage.Columns.Add("CommPointID", typeof(string));
                dtPersonalMessage.Columns.Add("CommPointName", typeof(string));

                //MemberCode
                DataTable dtMemberCode = new DataTable();
                dtMemberCode.Columns.Add("ID", typeof(int));
                dtMemberCode.Columns.Add("MemberCode", typeof(string));

                //ContentLanguageOptions
                DataTable dtLang = new DataTable();
                dtLang.Columns.Add("ID", typeof(int));
                dtLang.Columns.Add("LanguageCode", typeof(int));
                dtLang.Columns.Add("Title", typeof(string));
                dtLang.Columns.Add("Content", typeof(string));
                dtLang.Columns.Add("AppTitle", typeof(string));
                dtLang.Columns.Add("AppContent", typeof(string));
                dtLang.Columns.Add("ApplyAppLinkURL", typeof(bool));
                dtLang.Columns.Add("AppLinkURL", typeof(string));

                int _id = 1;
                foreach (var content in request.SendPersonalMessages)
                {

                    if (content.MessageContent.Any() && content.MessageContent.Count() == 1)
                    {
                        DataRow dr = dtPersonalMessage.NewRow();
                        dr["ID"] = _id;
                        dr["LanguageCode"] = content.MessageContent.FirstOrDefault().LanguageID;
                        dr["ApplicableSite"] = content.ApplicableSite;
                        dr["PushNotification"] = content.PushNotification;
                        dr["MessageTypeID"] = content.MessageTypeID;
                        dr["MessageTypeOptionID"] = content.MessageTypeOptionID;
                        dr["Title"] = content.MessageContent.FirstOrDefault().Title;
                        dr["Content"] = WebUtility.UrlDecode(content.MessageContent.FirstOrDefault().Content);
                        dr["AppTitle"] = content.MessageContent.FirstOrDefault().AppTitle;
                        dr["AppContent"] = WebUtility.UrlDecode(content.MessageContent.FirstOrDefault().AppContent);
                        dr["ApplyAppLinkURL"] = content.MessageContent.FirstOrDefault().ApplyAppDeepLink;
                        dr["AppLinkURL"] = content.MessageContent.FirstOrDefault().AppDeepLinkURL;
                        dr["SendDate"] = content.SendDate.ToUniversalTime();
                        dr["ExpireDate"] = content.ExpireDate.ToUniversalTime();
                        dr["SalesForceRefID"] = content.SalesforceRefID;
                        dr["BonusID"] = (content.CustomVariableInput != null && content.CustomVariableInput.BonusID != null) ? content.CustomVariableInput.BonusID : 0;
                        dr["PromotionID"] = (content.CustomVariableInput != null && content.CustomVariableInput.PromotionID != null) ? content.CustomVariableInput.PromotionID : 0;
                        dr["JourneyID"] = content.JourneyID;
                        dr["JourneyName"] = content.JourneyName;
                        dr["CommPointID"] = content.CommPointID;
                        dr["CommPointName"] = content.CommPointName;
                        dtPersonalMessage.Rows.Add(dr);

                        foreach (var member in content.SendTo)
                        {
                            DataRow drMember = dtMemberCode.NewRow();
                            drMember["ID"] = _id;
                            drMember["MemberCode"] = member;
                            dtMemberCode.Rows.Add(drMember);
                        }

                    }
                    else if (content.MessageContent.Any() && content.MessageContent.Count() > 1)
                    {
                        DataRow dr = dtPersonalMessage.NewRow();
                        dr["ID"] = _id;
                        dr["LanguageCode"] = content.MessageContent.FirstOrDefault().LanguageID;
                        dr["ApplicableSite"] = content.ApplicableSite;
                        dr["PushNotification"] = content.PushNotification;
                        dr["MessageTypeID"] = content.MessageTypeID;
                        dr["MessageTypeOptionID"] = content.MessageTypeOptionID;
                        dr["Title"] = content.MessageContent.FirstOrDefault().Title;
                        dr["Content"] = WebUtility.UrlDecode(content.MessageContent.FirstOrDefault().Content);
                        dr["AppTitle"] = content.MessageContent.FirstOrDefault().AppTitle;
                        dr["AppContent"] = content.MessageContent.FirstOrDefault().AppContent;
                        dr["ApplyAppLinkURL"] = content.MessageContent.FirstOrDefault().ApplyAppDeepLink;
                        dr["AppLinkURL"] = content.MessageContent.FirstOrDefault().AppDeepLinkURL;
                        dr["SendDate"] = content.SendDate.ToUniversalTime();
                        dr["ExpireDate"] = content.ExpireDate.ToUniversalTime();
                        dr["SalesForceRefID"] = content.SalesforceRefID;
                        dr["JourneyID"] = content.JourneyID;
                        dr["JourneyName"] = content.JourneyName;
                        dr["CommPointID"] = content.CommPointID;
                        dr["CommPointName"] = content.CommPointName;
                        dtPersonalMessage.Rows.Add(dr);

                        foreach (var lang in content.MessageContent.Skip(1))
                        {
                            DataRow drLang = dtLang.NewRow();
                            drLang["ID"] = _id;
                            drLang["Title"] = lang.Title;
                            drLang["Content"] = WebUtility.UrlDecode(lang.Content);
                            drLang["LanguageCode"] = lang.LanguageID;
                            drLang["AppTitle"] = lang.AppTitle;
                            drLang["ApplyAppLinkURL"] = lang.ApplyAppDeepLink;
                            drLang["AppLinkURL"] = lang.AppDeepLinkURL;
                            drLang["AppContent"] = lang.AppContent;
                            dtLang.Rows.Add(drLang);
                        }

                        foreach (var member in content.SendTo)
                        {
                            DataRow drMember = dtMemberCode.NewRow();
                            drMember["ID"] = _id;
                            drMember["MemberCode"] = member;
                            dtMemberCode.Rows.Add(drMember);
                        }
                    }

                    _id = _id + 1;
                }
                dtAll = new SendPersonalMessageCreationRequestDataBuilder { dtPersonalMessage = dtPersonalMessage, dtMemberCode = dtMemberCode, dtLang = dtLang };
                return dtAll;
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra External Repository | SendPersonalMessageCreationRequestDataBuilder | request {0} | Error: {1} | Error message: {2}, Stack Trace {3} ", JsonConvert.SerializeObject(request), ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }


        private List<PersonalMessageStatus> GetPersonalMessageStatus(GetSendPersonalMessageStatusRequest request)
        {
            try
            {
                var list = new List<PersonalMessageStatus>();
                _logger.Trace(String.Format("Personal Message Hydra External Repository | Function Name: GetPersonalMessageStatus | request : {0}", JsonConvert.SerializeObject(request)));

                DataTable dtPersonalMessageRefID = GetPersonalMessageStatusDataBuilder(request);
                using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
                {
                    string storedProcedureQuery = "sp_RetrievePersonalMessageStatusByID_HydraExternal";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        PersonalMessageRefIDTable = dtPersonalMessageRefID
                    });
                    param.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    list = connection.Query<PersonalMessageStatus>(storedProcedureQuery, param, commandType: CommandType.StoredProcedure).ToList();
                    var successstatus = param.Get<int>("@SuccessStatus");
                }
                return list;

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | GetPersonalMessageStatus Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }

        private DataTable GetPersonalMessageStatusDataBuilder(GetSendPersonalMessageStatusRequest request)
        {
            try
            {
                //PersonalMessageRefIDTable
                DataTable dtPersonalMessageRefID = new DataTable();
                dtPersonalMessageRefID.Columns.Add("SalesForceRefID", typeof(string));
                dtPersonalMessageRefID.Columns.Add("PersonalMessageID", typeof(int));
                dtPersonalMessageRefID.Columns.Add("PersonalMessageStatusID", typeof(int));

                foreach (var content in request.PersonalMessagesReq)
                {
                    DataRow dr = dtPersonalMessageRefID.NewRow();
                    dr["SalesForceRefID"] = content.SalesforceRefID;
                    dr["PersonalMessageID"] = content.PersonalMessageID;
                    dr["PersonalMessageStatusID"] = "0";
                    dtPersonalMessageRefID.Rows.Add(dr);
                }
                return dtPersonalMessageRefID;
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra External Repository | GetSendPersonalMessageStatusDataBuilder | request : {0} | Error: {1} | Error message: {2}, Stack Trace {2} ", JsonConvert.SerializeObject(request), ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }

        /// <summary>
        ///  Upload message content to azure blob
        /// </summary>
        /// <param name="sendPersonalMessage"></param>
        /// <param name="sendPersonalMessagesDBResponse"></param>
        private void UploadCreationMessageContentToBlobStorage(List<SendPersonalMessage> sendPersonalMessage, SendPersonalMessagesDBResponse sendPersonalMessagesDBResponse)
        {
            try
            {
                _logger.Info($"Personal Message Hydra External Service | UploadCreationMessageContentToBlobStorage | ");

                bool isSuccess = false;
                
                for (int i = 0; i < sendPersonalMessage.Count; i++)
                { 
                    for (int j = 0; j < sendPersonalMessagesDBResponse.SendPersonalMessagesRes.Count; j++)
                    {
                        int tempMessageId = 0;

                        if (i == j)
                        {
                            List<MessageContent> msgContent = sendPersonalMessage[i].MessageContent;
                            SendPersonalMessagesRes pmDbResponse = sendPersonalMessagesDBResponse.SendPersonalMessagesRes[j];
                            tempMessageId = pmDbResponse.PersonalMessageID;

                            MessageContent messageItem = msgContent.FirstOrDefault(x => x.LanguageID == pmDbResponse.LanguageId);

                            if (messageItem != null)
                            {
                                if (!string.IsNullOrEmpty(messageItem.Content))
                                {
                                    isSuccess = _azureHelper.UploadFileToStorage(messageItem.Content
                                                , _azureHelper.GetBlobFolderPathOfContent(pmDbResponse.PersonalMessageID, DateTime.UtcNow.ToString("yyyyMMdd"))
                                                , _blobContainerPersonalMesssage).Result;
                                }

                                if (!string.IsNullOrEmpty(messageItem.AppContent))
                                {
                                    isSuccess = _azureHelper.UploadFileToStorage(messageItem.AppContent
                                                , _azureHelper.GetBlobFolderPathOfAppContent(pmDbResponse.PersonalMessageID, DateTime.UtcNow.ToString("yyyyMMdd"))
                                                , _blobContainerPersonalMesssage).Result;
                                }
                            }
                                
                            List<PMHydraExternalMessageContentLang> itemContentLangs = sendPersonalMessagesDBResponse.PMHydraExternalMessageContentLangs
                                                                                       .Where(c => c.MessageId == tempMessageId)
                                                                                       .ToList();

                            if (itemContentLangs != null && itemContentLangs.Count > 0)
                            {
                                isSuccess = UploadMessageContentLangToBlobStorage(msgContent, itemContentLangs);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | UploadCreationMessageContentToBlobStorage | error message: {ex.Message} | Stack Trace{ex.ToString()}");
                throw ex;
            }
        }

        /// <summary>
        /// Upload Message content language to azure blob
        /// </summary>
        /// <param name="msgContent"></param>
        /// <param name="itemContentLangs"></param>
        /// <returns> return true when is success </returns>
        private bool UploadMessageContentLangToBlobStorage(List<MessageContent> msgContent, List<PMHydraExternalMessageContentLang> itemContentLangs)
        {
            try
            {
                bool isSuccess = false;
                itemContentLangs.ForEach(itemContentLang =>
                {
                    MessageContent messageItemContentLang = msgContent.FirstOrDefault(x => x.LanguageID == itemContentLang.LanguageId);

                    if (messageItemContentLang != null)
                    {
                        if (!string.IsNullOrEmpty(messageItemContentLang?.Content))
                        {
                            isSuccess = _azureHelper.UploadFileToStorage(messageItemContentLang.Content
                                        , _azureHelper.GetBlobFolderPathOfContent(itemContentLang.MessageContentLangId, DateTime.UtcNow.ToString("yyyyMMdd"))
                                        , _blobContainerPersonalMesssageLang).Result;
                        }

                        if (!string.IsNullOrEmpty(messageItemContentLang?.AppContent))
                        {
                            isSuccess = _azureHelper.UploadFileToStorage(messageItemContentLang.AppContent
                                        , _azureHelper.GetBlobFolderPathOfAppContent(itemContentLang.MessageContentLangId, DateTime.UtcNow.ToString("yyyyMMdd"))
                                        , _blobContainerPersonalMesssageLang).Result;
                        }
                    }
                });
                return isSuccess;
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Service | UploadMessageContentLangToBlobStorage | error message: {ex.Message} | Stack Trace{ex.ToString()}");
                throw ex;
            }
        }
        #endregion
    }
}