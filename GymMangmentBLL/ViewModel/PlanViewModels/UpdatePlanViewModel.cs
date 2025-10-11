using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.ViewModel.PlanViewModels
{
    internal class UpdatePlanViewModel
    {
       
        public string PlanName { get; set; } = null!;


        [Required(ErrorMessage = "Descriptoin is Required")]
        [StringLength(50,MinimumLength =5, ErrorMessage = "Descriptoin must between 5 and 50 characters.")]
        public string Descriptoin { get; set; } = null!;

        [Required(ErrorMessage = "Duration Days is Required")]
        [Range(1, 365, ErrorMessage = "Duration Days must be between 1 and 365.")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Price Days is Required")]
        [Range(0.1,10000, ErrorMessage = "Price must be between 1 and 10000.")]
        public decimal Price { get; set; }

    }
}
