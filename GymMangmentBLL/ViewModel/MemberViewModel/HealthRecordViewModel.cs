using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.ViewModel.MemberViewModel
{
    internal class HealthRecordViewModel
    {
        [Required (ErrorMessage = "Heigth is required")]
        [Range(0.1, 300, ErrorMessage = "Heigth must be between 0.1 and 300 cm.")]
        public  decimal Heigth { get; set; }

        [Required(ErrorMessage = "Weight is required")]
        [Range(0.1, 500, ErrorMessage = "Weight must be between 0.1 and 300 cm.")]
        public  decimal Weigth { get; set; }

        [Required(ErrorMessage = "BloodType is required")]
        [StringLength(3,ErrorMessage = "BloodType must be 3 char or less")]
        public string BloodType  { get; set; }= null!;

        public string? HealthNote { get; set; }
    }
}
