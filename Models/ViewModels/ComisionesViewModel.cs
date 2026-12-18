using System.ComponentModel.DataAnnotations;
using MiniCoreComisiones.Models;

namespace MiniCoreComisiones.Models.ViewModels;

public class ComisionVendedorDto
{
    public int VendedorId { get; set; }
    public string NombreVendedor { get; set; } = string.Empty;
    public int CantidadVentas { get; set; }
    public decimal TotalVentas { get; set; }
    public int? ReglaAplicadaId { get; set; }
    public decimal? MontoMinimoRegla { get; set; }
    public decimal PorcentajeComision { get; set; }
    public decimal ComisionCalculada { get; set; }
}

public class FiltroComisionesViewModel
{
    [DataType(DataType.Date)]
    [Display(Name = "Fecha Inicio")]
    public DateTime FechaInicio { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha Fin")]
    public DateTime FechaFin { get; set; }

    [Display(Name = "Vendedor")]
    public int? VendedorId { get; set; }

    public List<Vendedor> VendedoresDisponibles { get; set; } = new();
    public List<ComisionVendedorDto> Resultados { get; set; } = new();
    public List<Venta> VentasFiltradas { get; set; } = new();
    public List<Regla> ReglasDisponibles { get; set; } = new();

    public decimal TotalVentasGeneral => Resultados.Sum(r => r.TotalVentas);
    public decimal TotalComisionesGeneral => Resultados.Sum(r => r.ComisionCalculada);
}

public class TablasViewModel
{
    public List<Vendedor> Vendedores { get; set; } = new();
    public List<Venta> Ventas { get; set; } = new();
    public List<Regla> Reglas { get; set; } = new();
}
