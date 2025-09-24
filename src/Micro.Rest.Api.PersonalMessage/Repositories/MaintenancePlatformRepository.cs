using Dapper;
using Micro.Rest.Api.Hydra.Interfaces;
using Micro.Rest.Api.Hydra.Models.MaintenancePlatformModels;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.Hydra.Repositories
{
    public class MaintenancePlatformRepository: IMaintenancePlatformRepository
    {
        private string _connString, query;
        public MaintenancePlatformRepository(string connectionString)
        {
            _connString = connectionString;
            query = string.Empty;
        }

        public List<MaintenancePlatformSetting> GetMaintenancePlatformSetting()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connString))
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        query = @"SELECT [ID]
                                  ,[Platform]
                                  ,[Maintenance]
                                  ,[DatetimeFrom]
                                  ,[DatetimeTo]
                                  ,[Remark]
                                  ,[UpdatedDate]
                                  ,[UpdatedBy]
                                FROM [BackOfficeDB].[dbo].[MaintenancePlatformSetting] WITH (NOLOCK)";
                        return conn.Query<MaintenancePlatformSetting>(query).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Unknown token key");
            }

        }
    }
   
}