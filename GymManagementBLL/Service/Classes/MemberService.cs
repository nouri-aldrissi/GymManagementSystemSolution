using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;

using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Service.Classes
{
    internal class MemberService : IMemberService
    {
        public readonly IUnitOfWork _UnitOfWork;
        private readonly IMapper _mapper;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _UnitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public bool CreateMember(CreateMemberViewModel createMember)
        {

            if (IsEmailExists(createMember.Email) || IsPhoneExists(createMember.Phone)) return false;
            // Map CreateMemberViewModel to Member Entity - Mapping

            //var member = new Member()
            //{
            //    Name = createMember.Name,
            //    Email = createMember.Email,
            //    Phone = createMember.Phone,
            //    Gender = createMember.Gender,
            //    DateOfBirth = createMember.DateOfBirth,
            //    Address = new Address
            //    {
            //        BuidingNumber = createMember.BuildingNumber,
            //        Street = createMember.Street,
            //        City = createMember.City
            //    },
            //    HealthRecord = new HealthRecord
            //    {
            //        Height = createMember.healthRecordViewModel.Height,
            //        Weight = createMember.healthRecordViewModel.Weight,
            //        BloodType = createMember.healthRecordViewModel.BloodType,
            //        Note = createMember.healthRecordViewModel.Note

            //    }

            //};

            var MappedMember = _mapper.Map<CreateMemberViewModel,Member>(createMember);
            _UnitOfWork.GetRepository<Member>().Add(MappedMember);
           return _UnitOfWork.SaveChanges() > 0;



        }
        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _UnitOfWork.GetRepository<Member>().GetAll();
            if (Members == null || !Members.Any()) return [];
            // Map Members to MemberViewModel - Mapping
            // manual mapping
            //var memberViewModels = new List<MemberViewModel>();
            #region Way01
            //foreach (var member in Members)
            //{
            //    var memberViewModel = new MemberViewModel
            //    {
            //        Id = member.Id,
            //        Name = member.Name,
            //        Photo = member.Photo,
            //        Email = member.Email,
            //        Phone = member.Phone,
            //        Gender = member.Gender.ToString()
            //    };
            //    memberViewModels.Add(memberViewModel);
            //}
            #endregion

            #region Way01
            //var memberViewModels = Members.Select(member => new MemberViewModel
            //{
            //    Id = member.Id,
            //    Name = member.Name,
            //    Photo = member.Photo,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    Gender = member.Gender.ToString()
            //}).ToList();
            #endregion

            //var MappedSessions = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
            //return MappedSessions;

            var MappedMember = _mapper.Map<IEnumerable<Member> , IEnumerable<MemberViewModel>>(Members);
            return MappedMember;
        }

        public MemberViewModel? GetMemberDetails(int memberId)
        {
            var member = _UnitOfWork.GetRepository<Member>().GetById(memberId);
            if (member == null) return null;

            var viewModel = _mapper.Map<MemberViewModel>(member);

            var activeMembership = _UnitOfWork.GetRepository<MemberShip>()
                .GetAll(x => x.MemberId == memberId && x.Status == "Active")
                .FirstOrDefault();

            if (activeMembership != null)
            {
                var plan = _UnitOfWork.GetRepository<Plan>().GetById(activeMembership.PlanId);
                viewModel.PlanName = plan?.Name;
                viewModel.MembershipStartDate = activeMembership.CreatedAt; 
            }

            return viewModel;
        }


        public HealthRecordViewModel? GetMemberHealthDetails(int memberId)
        {
            var MemberHealthRecord = _UnitOfWork.GetRepository<HealthRecord>().GetById(memberId);
            if (MemberHealthRecord == null) return null;

            //var HealthRecordViewModel = new HealthRecordViewModel
            //{
            //    Height = MemberHealthRecord.Height,
            //    Weight = MemberHealthRecord.Weight,
            //    BloodType = MemberHealthRecord.BloodType,
            //    Note = MemberHealthRecord.Note
            //};
            //return HealthRecordViewModel;

            return _mapper.Map<HealthRecordViewModel>(MemberHealthRecord);
        }


        public MemberToUpdateViewModel? GetMemberToUpdate(int memberId)
        {
            var member = _UnitOfWork.GetRepository<Member>().GetById(memberId);
            if (member == null) return null;
            //var MemberToUpdateViewModel = new MemberToUpdateViewModel
            //{
            //    Name = member.Name,
            //    Email = member.Email,
            //    Phone = member.Phone,
            //    BuildingNumber = member.Address.BuidingNumber,
            //    Street = member.Address.Street,
            //    City = member.Address.City
            //};
            //return MemberToUpdateViewModel;
            return _mapper.Map<Member,MemberToUpdateViewModel>(member);
        }

        public bool RemoveMember(int memberId)
        {
            try
            {
                
                var MemberRepo = _UnitOfWork.GetRepository<Member>();  
                var member = MemberRepo.GetById(memberId);

                if (member == null) return false;

                var HasActiveMembership = _UnitOfWork.GetRepository<MemberSession>().GetAll(x => x.MemberId == memberId && x.Session.StartDate > DateTime.Now).Any();
                if (HasActiveMembership) return false;

                var MemberShipsRepo = _UnitOfWork.GetRepository<MemberShip>();
                var MemberShips = MemberShipsRepo.GetAll(x => x.MemberId == memberId);
                if (MemberShips.Any())
                {
                    foreach (var membership in MemberShips)
                        MemberShipsRepo.Delete(membership);
                }

                 MemberRepo.Delete(member);

                return _UnitOfWork.SaveChanges() > 0;

            }
            catch { return false; }
        }

        public bool UpdateMemberDetails(int memberId, MemberToUpdateViewModel memberToUpdate)
        {
            try
            {
                if (IsEmailExists(memberToUpdate.Email) || IsPhoneExists(memberToUpdate.Phone)) return false;
                var MemberRepo = _UnitOfWork.GetRepository<Member>();
                var member = MemberRepo.GetById(memberId);
                if (member == null) return false;

                //member.Email = memberToUpdate.Email;
                //member.Phone = memberToUpdate.Phone;
                //member.Address.BuidingNumber = memberToUpdate.BuildingNumber;
                //member.Address.Street = memberToUpdate.Street;
                //member.Address.City = memberToUpdate.City;
                _mapper.Map(memberToUpdate, member);
                member.UpdatedAt = DateTime.Now;
                MemberRepo.Update(member);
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
            return _UnitOfWork.GetRepository<Member>().GetAll(X => X.Email == email).Any();

        }
        private bool IsPhoneExists(string phone)
        {
            return _UnitOfWork.GetRepository<Member>().GetAll(X => X.Phone == phone).Any();
        }
        #endregion
    }
}
