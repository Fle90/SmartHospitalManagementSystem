using SmartHospitalSystem.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SmartHospitalSystem.Core.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<int> CountAsync(Expression<Func<T, bool>> filter = null);
        Task AddAsync(T Model);
        Task AddRangeAsync(IEnumerable<T> Models);
        Task UpdateAsync(T Model);
        Task DeleteAsync(T Model);
        Task DeleteRangeAsync(IEnumerable<T> values);
        //Task<T> GetByIdAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] Includes);
        Task<T> GetByIdAsync(Expression<Func<T, bool>> filter, Func<IQueryable<T>, IQueryable<T>> includeFunc = null);
        //Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] Includes);
        Task<PaginationResult<T>> GetAllAsync(Expression<Func<T, bool>> filter = null, PaginationParams? paginationParams = null , Func<IQueryable<T>, IQueryable<T>> includeFunc = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);
        Task SaveAsync();

    }
}
