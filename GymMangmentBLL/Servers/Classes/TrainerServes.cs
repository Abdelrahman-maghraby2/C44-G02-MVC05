using GymMangmentBLL.Servers.Interfaces;
using GymMangmentBLL.ViewModel.TrainerViewModels;
using GymMangmentDAL.Entites;
using GymMangmentDAL.Reposatories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.Servers.Classes
{
    internal class TrainerServes : ITrainerServes
    {
        private readonly IUniteOfWork _uniteOfWork;

        public TrainerServes(IUniteOfWork uniteOfWork)
        {
           _uniteOfWork = uniteOfWork;
        }
        public IEnumerable<TrainerViewModels> GetAllTrainers()
        {
            var Trainers = _uniteOfWork.GetReposatory<Trainer>().GetAll();
            if(Trainers ==null || !Trainers.Any()) return [];

            return Trainers.Select(x => new TrainerViewModels 
            { 
                Name = x.Name,
                Phone = x.Phone,
                Email = x.Email,
               Specialization=x.Specialties,
               Action= "Details"  //refer to action will happen in controller,
               
               
            });
           
        }

        public TrainerViewModels? GetTrainerDetails(int TrainerId)
        {
           var Trainer = _uniteOfWork.GetReposatory<Trainer>().GetById(TrainerId);
            if (Trainer == null) return null;
         
            return new TrainerViewModels
            {
               Email = Trainer.Email,
               Phone = Trainer.Phone,
               DateOfBirth = Trainer.DateOfBrith.ToString(),
               
               Address=new Address
               {
                   BuildingNumber=Trainer.Address.BuildingNumber,
                   City=Trainer.Address.City,
                   Street=Trainer.Address.Street
               }.ToString(),

            };
        }

        public UpdateTrainerViewModels? GetTrainerToUpdate(int TrainerId)
        {
            var Trainer = _uniteOfWork.GetReposatory<Trainer>().GetById(TrainerId);
            if(Trainer  == null ) return null;

            return new UpdateTrainerViewModels()
            {
                Name = Trainer.Name,
                Phone = Trainer.Phone,
                Email = Trainer.Email,
                Specialization = Trainer.Specialties.ToString(),
                BuildingNumber = Trainer.Address.BuildingNumber,
                Street = Trainer.Address.Street,
                City = Trainer.Address.City,
                DateOfBirth = Trainer.DateOfBrith.ToString("yyyy-MM-dd")
            };
        }

        public bool RemoveTrainer(int TrainerId)
        {
            throw new NotImplementedException();
        }

        public bool UpdateTrainer(int TrainerId, UpdateTrainerViewModels UpdateTrainer)
        {
           var Trainer = _uniteOfWork.GetReposatory<Trainer>().GetById(TrainerId);
            if (Trainer == null) return false;

            (Trainer.Name, Trainer.Phone, Trainer.Email, Trainer.Address.BuildingNumber, Trainer.Address.Street, Trainer.Address.City) =
                (UpdateTrainer.Name, UpdateTrainer.Phone, UpdateTrainer.Email, UpdateTrainer.BuildingNumber, UpdateTrainer.Street, UpdateTrainer.City);

            _uniteOfWork.GetReposatory<Trainer>().Update(Trainer);
            return _uniteOfWork.SaveChanges() > 0;
        }


    }
}
