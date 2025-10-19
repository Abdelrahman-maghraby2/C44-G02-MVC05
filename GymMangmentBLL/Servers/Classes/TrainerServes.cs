using GymMangmentBLL.Servers.Interfaces;
using GymMangmentBLL.ViewModel.TrainerViewModels;
using GymMangmentDAL.Entites;
using GymMangmentDAL.Reposatories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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

        public bool CreateTrainer(CreateTrainerViewModel createTrainer)
        {
            var Repo = _uniteOfWork.GetReposatory<Trainer>();
            if(IsEmailExists(createTrainer.Email) || IsPhoneExists(createTrainer.Phone))
                return false;
            var Trainer = new Trainer() 
            { 
                Name = createTrainer.Name,
                Email = createTrainer.Email,
                Phone = createTrainer.Phone,
                DateOfBrith = createTrainer.DateOfBirth,
                Gender = createTrainer.Gender,
                Specialties = createTrainer.Specialties,
                Address = new Address
                {
                    BuildingNumber = createTrainer.BuildingNumber,
                    Street = createTrainer.Street,
                    City = createTrainer.City
                }
            };
            Repo.Add(Trainer);
            return _uniteOfWork.SaveChanges() > 0;
        }

        public IEnumerable<TrainerViewModels> GetAllTrainers()
        {
            var Trainers = _uniteOfWork.GetReposatory<Trainer>().GetAll();
            if(Trainers ==null || !Trainers.Any()) return [];
            
            return Trainers.Select(t => new TrainerViewModels()
            {
                 Name = t.Name,
                 Phone = t.Phone,
                    Email = t.Email,
                    Id = t.Id,
                    Specialization = t.Specialties.ToString()
            });
        }

        public TrainerViewModels? GetTrainerDetails(int TrainerId)
        {
           var Trainer = _uniteOfWork.GetReposatory<Trainer>().GetById(TrainerId);
            if (Trainer is  null) return null;
         
            return new TrainerViewModels()
            {
               Email = Trainer.Email,
               Phone = Trainer.Phone,
               Name = Trainer.Name,
               Specialization = Trainer.Specialties.ToString(),
            };
        }

        public UpdateTrainerViewModels? GetTrainerToUpdate(int TrainerId)
        {
            try
            {
                var Trainer = _uniteOfWork.GetReposatory<Trainer>().GetById(TrainerId);
                if (Trainer is null) return null;

                return new UpdateTrainerViewModels()
                {
                    Name = Trainer.Name,
                    Email = Trainer.Email,
                    Phone = Trainer.Phone,
                    City = Trainer.Address.City,
                    Street = Trainer.Address.Street,
                    BuildingNumber = Trainer.Address.BuildingNumber
                    ,
                    Specialties = Trainer.Specialties
                };
            }
            catch { return null; }
            }

        public bool RemoveTrainer(int TrainerId)
        {
           var Repo =_uniteOfWork.GetReposatory<Trainer>();
            var TrainerToRemove = Repo.GetById(TrainerId);
           if(TrainerToRemove is null) return false;
            Repo.Delete(TrainerToRemove);
            return _uniteOfWork.SaveChanges() > 0;
        }

        public bool UpdateTrainer(UpdateTrainerViewModels UpdateTrainer, int TrainerId)
        {
            try
            {
                var Repo = _uniteOfWork.GetReposatory<Trainer>();
                var TrainerToUpdate = Repo.GetById(TrainerId);
                if (TrainerToUpdate == null || IsEmailExists(UpdateTrainer.Email) || IsPhoneExists(UpdateTrainer.Phone)) return false;
                TrainerToUpdate.Email = UpdateTrainer.Email;
                TrainerToUpdate.Phone = UpdateTrainer.Phone;
                TrainerToUpdate.Specialties = UpdateTrainer.Specialties;
                TrainerToUpdate.Address.BuildingNumber = UpdateTrainer.BuildingNumber;
                TrainerToUpdate.Address.Street = UpdateTrainer.Street;
                TrainerToUpdate.Address.City = UpdateTrainer.City;
                TrainerToUpdate.UpdatedAt = DateTime.Now;
                Repo.Update(TrainerToUpdate);
                return _uniteOfWork.SaveChanges() > 0;
            }
            catch { return false;
            }

        }

        #region Helper Methods
        private bool IsEmailExists(string Email)
        {
            return _uniteOfWork.GetReposatory<Member>().GetAll(x => x.Email == Email).Any();
        }
        private bool IsPhoneExists(string Phone)
        {
            return _uniteOfWork.GetReposatory<Member>().GetAll(x => x.Phone == Phone).Any();
        } 
        #endregion
    }
}
