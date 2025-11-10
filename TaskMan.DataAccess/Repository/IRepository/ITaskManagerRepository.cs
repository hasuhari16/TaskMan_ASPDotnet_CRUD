using TaskMan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskMan.DataAccess.Repository.IRepository
{
    public interface ITaskManagerRepository:IRepository<TaskEntry>
    {
        //take all methods from IRepository (get,getall,remove,removerange)

        //Add another 2 methods (optrs)

        void Update(TaskEntry taskEntry);  
    }
}
