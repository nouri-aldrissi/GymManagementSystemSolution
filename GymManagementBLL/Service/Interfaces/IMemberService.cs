using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementBLL.ViewModels.MemberViewModel;
using GymManagementDAL.Entities;

namespace GymManagementBLL.Service.Interfaces
{
    internal interface IMemberService
    {
         IEnumerable<MemberViewModel> GetAllMembers();
        bool CreateMember(CreateMemberViewModel createMember);
        MemberViewModel? GetMemberDetails(int memberId);
        HealthRecordViewModel? GetMemberHealthDetails(int memberId);

        MemberToUpdateViewModel? GetMemberToUpdate(int memberId);
        bool UpdateMemberDetails(int memberId, MemberToUpdateViewModel memberToUpdate);

        bool RemoveMember(int memberId);

    }
}
