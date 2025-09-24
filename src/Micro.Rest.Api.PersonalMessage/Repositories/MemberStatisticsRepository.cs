using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Micro.Rest.Api.PersonalMessage.Helpers;
using Micro.Rest.Api.PersonalMessage.Models;
using Micro.Rest.Api.PersonalMessage.Models.PersonalMessage.Transaction;
using NLog;

namespace Micro.Rest.Api.PersonalMessage.Repositories
{
    public class MemberStatisticsRepository
    {
        private readonly string _DBAnnouncementConnection;
        private readonly string _DBAnnouncementSecondaryConnection;
        private readonly string _DBNotificationConnection;
        private readonly string _DBNotificationConnectionSecondary;
        private readonly string _DBLinkedServerConnection;
        private readonly string _BuCode;
        private static Logger _logger = LogManager.GetLogger("PersonalMessageLog");

        public MemberStatisticsRepository(string buCode, string linkedServerConnection, string announcementConnection, string announcementSecondaryConnection, string notificationConnection, string notificationSecondaryConnection)
        {
            _BuCode = buCode;
            _DBLinkedServerConnection = linkedServerConnection.ToString();
            _DBAnnouncementConnection = announcementConnection;
            _DBAnnouncementSecondaryConnection = announcementSecondaryConnection;
            _DBNotificationConnection = notificationConnection;
            _DBNotificationConnectionSecondary = notificationSecondaryConnection;

        }
        /// <summary>
        /// Get unread transaction counts by member
        /// </summary>
        /// 
        public int GetTransactionCountByMember(string memberCode)
        {
            try
            {
                using (var conn = new SqlConnection(_DBNotificationConnectionSecondary))
                {
                    var sql = @"sp_GetMemberTransactionCounts";
                    var param = new DynamicParameters();
                    param.Add("@MemberCode", memberCode, dbType: DbType.String, size: 50);
                    return conn.ExecuteScalar<int>(sql, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {

                _logger.Error(string.Format("MemberStatisticR - TransactionCount - Error : {0}", ex));
                return 0;
            }
        }

        /// <summary>
        /// Get Transaction Count By Member
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Transaction Count By Member</returns>
        public async Task<int> GetTransactionCountByMemberAsync(string membercode)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_DBNotificationConnection))
                {
                    string sql = @"sp_GetMemberTransactionCounts";
                    await conn.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.Add("@MemberCode", membercode, dbType: DbType.String, size: 50);
                    return await conn.ExecuteScalarAsync<int>(sql, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"{nameof(GetTransactionCountByMemberAsync)} - Error : {ex}");
                throw ex;
            }
        }

        /// <summary>
        /// Get Member Transaction Count By OptionType 
        /// </summary>
        /// <param name="membercode">Membercode</param>
        /// <returns>Transaction Count By Member</returns>
        public async Task<PersonalMessageTransactionCount> GetTransactionCountByMemberAndOptionTypeAsync(string membercode)
        {
            PersonalMessageTransactionCount response = new PersonalMessageTransactionCount();
            List<PersonalMessageTransactionCountByOptionType> _list = new List<PersonalMessageTransactionCountByOptionType>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_DBNotificationConnectionSecondary))
                {
                    string sql = @"sp_GetMemberOptionTypeCounts";
                    await conn.OpenAsync();

                    using (SqlCommand command = conn.CreateCommand())
                    {
                        command.CommandText = sql;
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.Clear();
                        command.Parameters.Add(new SqlParameter("@MemberCode", SqlDbType.VarChar) { Value = membercode });
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                _list.Add(new PersonalMessageTransactionCountByOptionType
                                {
                                    OptionID = StringHelper.GetInt(reader["OptionID"]),
                                    Name = StringHelper.GetString(reader["Name"]),
                                    Count = StringHelper.GetInt(reader["Count"])
                                });

                            }
                        }
                        response.Data = _list;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"{nameof(GetTransactionCountByMemberAndOptionTypeAsync)} - Error : {ex}");
                throw ex;
            }

                return response;
        }


        /// <summary>
        /// Get unread personal message / announcements counts by member
        /// </summary>
        /// 
        public int GetUnreadMessageCountByMessageType(int TransactionType, string memberCode, string culture, string platform)
        {
            try
            {
                var newUnReadCount = 0;
                if (!string.IsNullOrEmpty(memberCode) && TransactionType > 0 && !string.IsNullOrEmpty(culture))
                {
                    UnreadItems unreadIds = new UnreadItems();
                    if (TransactionType != 1)
                    {
                        unreadIds = GetUnreadMessageId(TransactionType, culture, memberCode);
                    }

                    string platformID = null;
                    if (TransactionType == 1)
                    {
                        platformID = GetApplicableSiteID(platform);
                    }
                    else
                    {
                        platformID = GetPMApplicateSiteID(platform);
                    }

                    int languageID = 0;
                    if (languageID == 0)
                    {
                        languageID = GetLanguageID(culture);
                    }
                    using (var conn = new SqlConnection(_DBAnnouncementConnection))
                    {
                        var sql = @"sp_GetUnreadMessageCountByMessageType";
                        var param = new DynamicParameters();
                        param.AddDynamicParams(new
                        {
                            TransactionType = TransactionType,
                            MemberCode = memberCode,
                            Culture = languageID,
                            ApplicationSite = platformID
                        });

                        return newUnReadCount = unreadIds.OldMessageCount + conn.ExecuteScalar<int>(sql, param, commandType: CommandType.StoredProcedure);
                    }
                }
                else
                {
                    return 0;
                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("MemberStatisticR - UnreadCount - Error : {0}", ex));
                return 0;
            }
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
            try
            {
                using (SqlConnection conn = new SqlConnection(_DBAnnouncementConnection))
                {
                    string sql = @"sp_GetUnreadMessageCountByMessageType";
                    await conn.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        TransactionType = transactionType,
                        MemberCode = membercode,
                        Culture = languageID,
                        ApplicationSite = platformID
                    });

                    return await conn.ExecuteScalarAsync<int>(sql, param, commandType: CommandType.StoredProcedure);
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"{nameof(GetUnreadMessageCountByMessageTypeAsync)} - Error : {ex}");
                throw ex;
            }
        }

        /// <summary>
        /// Get Unread Message Id
        /// </summary>
        /// <param name="transactionType">TransactionType</param>
        /// <param name="membercode">Membercode</param>
        /// <returns>Unread Message Id</returns>
        public async Task<UnreadItems> GetUnreadMessageIdAsync(int transactionType, string membercode)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_DBNotificationConnection))
                {
                    string sql = @"sp_GetMemberStatisticUnreadCounts";
                    await conn.OpenAsync();
                    DynamicParameters param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        TransactionType = transactionType,
                        MemberCode = membercode
                    });
                    param.Add("OldMessageCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    IEnumerable<int> ids = await conn.QueryAsync<int>(sql, param, commandType: CommandType.StoredProcedure);
                    int oldMessageCount = param.Get<int>("@OldMessageCount");
                    return new UnreadItems { MessageId = ids.ToList(), OldMessageCount = oldMessageCount };
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"{nameof(GetUnreadMessageIdAsync)} - Error : {ex}");
                throw ex;
            }
        }

        #region Private methods
        /// <summary>
        /// Get language ID of given culture
        /// </summary>
        /// 
        public int GetLanguageID(string culture)
        {
            string sql = "SELECT ID FROM LANGUAGE WHERE LanguageCode = @culture";
            int result = 0;
            using (SqlConnection connection = new SqlConnection(_DBLinkedServerConnection))
            {
                connection.Open();
                var dynamicParameter = new DynamicParameters();
                dynamicParameter.Add("@culture", culture);
                result = connection.Query<int>(sql, dynamicParameter).FirstOrDefault();
            }
            return result;
        }
        /// <summary>
        /// Get Applicable Site ID of given platform
        /// </summary>
        /// 
        public string GetApplicableSiteID(string platform)
        {
            string applicationSite = null;
            if (!string.IsNullOrEmpty(platform))
            {
                switch (platform.Trim().ToLower())
                {
                    case "desktop":
                        applicationSite = "1";
                        break;
                    case "android":
                    case "ios":
                    case "mobile":
                        applicationSite = "2";
                        break;
                    case "skynet":
                        applicationSite = "3";
                        break;
                }
            }
            return applicationSite;
        }
        /// <summary>
        /// Get Applicable Site ID of given platform
        /// </summary>
        /// 
        private string GetPMApplicateSiteID(string platform)
        {
            string applicateSite = null;
            if (!string.IsNullOrEmpty(platform))
            {
                switch (platform.Trim().ToLower())
                {
                    case "desktop":
                        applicateSite = "1";
                        break;
                    case "mobile":
                    case "android":
                    case "ios":
                        applicateSite = "2";
                        break;
                    case "skynet":
                        applicateSite = "3";
                        break;
                }
            }
            return applicateSite;
        }
        /// <summary>
        /// Data table creation from List<int></int>
        /// </summary>
        /// 
        private DataTable UserDefineTables(List<int> Ids, string columnName)
        {
            var dt = new DataTable();
            dt.Columns.Add(columnName, typeof(string));
            foreach (var id in Ids)
            {
                DataRow dr = dt.NewRow();
                dr[columnName] = id;
                dt.Rows.Add(dr);
            }
            return dt;
        }
        /// <summary>
        /// Get unread message ids
        /// </summary>
        /// 
        private UnreadItems GetUnreadMessageId(int transactionType, string culture, string memberCode)
        {
            try
            {
                using (var conn = new SqlConnection(_DBNotificationConnectionSecondary))
                {
                    var sql = @"sp_GetMemberStatisticUnreadCounts_V1";
                    var param = new DynamicParameters();
                    param.AddDynamicParams(new
                    {
                        TransactionType = transactionType,
                        Culture = culture
                    });
                    if (_BuCode.Equals(Constant.Brand.Betway, StringComparison.OrdinalIgnoreCase))
                        param.Add("MemberCode", memberCode, dbType: DbType.String);
                    param.Add("OldMessageCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

                    var ids = conn.Query<int>(sql, param, commandType: CommandType.StoredProcedure).ToList();
                    var oldMessageCount = param.Get<int>("@OldMessageCount");
                    return new UnreadItems { OldMessageCount = oldMessageCount };
                }
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("MemberStatisticR - UnreadCount - Error : {0}", ex));
                return new UnreadItems();
            }
        }

        #endregion
    }
}