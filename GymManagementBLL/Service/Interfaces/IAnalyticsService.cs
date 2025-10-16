using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementBLL.ViewModels.AnalyticsViewModel;

namespace GymManagementBLL.Service.Interfaces
{
    public interface IAnalyticsService
    {
        AnalyticsViewModel GetAnalyticsViewModelDetails();
    }
}
