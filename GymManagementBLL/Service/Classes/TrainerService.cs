using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementBLL.ViewModels.TrainerViewModel;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Classes;
using GymManagementDAL.Repositories.Interfaces;
using static System.Collections.Specialized.BitVector32;

namespace GymManagementBLL.Service.Classes
{
    internal class TrainerService : ITrainerService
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

                //var trainer = new Trainer()
                //{
                //    Name = createTrainer.Name,
                //    Email = createTrainer.Email,
                //    Phone = createTrainer.Phone,
                //    Specialties = createTrainer.Specialties,
                //    DateOfBirth = createTrainer.DateOfBirth,
                //    CreatedAt = DateTime.Now,
                //    Address = new Address
                //    {
                //        BuidingNumber = createTrainer.BuildingNumber,
                //        State = createTrainer.Street,
                //        City = createTrainer.City
                //    },
                //};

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

            //return trainers.Select(trainer => new TrainerViewModel()
            //{
            //    Id = trainer.Id,
            //    Name = trainer.Name,
            //    Email = trainer.Email,
            //    Phone = trainer.Phone,
            //    Specialties = trainer.Specialties.ToString(),
            //});

            var mappedTrainers = _mapper.Map<IEnumerable<Trainer>,IEnumerable<TrainerViewModel>>(trainers);

            return mappedTrainers;


        }
     
        public TrainerViewModel? GetTrainerDetails(int trainerId)
        {
            var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer == null) return null;
            //return new TrainerViewModel()
            //{
            //    Id = trainer.Id,
            //    Name = trainer.Name,
            //    Email = trainer.Email,
            //    Phone = trainer.Phone,
            //    DateOfBirth = trainer.DateOfBirth.ToShortDateString(),
            //    Address = $"{trainer.Address.BuidingNumber}, {trainer.Address.City}, {trainer.Address.Street}"
            //};

            var mappedTrainer = _mapper.Map<Trainer,TrainerViewModel>(trainer);
            return mappedTrainer;

        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int trainerId)
        {
           var trainer = _UnitOfWork.GetRepository<Trainer>().GetById(trainerId);
            if (trainer == null) return null;
            //return new TrainerToUpdateViewModel()
            //{
            //    Name = trainer.Name,
            //    Email = trainer.Email,
            //    Phone = trainer.Phone,
            //    BuildingNumber = trainer.Address.BuidingNumber,
            //    Street = trainer.Address.Street,
            //    City = trainer.Address.City,
            //    Specialties = trainer.Specialties
            //};
            var MappTrainer = _mapper.Map<TrainerToUpdateViewModel>(trainer);
            return MappTrainer;
        }
        public bool UpdateTrainerDetails(int trainerId, TrainerToUpdateViewModel trainerToUpdate)
        {
            try
            {
                if (IsEmailExists(trainerToUpdate.Email) || IsPhoneExists(trainerToUpdate.Phone)) return false;
                var trainerRepo = _UnitOfWork.GetRepository<Trainer>();
                var trainer = trainerRepo.GetById(trainerId);

                if (trainer == null) return false;

                //trainer.Email = trainerToUpdate.Email;
                //trainer.Phone = trainerToUpdate.Phone;
                //trainer.Address.BuidingNumber = trainerToUpdate.BuildingNumber;
                //trainer.Address.Street = trainerToUpdate.Street;
                //trainer.Address.City = trainerToUpdate.City;
                //trainer.Specialties = trainerToUpdate.Specialties;
                //trainer.CreatedAt = DateTime.Now;
                _mapper.Map(trainer, trainerToUpdate);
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
