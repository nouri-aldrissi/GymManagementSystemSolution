using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymManagementDAL.Entities.Enums;

namespace GymManagementDAL.Entities
{
    public class Trainer : GymUser
    {
        // HireDate = CreatedAt from BaseEntity

        public Specialties Specialties { get; set; }

        public ICollection<Session> SessionTrainer { get; set; } = null!;
    }
}
