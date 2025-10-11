using GymMangmentBLL.ViewModel.TrainerViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentBLL.Servers.Interfaces
{
    internal interface ITrainerServes
    {
        IEnumerable<TrainerViewModels> GetAllTrainers();

        TrainerViewModels? GetTrainerDetails(int TrainerId);

        UpdateTrainerViewModels? GetTrainerToUpdate(int TrainerId);
        bool UpdateTrainer(int TrainerId, UpdateTrainerViewModels UpdateTrainer);

        bool RemoveTrainer(int TrainerId);
    }
}
