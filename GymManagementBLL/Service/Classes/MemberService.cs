using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
using GymManagementDAL.Entities;

using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Service.Classes
{
    internal class MemberService : IMemberService
    {
        public readonly IUnitOfWork _UnitOfWork;

        public MemberService(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }


        public bool CreateMember(CreateMemberViewModel createMember)
        {

            if (IsEmailExists(createMember.Email) || IsPhoneExists(createMember.Phone)) return false;
            // Map CreateMemberViewModel to Member Entity - Mapping

            var member = new Member()
            {
                Name = createMember.Name,
                Email = createMember.Email,
                Phone = createMember.Phone,
                Gender = createMember.Gender,
                DateOfBirth = createMember.DateOfBirth,
                Address = new Address
                {
                    BuidingNumber = createMember.BuildingNumber,
                    Street = createMember.Street,
                    City = createMember.City
                },
                HealthRecord = new HealthRecord
                {
                    Height = createMember.healthRecordViewModel.Height,
                    Weight = createMember.healthRecordViewModel.Weight,
                    BloodType = createMember.healthRecordViewModel.BloodType,
                    Note = createMember.healthRecordViewModel.Note

                }

            };
            _UnitOfWork.GetRepository<Member>().Add(member);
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
            var memberViewModels = Members.Select(member => new MemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Photo = member.Photo,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString()
            }).ToList();
            #endregion



            return memberViewModels;
        }

        public MemberViewModel? GetMemberDetails(int memberId)
        {
            var member = _UnitOfWork.GetRepository<Member>().GetById(memberId);
            if (member == null) return null;
            // Map Member to MemberViewModel - Mapping
            var ViewModel = new MemberViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Photo = member.Photo,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth,
                Address = $"{member.Address.BuidingNumber}, {member.Address.Street}, {member.Address.City}",
            };
            var Activemembership = _UnitOfWork.GetRepository<MemberShip>()
                .GetAll(x => x.MemberId == memberId && x.Status == "Active").FirstOrDefault();

            if (Activemembership != null)
            {
                ViewModel.PlanName = Activemembership.CreatedAt.ToShortDateString();
                ViewModel.MembershipStartDate = Activemembership.EndDate;
                var plan = _UnitOfWork.GetRepository<Plan>().GetById(Activemembership.PlanId);
                    ViewModel.PlanName = plan?.Name;
            }
            return ViewModel;
        }

        public HealthRecordViewModel? GetMemberHealthDetails(int memberId)
        {
            var MemberHealthRecord = _UnitOfWork.GetRepository<HealthRecord>().GetById(memberId);
            if (MemberHealthRecord == null) return null;

            var HealthRecordViewModel = new HealthRecordViewModel
            {
                Height = MemberHealthRecord.Height,
                Weight = MemberHealthRecord.Weight,
                BloodType = MemberHealthRecord.BloodType,
                Note = MemberHealthRecord.Note
            };
            return HealthRecordViewModel;
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int memberId)
        {
            var member = _UnitOfWork.GetRepository<Member>().GetById(memberId);
            if (member == null) return null;
            var MemberToUpdateViewModel = new MemberToUpdateViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuidingNumber,
                Street = member.Address.Street,
                City = member.Address.City
            };
            return MemberToUpdateViewModel;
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

                member.Email = memberToUpdate.Email;
                member.Phone = memberToUpdate.Phone;
                member.Address.BuidingNumber = memberToUpdate.BuildingNumber;
                member.Address.Street = memberToUpdate.Street;
                member.Address.City = memberToUpdate.City;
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
