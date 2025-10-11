using GymMangmentDAL.Entites;
using GymMangmentDAL.Entites.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.ViewModel.TrainerViewModels
{
    internal class TrainerViewModels
    {
        public string Name { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public Specialties Specialization { get; set; }
        public string Action { get; set; } = null!;

        public string? Address { get; set; }

        public string? DateOfBirth { get; set; }
    }
}
