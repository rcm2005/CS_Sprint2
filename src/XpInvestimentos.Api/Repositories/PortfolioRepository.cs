using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using XpInvestimentos.Api.Data;
using XpInvestimentos.Api.Models;

namespace XpInvestimentos.Api.Repositories;



///implementação especializada do repositório de carteiras, permitindo filtrar por cliente.


public class PortfolioRepository : Repository<Portfolio>, IPortfolioRepository
{
    private readonly AppDbContext _db;

    /// <summary>
    /// Construtor que recebe o contexto e passa para a base, além de armazenar o contexto
    /// localmente para consultas específicas.
    /// </summary>
    /// <param name="db">Contexto de banco de dados</param>
    public PortfolioRepository(AppDbContext db) : base(db)
    {
        _db = db;
    }





    public async Task<List<Portfolio>> ListByClientAsync(int clientId)
    {
        // Usa o contexto armazenado localmente para filtrar por ClientId.
        return await _db.Portfolios
            .AsNoTracking()
            .Where(p => p.ClientId == clientId)
            .ToListAsync();

            
    }
}