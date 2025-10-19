using GymMangmentDAL.Data.Contexts;
using GymMangmentDAL.Entites;
using GymMangmentDAL.Reposatories.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentDAL.Reposatories.Class
{
    public class SesstionReposatory : GenaricReposatory<Session>, ISesstionReposatory
    {
        private readonly GymDbcontext _dbcontext;

        public SesstionReposatory(GymDbcontext dbcontext):base(dbcontext) 
        {
          _dbcontext = dbcontext;
        }
        public IEnumerable<Session> GetAllSessionsWithTrainerAndCategory()
        {
            return _dbcontext.Sessions.Include(x => x.SesstionTrainer)
                                       .Include(x => x.SesstionCategory)
                                       .ToList();
        }

        public int GetCountOfBookedSlote(int sesstionId)
        {
           return _dbcontext.MemberSesstions.Count(x=>x.SessionId == sesstionId);
        }

        public Session? GetSessionByIdWithTrainerAndCategory(int Id)
        {
            return _dbcontext.Sessions.Include(x=>x.SesstionTrainer)
                                       .Include(x=>x.SesstionCategory)
                                       .FirstOrDefault(x=>x.Id==Id); 
        }
    }
}
