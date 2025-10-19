using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.ViewModel.SesstionViewModels
{
    internal class SesstionViewModel
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = null!;
        public string Descriptoin { get; set; } = null!;
        public string TrainerName { get; set; } = null!;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }

        public int AvaliableSoltes { get; set; }


        #region computes prop

        public string DateDisplay => $"{StartDate: MMM dd ,yyyy}";
        public string TimeRangeDisplay => $"{StartDate: hh :mm - tt}-{EndDate: hh:mm - tt}";
        public TimeSpan Duration =>EndDate - StartDate;

        public string Status 
        {
            get 
            {
                if (StartDate > DateTime.Now) return "upcoming";
                else if (StartDate <= DateTime.Now && EndDate > DateTime.Now) return "ongoing";
                else return "complited";
            }
        
        }
        #endregion
    }
}
