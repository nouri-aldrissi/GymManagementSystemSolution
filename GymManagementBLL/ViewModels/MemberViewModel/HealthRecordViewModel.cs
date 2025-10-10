using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.MemberViewModel
{
    internal class HealthRecordViewModel
    {
        [Required(ErrorMessage = "Height is required")]
        [Range(0.1, 300, ErrorMessage = "Height must be between 0.1 cm and 300 cm")]
        public decimal Height { get; set; } 
        [Required(ErrorMessage = "Weight is required")]
        [Range(0.1, 500, ErrorMessage = "Weight must be between 0.1 kg and 500 kg")]
        public decimal Weight { get; set; } 
        [Required(ErrorMessage = "Blood Type is required")]
        [RegularExpression(@"^(A|B|AB|O)[+-]$", ErrorMessage = "Blood Type must be one of the following: A+, A-, B+, B-, AB+, AB-, O+, O-")]
        [StringLength(3, ErrorMessage = "Blood Type must be Between  3 Characters or 1")]
        public string BloodType { get; set; } = null!;

        [StringLength(500, ErrorMessage = "Note cannot exceed 500 characters")]
        [DataType(DataType.MultilineText)]
        [Required(ErrorMessage = "Note is required")]
        public string? Note { get; set; }
    }
}
