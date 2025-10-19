using GymMangmentDAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentDAL.Reposatories.Interface
{
    public  interface ISesstionReposatory:IGenaricReposatory<Session>
    {
        IEnumerable<Session> GetAllSessionsWithTrainerAndCategory();

        Session? GetSessionByIdWithTrainerAndCategory(int Id);
        int GetCountOfBookedSlote(int sesstionId); 
    }
}
