using AutoMapper;
using GymMangmentBLL.Servers.Interfaces;
using GymMangmentBLL.ViewModel.SesstionViewModels;
using GymMangmentDAL.Entites;
using GymMangmentDAL.Reposatories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.Servers.Classes
{
    internal class SesstionServes : ISesstionServes 
    {
        private readonly IUniteOfWork _uniteOfWork;
        private readonly IMapper _mapper;

        public SesstionServes(IUniteOfWork uniteOfWork, IMapper mapper)
        {
            _uniteOfWork = uniteOfWork;
            _mapper = mapper;
        }

        public IEnumerable<SesstionViewModel> GetAllSesstions()
        {
            var Sesstions = _uniteOfWork.SesstionReposatory.GetAllSessionsWithTrainerAndCategory();

            if (Sesstions is null || !Sesstions.Any()) return [];

            #region Manual Mapping
            //return Sesstions.Select(x => new SesstionViewModel()
            //{
            //    Id = x.Id,
            //    Capacity = x.Capacity,
            //    Descriptoin = x.Descriptoin,
            //    EndDate = x.EndDate,
            //    StartDate = x.StartDate,
            //    TrainerName = x.SesstionTrainer.Name,
            //    CategoryName = x.SesstionCategory.CategoryName,
            //    AvaliableSoltes = x.Capacity - _uniteOfWork.SesstionReposatory.GetCountOfBookedSlote(x.Id),

            //}); 
            #endregion
            #region auto Mapping

            var MappedSesstions = _mapper.Map<IEnumerable<Session>,IEnumerable<SesstionViewModel>>(Sesstions);

            return MappedSesstions;


            #endregion
        }

        public SesstionViewModel? GetSesstionByID(int id)
        {
           var sesstions = _uniteOfWork.SesstionReposatory.GetSessionByIdWithTrainerAndCategory(id);
            if(sesstions is null )  return null;

            #region manual
            //return new SesstionViewModel()
            //{
            //    Capacity = sesstions.Capacity,
            //    Descriptoin = sesstions.Descriptoin,
            //    EndDate = sesstions.EndDate,
            //    StartDate = sesstions.StartDate,
            //    CategoryName = sesstions.SesstionCategory.CategoryName,
            //    TrainerName = sesstions.SesstionTrainer.Name,
            //    AvaliableSoltes = sesstions.Capacity - _uniteOfWork.SesstionReposatory.GetCountOfBookedSlote(sesstions.Id),
            //};  
            #endregion

            #region Auto
            var MappedSesstions = _mapper.Map<Session,SesstionViewModel>(sesstions);
            return MappedSesstions;
            #endregion
        }

        public bool CreateSesstion(CreateSessionViewModel createSesstion)
        {
            try
            {
                if (!IsTrainerExists(createSesstion.TrainerId)) return false;
                if (!IsCategoryExists(createSesstion.CategoryId)) return false;
                if (!IsValidDateRange(createSesstion.StartDate, createSesstion.EndDate)) return false;

                var MappedSesstion = _mapper.Map<CreateSessionViewModel, Session>(createSesstion);
                _uniteOfWork.SesstionReposatory.Add(MappedSesstion);
                return _uniteOfWork.SaveChanges() > 0;
            } catch { return false; }
        }
        public UpdateSessionViewModel? GetSessionToUpdate(int sesstionId)
        {
           var Sesstion = _uniteOfWork.SesstionReposatory.GetById(sesstionId);
            if(!IsSesstionAbaliableToUpdate(Sesstion!)) return null;
            return _mapper.Map<Session,UpdateSessionViewModel>(Sesstion!);
        }

        public bool UpdateSesstion(UpdateSessionViewModel updateSesstion, int sesstionId)
        {
            try
            {
                var Sesstion = _uniteOfWork.SesstionReposatory.GetById(sesstionId);

                if (!IsSesstionAbaliableToUpdate(Sesstion!)) return false;
                if (!IsTrainerExists(updateSesstion.TrainerId)) return false;

                if (!IsValidDateRange(updateSesstion.StartDate, updateSesstion.EndDate)) return false;

                _mapper.Map(updateSesstion, Sesstion);
                Sesstion!.UpdatedAt = DateTime.Now;
                return _uniteOfWork.SaveChanges() > 0;

            }
            catch
            {
                return false;
            }

        }
        public bool RemoveSesstion(int sesstionId)
        {
            try
            {
                var sesstion = _uniteOfWork.SesstionReposatory.GetById(sesstionId);
                if (!IsSesstionAbaliableToRemove(sesstion!)) return false;

                _uniteOfWork.SesstionReposatory.Delete(sesstion!);
                return _uniteOfWork.SaveChanges() > 0;
            }
            catch 
            {
                return false;
            }
            
        }

        #region HelperMehtods
        private bool IsTrainerExists(int TrainerId)
        { return _uniteOfWork.GetReposatory<Trainer>().GetById(TrainerId) is not null; }
        private bool IsCategoryExists(int categoryid)
        { return _uniteOfWork.GetReposatory<Category>().GetById(categoryid) is not null; }
        private bool IsValidDateRange (DateTime StartDate , DateTime EndDate)
        { return EndDate > StartDate && StartDate > DateTime.Now; }

        private bool IsSesstionAbaliableToUpdate(Session session)
        { 
            if(session == null) return false;
            if(session.EndDate < DateTime.Now  ) return false;
            if(session.StartDate <= DateTime.Now )  return false;

            var HasActiveBook = _uniteOfWork.SesstionReposatory.GetCountOfBookedSlote(session.Id) > 0;
            if(HasActiveBook )  return false;
            return true;
        }
        private bool IsSesstionAbaliableToRemove(Session session)
        { 
            if(session == null) return false;
            if(session.StartDate > DateTime.Now  ) return false;
            if(session.StartDate <= DateTime.Now && session.EndDate >DateTime.Now )  return false;

            var HasActiveBook = _uniteOfWork.SesstionReposatory.GetCountOfBookedSlote(session.Id) > 0;
            if(HasActiveBook )  return false;
            return true; 
        }


        #endregion
    }
}
