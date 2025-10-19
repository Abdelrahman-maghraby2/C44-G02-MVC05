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
        public int Id { get; set; }
        public string? Photo { get; set; }
        public string Name { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Specialization { get; set; }=null!;
        public string Gender { get; set; }=null!;
        public string Address { get; set; }= null!;
        public string DateOfBirth { get; set; } = null!;    
        
    }
}
