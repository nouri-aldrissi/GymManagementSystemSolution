using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.PlanViewModel;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;
using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Service.Classes
{
    internal class PlanService : IPlanService
    {
        public IUnitOfWork _unitOfWork { get; }
        public IMapper _Mapper { get; }

        public PlanService(IUnitOfWork unitOfWork ,IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _Mapper = mapper;
        }


        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var plans = _unitOfWork.GetRepository<Plan>().GetAll();
            if (plans == null || !plans.Any()) return [];
            //return plans.Select(p => new PlanViewModel
            //{
            //    Id = p.Id,
            //    Name = p.Name,
            //    Description = p.Description,
            //    DurationDays = p.DurationDays,
            //    Price = p.Price,
            //    IsActive = p.IsActive
            //}).ToList();
            var MappedPlans = _Mapper.Map<IEnumerable<Plan>, IEnumerable<PlanViewModel>>(plans);
            return MappedPlans;

        }

        public PlanViewModel? GetPlanDetails(int planId)
        {
           var plan = _unitOfWork.GetRepository<Plan>().GetById(planId);
            if (plan == null) return null;
            //return new PlanViewModel
            //{
            //    Id = plan.Id,
            //    Name = plan.Name,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays,
            //    Price = plan.Price,
            //    IsActive = plan.IsActive
            //};
            var MappedPlans = _Mapper.Map<Plan, PlanViewModel>(plan);
            return MappedPlans;

        }

        public UpdatePlanViewModel? GetPlanToUpdate(int planId)
        {
            var plan = _unitOfWork.GetRepository<Plan>().GetById(planId);
            if (plan is null || plan.IsActive == false || HasActiveMembersShips(planId)) return null;
         
            //return new UpdatePlanViewModel
            //{
            //    Name = plan.Name,
            //    Description = plan.Description,
            //    DurationDays = plan.DurationDays,
            //    Price = plan.Price
            //};

            var MappedPlans = _Mapper.Map<UpdatePlanViewModel>(plan);
            return MappedPlans;


        }

        public bool UpdatePlan(int planId, UpdatePlanViewModel planToUpdate)
        {
           try
            {
                var PlanRepo = _unitOfWork.GetRepository<Plan>();
                var plan = PlanRepo.GetById(planId);
                if (plan is null || HasActiveMembersShips(planId)) return false;
                //plan.Name = planToUpdate.Name;
                //plan.Description = planToUpdate.Description;
                //plan.DurationDays = planToUpdate.DurationDays;
                //plan.Price = planToUpdate.Price;
                _Mapper.Map(plan,planToUpdate);
                plan.UpdatedAt = DateTime.Now;
                PlanRepo.Update(plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            { return false; }
        }

        public bool ToggleStatus(int planId)
        {
            var PlanRepo = _unitOfWork.GetRepository<Plan>();
            var plan = PlanRepo.GetById(planId);

            if (plan is null || HasActiveMembersShips(planId)) return false;

            plan.IsActive = plan.IsActive == true ? false : true;
            try
            {
               
                PlanRepo.Update(plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch { return false; }


        }


        #region Helper Met
        private bool HasActiveMembersShips(int planId)
        {
           return _unitOfWork.GetRepository<MemberShip>()
                .GetAll(m => m.PlanId == planId && m.Status == "Active")
                .Any();

        }

        #endregion
    }
}
