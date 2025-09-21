using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using XpInvestimentos.Api.Data;

namespace XpInvestimentos.Api.Repositories
{

    /// Implementação de repositório usando EF Core.
    /// Classe genérica que pode ser utilizada para qualquer entidade (client, portifolio..)


    public class Repository<T> : IRepository<T> where T : class
    {
        private readonly AppDbContext _db;

        public Repository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            // Para entidades com PK simples "Id"
            return await _db.Set<T>().FindAsync(id);
        }

        public async Task<List<T>> GetAllAsync()        // <- implementação que faltava...
        {
            return await _db.Set<T>()
                            .AsNoTracking()
                            .ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            _db.Set<T>().Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            _db.Set<T>().Update(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await GetByIdAsync(id);
            if (entity is null) return;

            _db.Set<T>().Remove(entity);
            await _db.SaveChangesAsync();
        }
    }
}
