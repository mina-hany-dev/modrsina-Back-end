using Modrsina.Application.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modrsina.Application.Interface.DashboardInterfaces
{
    public interface ITeacherDashboardService
    {
        Task<DashboardTeacherdto> GetDashboardTeacherData();
        Task<WalletDataDto> GetWalletData();
    }
}
