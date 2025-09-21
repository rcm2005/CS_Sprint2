using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XpInvestimentos.Api.Models;

/// <summary>
/// Entidade que representa uma carteira de investimentos associada a um cliente.
/// </summary>
public class Portfolio
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [ForeignKey(nameof(Client))]
    public int ClientId { get; set; }

    /// <summary>
    /// Navegação para o cliente dono da carteira.
    /// </summary>
    public Client Client { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [MaxLength(500)]
    public string? Description { get; set; }
}