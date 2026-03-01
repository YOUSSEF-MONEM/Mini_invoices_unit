using Invoices.Core.EntityEnterface;
using Invoices.Core.InterfaceRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Infrastructure.Repositories
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class, IEntity
    {
        protected readonly InvoicesDbContext _dbContext;

        public BaseRepository(InvoicesDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public virtual async Task<T?> AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            return entity;
        }

        public virtual async Task<bool> DeleteAsync(T entity)
        {
            _dbContext.Set<T>().Remove(entity);
            return true;
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public virtual async Task<IEnumerable<T?>> ViewAllAsync(int page = 1, int pageSize = 10)
        {
            return await _dbContext.Set<T>()
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public virtual async Task<T?> ViewByIdAsync(int id)
        {
            return await _dbContext.Set<T>()
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
