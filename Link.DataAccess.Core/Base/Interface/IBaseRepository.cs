using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Link.DataAccess.Core.Base
{
    public interface IBaseRepository <T> where T : class
    {
        Task <List<T>> GetAll(Expression<Func<T, T>> Include = null);

        Task <T> GetById(Expression<Func<T, bool>> Expression, Expression<Func<T, object>> Include = null);
        
        Task Insert(T entity);
        
        Task Update(T entity);
        
        Task Delete(T entity);

        IQueryable<T> SearchFor(Expression<Func<T, bool>> predicate, bool Easyload = true);
    }
}
