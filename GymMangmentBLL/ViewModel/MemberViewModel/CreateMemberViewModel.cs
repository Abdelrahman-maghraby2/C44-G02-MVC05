using GymMangmentDAL.Entites.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.ViewModel.MemberViewModel
{
    internal class CreateMemberViewModel
    {
        [Required (ErrorMessage = "Name is Required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 3 and 50 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces.")]
        public string Name { get; set; } = null!;

        [Required (ErrorMessage = "Email is Required")]
        [StringLength(100,MinimumLength =5,ErrorMessage ="email must be between 5 and 100 characters.")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "Invalid Email Format")]
        public string Email { get; set; } = null!;

        [Required (ErrorMessage = "Phone is Required")]
        [Phone(ErrorMessage = "Invalid Phone Format ")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be Vvalid Egyption Phone Number  format.")]
        public string Phone { get; set; } = null!;

        [Required (ErrorMessage= "DateOfBirth is required")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender  is required")]
        public Gender Gender { get;set; }

        [Required(ErrorMessage = "Building Number is required")]
        [Range(1,1000, ErrorMessage = "Building Number must be between 1 and 1000.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 30 characters.")]
        public string Street { get; set; } = null!;


        [Required(ErrorMessage = "Street is required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City must be between 2 and 30 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces.")]

        public string City { get; set; }=null!;

        [Required(ErrorMessage = "HealthRecord is required")]
        public HealthRecordViewModel HealthRecordViewModel { get; set; } = null!;

    }
}
