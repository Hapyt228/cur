using System.Collections.Generic;
using System.Threading.Tasks;

namespace Kursah.Data.Interfaces
{
    // T - это тип сущности (например, Tram, Tenant)
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(object id);
        Task AddAsync(T entity);
        void Update(T entity);
        void Remove(T entity);
        Task SaveChangesAsync();
    }
}