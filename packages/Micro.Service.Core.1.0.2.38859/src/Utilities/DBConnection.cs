using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Micro.Service.Core.Utilities
{
    public class DBConnection
    {
        /// <summary>
        /// This method can access both the Affiliate POC DB based on the parameter passed in
        /// </summary>
        /// <param name="BuCode">The code of business unit.</param>
        /// <returns></returns>
        public static string AffiliateDBConnString(string buCode)
        {
            if (String.IsNullOrWhiteSpace(buCode)) throw new ArgumentNullException(nameof(buCode));

            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[Constant.AffiliateConnStringName + buCode];
            if (settings == null) throw new ArgumentException("Unknown business unit code.", nameof(buCode));

            return settings.ConnectionString;
        }

        public static string BackOffice_DBConnString()
        {
            return ConfigurationManager.ConnectionStrings[Constant.BackOffice_DBConn].ConnectionString;
        }

        public static string BusinessUnit_DBConnString()
        {
            return ConfigurationManager.ConnectionStrings[Constant.BusinessUnit_DB].ConnectionString;
        }

        public static string CallLog_DBConnString(DBAccess access)
        {
            return ConfigurationManager.ConnectionStrings[access == DBAccess.Read ? Constant.CaseLog_DBConn_RD : Constant.CaseLog_DBConn_WR].ConnectionString;
        }

        public static string Communication_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.DB_COMMUNICATION + buCode].ConnectionString;
        }

        public static string Compliance_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.Compliance_DBConn + buCode].ConnectionString;
        }

        public static string MemberQueries_DBConnString(DBAccess ReadWrite)
        {
            if (ReadWrite == DBAccess.Read)
                return ConfigurationManager.ConnectionStrings[Constant.MemberQueries_DBConn_RD].ConnectionString;
            else
                return ConfigurationManager.ConnectionStrings[Constant.MemberQueries_DBConn_WR].ConnectionString;
        }

        public static string Member_DBConnString(string buCode, DBAccess dbAccess)
        {
            if (dbAccess == DBAccess.Read)
                return ConfigurationManager.ConnectionStrings[Constant.MEMBER_RD + buCode].ConnectionString;
            else
                return ConfigurationManager.ConnectionStrings[Constant.MEMBER_WR + buCode].ConnectionString;
        }

        public static string Member_Hydra_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.Member_Hydra_DBConn + buCode].ConnectionString;
        }

        public static string Payment_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.Payment_DBConn + buCode].ConnectionString;
        }

        public static string Security_DBConnString()
        {
            return ConfigurationManager.ConnectionStrings[Constant.Security_DBConn].ConnectionString;
        }

        public static string Transaction_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.Transaction_DBConn + buCode].ConnectionString;
        }

        public static string URP_DBConnString()
        {
            return ConfigurationManager.ConnectionStrings[Constant.URP_DBConn].ConnectionString;
        }

        public static string Verification_Hydra_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.Verification_Hydra_DBConn + buCode].ConnectionString;
        }

        public static string DataWareHouseOLAPConnString()
        {
            return ConfigurationManager.ConnectionStrings[Constant.Nettium_Cube_OLAP].ConnectionString;
        }

        // TODO: Temporary calling Hydra db
        public static string HydraBackOffice_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.HydraBO_DBConn + buCode].ConnectionString;
        }
		public static string AffiliateDB_DBConnString(string buCode)
		{
			return ConfigurationManager.ConnectionStrings[Constant.AffiliateDB_DBConn + buCode].ConnectionString;
		}

        public static string HydraVIP_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.HydraVIP_DBConn + buCode].ConnectionString;
        }

        public static string HydraPayment_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.HydraPayment_DBConn + buCode].ConnectionString;
        }

        public static string HydraReporting_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.HydraReporting_DBConn + buCode].ConnectionString;
        }

        public static string Campaign_DBConnString()
        {
            return ConfigurationManager.ConnectionStrings[Constant.Campaign_DBConn].ConnectionString;
        }

        public static string Promotion_DBConnString()
        {
            return ConfigurationManager.ConnectionStrings[Constant.Promotion_DBConn].ConnectionString;
        }

        public static string CampaignPromotion_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.CampaignPromotion_DBConn + buCode].ConnectionString;
        }

        public static string Content_DBConnString(string buCode)
        {
            return ConfigurationManager.ConnectionStrings[Constant.Content_DBConn + buCode].ConnectionString;
        }

        public static string Integration_DBConnString()
        {
            return ConfigurationManager.ConnectionStrings[Constant.Integration_DBConn].ConnectionString;
        }

    }
}
