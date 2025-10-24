using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementBLL.ViewModels.SessionViewModel;
using GymManagementBLL.ViewModels.SessionViewModels;

namespace GymManagementBLL.Service.Interfaces
{
    public interface ISessionService
    {
        IEnumerable<SessionViewModel> GetAllSessions();
        
        SessionViewModel? GetSessionById(int sessionId);
        bool CreateSession(CreateSessionViewModel ceateSession);
        UpdateSessionViewModel? GetSessionForUpdate(int sessionId);
        bool UpdateSession(UpdateSessionViewModel updateSession , int sessionId);
        bool RemoveSession(int sessionId);

        IEnumerable<TrainerSelectViewModel> GetAllTrainersForDropDown();
        IEnumerable<CategorySelectViewModel> GetAllCategoryForDropDown();
    }
}
