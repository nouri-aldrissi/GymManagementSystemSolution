using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using AutoMapper.Execution;
using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementBLL.ViewModels.TrainerViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using static System.Collections.Specialized.BitVector32;

namespace GymManagementBLL.Service.Classes
{
    public class TrainerService : ITrainerService
    {
        public readonly IUnitOfWork _UnitOfWork;
        private readonly IMapper _mapper;

        public TrainerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _UnitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public bool CreateTrainer(CreateTrainerViewModel createTrainer)
        {

            try
            {
                if (IsEmailExists(createTrainer.Email) || IsPhoneExists(createTrainer.Phone)) return false;

                

                var MappedTrainer = _mapper.Map<Trainer>(createTrainer);
                MappedTrainer.CreatedAt = DateTime.Now;
                _UnitOfWork.GetRepository<Trainer>().Add(MappedTrainer);
                return _UnitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

        }

        public IEnumerable<TrainerViewModel> GetAllTrainers()
        {
            var trainers = _UnitOfWork.GetRepository<Trainer>().GetAll();
            if (trainers == null || !trainers.Any()) return [];

            

            var mappedTrainers = _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(trainers);

            return mappedTrainers;


        }

        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {
            var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer == null) return null;
           
            var mappedTrainer = _mapper.Map<Trainer, TrainerViewModel>(trainer);
            return mappedTrainer;

        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int trainerId)
        {
            try
            {
                var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
                if (trainer == null) return null;

                return  _mapper.Map<TrainerToUpdateViewModel>(trainer);
            }
            catch
            {
                return null;
            }
           
        }
        public bool UpdateTrainerDetails(int trainerId, TrainerToUpdateViewModel updatedTrainer)
        {

            try
            {
            
                var EmailExit = _UnitOfWork.GetRepository<Trainer>()
                   .GetAll(X => X.Email == updatedTrainer.Email && X.Id != trainerId).Any();

                var PhoneExit = _UnitOfWork.GetRepository<Trainer>()
                    .GetAll(X => X.Phone == updatedTrainer.Phone && X.Id != trainerId).Any();

                if (EmailExit || PhoneExit) return false;

                var trainerRepo = _UnitOfWork.GetRepository<Trainer>();
                var trainer = trainerRepo.GetById(trainerId);
                if (trainer == null) return false;
              
                _mapper.Map(trainer, updatedTrainer);
                trainer!.UpdatedAt = DateTime.Now;
                trainerRepo.Update(trainer);
                return _UnitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }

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