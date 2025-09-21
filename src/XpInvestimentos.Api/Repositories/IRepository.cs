using System.Collections.Generic;
using System.Threading.Tasks;

namespace XpInvestimentos.Api.Repositories
{

    /// Contrato genérico de repositório para CRUD.

    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();          // <- método exigido pelo filesController toma cuidado
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task DeleteAsync(int id);
    }
}
