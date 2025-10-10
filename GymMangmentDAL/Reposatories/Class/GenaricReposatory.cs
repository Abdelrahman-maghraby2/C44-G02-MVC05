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
    public  class GenaricReposatory<TEntity> : IGenaricReposatory<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDbcontext _dbcontext;

        public GenaricReposatory(GymDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public int Add(TEntity entity)
        {
          _dbcontext.Set<TEntity>().Add(entity);
            return _dbcontext.SaveChanges();
        }

        public int Delete(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Remove(entity);
            return _dbcontext.SaveChanges();
        }

        public IEnumerable<TEntity> GetAll(Func<TEntity, bool>? condition = null)
        {
            if (condition is null)
                return _dbcontext.Set<TEntity>().AsNoTracking().ToList();
            else
                return _dbcontext.Set<TEntity>().AsNoTracking().Where(condition).ToList();
        }
        public TEntity? GetById(int id)=> _dbcontext.Set<TEntity>().Find(id);

        public int Update(TEntity entity)
        {
            _dbcontext.Set<TEntity>().Update(entity);
            return _dbcontext.SaveChanges();
        }
    }
}
