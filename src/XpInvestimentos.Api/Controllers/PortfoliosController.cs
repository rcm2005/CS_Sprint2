using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using XpInvestimentos.Api.Models;
using XpInvestimentos.Api.Repositories;

namespace XpInvestimentos.Api.Controllers;

/// <summary>
/// Controller responsável pelo CRUD de carteiras associadas a um cliente.
/// </summary>
[ApiController]
[Route("api/clients/{clientId:int}/[controller]")]
// Requer autenticação para manipular carteiras
[Microsoft.AspNetCore.Authorization.Authorize]
public class PortfoliosController : ControllerBase
{
    private readonly IPortfolioRepository _portfolioRepo;
    private readonly IRepository<Client> _clientRepo;

    public PortfoliosController(IPortfolioRepository portfolioRepo, IRepository<Client> clientRepo)
    {
        _portfolioRepo = portfolioRepo;
        _clientRepo = clientRepo;
    }

    // DTO de entrada para criação/atualização de carteira (evita exigir Client no body)
    public class PortfolioCreateDto
    {
        [System.ComponentModel.DataAnnotations.Required]
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    /// <summary>
    /// Lista todas as carteiras de um cliente.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Portfolio>>> GetPortfolios(int clientId)
    {
        var client = await _clientRepo.GetByIdAsync(clientId);
        if (client is null)
        {
            return NotFound("Cliente não encontrado");
        }
        var portfolios = await _portfolioRepo.ListByClientAsync(clientId);
        return Ok(portfolios);
    }

    /// <summary>
    /// Obtém uma carteira específica de um cliente.
    /// </summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Portfolio>> GetPortfolio(int clientId, int id)
    {
        var client = await _clientRepo.GetByIdAsync(clientId);
        if (client is null)
        {
            return NotFound("Cliente não encontrado");
        }
        var portfolio = await _portfolioRepo.GetByIdAsync(id);
        if (portfolio is null || portfolio.ClientId != clientId)
        {
            return NotFound("Carteira não encontrada");
        }
        return Ok(portfolio);
    }

    /// <summary>
    /// Cria uma nova carteira para o cliente.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Portfolio>> CreatePortfolio(int clientId, [FromBody] PortfolioCreateDto dto)
    {
        var client = await _clientRepo.GetByIdAsync(clientId);
        if (client is null)
        {
            return NotFound("Cliente não encontrado");
        }
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var portfolio = new Portfolio
        {
            Id = 0,
            ClientId = clientId,
            Name = dto.Name,
            Description = dto.Description
        };

        var created = await _portfolioRepo.AddAsync(portfolio);
        return CreatedAtAction(nameof(GetPortfolio), new { clientId, id = created.Id }, created);
    }

    /// <summary>
    /// Atualiza uma carteira existente.
    /// </summary>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePortfolio(int clientId, int id, [FromBody] PortfolioCreateDto dto)
    {
        var client = await _clientRepo.GetByIdAsync(clientId);
        if (client is null)
        {
            return NotFound("Cliente não encontrado");
        }
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var existing = await _portfolioRepo.GetByIdAsync(id);
        if (existing is null || existing.ClientId != clientId)
        {
            return NotFound("Carteira não encontrada");
        }

        existing.Name = dto.Name;
        existing.Description = dto.Description;

        await _portfolioRepo.UpdateAsync(existing);
        return NoContent();
    }

    /// <summary>
    /// Remove uma carteira de um cliente.
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePortfolio(int clientId, int id)
    {
        var existing = await _portfolioRepo.GetByIdAsync(id);
        if (existing is null || existing.ClientId != clientId)
        {
            return NotFound("Carteira não encontrada");
        }
        await _portfolioRepo.DeleteAsync(id);
        return NoContent();
    }
}