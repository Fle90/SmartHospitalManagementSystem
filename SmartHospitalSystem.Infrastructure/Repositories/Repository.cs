using Microsoft.EntityFrameworkCore;
using SmartHospitalSystem.Core.Interfaces;
using SmartHospitalSystem.Core.Models;
using SmartHospitalSystem.Infrastructure.ApplicationDbContext;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace SmartHospitalSystem.Infrastructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly HospitalDbContext context;

        public Repository(HospitalDbContext context)
        {
            this.context = context;
        }
        public async Task AddAsync(T model)
        {
            await context.Set<T>().AddAsync(model) ;
        }


        public async Task DeleteAsync(T model)
        {
            context.Set<T>().Remove(model);
            await context.SaveChangesAsync();
        }

        public async Task  UpdateAsync(T model)
        {
             context.Set<T>().Update(model);
             await context.SaveChangesAsync();
        }

        public async Task SaveAsync()
        {
            await context.SaveChangesAsync();
        }

        //public async Task<T> GetByIdAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] Includes)
        //{
        //    IQueryable<T> values = context.Set<T>();
        //    foreach (var include in Includes)
        //    {
        //        values = values.Include(include);
        //    }
        //    return await values.FirstOrDefaultAsync(predicate);
        //}
        public async Task<T> GetByIdAsync(Expression<Func<T, bool>> filter,Func<IQueryable<T>, IQueryable<T>> includeFunc = null)
        {
            IQueryable<T> query = context.Set<T>();

            if (includeFunc != null)
                query = includeFunc(query);

            return await query.FirstOrDefaultAsync(filter);
        }

        //public async Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] Includes)
        //{
        //    IQueryable<T> values = context.Set<T>();
        //    foreach (var include in Includes)
        //    {
        //        values = values.Include(include);
        //    }
        //    return await values.ToListAsync();
        //}
        public async Task<PaginationResult<T>> GetAllAsync(Expression<Func<T, bool>> filter = null, 
            PaginationParams? paginationParams = null, Func<IQueryable<T>, IQueryable<T>> includeFunc = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null)
        {
            IQueryable<T> query = context.Set<T>();

            if (includeFunc != null)
                query = includeFunc(query);
            if (orderBy != null)
                query = orderBy(query);
            if (filter != null)
                query = query.Where(filter);
            var totalItems = await query.CountAsync();
            List<T> items;
            if (paginationParams == null)
            {
               
                items = await query.ToListAsync();
            }
            else
            {
                
                items = await query.Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                                   .Take(paginationParams.PageSize)
                                   .ToListAsync();
            }
            return new PaginationResult<T>
            {
                Data = items,
                TotalCount = totalItems,
                PageNumber = paginationParams?.PageNumber ?? 1,
                PageSize = paginationParams?.PageSize ?? totalItems
            };
        }



        public async Task AddRangeAsync(IEnumerable<T> Models)
        {
            await context.Set<T>().AddRangeAsync(Models);
        }

        public Task<int> CountAsync(Expression<Func<T, bool>> filter = null)
        {
            if (filter != null)
            {
                return context.Set<T>().CountAsync(filter);
            }
            return context.Set<T>().CountAsync();
        }

        public async Task DeleteRangeAsync(IEnumerable<T> values)
        {
            context.Set<T>().RemoveRange(values);
            await context.SaveChangesAsync();
        }
    }
}
