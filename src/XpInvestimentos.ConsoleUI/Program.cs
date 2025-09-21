using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace XpInvestimentos.ConsoleUI;

internal class Program
{
    private static readonly HttpClient http = new();
    private static string? _token;
    private const string BaseUrl = "http://localhost:5000"; // ajuste conforme a porta configurada

    private static async Task Main()
    {
        Console.WriteLine("XP Investimentos - Interface de Console\n");
        http.BaseAddress = new Uri(BaseUrl);
        while (true)
        {
            if (_token is null)
            {
                await ShowAuthMenu();
            }
            else
            {
                await ShowMainMenu();
            }
        }
    }

    private static async Task ShowAuthMenu()
    {
        Console.WriteLine("\n=== Autenticação ===");
        Console.WriteLine("1. Registrar");
        Console.WriteLine("2. Login");
        Console.WriteLine("0. Sair");
        Console.Write("Escolha uma opção: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                await Register();
                break;
            case "2":
                await Login();
                break;
            case "0":
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Opção inválida.");
                break;
        }
    }

    private static async Task Register()
    {
        Console.Write("Usuário: ");
        var username = Console.ReadLine()?.Trim();
        Console.Write("Senha: ");
        var password = ReadPassword();
        var payload = JsonSerializer.Serialize(new { username, password });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await http.PostAsync("/api/auth/register", content);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("\nUsuário registrado com sucesso.\n");
        }
        else
        {
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"\nFalha ao registrar: {response.StatusCode} - {body}\n");
        }
    }

    private static async Task Login()
    {
        Console.Write("Usuário: ");
        var username = Console.ReadLine()?.Trim();
        Console.Write("Senha: ");
        var password = ReadPassword();
        var payload = JsonSerializer.Serialize(new { username, password });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await http.PostAsync("/api/auth/login", content);
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"\nFalha no login: {(int)response.StatusCode} {response.ReasonPhrase}\n{errorBody}\n");
            return;
        }
        var body = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(body);
        if (doc.RootElement.TryGetProperty("token", out var tokenElement))
        {
            _token = tokenElement.GetString();
            http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            Console.WriteLine("\nLogin efetuado. Token atribuído.\n");
        }
        else
        {
            Console.WriteLine("\nResposta inesperada durante o login.\n");
        }
    }

    private static async Task ShowMainMenu()
    {
        Console.WriteLine("\n=== Menu Principal ===");
        Console.WriteLine("1. Listar clientes");
        Console.WriteLine("2. Cadastrar cliente");
        Console.WriteLine("3. Atualizar cliente");
        Console.WriteLine("4. Remover cliente");
        Console.WriteLine("5. Listar carteiras de um cliente");
        Console.WriteLine("6. Cadastrar carteira");
        Console.WriteLine("7. Atualizar carteira");
        Console.WriteLine("8. Remover carteira");
        Console.WriteLine("9. Exportar dados (JSON)");
        Console.WriteLine("10. Exportar dados (TXT)");
        Console.WriteLine("11. Importar dados de JSON");
        Console.WriteLine("12. Logout");
        Console.WriteLine("0. Sair");
        Console.Write("Escolha uma opção: ");
        var choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                await ListClients();
                break;
            case "2":
                await CreateClient();
                break;
            case "3":
                await UpdateClient();
                break;
            case "4":
                await DeleteClient();
                break;
            case "5":
                await ListPortfolios();
                break;
            case "6":
                await CreatePortfolio();
                break;
            case "7":
                await UpdatePortfolio();
                break;
            case "8":
                await DeletePortfolio();
                break;
            case "9":
                await ExportData("json");
                break;
            case "10":
                await ExportData("txt");
                break;
            case "11":
                await ImportData();
                break;
            case "12":
                _token = null;
                http.DefaultRequestHeaders.Authorization = null;
                Console.WriteLine("Logout realizado.\n");
                break;
            case "0":
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("Opção inválida.");
                break;
        }
    }

    private static async Task ListClients()
    {
        var response = await http.GetAsync("/api/clients");
        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"Erro: {response.StatusCode}");
            return;
        }
        var body = await response.Content.ReadAsStringAsync();
        var clients = JsonSerializer.Deserialize<List<Client>>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        Console.WriteLine("\nClientes:");
        if (clients is null || clients.Count == 0)
        {
            Console.WriteLine("(vazio)");
            return;
        }
        foreach (var c in clients)
        {
            Console.WriteLine($"Id={c.Id} | Nome={c.Name} | Email={c.Email} | Telefone={c.Phone}");
        }
    }

    private static async Task CreateClient()
    {
        Console.Write("Nome: ");
        var name = Console.ReadLine()?.Trim();
        Console.Write("Email: ");
        var email = Console.ReadLine()?.Trim();
        Console.Write("Telefone: ");
        var phone = Console.ReadLine()?.Trim();
        var payload = JsonSerializer.Serialize(new { Name = name, Email = email, Phone = phone });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await http.PostAsync("/api/clients", content);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Cliente criado com sucesso.");
        }
        else
        {
            Console.WriteLine($"Erro ao criar cliente: {response.StatusCode}");
        }
    }

    private static async Task UpdateClient()
    {
        Console.Write("ID do cliente a atualizar: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        Console.Write("Nome: ");
        var name = Console.ReadLine()?.Trim();
        Console.Write("Email: ");
        var email = Console.ReadLine()?.Trim();
        Console.Write("Telefone: ");
        var phone = Console.ReadLine()?.Trim();
        var payload = JsonSerializer.Serialize(new { Id = id, Name = name, Email = email, Phone = phone });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await http.PutAsync($"/api/clients/{id}", content);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Cliente atualizado.");
        }
        else
        {
            Console.WriteLine($"Falha ao atualizar: {response.StatusCode}");
        }
    }

    private static async Task DeleteClient()
    {
        Console.Write("ID do cliente a remover: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        var response = await http.DeleteAsync($"/api/clients/{id}");
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Cliente removido.");
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine("Cliente não encontrado.");
        }
        else
        {
            Console.WriteLine($"Falha ao remover: {response.StatusCode}");
        }
    }

    private static async Task ListPortfolios()
    {
        Console.Write("ID do cliente: ");
        if (!int.TryParse(Console.ReadLine(), out var clientId))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        var response = await http.GetAsync($"/api/clients/{clientId}/portfolios");
        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"Erro: {response.StatusCode}");
            return;
        }
        var body = await response.Content.ReadAsStringAsync();
        var portfolios = JsonSerializer.Deserialize<List<Portfolio>>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        Console.WriteLine("\nCarteiras:");
        if (portfolios is null || portfolios.Count == 0)
        {
            Console.WriteLine("(vazio)");
            return;
        }
        foreach (var p in portfolios)
        {
            Console.WriteLine($"Id={p.Id} | Nome={p.Name} | Descrição={p.Description}");
        }
    }

    private static async Task CreatePortfolio()
    {
        Console.Write("ID do cliente: ");
        if (!int.TryParse(Console.ReadLine(), out var clientId))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        Console.Write("Nome da carteira: ");
        var name = Console.ReadLine()?.Trim();
        Console.Write("Descrição (objetivo): ");
        var description = Console.ReadLine()?.Trim();
        var payload = JsonSerializer.Serialize(new { name = name, description = description });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await http.PostAsync($"/api/clients/{clientId}/portfolios", content);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Carteira criada com sucesso.");
        }
        else
        {
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Erro ao criar carteira: {(int)response.StatusCode} {response.ReasonPhrase}");
            if (!string.IsNullOrWhiteSpace(body))
            {
                Console.WriteLine("Detalhes: " + body);
            }
        }
    }

    private static async Task UpdatePortfolio()
    {
        Console.Write("ID do cliente: ");
        if (!int.TryParse(Console.ReadLine(), out var clientId))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        Console.Write("ID da carteira: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        Console.Write("Nome da carteira: ");
        var name = Console.ReadLine()?.Trim();
        Console.Write("Descrição (objetivo): ");
        var description = Console.ReadLine()?.Trim();
        var payload = JsonSerializer.Serialize(new { name = name, description = description });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");
        var response = await http.PutAsync($"/api/clients/{clientId}/portfolios/{id}", content);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Carteira atualizada.");
        }
        else
        {
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Erro ao atualizar carteira: {(int)response.StatusCode} {response.ReasonPhrase}");
            if (!string.IsNullOrWhiteSpace(body))
            {
                Console.WriteLine("Detalhes: " + body);
            }
        }
    }

    private static async Task DeletePortfolio()
    {
        Console.Write("ID do cliente: ");
        if (!int.TryParse(Console.ReadLine(), out var clientId))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        Console.Write("ID da carteira a remover: ");
        if (!int.TryParse(Console.ReadLine(), out var id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }
        var response = await http.DeleteAsync($"/api/clients/{clientId}/portfolios/{id}");
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Carteira removida.");
        }
        else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine("Carteira não encontrada.");
        }
        else
        {
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Erro ao remover carteira: {(int)response.StatusCode} {response.ReasonPhrase}");
            if (!string.IsNullOrWhiteSpace(body))
            {
                Console.WriteLine("Detalhes: " + body);
            }
        }
    }

    private static async Task ExportData(string type)
    {
        string route = type == "json" ? "/api/files/export/json" : "/api/files/export/txt";
        var response = await http.GetAsync(route);
        if (!response.IsSuccessStatusCode)
        {
            Console.WriteLine($"Erro ao exportar: {response.StatusCode}");
            return;
        }
        var data = await response.Content.ReadAsByteArrayAsync();
        Console.Write("Digite o caminho do arquivo para salvar (incluir extensão): ");
        var path = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(path))
        {
            Console.WriteLine("Caminho inválido.");
            return;
        }
        await File.WriteAllBytesAsync(path, data);
        Console.WriteLine("Arquivo exportado para " + path);
    }

    private static async Task ImportData()
    {
        Console.Write("Digite o caminho do arquivo JSON para importar: ");
        var path = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }
        var content = new MultipartFormDataContent();
        var fileStream = File.OpenRead(path);
        var fileContent = new StreamContent(fileStream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        content.Add(fileContent, "file", Path.GetFileName(path));
        var response = await http.PostAsync("/api/files/import", content);
        fileStream.Dispose();
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("Dados importados com sucesso.");
        }
        else
        {
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Erro na importação: {response.StatusCode} - {body}");
        }
    }

    private static string ReadPassword()
    {
        var pwd = new StringBuilder();
        ConsoleKeyInfo key;
        do
        {
            key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Backspace && pwd.Length > 0)
            {
                pwd.Length--;
                Console.Write("\b \b");
            }
            else if (!char.IsControl(key.KeyChar))
            {
                pwd.Append(key.KeyChar);
                Console.Write("*");
            }
        } while (key.Key != ConsoleKey.Enter);
        Console.WriteLine();
        return pwd.ToString();
    }

    // Representações simplificadas das entidades para desserialização
    private record Client
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
    private record Portfolio
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}