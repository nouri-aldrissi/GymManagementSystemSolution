using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementDAL.Entities
{
    public class HealthRecord : BaseEntity
    {
        // Id [FK] => Member.Id

        public decimal Height { get; set; } // in cm
        public decimal Weight { get; set; } // in kg
        public string BloodType { get; set; } = null!;
        public string? Note { get; set; }
        


    }
}
