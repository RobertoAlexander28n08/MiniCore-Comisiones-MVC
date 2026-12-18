using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniCoreComisiones.Models;

public class Venta
{
    public int VentaId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Fecha de venta")]
    public DateTime FechaVenta { get; set; }

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Cuota / Monto")]
    public decimal Monto { get; set; }

    [Required]
    [Display(Name = "Vendedor")]
    public int VendedorId { get; set; }

    public Vendedor? Vendedor { get; set; }
}
