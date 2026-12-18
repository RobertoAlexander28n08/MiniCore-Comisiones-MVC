using System.ComponentModel.DataAnnotations;

namespace MiniCoreComisiones.Models;

public class Vendedor
{
    public int VendedorId { get; set; }

    [Required(ErrorMessage = "El nombre del vendedor es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Vendedor")]
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
