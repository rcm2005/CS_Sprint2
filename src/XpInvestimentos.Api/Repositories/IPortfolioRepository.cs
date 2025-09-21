using XpInvestimentos.Api.Models;

namespace XpInvestimentos.Api.Repositories;


/// Interface especializada para carteiras.  Além das operações básicas, possui um método
/// 
/// para listar carteiras de um cliente específico.



public interface IPortfolioRepository : IRepository<Portfolio>
{

    /// Lista todas as carteiras pertencentes a um cliente.

    Task<List<Portfolio>> ListByClientAsync(int clientId);
}