using GymMangmentDAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangmentDAL.Reposatories.Interface
{
    public interface IUniteOfWork
    {
        public ISesstionReposatory SesstionReposatory { get; }
        IGenaricReposatory<TEntitiy> GetReposatory<TEntitiy>() where TEntitiy : BaseEntity, new();

        int SaveChanges();
    }
}
