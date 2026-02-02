using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Contracts
{
    public interface IRepositoryBase<T>
    {
        IQueryable<T> ListAll(bool trackChanges); 
        IQueryable<T> ListByCondition(Expression<Func<T, bool>> expression, bool trackChanges);
        Task<bool> Create(T entity); 
        Task<bool> Update(T entity); 
        ValueTask<bool> UpdateRange(List<T> entities);
        Task<bool> Delete(T entity);
    }
}
