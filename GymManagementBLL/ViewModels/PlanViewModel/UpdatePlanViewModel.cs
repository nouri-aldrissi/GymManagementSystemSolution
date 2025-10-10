using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementBLL.ViewModels.PlanViewModel
{
    internal class UpdatePlanViewModel
    {
        [Required(ErrorMessage = "PlanName is required")]
        [StringLength(50, ErrorMessage = "PlanName must be less 50 Characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "PlanName can only contain letters and spaces")]
        public string PlanName { get; set; } = null!;
        [Required(ErrorMessage = "Description is required")]
        [StringLength(50, MinimumLength = 5, ErrorMessage = "Name must be Between 5 and 50 Characters")]
        public string Description { get; set; } = null!;
        [Required(ErrorMessage = "DurationInDays is required")]
        [Range(1, 365, ErrorMessage = "DurationInDays must be between 1 and 365 days")]
        public int DurationInDays { get; set; }
        [Required(ErrorMessage = "Price is required")]
        [Range(0.1, 10000, ErrorMessage = "Price must be between 0.1 and 10000")]
        public decimal Price { get; set; }

    }
}
