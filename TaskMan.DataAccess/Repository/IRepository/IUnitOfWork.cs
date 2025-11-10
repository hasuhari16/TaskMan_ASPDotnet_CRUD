using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskMan.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ITaskManagerRepository TaskManagerRepository { get;  }
       
        void Save();  //global Method
    }
}
