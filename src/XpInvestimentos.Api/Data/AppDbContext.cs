using Microsoft.EntityFrameworkCore;
using XpInvestimentos.Api.Models;

namespace XpInvestimentos.Api.Data;


/// representa o contexto de banco de dados da aplicação usa sqlite como provedor de armazenamento.

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Portfolio> Portfolios => Set<Portfolio>();


    /// Conjunto de usuários registrados utilizados para autenticação

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // Configura relacionamento (um para muitos) entre Client e Portfolio, com exclusão em cascata
        builder.Entity<Client>()
            .HasMany(c => c.Portfolios)
            .WithOne(p => p.Client)
            .HasForeignKey(p => p.ClientId)
            .OnDelete(DeleteBehavior.Cascade);

        // Garante que o nome de usuário seja único
        builder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}