using GymMangmentDAL.Data.Contexts;
using GymMangmentDAL.Entites;
using GymMangmentDAL.Reposatories.Interface;
using Microsoft.EntityFrameworkCore.Query.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentDAL.Reposatories.Class
{
    public class UniteOfWork : IUniteOfWork
    {
        private readonly GymDbcontext _dbcontext;

        public UniteOfWork(GymDbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        private readonly Dictionary<Type, object> _reposatories = new();
        public IGenaricReposatory<TEntitiy> GetReposatory<TEntitiy>() where TEntitiy : BaseEntity, new()
        {
            var EntitiyType = typeof(TEntitiy);
            if(_reposatories.ContainsKey(EntitiyType))
                return(IGenaricReposatory<TEntitiy>) _reposatories[EntitiyType];
            var NewRepo=new GenaricReposatory<TEntitiy>(_dbcontext);
            _reposatories[EntitiyType] = NewRepo;
            return NewRepo;

        }

        public int SaveChanges()
        {
            return _dbcontext.SaveChanges();
        }
    }
}
