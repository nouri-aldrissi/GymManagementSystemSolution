using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using GymManagementBLL.Service.AttachmentService;
using GymManagementBLL.Service.Interfaces;
using GymManagementBLL.ViewModels.MemberViewModel;
using GymManagementBLL.ViewModels.SessionViewModels;
using GymManagementDAL.Entities;

using GymManagementDAL.Repositories.Interfaces;

namespace GymManagementBLL.Service.Classes
{
    public class MemberService : IMemberService
    {
        public readonly IUnitOfWork _UnitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork, IMapper mapper , IAttachmentService attachmentService)
        {
            _UnitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;

        }

        public bool CreateMember(CreateMemberViewModel createMember)
        {

            try
            {
                if (IsEmailExists(createMember.Email) || IsPhoneExists(createMember.Phone)) return false;

                var PhotoName = _attachmentService.Upload("Members", createMember.PhotoFile);
                if(string.IsNullOrEmpty(PhotoName)) return false;


                var MappedMember = _mapper.Map<CreateMemberViewModel, Member>(createMember);
                MappedMember.Photo = PhotoName;

                _UnitOfWork.GetRepository<Member>().Add(MappedMember);

                var IsCreated = _UnitOfWork.SaveChanges() > 0;

                if(!IsCreated)
                {
                    _attachmentService.Delete(PhotoName, "Members");
                }
                return IsCreated;
            }
            catch 
            { 
                return false;
            }

        }
        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _UnitOfWork.GetRepository<Member>().GetAll();
            if (Members == null || !Members.Any()) return [];
          
            var MappedMember = _mapper.Map<IEnumerable<MemberViewModel>>(Members);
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
           try
            {
                var MemberHealthRecord = _UnitOfWork.GetRepository<HealthRecord>().GetById(memberId);
                if (MemberHealthRecord == null) return null;
                return _mapper.Map<HealthRecordViewModel>(MemberHealthRecord);
            }
            catch
            {
                return null;
            }
        }


        public MemberToUpdateViewModel? GetMemberToUpdate(int memberId)
        {
            try
            {
                var member = _UnitOfWork.GetRepository<Member>().GetById(memberId);
                if (member == null) return null;
                return _mapper.Map<Member, MemberToUpdateViewModel>(member);
            }
            catch
            {
                return null;
            }
          
        }

        public bool RemoveMember(int memberId)
        {
            try
            {
                
                var MemberRepo = _UnitOfWork.GetRepository<Member>();  
                var member = MemberRepo.GetById(memberId);

                if (member == null) return false;

                var SessionId = _UnitOfWork.GetRepository<MemberSession>()
                    .GetAll(x => x.MemberId == memberId).Select(X=>X.SessionId);

                var ActiveMemberSession = _UnitOfWork.GetRepository<Session>()
                    .GetAll(x => SessionId.Contains(x.Id) && x.StartDate > DateTime.Now)
                    .Any();

                if (ActiveMemberSession) return false;

                var MemberShipsRepo = _UnitOfWork.GetRepository<MemberShip>();
                var MemberShips = MemberShipsRepo.GetAll(x => x.MemberId == memberId);
                if (MemberShips.Any())
                {
                    foreach (var membership in MemberShips)
                        MemberShipsRepo.Delete(membership);
                }

                 MemberRepo.Delete(member);

                var IsDeleted = _UnitOfWork.SaveChanges() > 0;
                if (IsDeleted)
                    _attachmentService.Delete(member.Photo, "Members");
                return IsDeleted;

            }
            catch { return false; }
        }

        public bool UpdateMemberDetails(int memberId, MemberToUpdateViewModel memberToUpdate)
        {
            try
            {
               var EmailExit = _UnitOfWork.GetRepository<Member>()
                    .GetAll(X => X.Email == memberToUpdate.Email && X.Id != memberId).Any();

                var PhoneExit = _UnitOfWork.GetRepository<Member>()
                    .GetAll(X => X.Phone == memberToUpdate.Phone && X.Id != memberId).Any();

                if (EmailExit || PhoneExit) return false;

                var MemberRepo = _UnitOfWork.GetRepository<Member>();
                var member = MemberRepo.GetById(memberId);
                if (member == null) return false;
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
