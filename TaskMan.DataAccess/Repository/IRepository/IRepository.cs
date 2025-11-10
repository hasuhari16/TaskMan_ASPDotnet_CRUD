using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace TaskMan.DataAccess.Repository.IRepository
{
    public interface IRepository<T> where T : class
    {
        //t -> Product(Category) CRUD opt related in one file
        IEnumerable<T> GetAll(string? includeProps=null);  //--> for edit reterive all data list for every time

        T Get(Expression<Func<T, bool>> filter, string? includeProps=null);

        void Add(T entity);
        void Remove(T entity);
        void Removerange(IEnumerable<T> entity);

    }
}
