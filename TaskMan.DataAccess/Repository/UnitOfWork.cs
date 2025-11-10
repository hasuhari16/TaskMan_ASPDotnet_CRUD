using TaskMan.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskMan.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDBContext _AppDB; //DEPENDENCY INJECTION
        public ITaskManagerRepository TaskManagerRepository { get; private set; }

        public UnitOfWork(ApplicationDBContext db)
        {
            _AppDB = db;

            //we can define other repo in future --> Product,Customer,Admin etc...

            TaskManagerRepository = new TaskManagerRepository(_AppDB);
            
        }
        public void Save()
        {
            _AppDB.SaveChanges();
        }
    }
}
