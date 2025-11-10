using TaskMan.DataAccess.Repository.IRepository;
using TaskMan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace TaskMan.DataAccess.Repository
{
    public class TaskManagerRepository : Repository<TaskEntry>, ITaskManagerRepository
    {
        private ApplicationDBContext _AppDB; //dependency injection

        public TaskManagerRepository(ApplicationDBContext db) : base(db)
        {
            _AppDB = db;

        }


        public void Update(TaskEntry task)
        {
            _AppDB.TaskEntries.Update(task);
        }
    }
}
