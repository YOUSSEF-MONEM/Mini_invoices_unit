using System;
using System.Collections.Generic;
using System.Text;

namespace Invoices.Core.InterfaceRepositories
{
    public interface IBaseRepository<T> where T : class
    {
        Task<T?> AddAsync(T entity);
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T?>> ViewAllAsync(int page = 1, int pageSize = 20);
        Task<bool> DeleteAsync(T entity);
        Task<T?> ViewByIdAsync(int id);
    }
}
