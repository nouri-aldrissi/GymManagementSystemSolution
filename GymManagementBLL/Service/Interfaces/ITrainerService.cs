 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementBLL.ViewModels.TrainerViewModel;

namespace GymManagementBLL.Service.Interfaces
{
    internal interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAllTrainers();
        bool CreateTrainer(CreateTrainerViewModel createTrainer);

        bool UpdateTrainerDetails(int trainerId, TrainerToUpdateViewModel trainerToUpdate);
        TrainerToUpdateViewModel? GetTrainerToUpdate(int trainerId);
        bool RemoveTrainer(int trainerId);
        TrainerViewModel? GetTrainerDetails(int trainerId);
          
     


    }
}
