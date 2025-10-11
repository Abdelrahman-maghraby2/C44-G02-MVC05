using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.ViewModel.PlanViewModels
{
    internal class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;

        public string Descriptoin { get; set; } = null!;

        public int DurationDays { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; }
    }
}
