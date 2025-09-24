using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Dapper;
using Micro.Rest.Api.PersonalMessage.HangFire;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable;
using Micro.Rest.Api.PersonalMessage.Services.Response;
using Micro.Rest.Api.PersonalMessage.UI.Services.Consumer;
using Micro.Rest.Api.PersonalMessage.Utilities;
using Micro.Rest.Api.PersonalMessage.UI.Services.Parser;
using Microsoft.AspNet.SignalR;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NLog;
using static Micro.Rest.Api.PersonalMessage.Models.Enums;
using Micro.Rest.Api.PersonalMessage.Constant;

namespace Micro.Rest.Api.PersonalMessage.Repositories
{
    /// <summary>
    /// The repository dealing with <see cref="PersonalMessage"/>.
    /// </summary>
    public class HangFireRepository
    {
        #region Properties

        //public SqlConnection DBConnection { get; private set; }
        private readonly string _DBHangFireConnection;
        private readonly string _DBNotificationConnection;
        private readonly string _DBAnnouncementConnection;
        private readonly string _DBAnnouncementSecondaryConnection;
        private readonly string _BuCode;
        private static Logger _logger = LogManager.GetLogger("PersonalMessageLog");
        private PushServiceSettings _pushServiceSettings;

        #endregion

        #region Constructor
        /// <summary>
        /// Initialize a new instance of <see cref="PersonalMessageRepository"/>.
        /// </summary>
        /// <param name="hangFireconnection"></param>
        /// <param name="notificationConnection"></param>
        /// <param name="announcementConnection"></param>
        /// <param name="buCode"></param>
        public HangFireRepository(string hangFireconnection, string buCode, string notificationConnection, string announcementConnection, string announcementSecondaryConnection)
        {
            _DBHangFireConnection = hangFireconnection;
            _BuCode = buCode;
            _DBNotificationConnection = notificationConnection;
            _DBAnnouncementConnection = announcementConnection;
            _DBAnnouncementSecondaryConnection = announcementSecondaryConnection;
        }

        #endregion
        #region Internal Methods
        public MessageObjInbox MapToPMViewModel(PersonalMessageRecord pmr, List<PersonalMessageLang> langList)
        {
            _logger.Trace(String.Format("Personal Message Hydra Repository | Function Name: MapToPMViewModel | pmr {0} | langlist {1}", JsonConvert.SerializeObject(pmr), JsonConvert.SerializeObject(langList)));

            if (pmr == null || langList == null || langList.Count() == 0)
                throw new Exception("Error MapToPMViewModel - The given record / lang list is null/empty count.");

            MessageObjInbox pmRec = new MessageObjInbox();

            pmRec.MessageID = pmr.MessageID;
            pmRec.Inbox_PredefinedMembers = pmr.PreDefinedMembers.Split(',').ToList<string>();
            pmRec.Inbox_LangTopic = langList.Select(x => x.Title).ToArray();
            pmRec.Inbox_LangContent = langList.Select(x => x.Content).ToArray();
            pmRec.Inbox_LangAppTitle = langList.Select(x => x.AppTitle).ToArray();
            pmRec.Inbox_LangAppContent = langList.Select(x => x.AppContent).ToArray();
            pmRec.Inbox_LanguageCode = langList.Select(x => x.LanguageCode.ToString()).ToArray();
            if (pmr.SendToOption.HasValue)
                pmRec.SendToOption = pmr.SendToOption.Value;
            pmRec.AppTitle = pmr.AppTitle;
            pmRec.AppContent = pmr.AppContent;
            pmRec.ApplicableSite = pmr.ApplicableSite;
            pmRec.AppLinkURL = pmr.AppLinkURL;
            pmRec.ApplyAppLinkURL = pmr.ApplyAppLinkURL;
            pmRec.Title = pmr.Title;
            pmRec.Content = pmr.Content;
            pmRec.CreateBy = pmr.CreateBy;
            pmRec.CreationDate = pmr.CreationDate;
            pmRec.DeliveryStateID = pmr.DeliveryStateID;
            pmRec.DocTypeID = pmr.DocTypeID;
            pmRec.ExpireDate = pmr.ExpireDate;
            pmRec.Headline = pmr.Headline;
            pmRec.IsDeleted = pmr.IsDeleted;
            pmRec.IsShow = pmr.IsShow;
            pmRec.MessageStatusID = pmr.MessageStatusID;
            pmRec.MessageTypeID = pmr.MessageTypeID;
            pmRec.MessageTypeOptionID = pmr.MessageTypeOptionID;
            pmRec.PushNotification = pmr.PushNotification;
            if (pmr.SendOn.HasValue)
                pmRec.SendOn = pmr.SendOn.Value;
            pmRec.SendTo = pmr.SendTo;
            pmRec.SendToOption = pmr.SendToOption;
            pmRec.CreationChannelID = pmr.CreationChannelID;
            pmRec.SalesForceRefID = pmr.SalesForceRefID;

            return pmRec;
        }

        public List<CustomVariableParameterModel> GetMessageVariablesByMessageID(int messageId, bool isAnnouncement)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra Repository | Function Name: GetMessageVariablesByMessageID"));
                using (var conn = new SqlConnection(_DBAnnouncementSecondaryConnection))
                {
                    string query = @"sp_PersonalMessageAnnouncementCustomVariableParameterRetrievalByMessageID";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new { @messageId = messageId, @isAnnouncement = isAnnouncement });
                    return conn.Query<CustomVariableParameterModel>(query, param, commandType: CommandType.StoredProcedure).ToList();
                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | GetMessageVariablesByMessageID Error: {0} | Error message: {1}, Stack Trace {2} [messageId : {3}   ,  isAnnouncement : {4}]", ex, ex.Message, ex.StackTrace.ToString(), messageId, isAnnouncement));
                throw ex;
            }

        }

        #endregion
        #region HangFire

        public int InsertNewsPushNotificationQueue(string brandCode, string userName, int newsId)
        {
            string insertQuery = @"INSERT INTO [dbo].[News_PushNotification]
                              ([BrandCode]
                              ,[NewsId]
                              ,[JobId]
                              ,[CreatedBy]
                              ,[CreatedAt])
                        VALUES
                              (@brandCode
                              ,@newsId
                              ,NULL
                              ,@userName
                              ,GETDATE())
                              Select Scope_Identity();";

            using (var conn = new SqlConnection(_DBHangFireConnection))
            {
                conn.Open();
                using (var cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@brandCode", brandCode);
                    cmd.Parameters.AddWithValue("@userName", userName);
                    cmd.Parameters.AddWithValue("@newsId", newsId);

                    try
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("InsertNewsPushNotificationQueue: " + ex.Message);
                    }
                }
            }
        }

        public void UpdateNewsPushNotificationJobIdQueue(int id, int jobId)
        {
            string Query = @"UPDATE [dbo].[News_PushNotification]
                         SET [JobId] = @JobId
                         WHERE id = @id";

            using (var conn = new SqlConnection(_DBHangFireConnection))
            {
                conn.Open();
                using (var cmd = new SqlCommand(Query, conn))
                {
                    cmd.Parameters.AddWithValue("@JobId", jobId);
                    cmd.Parameters.AddWithValue("@id", id);
                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("UpdateNewsPushNotificationJobIdQueue: " + ex.Message);
                    }
                }
            }
        }

        public int GetHangFireJobIdByNewsId(int newsId, string brandCode)
        {
            string selectQuery = @"SELECT TOP 1 [JobId]
                               FROM [HangFireDB_Hydra].[dbo].[News_PushNotification] WITH (NOLOCK)
                               WHERE [NewsId] = @newsId AND [BrandCode] = @brandCode 
                               ORDER BY [JobId] DESC";

            using (var conn = new SqlConnection(_DBHangFireConnection))
            {
                conn.Open();
                using (var cmd = new SqlCommand(selectQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@newsId", newsId);
                    cmd.Parameters.AddWithValue("@brandCode", brandCode);

                    try
                    {
                        return Convert.ToInt32(cmd.ExecuteScalar());
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("GetHangFireJobIdByNewsId: " + ex.Message);
                    }
                }
            }
        }

        #region "Personal Message & Announcement"
        public dynamic PMA_GetHangFireJobByMessageId(int ID, string brandCode, bool isAnnouncement = false)
        {
            dynamic messageJob = new JObject();
            using (var conn = new SqlConnection(_DBHangFireConnection))
            {
                conn.Open();

                using (var cmd = new SqlCommand("sp_tblPersonalMessageAnnouncement_GetPushNotification", conn))
                {
                    try
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MessageID", ID);
                        cmd.Parameters.AddWithValue("@BrandCode", brandCode);
                        cmd.Parameters.AddWithValue("@IsAnnouncement", isAnnouncement ? "1" : "0");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //messageJob.ID = Convert.ToInt32(reader["MessageID"]);
                                if (isAnnouncement)
                                    messageJob.AnnouncementID = Convert.ToInt32(reader["AnnouncementID"]);
                                else
                                    messageJob.PersonalMessageID = Convert.ToInt32(reader["PersonalMessageID"]);

                                messageJob.BrandCode = reader["BrandCode"].ToString();
                                messageJob.JobId = Convert.ToInt32(reader["JobId"]);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("PMA_GetHangFireJobByMessageId: " + ex.Message);
                    }
                }
            }
            return messageJob;
        }


        public dynamic PMA_GetHangFireExpireJobByMessageId(int ID, string brandCode, bool isAnnouncement = false)
        {
            dynamic messageJob = new JObject();
            using (var conn = new SqlConnection(_DBHangFireConnection))
            {
                conn.Open();

                using (var cmd = new SqlCommand("sp_tblPersonalMessageAnnouncement_GetExpireJob", conn))
                {
                    try
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MessageID", ID);
                        cmd.Parameters.AddWithValue("@BrandCode", brandCode);
                        cmd.Parameters.AddWithValue("@IsAnnouncement", isAnnouncement ? "1" : "0");

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                //messageJob.ID = Convert.ToInt32(reader["MessageID"]);
                                if (isAnnouncement)
                                    messageJob.AnnouncementID = Convert.ToInt32(reader["AnnouncementID"]);
                                else
                                    messageJob.PersonalMessageID = Convert.ToInt32(reader["PersonalMessageID"]);

                                messageJob.BrandCode = reader["BrandCode"].ToString();
                                messageJob.JobId = Convert.ToInt32(reader["JobId"]);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("PMA_GetHangFireExpireJobByMessageId: " + ex.Message);
                    }
                }
            }
            return messageJob;
        }

        public int PMA_InsertNewPustNotificationMessageIntoQueue(int ID, string brandCode, bool isAnnouncement = false)
        {
            int recID = 0;

            using (var conn = new SqlConnection(_DBHangFireConnection))
            {
                conn.Open();

                using (var cmd = new SqlCommand("sp_tblPersonalMessageAnnouncement_PushNotificationNewInsertion", conn))
                {
                    try
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MessageID", ID);
                        cmd.Parameters.AddWithValue("@BrandCode", brandCode);
                        cmd.Parameters.AddWithValue("@JobID", DBNull.Value);
                        cmd.Parameters.AddWithValue("@CreateBy", "sf");
                        cmd.Parameters.AddWithValue("@IsAnnouncement", isAnnouncement ? "1" : "0");

                        SqlParameter newId = new SqlParameter();
                        newId.ParameterName = "@ID";
                        newId.DbType = DbType.Int32;
                        newId.Direction = ParameterDirection.Output;
                        cmd.Parameters.Add(newId);

                        var retRow = cmd.ExecuteNonQuery();

                        if (retRow > 0)
                            recID = Convert.ToInt32(cmd.Parameters["@ID"].Value);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("InsertNewPustNotificationMessageIntoQueue: " + ex.Message);
                    }
                }
            }

            return recID;
        }

        public bool PMA_UpdateNewsPushNotificationMessageJobIdInQueue(int recordID, int messageID, int jobID, bool isAnnouncement = false)
        {
            bool res = false;

            using (var conn = new SqlConnection(_DBHangFireConnection))
            {
                conn.Open();

                using (var cmd = new SqlCommand("sp_tblPersonalMessageAnnouncement_PustNotificationUpdate", conn))
                {
                    try
                    {
                        cmd.Parameters.AddWithValue("@ID", recordID);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MessageID", messageID);
                        cmd.Parameters.AddWithValue("@JobID", jobID);
                        cmd.Parameters.AddWithValue("@ModifiedBy", "sf");
                        cmd.Parameters.AddWithValue("@IsAnnouncement", isAnnouncement ? "1" : "0");

                        res = Convert.ToBoolean(cmd.ExecuteNonQuery());
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("InsertNewPustNotificationMessageIntoQueue: " + ex.Message);
                    }
                }
            }

            return res;
        }

        public int PMA_UpdateExpireJob(string brandCode, int messageID, int jobID, string modifiedBy = "", bool isAnnouncement = false)
        {
            int res = 0;

            using (var conn = new SqlConnection(_DBHangFireConnection))
            {
                conn.Open();

                using (var cmd = new SqlCommand("sp_tblPersonalMessageAnnouncement_UpdateExpireJob", conn))
                {
                    try
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@MessageID", messageID);
                        cmd.Parameters.AddWithValue("@BrandCode", brandCode);
                        cmd.Parameters.AddWithValue("@JobID", jobID);
                        cmd.Parameters.AddWithValue("@ModifiedBy", modifiedBy);
                        cmd.Parameters.AddWithValue("@IsAnnouncement", isAnnouncement ? "1" : "0");

                        res = cmd.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("PMA_UpdateExpireJob: " + ex.Message);
                    }
                }
            }

            return res;
        }
        #endregion

        #endregion

        #region Push Notification
        public void InsertIndividualMessageContent<T>(string brandCode, T message, bool isAnnouncement = false)
        {

            var individualMessageTable = new DataTable();

            individualMessageTable.Columns.Add("ID", typeof(int));
            individualMessageTable.Columns.Add("MemberCode", typeof(string));
            individualMessageTable.Columns.Add("Language", typeof(string));
            individualMessageTable.Columns.Add("AppContent", typeof(string));
            individualMessageTable.Columns.Add("TextContent", typeof(string));


            var msg = message as PersonalMessageHF;
            foreach (MessageDetails i in msg.MessageDetails)
            {
                DataRow dr = individualMessageTable.NewRow();
                dr["ID"] = msg.MessageId;
                dr["MemberCode"] = i.MemberCode;
                dr["TextContent"] = !string.IsNullOrEmpty(i.MessageContent) ? WebUtility.UrlDecode(i.MessageContent) : string.Empty;
                dr["AppContent"] = !string.IsNullOrEmpty(i.AppContent) ? WebUtility.UrlDecode(i.AppContent) : string.Empty;
                dr["Language"] = i.Language.ToString();
                individualMessageTable.Rows.Add(dr);
            }


            if (individualMessageTable.Rows.Count > 0)
            {
                using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlCommand command = connection.CreateCommand())
                        {
                            string storedProcedureQuery = "sp_PersonalMessageAnnouncemenIndividualMessageContentInsertion";
                            var param = new DynamicParameters();

                            if (individualMessageTable != null && individualMessageTable.Rows.Count > 0)
                                param.Add("@IndividualMessageList", individualMessageTable.AsTableValuedParameter());
                            param.Add("@IsAnnouncement",false);
                            connection.Execute(storedProcedureQuery, param, commandType: CommandType.StoredProcedure);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }
            }
        }

        public int LogPMASendIssue(string brandCode, int messageID, string memberCode, string errorCode, string errorDescription, string createBy = "", bool isAnnouncement = false)
        {

            using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageAnnouncementIssueInsertion";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = messageID });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = memberCode });
                        command.Parameters.Add(new SqlParameter("@Application", SqlDbType.VarChar) { Value = "MicroRestPersonalMessage" });
                        command.Parameters.Add(new SqlParameter("@ErrorCode", SqlDbType.VarChar) { Value = errorCode });
                        command.Parameters.Add(new SqlParameter("@ErrorDescription", SqlDbType.VarChar) { Value = errorDescription });
                        if (!string.IsNullOrEmpty(createBy))
                            command.Parameters.Add(new SqlParameter("@CreateBy", SqlDbType.VarChar) { Value = createBy });
                        command.Parameters.Add(new SqlParameter("@IsAnnouncement", SqlDbType.Bit) { Value = isAnnouncement });

                        SqlParameter paramRecId = new SqlParameter();
                        paramRecId.ParameterName = "@RecId";
                        paramRecId.DbType = DbType.Int32;
                        paramRecId.Direction = ParameterDirection.Output;
                        command.Parameters.Add(paramRecId);

                        int ret = command.ExecuteNonQuery();

                        if (ret > 0)
                            return Convert.ToInt32(command.Parameters["@RecId"].Value);
                        else return -1;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public int UpdatePMAMessageStatus(string brandCode, int messageID, int messageStatusID, string modifiedBy = "", bool isAnnouncement = false)
        {

            // 1 - New, 2 - Scheduled, 3 - Active, 4 - Expired, 5 - Deactivated
            using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
            {
                try
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageAnnouncementUpdateMessageStatus";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = messageID });
                        command.Parameters.Add(new SqlParameter("@MessageStatusID", SqlDbType.Int) { Value = messageStatusID });
                        if (!string.IsNullOrEmpty(modifiedBy))
                            command.Parameters.Add(new SqlParameter("@ModifiedBy", SqlDbType.VarChar) { Value = modifiedBy });
                        command.Parameters.Add(new SqlParameter("@IsAnnouncement", SqlDbType.Bit) { Value = isAnnouncement });

                        int ret = command.ExecuteNonQuery();

                        return ret;
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        public void UpdatePMAMessageDelivery(string brand, string messageId, int deliveryState, bool isAnnouncement)
        {
            try
            {
                using (var conn = new SqlConnection(_DBAnnouncementConnection))
                {
                    conn.Open();
                    using (SqlCommand command = conn.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_PersonalMessageAnnouncementUpdateMessageDelivery";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = messageId });
                        command.Parameters.Add(new SqlParameter("@DeliveryStateID", SqlDbType.Int) { Value = deliveryState });
                        command.Parameters.Add(new SqlParameter("@ModifiedBy", SqlDbType.VarChar) { Value = "system - hangfire" });
                        command.Parameters.Add(new SqlParameter("@IsAnnouncement", SqlDbType.Bit) { Value = isAnnouncement });

                        int ret = command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.ErrorException(string.Format("Error updating status of the message ID - {0}, brand - {1}, deliveryState - {2}, IsAnnouncement  - {3}", messageId, brand, deliveryState, isAnnouncement), ex);
            }
        }

        public bool PostPersonalMessageInsertion(PersonalMessageHF personalMessage, string _brand = "")
        {
            var memberCodeTable = new DataTable();
            if (!personalMessage.IsSendToAll)
            {
                memberCodeTable = Helper.ToDataTable(personalMessage.MessageDetails.Select(x => new MemberCodeTable { MemberCode = x.MemberCode }).ToList());
            }

            _logger.Info($"SignalR Start PushServiceSettings {_brand}");
            _pushServiceSettings = new PushServiceSettings(_brand);

            if (!string.IsNullOrEmpty(_brand))
            {
                using (
                    var conn =
                        new SqlConnection(
                            System.Configuration.ConfigurationManager.ConnectionStrings[$"{_brand.ToUpper()}NotificationDB"].ConnectionString))
                {
                    try
                    {
                        conn.Open();

                        var sql = @"sp_PostPersonalMessageInsertion";
                        var parameter = new DynamicParameters();
                        parameter.AddDynamicParams(new
                        {
                            MessageId = personalMessage.MessageId,
                            CategoryId = personalMessage.CategoryId,
                            MessageTemplateContent = GetMessageContent(personalMessage.MessageTemplateContent),
                            IsSendToAll = personalMessage.IsSendToAll == true ? 1 : 0,
                            JobID = personalMessage.JobID,
                            BrandCode = _brand
                        });
                        parameter.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);

                        if (memberCodeTable != null && memberCodeTable.Rows.Count > 0)
                            parameter.Add("@MemberCodeList", memberCodeTable.AsTableValuedParameter());
                        var result = conn.Execute(sql, parameter, commandType: CommandType.StoredProcedure);

                        if (parameter.Get<int>("SuccessStatus") == 0)
                        {
                            Exception e = new Exception(string.Format("PersonalMessageR PostPersonalMessage Error in sp_PostPersonalMessageInsertion - [{0}]", JsonConvert.SerializeObject(personalMessage)));
                            throw e;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.Error(string.Format("PersonalMessageR Error : {0}, Error message: {1}, Stack  Trace {2}, MessageID {3}", ex, ex.Message, ex.StackTrace.ToString(), personalMessage.MessageId));

                        LogPMASendIssue(_brand, personalMessage.MessageId, string.Empty, ex.ToString(), ex.Message.ToString(), "system - hangfire", false);

                        return false;
                    }

                    finally
                    {
                        conn.Close();
                    }
                }

                PushPersonalMessage(personalMessage, _brand);
                return true;
            }
            else
            {
                _logger.Error($"PersonalMessageR Error : Brand is empty, MessageID {personalMessage.MessageId}");
                return false;
            }
        }

        private string GetMessageContent(string messageContent)
        {
            int messageContentCountLimit = 50;
            if (!string.IsNullOrEmpty(messageContent))
            {
                if (messageContent.Length > messageContentCountLimit)
                {
                    //trim to 50 characters because of limit constraint
                    return messageContent.Substring(0, messageContentCountLimit);
                }
                else
                {
                    return messageContent;
                }
            }
            return string.Empty;
        }

        private async Task PushPersonalMessage(PersonalMessageHF personalMessage, string _brand)
        {

            var _logmemberCode = string.Empty;
            await Task.Run(() =>
            {
                _logger.Info($"SignalR Start PostPersonalMessage Push Start| ID: {personalMessage.MessageId} | Request: {JsonConvert.SerializeObject(personalMessage)}");
                try
                {
                    var sendToAllMessage = new MessageDetails();

                    if (personalMessage.IsSendToAll)
                    {
                        if (personalMessage.MessageDetails == null || personalMessage.MessageDetails.Count() == 0)
                        {
                            sendToAllMessage.MessageContent = personalMessage.MessageTemplateContent ?? "msg";
                            sendToAllMessage.Language = 1; //English
                        }
                        else
                            sendToAllMessage = personalMessage.MessageDetails[0];

                        #region Skynet
                        if ((personalMessage.IsSkyNet) && (!string.IsNullOrEmpty(_brand)) &&
                            (_brand.Equals(Brand.RB88, StringComparison.OrdinalIgnoreCase) || _brand.Equals(Brand.Betway, StringComparison.OrdinalIgnoreCase)))
                        {

                            _logger.Info($"Start SkyNet notification Send to all | IsSendToAll: {personalMessage.IsSendToAll} | message: {sendToAllMessage.MessageContent} | language: {sendToAllMessage.Language}");

                            var _pushNotificationResponse = PushToSkynet(Convert.ToString(sendToAllMessage.Language), sendToAllMessage.AppTitle, sendToAllMessage.AppContent);

                            _logger.Info($"Completed SkyNet notification Send to all | IsSendToAll: {personalMessage.IsSendToAll} | message: {sendToAllMessage.MessageContent} | language: {sendToAllMessage.Language} | response: {_pushNotificationResponse.Message} | issuccess : {_pushNotificationResponse.IsSuccess.ToString()}");
                        }

                        #endregion


                        #region PushNotification Native 
                        if (_pushServiceSettings.IsBroadcastForPersonalMessageAnnouncement)
                        {
                            if (personalMessage.PushNotificationType.IsNative)
                            {
                                if (sendToAllMessage != null)
                                {
                                    if (sendToAllMessage.Language.ToString() == ((int)LanguageEnum.Chinese).ToString() || sendToAllMessage.Language.ToString() == ((int)LanguageEnum.Thai).ToString())
                                    {
                                        var title = DecodeHTML(sendToAllMessage.AppTitle);
                                        var content = DecodeHTML(sendToAllMessage.AppContent);
                                        var maxTitle = 50;
                                        var maxContent = 250;
                                        var addOnTitle = 47;
                                        var addOnContent = 247;

                                        if (title.Length > maxTitle)
                                        {
                                            title = title.Substring(0, addOnTitle);
                                            title = title + "...";
                                        }

                                        if (content.Length > maxContent)
                                        {
                                            content = content.Substring(0, addOnContent);
                                            content = content + "...";
                                        }

                                        SendNotificationToMobileApp(string.Empty, title, 0, sendToAllMessage.Language.ToString(), true, content);
                                    }
                                }

                            }
                        }
                        #endregion
                    }
                    else
                    {
                        foreach (var message in personalMessage.MessageDetails)
                        {
                            #region Skynet
                            if ((personalMessage.IsSkyNet) && (!string.IsNullOrEmpty(_brand)) &&
                         (_brand.Equals(Brand.RB88, StringComparison.OrdinalIgnoreCase) || _brand.Equals(Brand.Betway, StringComparison.OrdinalIgnoreCase)))
                            {

                                _logger.Info($"Start SkyNet Personal Message By user | member: {message.MemberCode}  | message: {message.MessageContent} | language: {message.Language}");
                                List<string> _memberCode = new List<string>();
                                _memberCode.Add(message.MemberCode);

                                var _pushNotificationResponse = PushToSkynet(Convert.ToString(message.Language), message.AppTitle, message.AppContent, _memberCode);

                                _logger.Info($"Completed SkyNet Personal Message By user | member: {message.MemberCode}  | message: {message.MessageContent} | language: {message.Language} | response: {_pushNotificationResponse.Message} | issuccess : {_pushNotificationResponse.IsSuccess.ToString()}");

                            }
                            #endregion

                            #region PushNotification Native 
                            if (_pushServiceSettings.IsBroadcastForPersonalMessageAnnouncement && personalMessage.PushNotificationType.IsNative)
                            {
                                _logmemberCode = message.MemberCode;
                                var title = DecodeHTML(message.AppTitle, message.MemberCode);
                                var content = DecodeHTML(message.AppContent, message.MemberCode);
                                var maxTitle = 50;
                                var maxContent = 250;
                                var addOnTitle = 47;
                                var addOnContent = 247;

                                if (title.Length > maxTitle)
                                {
                                    title = title.Substring(0, addOnTitle);
                                    title = title + "...";
                                }

                                if (content.Length > maxContent)
                                {
                                    content = content.Substring(0, addOnContent);
                                    content = content + "...";
                                }

                                SendNotificationToMobileApp(message.MemberCode, title, 0, message.Language.ToString(), true, content);

                            }
                            #endregion
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.Error(string.Format("Personal Message Notification Post Error : {0} | MessageID : {1}", ex.ToString(), personalMessage.MessageId));

                    LogPMASendIssue(_brand, personalMessage.MessageId, string.Empty, ex.ToString(), ex.Message.ToString(), "system - hangfire", false);
                }

                _logger.Info($"SignalR Start PostPersonalMessage Push End| ID: {personalMessage.MessageId} | Request: {JsonConvert.SerializeObject(personalMessage)}");
            });
        }

        private string DecodeHTML(string html, string memberCode = null)
        {
            try
            {
                _logger.Info(string.Format("SignalR Start DecodeHTML |  MemberCode: {0}, Message: {1}", memberCode, html));
                if (!string.IsNullOrEmpty(html))
                {
                    Regex NonExplicitLines = new Regex("\\r|\\n", RegexOptions.Multiline | RegexOptions.Compiled);
                    Regex DivEndings = new Regex("</div>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
                    Regex LineBreaks = new Regex("</br\\s*>", RegexOptions.IgnoreCase | RegexOptions.Compiled);
                    Regex Tags = new Regex("<[^>]*>", RegexOptions.Compiled);
                    html = WebUtility.UrlDecode(html);
                    if (string.IsNullOrEmpty(html))
                        return html;
                    html = html.Trim();
                    html = NonExplicitLines.Replace(html, string.Empty);
                    html = DivEndings.Replace(html, Environment.NewLine);
                    html = LineBreaks.Replace(html, Environment.NewLine);
                    html = Tags.Replace(html, string.Empty).Trim();
                }
                _logger.Info(string.Format("SignalR End DecodeHTML |  MemberCode: {0}, Message: {1}", memberCode, html));
                return WebUtility.HtmlDecode(html);
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("SignalR DecodeHTML Error : {0}, (Member Code: {1}, Message: {2})", ex, memberCode, html));
                return string.Empty;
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

        private void SendNotificationToMobileApp(string id, string message, int category, string language, bool ispma = false, string messagecontent = "")
        {
            if (ispma)
            {
                int.TryParse(language, out int languageId);
                language = GetLanguageCode(languageId);

                if (string.IsNullOrEmpty(message) || string.IsNullOrEmpty(messagecontent))
                {
                    _logger.Info($"Push Notification to Mobile App | membercode: {id} | message : {message} | content : {messagecontent} | category: {category} | language: {language} | ispma: {ispma}");
                    return;
                }
            }
            else
            {
                _logger.Info($"Push Notification to Mobile App | membercode: {id} | message : {message} | category: {category} | language: {language} | ispma: {ispma}");
            }

            try
            {
                using (var serNativeInstance = new MobileNativePushNotificationService())
                {
                    MobileNativePushNotificationResponse response = null;
                    if (string.IsNullOrEmpty(id))
                    {

                        int applicationTypeAndroid = 15,
                            applicationTypeIOS = 16;

                        if (_BuCode.Equals(Brand.RB88, StringComparison.OrdinalIgnoreCase))
                        {
                            applicationTypeAndroid = (int)ApplicationTypeEnum.RB88_android;
                            applicationTypeIOS = (int)ApplicationTypeEnum.RB88_ios;
                        }
                        else if (_BuCode.Equals(Brand.TLC, StringComparison.OrdinalIgnoreCase))
                        {
                            applicationTypeAndroid = (int)ApplicationTypeEnum.TLCNative_android;
                            applicationTypeIOS = (int)ApplicationTypeEnum.TLCNative_ios;
                        }

                        response = serNativeInstance.PushNativeNotification(string.Empty, message, applicationTypeAndroid, string.Empty, category, language, ispma, messagecontent);
                        response = serNativeInstance.PushNativeNotification(string.Empty, message, applicationTypeIOS, string.Empty, category, language, ispma, messagecontent);
                    }
                    else
                    {
                        // Member based notification
                        response = serNativeInstance.PushNativeNotification(id, message.IndexOf("<a href") >= 0 ? message.Split(',')[0].Trim() : message, 0, string.Empty, category, language, ispma, messagecontent);
                    }
                    if (response.ErrorCode > 0) _logger.Error(string.Format("Push Notification to All Service Response Error , Message {0}", response.Desc));
                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Push Notification to Mobile App Error, Error : {0}, (ID: {1}, Message: {2}, Content: {3}, Category: {4}, Language: {5}, IsPMA: {6})", ex.ToString(), id, message, messagecontent, category, language, ispma));
            }
        }

        private PushNotificationResponse PushToSkynet(string _LanguageCode = "", string _Title = "", string _Message = "", List<string> _MemberCode = null)
        {
            PushNotificationResponse response = new PushNotificationResponse();
            try
            {
                if (_MemberCode == null)
                    _MemberCode = new List<string>();

                JsonNetSerializer jsonNetSerializer = new JsonNetSerializer();
                HttpClientAPI httpClient = new HttpClientAPI();
                var encryption = new Encryption();
                string IvKey = string.Empty;
                char Format = '\"';
                string Exceptionmessage = string.Empty;
                string _UseLanguageCode = _pushServiceSettings.SkyNetLanguageCodes.FirstOrDefault(); //Default Language [en-us]

                if (!string.IsNullOrEmpty(_LanguageCode) && (_pushServiceSettings.SkyNetLanguageCodes.All(_LanguageCode.Contains)))
                {
                    _UseLanguageCode = _LanguageCode;
                }
                HttpStatusCode StatusCode = new HttpStatusCode();
                string ApiUrl = _pushServiceSettings.SkyNetPushServiceURL;
                PushNotificationRequest request = new PushNotificationRequest();
                request.Language = _UseLanguageCode;
                request.Message = string.Format("[{0}]. {1}", DecodeHTML(_Title), DecodeHTML(_Message));
                request.Usernames = _MemberCode;

                string requestString = jsonNetSerializer.Serialize(request);
                var encryptBody = encryption.Encrypt(requestString, _pushServiceSettings.SkyNetKey, out IvKey);
                var requestBody = Format + encryptBody + IvKey + Format;

                _logger.Info("SkynetServiceRequest ApiUrl: {0}, RequestBody: {1}, RequestString: {2}, Message: {3}, MemberCode: {4}", ApiUrl, requestBody, requestString, _Message, string.Join(",", _MemberCode).ToString());

                var Response = string.Empty;
                if (_pushServiceSettings.IsBroadcastForPersonalMessageAnnouncement)
                {
                    httpClient.ProcessRequest(ApiUrl, requestBody, out StatusCode, out Exceptionmessage);
                }
                _logger.Info("SkynetServiceResponse StatusCode: {0}, Response: {1}, Exceptionmessage: {2}", StatusCode, Response, Exceptionmessage ?? string.Empty);

                response.Message = StatusCode == HttpStatusCode.OK ? "Success" : Response;
                response.IsSuccess = StatusCode == HttpStatusCode.OK ? true : false;
            }
            catch (Exception ex)
            {
                _logger.Error("SkynetServiceResponse Exceptionmessage: {0}, MemberCode : {1}", ex.ToString(), string.Join(",", _MemberCode).ToString());

                response.Message = ex.ToString();
                response.IsSuccess = false;
            }
            return response;
        }

        public int GetHangFireJobIdByMessageId(string buCode, Int32 messageId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_DBHangFireConnection))
                {
                    connection.Open();
                    var param = new DynamicParameters();
                    param.Add("messageId", messageId, DbType.Int32);
                    param.Add("buCode", buCode, DbType.String);

                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = @"SELECT TOP 1 [JobId]
                                               FROM  [dbo].[tblPersonalMessage_PushNotification] WITH (NOLOCK)
                                               WHERE [PersonalMessageID] = @messageId AND [BrandCode] = @buCode 
                                               ORDER BY [JobId] DESC";

                        return connection.Query<int>(command.CommandText, param, commandType: CommandType.Text).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("GetHangFireJobIdByMessageId : " + ex.Message);
            }
        }

        public int GetHangFireExpiryJobIdByMessageId(string buCode, Int32 messageId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_DBHangFireConnection))
                {
                    connection.Open();
                    var param = new DynamicParameters();
                    param.Add("messageId", messageId, DbType.Int32);
                    param.Add("buCode", buCode, DbType.String);

                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = @"SELECT TOP 1 [JobId]
                                               FROM  [dbo].[tblPersonalMessage_ExpireJob] WITH (NOLOCK)
                                               WHERE [PersonalMessageID] = @messageId AND [BrandCode] = @buCode 
                                               ORDER BY [JobId] DESC";

                        return connection.Query<int>(command.CommandText, param, commandType: CommandType.Text).FirstOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("GetHangFireExpiryJobIdByMessageId : " + ex.Message);
            }
        }

        #endregion
    }
}


