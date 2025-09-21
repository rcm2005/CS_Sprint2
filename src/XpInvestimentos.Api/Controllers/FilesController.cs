using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http; // Necessário para IFormFile
using XpInvestimentos.Api.Models;
using XpInvestimentos.Api.Repositories;

namespace XpInvestimentos.Api.Controllers

    ///
{

    /// endpoints para exportar/importar dados joson e txt

    [ApiController]
    [Route("api/[controller]")]
// Endpoints de arquivos exigem autenticação
[Microsoft.AspNetCore.Authorization.Authorize]
    public class FilesController : ControllerBase
    {
        private readonly IRepository<Client> _clients;
        private readonly IPortfolioRepository _portfolios;

        public FilesController(IRepository<Client> clients, IPortfolioRepository portfolios)
        {
            _clients = clients;
            _portfolios = portfolios;
        }


        // Exporta todos os clientes e carteiras em um único JSON.

        [HttpGet("export/json")]
        public async Task<IActionResult> ExportJson()
        {
            var allClients = await _clients.GetAllAsync();
            var list = new List<object>();

            foreach (var c in allClients)
            {
                var pf = await _portfolios.ListByClientAsync(c.Id);
                list.Add(new
                {
                    client = new
                    {
                        c.Id,
                        c.Name,
                        c.Email,
                        c.Phone
                    },
                    portfolios = pf.Select(p => new
                    {
                        p.Id,
                        p.ClientId,
                        p.Name,
                        p.Description
                    }).ToList()
                });
            }

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };

            var payload = JsonSerializer.SerializeToUtf8Bytes(list, options);
            var fileName = $"backup_clients_portfolios.json";
            return File(payload, "application/json", fileName);
        }


        /// Exporta um relatório de texto simples (TXT) com clientes e suas carteiras.

        [HttpGet("export/txt")]
        public async Task<IActionResult> ExportTxt()
        {
            var sb = new StringBuilder();
            var allClients = await _clients.GetAllAsync();

            foreach (var c in allClients)
            {
                sb.AppendLine($"Cliente {c.Id}: {c.Name} | Email: {c.Email} | Fone: {c.Phone}");
                var pf = await _portfolios.ListByClientAsync(c.Id);
                if (pf.Any())
                {
                    foreach (var p in pf)
                    {
                        sb.AppendLine($"  - Carteira {p.Id}: {p.Name}");
                        if (!string.IsNullOrWhiteSpace(p.Description))
                            sb.AppendLine($"    Objetivo: {p.Description}");
                    }
                }
                else
                {
                    sb.AppendLine("  (sem carteiras)");
                }
                sb.AppendLine();
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            var fileName = "relatorio_clientes_carteiras.txt";
            return File(bytes, "text/plain; charset=utf-8", fileName);
        }


        // !!!ATENÇÃO, AVISO!!!
        /// <summary>
        /// Importa um JSON multipart/form-data no formato exportado pelo endpoint /export/json.
        /// A anotação [Consumes] informa ao swagger que esta ação recebe um arquivo.
        /// Toma cuidado pra não usar o [FromForm] em conjunto com IFormFile, pois isso causa erro na geração
        /// do swagger... O ASP.NET Core faz o binding automaticamente a partir do form-data.
        /// </summary>
        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(10 * 1024 * 1024)]
        public async Task<IActionResult> ImportJson(IFormFile file)
        {
            if (file is null || file.Length == 0)
                return BadRequest("Arquivo não enviado ou vazio.");

            string json;
            using (var stream = file.OpenReadStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
                json = await reader.ReadToEndAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };

            List<ImportEnvelope>? envelopes;
            try
            {
                envelopes = JsonSerializer.Deserialize<List<ImportEnvelope>>(json, options);
            }
            catch (JsonException)
            {
                return BadRequest("JSON inválido.");
            }

            if (envelopes is null || envelopes.Count == 0)
                return BadRequest("JSON vazio ou em formato inesperado.");

            var importedClients = 0;
            foreach (var env in envelopes)
            {
                if (env.Client is null) continue;

                // Zera IDs para evitar colisão e deixar o EF gerar novas chaves
                env.Client.Id = 0;
                if (env.Portfolios != null)
                {
                    foreach (var p in env.Portfolios)
                    {
                        p.Id = 0;
                        p.ClientId = 0; // EF vai setar quando anexado ao Client.Portfolios
                    }
                    env.Client.Portfolios = env.Portfolios;
                }

                await _clients.AddAsync(env.Client);
                importedClients++;
            }

            return Ok(new { imported = importedClients });
        }

        // DTO usado apenas para import; espelha o JSON exportado
        private sealed class ImportEnvelope
        {
            public Client? Client { get; set; }
            public List<Portfolio>? Portfolios { get; set; }
        }
    }
}
