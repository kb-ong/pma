using Micro.Rest.Api.Hydra.Interfaces;
using Micro.Rest.Api.Hydra.Models.MaintenancePlatformModels;
using Micro.Rest.Api.Hydra.Repositories;
using Micro.Rest.Api.Hydra.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Micro.Rest.Api.Hydra.Services
{
    public class MaintenancePlatformService : IMaintenancePlatformService
    {
        private readonly string _BUCode, _HydraBOConnection;
        internal IMaintenancePlatformRepository _IRepo;
        private Nettium.Bonus.IBonusAccountProvider _provider;

        public MaintenancePlatformService(string buCode)
        {
            _BUCode = buCode;
            _HydraBOConnection = DBConnection.HydraBackOffice_DBConnString(_BUCode);
        }
        public List<MaintenancePlatformSetting> GetMaintenancePlatformSetting()
        {
            _IRepo = _IRepo ?? new MaintenancePlatformRepository(_HydraBOConnection);
            return _IRepo.GetMaintenancePlatformSetting();
        }

    }
}