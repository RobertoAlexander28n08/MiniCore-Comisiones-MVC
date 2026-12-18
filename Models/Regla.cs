using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniCoreComisiones.Models;

public class Regla
{
    public int ReglaId { get; set; }

    [Required]
    [Column(TypeName = "decimal(5,4)")]
    [Display(Name = "Porcentaje (rule)")]
    public decimal Porcentaje { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Monto mínimo (Amount)")]
    public decimal MontoMinimo { get; set; }
}
