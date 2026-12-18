using Microsoft.AspNetCore.Mvc;
using MiniCoreComisiones.Services;

namespace MiniCoreComisiones.Controllers;

public class ComisionesController : Controller
{
    private readonly IComisionService _comisionService;

    // Rango de fechas por defecto del ejemplo mostrado en el video de Loom (02/06/2025 al 26/06/2025)
    private static readonly DateTime DefaultFechaInicio = new(2025, 6, 2);
    private static readonly DateTime DefaultFechaFin = new(2025, 6, 26);

    public ComisionesController(IComisionService comisionService)
    {
        _comisionService = comisionService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(DateTime? fechaInicio, DateTime? fechaFin, int? vendedorId)
    {
        var inicio = fechaInicio ?? DefaultFechaInicio;
        var fin = fechaFin ?? DefaultFechaFin;

        if (inicio.Date > fin.Date)
        {
            ModelState.AddModelError(string.Empty, "La fecha de inicio no puede ser mayor que la fecha fin.");
            var tablasVacias = await _comisionService.CalcularComisionesAsync(DefaultFechaInicio, DefaultFechaFin, vendedorId);
            tablasVacias.FechaInicio = inicio.Date;
            tablasVacias.FechaFin = fin.Date;
            tablasVacias.Resultados.Clear();
            tablasVacias.VentasFiltradas.Clear();
            return View(tablasVacias);
        }

        var modelo = await _comisionService.CalcularComisionesAsync(inicio, fin, vendedorId);
        return View(modelo);
    }

    [HttpGet]
    public async Task<IActionResult> Tablas()
    {
        var modelo = await _comisionService.ObtenerTablasAsync();
        return View(modelo);
    }
}
