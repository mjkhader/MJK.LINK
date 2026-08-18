using Link.DataAccess.DBContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Link.DataAccess.Core.Base
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private HealthDbContext _context;

        private DbSet<T> _entities;
        private DbSet<T> Entities => _entities ??= _context.Set<T>();

        public BaseRepository(HealthDbContext context)
        {
            _context = context;
        }
        public async Task<List<T>> GetAll(Expression<Func<T, T>> Include = null)
        {
            return Include == null ? await Entities.ToListAsync() : await Entities.Include(Include).ToListAsync();

        }

        public async Task<T> GetById(Expression<Func<T, bool>> Expression, Expression<Func<T, object>> Include = null)
        {
            T obj = Include == null
                ? await Entities.FirstOrDefaultAsync(Expression)
                : await Entities.Include(Include).FirstOrDefaultAsync(Expression);
            return obj;
        }

        public async Task Insert(T entity)
        {
            try
            {
                if (entity == null)
                {
                    throw new ArgumentNullException("entity");
                }


                _ = Entities.Add(entity);

                _ = await _context.SaveChangesAsync();
            }
            catch (ValidationException dbEx)
            {
                Exception fail = new Exception(dbEx.ValidationResult.ErrorMessage, dbEx);
                throw fail;
            }

        }

        public async Task Update(T entity)
        {
            try
            {
                if (entity == null)
                {
                    throw new ArgumentNullException("entity");
                }

                _ = Entities.Attach(entity);

                EntityEntry<T> entry = _context.Entry(entity);
                entry.State = EntityState.Modified;
                _ = await _context.SaveChangesAsync();
            }
            catch (ValidationException dbEx)
            {
                Exception fail = new Exception(dbEx.ValidationResult.ErrorMessage, dbEx);
                throw fail;
            }
        }

        public async Task Delete(T entity)
        {
            try
            {
                if (entity == null)
                {
                    throw new ArgumentNullException("entity");
                }
                _ = Entities.Remove(entity);
                _context.Entry(entity).State = EntityState.Deleted;
                _ = await _context.SaveChangesAsync();

            }
            catch (ValidationException dbEx)
            {
                Exception fail = new Exception(dbEx.ValidationResult.ErrorMessage, dbEx);
                throw fail;
            }

        }

         public IQueryable<T> SearchFor(Expression<Func<T, bool>> predicate, bool Easyload = true)
        {
            try
            {
                if (predicate == null)
                {
                    throw new ArgumentNullException("entity");
                }
                return Entities.Where(predicate);
            }
            catch (ValidationException dbEx)
            {
                Exception fail = new Exception(dbEx.ValidationResult.ErrorMessage, dbEx);
                throw fail;
            }

        }
    }
}
