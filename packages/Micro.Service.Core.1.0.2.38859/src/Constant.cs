using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Service.Core
{
    public static class Constant
    {
        public const string RD = "_RD";
        public const string WD = "_WR";

        //Database Name
        public const string Affiliate_DBConn = "AffiliatePOC";
        public const string BackOffice_DBConn = "BackOfficeDB";
        public const string BusinessUnit_DB = "BusinessUnitDB";
        public const string Compliance_DBConn = "ComplianceDB_";
        public const string CaseLog_DBConn_RD = "CaseLogDB_RD";
        public const string CaseLog_DBConn_WR = "CaseLogDB_WR";
        public const string DB_COMMUNICATION = "CommunicationDB_";
        public const string MEMBER_RD = "MemberDB_RD_";
        public const string MEMBER_WR = "MemberDB_WR_";
        public const string MemberQueries_DBConn_RD = "MemberQueriesDB_RD";
        public const string MemberQueries_DBConn_WR = "MemberQueriesDB_WR";
        public const string Member_Hydra_DBConn = "MemberHydraDB_";
        public const string Payment_DBConn = "PaymentDB_";
        public const string Security_DBConn = "SecurityDB";
        public const string Transaction_DBConn = "TransactionDB_";
        public const string Verification_Hydra_DBConn = "VerificationHydraDB_";
        public const string URP_DBConn = "URPDB";
        public const string Campaign_DBConn = "CampaignDB";
        public const string Promotion_DBConn = "PromotionDB";
        public const string CampaignPromotion_DBConn = "CampaignPromotionDB_";
        public const string Nettium_Cube_OLAP = "Nettium_Cube_OLAP";
        public const string Content_DBConn = "ContentDB_";
        public const string Integration_DBConn = "Integration";

        public const string AffiliateConnStringName = "AFF_";

        // TODO: Temporary calling in MQM
        public const string HydraBO_DBConn = "HydraBO_";
		public const string HydraVIP_DBConn = "HydraVIP_";
		public const string HydraPayment_DBConn = "HydraPayment_";
		public const string HydraReporting_DBConn = "HydraReporting_";
		public const string AffiliateDB_DBConn = "AffiliateDB_";

        //Network Drive File Directory
        public static readonly string NETWORK_DRIVE_FILE_DIRECTORY = ConfigurationManager.AppSettings["NetworkDriveFileDirectory"];

        //Communication
        public static readonly string COMMUNICATION_MAX_PARALLEL = ConfigurationManager.AppSettings["COMMUNICATION_MAX_PARALLEL"];
        public static readonly string THREEC_COMMUNICATION_URL = ConfigurationManager.AppSettings["THREEC_COMMUNICATION_URL"];

        //Environment
        public static readonly string IS_DEVELOPMENT = ConfigurationManager.AppSettings["IS_DEVELOPMENT"];
    }
}
