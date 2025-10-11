using GymMangmentBLL.ViewModel.PlanViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.Servers.Interfaces
{
    internal interface IPlanServes
    {
        IEnumerable<PlanViewModel>GetAllPlans();

        PlanViewModel? GetPlanDetails(int PlanId);

        UpdatePlanViewModel? GetPlanToUpdate(int PlanId);

        bool UpdatePlan(int PlanId, UpdatePlanViewModel UpdatePlan);

        bool ToggleStatus(int PlanId);
    }
}
