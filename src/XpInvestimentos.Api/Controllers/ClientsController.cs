using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.Threading.Tasks;
using XpInvestimentos.Api.Models;
using XpInvestimentos.Api.Repositories;

namespace XpInvestimentos.Api.Controllers;


// Controller responsável pelo CRUD de clientes.

[ApiController]
[Route("api/[controller]")]
// Requer autenticação para qualquer operação sobre clientes
[Microsoft.AspNetCore.Authorization.Authorize]
public class ClientsController : ControllerBase
{
    private readonly IRepository<Client> _clientRepo;

    public ClientsController(IRepository<Client> clientRepo)
    {
        _clientRepo = clientRepo;
    }

    /// <summary>
    /// Lista todos os clientes cadastrados.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<List<Client>>> GetClients()
    {
        // Usa GetAllAsync definido no repositório genérico. Evita usar o método inexistente ListAsync, que causava erro de compilação.
        var clients = await _clientRepo.GetAllAsync();
        return Ok(clients);
    }

 
    // Obtém um cliente pelo seu ID.

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Client>> GetClient(int id)
    {
        var client = await _clientRepo.GetByIdAsync(id);
        if (client is null)
        {
            return NotFound();
        }
        return Ok(client);
    }


    //Cria um novo cliente.
    [HttpPost]
    public async Task<ActionResult<Client>> CreateClient([FromBody] Client client)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        var created = await _clientRepo.AddAsync(client);
        return CreatedAtAction(nameof(GetClient), new { id = created.Id }, created);
    }



    // Atualiza um cliente existente.


    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateClient(int id, [FromBody] Client update)
    {
        if (id != update.Id)
        {
            return BadRequest("ID da rota não corresponde ao corpo da requisição");
        }
        var existing = await _clientRepo.GetByIdAsync(id);
        if (existing is null)
        {
            return NotFound();
        }
        existing.Name = update.Name;
        existing.Email = update.Email;
        existing.Phone = update.Phone;
        await _clientRepo.UpdateAsync(existing);
        return NoContent();
    }


    // Remove um cliente pelo ID.  As carteiras associadas serão removidas em cascata.

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteClient(int id)
    {
        // Verifica se o cliente existe antes de remover, para retornar 404 caso não exista.
        var existing = await _clientRepo.GetByIdAsync(id);
        if (existing is null)
        {
            return NotFound();
        }
        await _clientRepo.DeleteAsync(id);
        return NoContent();
    }
}