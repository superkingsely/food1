using Contracts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public abstract class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected internal RepositoryContext RepositoryContext;
        public RepositoryBase(RepositoryContext repositoryContext) => RepositoryContext = repositoryContext;

        public IQueryable<T> ListAll(bool trackChanges) => !trackChanges ? RepositoryContext.Set<T>()
            .AsNoTracking() : RepositoryContext.Set<T>(); 

        public IQueryable<T> ListByCondition(Expression<Func<T, bool>> expression, bool trackChanges) => !trackChanges ? RepositoryContext.Set<T>()
            .Where(expression)
            .AsNoTracking() :
            RepositoryContext.Set<T>()
            .Where(expression);

        public async Task<T> FindByCondition(Expression<Func<T, bool>> expression, bool trackChanges) => !trackChanges ? await RepositoryContext.Set<T>()
            .AsNoTracking()
            .FirstOrDefaultAsync(expression) :
            await RepositoryContext.Set<T>()
            .FirstOrDefaultAsync(expression);

        public async Task<bool> Create(T entity)
        {
            await RepositoryContext.Set<T>().AddAsync(entity);
            return await RepositoryContext.SaveChangesAsync() > 0;
        }

        public async ValueTask<bool> AddRangeAsync(List<T> entity) 
        {
            await RepositoryContext.Set<T>().AddRangeAsync(entity);
            return await RepositoryContext.SaveChangesAsync() > 0;
        }
        public async Task<bool> Update(T entity)
        {
            RepositoryContext.Set<T>().Update(entity);
            return await RepositoryContext.SaveChangesAsync() > 0;
        }
        public async ValueTask<bool> UpdateRange(List<T> entities)
        {
            RepositoryContext.UpdateRange(entities);
            return await RepositoryContext.SaveChangesAsync() > 0;
        }
        public async Task<bool> Delete(T entity)
        {
            RepositoryContext.Set<T>().Remove(entity);
            return await RepositoryContext.SaveChangesAsync() > 0;
        }
        public async Task<bool> DeleteRange(List<T> entity)
        {
            RepositoryContext.Set<T>().RemoveRange(entity);
            return await RepositoryContext.SaveChangesAsync() > 0;
        }
    }
}
