using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using Dapper;
using Micro.Rest.Api.PersonalMessage.Constant;
using Micro.Rest.Api.PersonalMessage.ExternalAPI;
using Micro.Rest.Api.PersonalMessage.Helpers;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.CustomVariable;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.PersonalMessageCreation.Hydra;
using Micro.Rest.Api.PersonalMessage.Utilities;
using NLog;
using static Micro.Rest.Api.PersonalMessage.Models.Enums;
using MemberProfileContract = Micro.Rest.Client.MemberProfile.v2.Contracts;

namespace Micro.Rest.Api.PersonalMessage.Repositories
{


    public class PersonalMessageHydraRepository
    {
        private static readonly Logger _logger = LogManager.GetLogger("PersonalMessageLog");
        private readonly string _DBConnection;
        private readonly string _DBLinkedServerConnection;
        private readonly string _DBAnnouncementConnection;
        private readonly string _DBAnnouncementSecondaryConnection;
        private readonly string _BuCode;
        private readonly bool isTargetedBrands = false;
        private static MemberProfileAPI _memberProfileAPI;


        public PersonalMessageHydraRepository(string connection, string linkedServerConnection, string buCode, string announcementConnection, string announcementSecondaryConnection)
        {
            _BuCode = buCode;
            _DBConnection = connection.ToString();
            _DBLinkedServerConnection = linkedServerConnection.ToString();
            _DBAnnouncementConnection = announcementConnection;
            _DBAnnouncementSecondaryConnection = announcementSecondaryConnection;
            string[] enableBrands = ConfigurationManager.AppSettings["BlobStorageEnableBrandConfig"].Split(',');
            isTargetedBrands = enableBrands.Any(i => i.Equals(_BuCode, StringComparison.OrdinalIgnoreCase));
            _memberProfileAPI = new MemberProfileAPI(ConfigurationManager.AppSettings["MemberProfileAPI"]);
        }

        internal PMHydraCreationResponse CreatePersonalMessageHydra(PMHydraCreationRequest request)
        {
            PMHydraCreationResponse response = new PMHydraCreationResponse();

            try
            {
                _logger.Trace(string.Format("Personal Message Hydra Repository | Function Name: CreatePersonalMessageHydra"));
                response = PersonalMessageCreation(request, MemberCodeDataTableBuilder(request.memberCodes, "MemberCode"), MessageContentLangDataTableBuilder(request.MessageContentLang));
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | CreatePersonalMessageHydra Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }

            return response;
        }

        internal PMHydraUpdateResponse UpdatePersonalMessageHydra(PMHydraUpdateRequest request)
        {
            PMHydraUpdateResponse response = new PMHydraUpdateResponse();
            try
            {
                _logger.Trace($"Personal Message Hydra Repository | Function Name: UpdatePersonalMessageHydra");
                response = PersonalMessageUpdate(request, MemberCodeDataTableBuilder(request.memberCodes, "MemberCode"), Helper.ToDataTable(request.MessageContentLang));
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Repository | UpdatePersonalMessageHydra Error: {ex} | Error message: {ex.Message}, Stack Trace {ex.StackTrace.ToString()} ");
                response = new PMHydraUpdateResponse { ErrorMessage = ex.Message, Result = false };
            }

            return response;
        }

        internal bool DeletePersonalMessageById(int messageId, string userName)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra Repository | Function Name: DeletePersonalMessageById"));
                using (var conn = new SqlConnection(_DBAnnouncementConnection))
                {
                    string query = @"sp_DeletePersonalMessageById_Hydra";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new { MessageID = messageId, UserName = userName });

                    param.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    conn.Execute(query, param, commandType: CommandType.StoredProcedure);
                    var success = Convert.ToBoolean(param.Get<int>("@SuccessStatus"));

                    return success;

                }

            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | DELETE Error: {0} | Error message: {1}, Stack Trace {2} [messageId : {3} ]", ex, ex.Message, ex.StackTrace.ToString(), messageId));
                throw ex;
            }
        }

        internal bool SoftDeletePersonalMessageById(int messageId, string userName)
        {
            try
            {
                _logger.Trace($"Personal Message Hydra Repository | Function Name: SoftDeletePersonalMessageById | MessageId : {messageId}");
                using (var conn = new SqlConnection(_DBAnnouncementConnection))
                {
                    string query = @"sp_SoftDeletePersonalMessageById";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new { MessageID = messageId, UserName = userName });

                    param.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    conn.Execute(query, param, commandType: CommandType.StoredProcedure);
                    var success = Convert.ToBoolean(param.Get<int>("@SuccessStatus"));

                    return success;
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Repository | SoftDeletePersonalMessageById | Error: {ex} | Error message: {ex.Message}, Stack Trace {ex.ToString()} [messageId : {messageId} ]");
                throw ex;
            }
        }
        internal PMHydraRetrievalResponse RetrievePersonalMessageById(int messageId)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra Repository | Function Name: RetrievePersonalMessageById"));

                using (var conn = new SqlConnection(_DBAnnouncementSecondaryConnection))
                {
                    string query = isTargetedBrands
                                   ? @"sp_RetrievePersonalMessageById_Hydra_V1"
                                   : @"sp_RetrievePersonalMessageById_Hydra";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new { @messageId = messageId });
                    var result = conn.QueryMultiple(query, param, commandType: CommandType.StoredProcedure);

                    var tblPersonalMessageRes = result.Read<HydraMessageItem>().First();
                    var tblPersonalMessageLangRes = result.Read<HydraMessageContentLang>().ToList();
                    var tblCustomerList = result.Read<PMPredefinedMembersListById>().ToList();

                    return new PMHydraRetrievalResponse { MessageItem = tblPersonalMessageRes, MessageContentLang = tblPersonalMessageLangRes, MemberCodes = tblCustomerList };

                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | RetrievePersonalMessageById Error: {0} | Error message: {1}, Stack Trace {2} [messageId : {3} ]", ex, ex.Message, ex.StackTrace.ToString(), messageId));
                throw ex;
            }
        }

        internal PMHydraRetrievalListResponse RetrievePersonalMessageList(PMHydraListRequest item)
        {
            PMHydraRetrievalListResponse response = new PMHydraRetrievalListResponse();
            List<HydraMessageListItem> list = new List<HydraMessageListItem>();
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra Repository | Function Name: RetrievePersonalMessageList"));

                using (SqlConnection connection = new SqlConnection(_DBAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        command.CommandText = "dbo.sp_RetrievePersonalMessageList_Hydra";
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MessageID", SqlDbType.Int) { Value = item.MessageID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = item.MemberCode ?? string.Empty });
                        command.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar) { Value = item.Title ?? string.Empty });
                        command.Parameters.Add(new SqlParameter("@LanguageCode", SqlDbType.TinyInt) { Value = item.LanguageCode ?? 0 });
                        command.Parameters.Add(new SqlParameter("@DocTypeID", SqlDbType.Int) { Value = item.DocumentTypeID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MessageTypeID", SqlDbType.Int) { Value = item.MessageTypeID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MessageTypeOptionID", SqlDbType.Int) { Value = item.MessageTypeOptionID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@MessageStatusID", SqlDbType.Int) { Value = item.MessageStatusID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@DeliveryStateID", SqlDbType.Int) { Value = item.DeliveryStateID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@CreationChannelID", SqlDbType.Int) { Value = item.CreationChannelID ?? 0 });
                        command.Parameters.Add(new SqlParameter("@PageIndex", SqlDbType.Int) { Value = item.PageIndex });
                        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = item.PageSize });
                        command.Parameters.Add(new SqlParameter("@IsAsc", SqlDbType.Int) { Value = item.IsAscending });
                        if (item.UpdatedDateFrom != null)
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateFrom", item.UpdatedDateFrom?.ToString("yyyy-MM-dd HH:mm:ss")));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateFrom", SqlDbType.DateTime) { Value = DBNull.Value });
                        }
                        if (item.UpdatedDateTo != null)
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateTo", item.UpdatedDateTo?.ToString("yyyy-MM-dd HH:mm:ss")));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@UpdatedDateTo", SqlDbType.DateTime) { Value = DBNull.Value });
                        }

                        if (item.CreationDateFrom != null)
                        {
                            command.Parameters.Add(new SqlParameter("@CreationDateFrom", item.CreationDateFrom?.ToString("yyyy-MM-dd HH:mm:ss")));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@CreationDateFrom", SqlDbType.DateTime) { Value = DBNull.Value });
                        }
                        if (item.CreationDateTo != null)
                        {
                            command.Parameters.Add(new SqlParameter("@CreationDateTo", item.UpdatedDateTo?.ToString("yyyy-MM-dd HH:mm:ss")));
                        }
                        else
                        {
                            command.Parameters.Add(new SqlParameter("@CreationDateTo", SqlDbType.DateTime) { Value = DBNull.Value });
                        }



                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                HydraMessageListItem _item = new HydraMessageListItem
                                {
                                    No = StringHelper.GetInt(reader["No"]),
                                    MessageID = StringHelper.GetInt(reader["MessageID"]),
                                    ApplicableSite = StringHelper.GetString(reader["ApplicableSite"]),
                                    Title = WebUtility.UrlEncode(StringHelper.GetString(reader["Title"])),
                                    TotalReadCount = StringHelper.GetInt(reader["TotalReadCount"]),
                                    TotalOpenCount = StringHelper.GetInt(reader["TotalOpenCount"]),
                                    EN_US = StringHelper.GetString(HasColumn(reader, "1") ? reader["1"] : string.Empty),
                                    ZH_CN = StringHelper.GetString(HasColumn(reader, "2") ? reader["2"] : string.Empty),
                                    VI_VN = StringHelper.GetString(HasColumn(reader, "3") ? reader["3"] : string.Empty),
                                    TH_TH = StringHelper.GetString(HasColumn(reader, "4") ? reader["4"] : string.Empty),
                                    ID_ID = StringHelper.GetString(HasColumn(reader, "5") ? reader["5"] : string.Empty),
                                    MessageTypeName = StringHelper.GetString(reader["MessageTypeName"]),
                                    MessageTypeOptionName = StringHelper.GetString(reader["MessageTypeOptionName"]),
                                    SendToOption = StringHelper.GetNullableInt(reader["SendToOption"]),
                                    UpdatedDate = StringHelper.GetNullableDate(reader["ModifiedDate"]),
                                    UpdatedBy = StringHelper.GetString(reader["ModifiedBy"]),
                                    MessageStatusID = StringHelper.GetInt(reader["MessageStatusID"]),
                                    CreationChannelID = StringHelper.GetInt(reader["CreationChannelID"]),
                                    CreationChannelName = StringHelper.GetString(reader["CreationChannelName"]),
                                    TotalRecords = Convert.ToInt32(reader["TotalRecords"].ToString()),
                                    TotalSentRecords = StringHelper.GetInt(reader["TotalSentCount"]),
                                    SendOn = StringHelper.GetNullableDate(reader["SendDate"]),
                                    ExpireDate = StringHelper.GetNullableDate(reader["ExpireDate"])
                                };


                                list.Add(_item);

                            }
                        }
                        response.MessageItems = list;
                        if (list != null && list.Count > 0)
                            response.TotalRecords = list.FirstOrDefault().TotalRecords;
                        else
                            response.TotalRecords = 0;

                    }

                    /* Map for total Sent value for those Send to All and Active status */
                    List<HydraMessageListItem> messageItems = list.Where(x => x.SendToOption == (int)SendToOption.All &&
                                                               x.MessageStatusID == (int)MessageStatus.Active)
                                                               .ToList();

                    if (messageItems != null && messageItems.Count > 0)
                    {
                        var totalRecords = GetMembersTotalSentCount(MessageDetailsDataTableBuilder(messageItems));

                        foreach (var result in totalRecords)
                        {
                            var messageItem = list.FirstOrDefault(i => i.MessageID == result.MessageID);
                            messageItem.TotalSentRecords = result.English + result.Chinese + result.Thailand
                                                            + result.Vietnam + result.Indonesian;
                        }
                    }
                }
                return new PMHydraRetrievalListResponse { MessageItems = list, TotalRecords = (list.Count() > 0 && list != null ? list.FirstOrDefault().TotalRecords : 0) };


            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | RetrievePersonalMessageList Error: {0} | Error message: {1}, Stack Trace {2} ]", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }

        private List<MessageCountDetails> MessageDetailsDataTableBuilder(List<HydraMessageListItem> messageItemList)
        {
            List<MessageCountDetails> messages = new List<MessageCountDetails>();
            try
            {
                foreach (HydraMessageListItem messageItem in messageItemList)
                {
                    List<string> languageList = new List<string>();

                    if (!string.IsNullOrEmpty(messageItem.EN_US))
                        languageList.Add(Language.English.ToLower());
                    if (!string.IsNullOrEmpty(messageItem.ZH_CN))
                        languageList.Add(Language.Chinese.ToLower());
                    if (!string.IsNullOrEmpty(messageItem.TH_TH))
                        languageList.Add(Language.Thailand.ToLower());
                    if (!string.IsNullOrEmpty(messageItem.VI_VN))
                        languageList.Add(Language.Vietnam.ToLower());
                    if (!string.IsNullOrEmpty(messageItem.ID_ID))
                        languageList.Add(Language.Indonesian.ToLower());

                    if (messageItem.ExpireDate != null)
                        messageItem.ExpireDate = Convert.ToDateTime(messageItem.ExpireDate).ToLocalTime();

                    messages.Add(new MessageCountDetails
                    {
                        MessageId = (int)messageItem.MessageID,
                        LanguageList = languageList,
                        ExpiredDate = messageItem.ExpireDate
                    });
                }
                return messages;
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | MessageDetailsDataTableBuilder Error: {0} | Error message: {1}, Stack Trace {2} ]", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }

        public List<TotalMemberCount> GetMembersTotalSentCount(List<MessageCountDetails> messages)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra Repository | Function Name: GetMembersTotalSentCount"));


                List<TotalMemberCount> memberCounts = new List<TotalMemberCount>();

                foreach (MessageCountDetails messageItem in messages)
                {
                    var counts = _memberProfileAPI.GetMemberTotalCountBasedOnLanguage(messageItem.LanguageList, messageItem.ExpiredDate);

                    memberCounts.Add(new TotalMemberCount
                    {
                        MessageID = messageItem.MessageId,
                        English = (int)(counts.SingleOrDefault(x => x.Language.Equals(Language.English, StringComparison.OrdinalIgnoreCase))?.Count ?? 0),
                        Chinese = (int)(counts.SingleOrDefault(x => x.Language.Equals(Language.Chinese, StringComparison.OrdinalIgnoreCase))?.Count ?? 0),
                        Thailand = (int)(counts.SingleOrDefault(x => x.Language.Equals(Language.Thailand, StringComparison.OrdinalIgnoreCase))?.Count ?? 0),
                        Vietnam = (int)(counts.SingleOrDefault(x => x.Language.Equals(Language.Vietnam, StringComparison.OrdinalIgnoreCase))?.Count ?? 0),
                        Indonesian = (int)(counts.SingleOrDefault(x => x.Language.Equals(Language.Indonesian, StringComparison.OrdinalIgnoreCase))?.Count ?? 0),
                    });
                }
                return memberCounts;
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | GetMembersTotalSentCount Error: {0} | Error message: {1}, Stack Trace {2} ]", ex, ex.Message, ex.StackTrace.ToString()));
                throw ex;
            }
        }

        internal List<PMHydraHistoryResponse> GetAllPersonalMessageByMemberCode(string memberCode, string Language, string title, int type, DateTime? updatedFrom, DateTime? updatedTo)
        {
            try
            {
                _logger.Trace(String.Format("Personal Message Hydra Repository | Function Name: GetAllPersonalMessageByMemberCode"));

                using (SqlConnection connection = new SqlConnection(_DBAnnouncementSecondaryConnection))
                {
                    connection.Open();
                    var param = new DynamicParameters();
                    string query = @"sp_PersonalMessageGetAllPersonalMessageByMemberCode";
                    param.Add("@memberCode", memberCode, dbType: DbType.String);
                    param.Add("@languageCode", StringHelper.GetLangaugeID(Language), dbType: DbType.Int32);
                    param.Add("@title", title ?? "", dbType: DbType.String);
                    param.Add("@type", type, dbType: DbType.Int32);
                    param.Add("@updatedFrom", updatedFrom, dbType: DbType.DateTime);
                    param.Add("@updatedTo", updatedTo, dbType: DbType.DateTime);

                    var results = connection.Query(query, param, commandTimeout: 3600, commandType: CommandType.StoredProcedure).ToList();

                    var response = results.Select(result => new PMHydraHistoryResponse
                    {
                        MessageID = result.MessageID,
                        Title = string.IsNullOrEmpty(result.Title) ? result.AppTitle : result.Title,
                        MessageTypeOptionID = result.MessageTypeOptionID.ToString(),
                        ModifiedBy = result.ModifiedBy,
                        ModifiedDate = result.ModifiedDate
                    }).ToList();

                    return response;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | GetAllPersonalMessageByMemberCode Error: {0} | Error message: {1}, Stack Trace {2} [memberCode : {3} ]", ex, ex.Message, ex.StackTrace.ToString(), memberCode));
                throw ex;
            }
        }

        public static bool HasColumn(SqlDataReader Reader, string ColumnName)
        {
            foreach (DataRow row in Reader.GetSchemaTable().Rows)
            {
                if (row["ColumnName"].ToString().ToUpper() == ColumnName.ToUpper())
                    return true;
            }
            //Still here? Column not found.
            return false;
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


        #region Private methods

        private DataTable MemberCodeDataTableBuilder(List<string> memberCodes, string columnName)
        {
            var dt = new DataTable();
            dt.Columns.Add(columnName, typeof(string));
            foreach (var memberCode in memberCodes)
            {
                DataRow dr = dt.NewRow();
                dr[columnName] = memberCode;
                dt.Rows.Add(dr);
            }
            return dt;
        }

        private DataTable MessageContentLangDataTableBuilder(List<HydraMessageContentLang> contentLang)
        {
            var dt = new DataTable();
            dt.Columns.Add("Title", typeof(string));
            dt.Columns.Add("Content", typeof(string));
            dt.Columns.Add("LanguageCode", typeof(int));
            dt.Columns.Add("AppTitle", typeof(string));
            dt.Columns.Add("ApplyAppLinkURL", typeof(bool));
            dt.Columns.Add("AppLinkURL", typeof(string));
            dt.Columns.Add("AppContent", typeof(string));


            foreach (var content in contentLang)
            {
                DataRow dr = dt.NewRow();
                dr["Title"] = content.Title;
                dr["Content"] = content.Content;
                dr["LanguageCode"] = content.LanguageCode;
                dr["AppTitle"] = content.AppTitle;
                dr["ApplyAppLinkURL"] = content.ApplyAppLinkURL;
                dr["AppLinkURL"] = content.AppLinkURL;
                dr["AppContent"] = content.AppContent;
                dt.Rows.Add(dr);
            }
            return dt;
        }

        #endregion


        #region DB Transaction

        private PMHydraCreationResponse PersonalMessageCreation(PMHydraCreationRequest item, DataTable memberCodes, DataTable personalMessageContentLang)
        {
            try
            {
                _logger.Trace(string.Format("Personal Message Hydra Repository | Function Name: PersonalMessageCreation"));
                
                using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
                {
                    string storedProcedureQuery = isTargetedBrands 
                                                   ? "sp_PersonalMessageNewInsert_Hydra_V1"
                                                   : "sp_PersonalMessageNewInsert_Hydra";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        ApplicableSite = item.MessageItem.ApplicableSite,
                        LanguageCode = item.MessageItem.LanguageCode,
                        Title = item.MessageItem.Title,
                        IsShow = item.MessageItem.IsShow,
                        IsDeleted = item.MessageItem.IsDeleted,
                        DocTypeID = item.MessageItem.DocumentTypeId,
                        MessageType = item.MessageItem.MessageTypeID,
                        MessageTypeTransactionID = item.MessageItem.MessageTypeOptionID,
                        SendOnOption = item.MessageItem.SendOnOption,
                        SendDate = item.MessageItem.SendOn,
                        ExpireOnOption = item.MessageItem.ExpireOnOption,
                        ExpireDate = item.MessageItem.ExpireDate,
                        ExpireAfterDays = item.MessageItem.ExpireAfterDays,
                        SendToOption = item.MessageItem.SendToOption,
                        AppTitle = item.MessageItem.AppTitle,
                        ApplyAppLinkURL = item.MessageItem.ApplyAppLinkURL,
                        AppLinkURL = item.MessageItem.AppLinkURL,
                        CreateBy = item.MessageItem.CreateBy,
                        MemberCodeTable = memberCodes,
                        ContentLanguageOptionTable = personalMessageContentLang,
                        Headline = item.MessageItem.Headline,
                        PushNotification = item.MessageItem.PushNotification,
                        CreationChannelID = item.MessageItem.CreationChannelID,
                        SuccessStatus = 0

                    });

                    if (!isTargetedBrands)
                    {
                        param.Add("@Content", item.MessageItem.Content, DbType.String);
                        param.Add("@AppContent", item.MessageItem.AppContent, DbType.String);
                    }

                    param.Add("@MessageID", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    List<PMHydraMessageContentLang> messageContentLang = connection.Query<PMHydraMessageContentLang>(storedProcedureQuery, param, commandType: CommandType.StoredProcedure).ToList();

                    return new PMHydraCreationResponse
                    {
                        MessageId = param.Get<int>("@MessageID"),
                        PMHydraMessageContentLang = messageContentLang
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("Personal Message Hydra Repository | CreatePersonalMessageHydra Error: {0} | Error message: {1}, Stack Trace {2} ", ex, ex.Message, ex.ToString()));
                throw ex;
            }
        }

        private PMHydraUpdateResponse PersonalMessageUpdate(PMHydraUpdateRequest item, DataTable memberCodes, DataTable personalMessageContentLang)
        {
            try
            {
                _logger.Trace($"Personal Message Hydra Repository | Function Name: PersonalMessageUpdate");

                using (SqlConnection connection = new SqlConnection(_DBAnnouncementConnection))
                {
                    string storedProcedureQuery = isTargetedBrands 
                                                  ? "sp_PersonalMessageUpdate_Hydra_V1" 
                                                  : "sp_PersonalMessageUpdate_Hydra";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        MessageID = item.MessageItem.MessageID,
                        ApplicableSite = item.MessageItem.ApplicableSite,
                        LanguageCode = item.MessageItem.LanguageCode,
                        PushNotification = item.MessageItem.PushNotification,
                        Headline = item.MessageItem.Headline,
                        Title = item.MessageItem.Title,
                        IsShow = item.MessageItem.IsShow,
                        IsDeleted = item.MessageItem.IsDeleted,
                        DocTypeID = item.MessageItem.DocumentTypeId,
                        MessageTypeID = item.MessageItem.MessageTypeID,
                        MessageTypeOptionID = item.MessageItem.MessageTypeOptionID,
                        SendOnOption = item.MessageItem.SendOnOption,
                        SendDate = item.MessageItem.SendOn,
                        ExpireOnOption = item.MessageItem.ExpireOnOption,
                        ExpiredOn = item.MessageItem.ExpireDate,
                        ExpireAfterDays = item.MessageItem.ExpireAfterDays,
                        SendToOption = item.MessageItem.SendToOption,
                        AppTitle = item.MessageItem.AppTitle,
                        ApplyAppLinkURL = item.MessageItem.ApplyAppLinkURL,
                        AppLinkURL = item.MessageItem.AppLinkURL,
                        ModifiedBy = item.MessageItem.UpdatedBy,
                        MemberCodeList = memberCodes,
                        PersonalMessageLangList = personalMessageContentLang,
                        EditMessageJobFlag = item.EditMessageJobFlag,
                        SuccessStatus = 0
                    });

                    if (!isTargetedBrands)
                    {
                        param.Add("@Content", item.MessageItem.Content, DbType.String);
                        param.Add("@AppContent", item.MessageItem.AppContent, DbType.String);
                    }

                    param.Add("@SuccessStatus", dbType: DbType.Int32, direction: ParameterDirection.Output);
                    List<PMHydraMessageContentLang> messageContentLang = connection.Query<PMHydraMessageContentLang>(storedProcedureQuery, param, commandType: CommandType.StoredProcedure).ToList();

                    return new PMHydraUpdateResponse
                    {
                        Result = Convert.ToBoolean(param.Get<int>("@SuccessStatus")),
                        PMHydraMessageContentLang = messageContentLang
                    };
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Personal Message Hydra Repository | UpdatePersonalMessageHydra Error: {ex} | Error message: {ex.Message}, Stack Trace {ex.ToString()} ");
                throw ex;
            }
        }


        #endregion
    }
}