using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace TaskMan.DataAccess.Repository.IRepository
{
    public class Repository<T> : IRepository<T> where T : class //-<T> class set as generic
    {

        private readonly ApplicationDBContext _AppDB; //dependency injection

        internal DbSet<T> dbSet;

        public Repository(ApplicationDBContext db)
        {
            _AppDB = db;
            this.dbSet = db.Set<T>();
            //_AppDB.BookCategories==dbset

        }
        public void Add(T entity)
        {
            dbSet.Add(entity);
        }

        public T Get(Expression<Func<T, bool>> filter,string? includeProps)
        {
            IQueryable<T> query = dbSet;
            query = query.Where(filter);

            if (!string.IsNullOrEmpty(includeProps))
            {
                foreach (var iProp in includeProps.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(iProp);
                }
            }   

            return query.FirstOrDefault();
        }

        public IEnumerable<T> GetAll(string? includeProps = null)
        {

            IQueryable<T> query = dbSet;

            if (!string.IsNullOrEmpty(includeProps))
            {
                foreach (var iProp in includeProps.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(iProp);
                }
            }

            return query.ToList();
        }

        public void Remove(T entity)
        {
            dbSet.Remove(entity);
        }

        public void Removerange(IEnumerable<T> entity)
        {
            dbSet.RemoveRange(entity);
        }
    }

}
