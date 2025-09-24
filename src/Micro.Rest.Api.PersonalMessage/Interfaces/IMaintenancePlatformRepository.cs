using Micro.Rest.Api.Hydra.Models.MaintenancePlatformModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Micro.Rest.Api.Hydra.Interfaces
{
    public interface IMaintenancePlatformRepository
    {
        List<MaintenancePlatformSetting> GetMaintenancePlatformSetting();
    }
}
