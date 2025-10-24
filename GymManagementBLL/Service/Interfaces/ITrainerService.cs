using GymManagementBLL.ViewModels.TrainerViewModels;

namespace GymManagementBLL.Service.Interfaces
{
	public interface ITrainerService
	{
		IEnumerable<TrainerViewModel> GetAllTrainers();
		bool CreateTrainer(CreateTrainerViewModel createdTrainer);
		TrainerViewModel? GetTrainerDetails(int trainerId);
		TrainerToUpdateViewModel? GetTrainerToUpdate(int trainerId);
		bool UpdateTrainerDetails( int trainerId ,TrainerToUpdateViewModel updatedTrainer);
		bool RemoveTrainer(int trainerId);
	}
}
