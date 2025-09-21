using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IO;
using System.Text.Json.Serialization;
using XpInvestimentos.Api.Data;
using XpInvestimentos.Api.Repositories;

var builder = WebApplication.CreateBuilder(args);

// configurações de serviços
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Ignora ciclos de referência Client -> portfolio -> client
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

// Configura o DbContext com SQLite.  A string de conexão é carregada de appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var conn = builder.Configuration.GetConnectionString("DefaultConnection");
    // se não houver string configurada ele usa o caminho padrão
    conn ??= "Data Source=data/database.db";
    // garante a existência da pasta
    var dataDir = Path.GetDirectoryName(conn.Replace("Data Source=", string.Empty));
    if (!string.IsNullOrWhiteSpace(dataDir))
    {
        Directory.CreateDirectory(dataDir);
    }
    options.UseSqlite(conn);
});

//registrando repositorios
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

builder.Services.AddScoped<IPortfolioRepository, PortfolioRepository>();

// configuração de autenticação jwt //(cuidado com a senha aqui)
var jwtKey = builder.Configuration["Jwt:Key"] ?? "super_secret_key_12345";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "XpInvestimentosApi";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

// ajusta o swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Habilita Swagger em ambiente de desenvolviment
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();

// Ordem: autenticação antes de autorização
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();



// Garante a criação do banco e das tabelas.
// Usa EnsureCreated para evitar problema em cenários sem migrações.
// Em projetos oficiais se usa migração explícita (Migrate).

// 📘 Analogia simples:
// Imagine que seu banco é um caderno de anotações:
//
// EnsureCreated() é como falar:
// "Se eu ainda não tiver um caderno, compra um novo em branco e escreve o índice inicial.
//  Se já tiver, deixa do jeito que está."
//
// Migrate() é como falar:
// "Se eu já tenho o caderno, compara minhas anotações antigas com o modelo atual
//  e adiciona/atualiza as páginas necessárias sem apagar o que já está escrito."

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    
    db.Database.EnsureCreated();
}

app.Run();