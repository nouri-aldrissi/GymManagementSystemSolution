using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.TrainerViewModel;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Service.Classes
{
    internal class TrainerService : ITrainerService
    {
        public readonly IUnitOfWork _UnitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }
        public bool CreateTrainer(CreateTrainerViewModel createTrainer)
        {
            if (IsEmailExists(createTrainer.Email) || IsPhoneExists(createTrainer.Phone)) return false;

            var trainer = new Trainer()
            {
                Name = createTrainer.Name,
                Email = createTrainer.Email,
                Phone = createTrainer.Phone,
                Specialties = createTrainer.Specialties,
                DateOfBirth = createTrainer.DateOfBirth,
                CreatedAt = DateTime.Now,
                Address = new Address
                {
                    BuidingNumber = createTrainer.BuildingNumber,
                    State = createTrainer.Street,
                    City = createTrainer.City
                },
            };
            _UnitOfWork.GetRepository<Trainer>().Add(trainer);
            return _UnitOfWork.SaveChanges() > 0;

        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
          var trainers = _UnitOfWork.GetRepository<Trainer>().GetAll();
            if (trainers == null || !trainers.Any()) return [];
            var trainerViewModels = trainers.Select(trainer => new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                Specialties = trainer.Specialties.ToString(),
            }).ToList();

            return trainerViewModels;



        }

        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {
            var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer == null) return null;
            var trainerViewModel = new TrainerViewModel
            {
                Id = trainer.Id,
                Name = trainer.Name,
                Email = trainer.Email,
                Phone = trainer.Phone,
                DateOfBirth = trainer.DateOfBirth,
                Address = $"{trainer.Address.BuidingNumber}, {trainer.Address.City}, {trainer.Address.State}"
            };

            return trainerViewModel;
        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int trainerId)
        {
           var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer == null) return null;
            var trainerToUpdate = new TrainerToUpdateViewModel
            {
                Email = trainer.Email,
                Phone = trainer.Phone,
                BuildingNumber = trainer.Address.BuidingNumber,
                Street = trainer.Address.State,
                City = trainer.Address.City,
                Specialties = trainer.Specialties
            };
            return trainerToUpdate;
        }

        public bool RemoveTrainer(int trainerId)
        {
            try
            {
                var trainerRepo = _UnitOfWork.GetRepository<Trainer>();
                var trainer = trainerRepo.GetById(trainerId);
                if (trainer == null) return false;
                var HasTrainingSessions = _UnitOfWork.GetRepository<Session>().GetAll(ts => ts.TrainerId == trainerId).Any();
                if (HasTrainingSessions) return false;
                trainerRepo.Delete(trainer);
                return _UnitOfWork.SaveChanges() > 0;

            }
            catch 
            { 
                return false;
            }

        }

        public bool UpdateTrainerDetails(int trainerId, TrainerToUpdateViewModel trainerToUpdate)
        {
            try
            {
                if (IsEmailExists(trainerToUpdate.Email) || IsPhoneExists(trainerToUpdate.Phone)) return false;
                var trainerRepo = _UnitOfWork.GetRepository<Trainer>();
                var trainer = trainerRepo.GetById(trainerId);

                if (trainer == null) return false;

                trainer.Email = trainerToUpdate.Email;
                trainer.Phone = trainerToUpdate.Phone;
                trainer.Address.BuidingNumber = trainerToUpdate.BuildingNumber;
                trainer.Address.State = trainerToUpdate.Street;
                trainer.Address.City = trainerToUpdate.City;
                trainer.Specialties = trainerToUpdate.Specialties;
                trainer.CreatedAt = DateTime.Now;
                trainerRepo.Update(trainer);
                return _UnitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

        }

        #region Helper Methods
        private bool IsEmailExists(string email)
        {
            return _UnitOfWork.GetRepository<Trainer>().GetAll(X => X.Email == email).Any();

        }
        private bool IsPhoneExists(string phone)
        {
            return _UnitOfWork.GetRepository<Trainer>().GetAll(X => X.Phone == phone).Any();
        }
        #endregion
    }
}
