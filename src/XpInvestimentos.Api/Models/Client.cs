using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace XpInvestimentos.Api.Models;

/// <summary>
/// Entidade que representa um cliente cadastrado no sistema.
/// </summary>
public class Client
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [EmailAddress]
    [MaxLength(100)]
    public string? Email { get; set; }

    [MaxLength(50)]
    public string? Phone { get; set; }

    public ICollection<Portfolio> Portfolios { get; set; } = new List<Portfolio>();
}