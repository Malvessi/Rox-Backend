using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using StockManager.Domain.Enums;

namespace StockManager.Domain.Entities;

[Table("StockMovements")] // nome da tabela no banco
public class StockMovement
{
    [Key] // chave primária
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required] // chave estrangeira obrigatória
    public int ProductId { get; set; }

    [ForeignKey("ProductId")]
    public Product Product { get; set; } = null!;

    [Required]
    public MovementType Type { get; set; } // enum mapeado como int por padrão

    [Required]
    public int Quantity { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public string Reason { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;

    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
