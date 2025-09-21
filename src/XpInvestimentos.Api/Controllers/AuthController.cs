using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using XpInvestimentos.Api.Models;
using XpInvestimentos.Api.Repositories;

namespace XpInvestimentos.Api.Controllers;

/// <summary>
/// Controlador responsável por autenticação (registro e login).
/// Ao registrar, cria um usuário com nome de usuário e senha (armazenada como hash).
/// Ao efetuar login com credenciais válidas, retorna um token JWT para uso nas demais rotas.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IRepository<User> _users;
    private readonly IConfiguration _config;

    public AuthController(IRepository<User> users, IConfiguration config)
    {
        _users = users;
        _config = config;
    }

    /// <summary>
    /// Registra um novo usuário.  Retorna 400 se o nome de usuário já existir.
    /// </summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        // verifica duplicidade de username
        var all = await _users.GetAllAsync();
        if (all.Any(u => u.Username == request.Username))
        {
            return BadRequest("Nome de usuário já cadastrado.");
        }

        var user = new User
        {
            Username = request.Username,
            PasswordHash = HashPassword(request.Password)
        };

        await _users.AddAsync(user);
        return Ok(new { message = "Usuário registrado com sucesso." });
    }

    /// <summary>
    /// Efetua login de um usuário.  Retorna um token JWT se as credenciais estiverem corretas.
    /// </summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var all = await _users.GetAllAsync();
        var user = all.FirstOrDefault(u => u.Username == request.Username);
        if (user is null || !VerifyPassword(request.Password, user.PasswordHash))
        {
            return Unauthorized("Usuário ou senha inválidos.");
        }

        var token = GenerateJwtToken(user);
        return Ok(new { token });
    }

    private string GenerateJwtToken(User user)
    {
        var issuer = _config["Jwt:Issuer"] ?? "XpInvestimentosApi";
        var key = _config["Jwt:Key"] ?? "super_secret_key_12345";

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username)
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: issuer,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(6),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
    }

    private string HashPassword(string password)
    {
        // Usa SHA256 para criar um hash simples.  Em aplicações reais, considere usar BCrypt ou Argon2.
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private bool VerifyPassword(string password, string hash)
    {
        return HashPassword(password) == hash;
    }

    public record RegisterRequest(string Username, string Password);
    public record LoginRequest(string Username, string Password);
}