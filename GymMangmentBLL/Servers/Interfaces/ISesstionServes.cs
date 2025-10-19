using GymMangmentBLL.ViewModel.SesstionViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.Servers.Interfaces
{
    internal interface ISesstionServes
    {
        IEnumerable<SesstionViewModel> GetAllSesstions();
            
        SesstionViewModel? GetSesstionByID(int id);

        bool CreateSesstion(CreateSessionViewModel createSesstion);

        UpdateSessionViewModel? GetSessionToUpdate(int sesstionId);

        bool UpdateSesstion(UpdateSessionViewModel updateSesstion ,int sesstionId);

        bool RemoveSesstion(int sesstionId);
    }
}
