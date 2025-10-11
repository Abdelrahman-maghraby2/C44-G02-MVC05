using GymMangmentBLL.Servers.Interfaces;
using GymMangmentBLL.ViewModel.PlanViewModels;
using GymMangmentDAL.Entites;
using GymMangmentDAL.Reposatories.Class;
using GymMangmentDAL.Reposatories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.Servers.Classes
{
    internal class PlanServes : IPlanServes
    {
        private readonly IUniteOfWork _uniteOfWork;

        public PlanServes(IUniteOfWork uniteOfWork)
        {
            _uniteOfWork = uniteOfWork;
        }
        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = _uniteOfWork.GetReposatory<Plan>().GetAll();
            if (Plans == null || !Plans.Any()) return [];

            return Plans.Select(x => new PlanViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Descriptoin = x.Descriptoin,
                DurationDays = x.DurationDays,
                Price = x.Price,
                IsActive = x.IsActive
            });
        }

        public PlanViewModel? GetPlanDetails(int PlanId)
        {
            var Plan = _uniteOfWork.GetReposatory<Plan>().GetById(PlanId);
            if (Plan == null) return null;

            return new PlanViewModel
            {
                Id = Plan.Id,
                Name = Plan.Name,
                Descriptoin = Plan.Descriptoin,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price,
                IsActive = Plan.IsActive
            };
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int PlanId)
        {
            var Plan = _uniteOfWork.GetReposatory<Plan>().GetById(PlanId);
            if (Plan == null || Plan.IsActive == false || HasActiveMemberShip(PlanId)) return null;

            return new UpdatePlanViewModel()
            {
                Descriptoin = Plan.Descriptoin,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price,
                PlanName = Plan.Name
            };
        }

        public bool ToggleStatus(int PlanId)
        {
            var Plan = _uniteOfWork.GetReposatory<Plan>().GetById(PlanId);
            if (Plan == null||HasActiveMemberShip(PlanId)) return false;

            Plan.IsActive= Plan.IsActive == true?false:true;

            try {
                _uniteOfWork.GetReposatory<Plan>().Update(Plan);
                return _uniteOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdatePlan(int PlanId, UpdatePlanViewModel UpdatePlan)
        {
            try
            {
                var Plan = _uniteOfWork.GetReposatory<Plan>().GetById(PlanId);
                if (Plan == null || HasActiveMemberShip(PlanId)) return false;

                (Plan.DurationDays, Plan.Descriptoin, Plan.Price, Plan.CreatedAt) =
                    (UpdatePlan.DurationDays, UpdatePlan.Descriptoin, UpdatePlan.Price, DateTime.Now);
                _uniteOfWork.GetReposatory<Plan>().Update(Plan);
                return _uniteOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        #region HelperMethod

        private bool HasActiveMemberShip(int planId)
        {
            return _uniteOfWork.GetReposatory<MemberShip>().GetAll(x => x.PlanId == planId && x.Status == "Active").Any();
        }

        #endregion
    }
}
