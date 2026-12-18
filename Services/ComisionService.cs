using Microsoft.EntityFrameworkCore;
using MiniCoreComisiones.Data;
using MiniCoreComisiones.Models;
using MiniCoreComisiones.Models.ViewModels;

namespace MiniCoreComisiones.Services;

public interface IComisionService
{
    Task<FiltroComisionesViewModel> CalcularComisionesAsync(DateTime fechaInicio, DateTime fechaFin, int? vendedorId = null);
    Task<TablasViewModel> ObtenerTablasAsync();
}

public class ComisionService : IComisionService
{
    private readonly AppDbContext _context;

    public ComisionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<FiltroComisionesViewModel> CalcularComisionesAsync(
        DateTime fechaInicio,
        DateTime fechaFin,
        int? vendedorId = null)
    {
        var inicio = fechaInicio.Date;
        var finExclusivo = fechaFin.Date.AddDays(1);

        var todosVendedores = await _context.Vendedores
            .AsNoTracking()
            .OrderBy(v => v.VendedorId)
            .ToListAsync();

        var reglas = await _context.Reglas
            .AsNoTracking()
            .ToListAsync();

        // Ordenar en memoria por MontoMinimo descendente (evita limitaciones de decimal en SQLite)
        var reglasOrdenadas = reglas
            .OrderByDescending(r => r.MontoMinimo)
            .ThenByDescending(r => r.Porcentaje)
            .ToList();

        var queryVentas = _context.Ventas
            .AsNoTracking()
            .Include(v => v.Vendedor)
            .Where(v => v.FechaVenta >= inicio && v.FechaVenta < finExclusivo);

        if (vendedorId.HasValue)
        {
            queryVentas = queryVentas.Where(v => v.VendedorId == vendedorId.Value);
        }

        var ventasFiltradas = await queryVentas
            .OrderBy(v => v.FechaVenta)
            .ThenBy(v => v.VentaId)
            .ToListAsync();

        var vendedoresObjetivo = vendedorId.HasValue
            ? todosVendedores.Where(v => v.VendedorId == vendedorId.Value).ToList()
            : todosVendedores;

        var resultados = new List<ComisionVendedorDto>();

        foreach (var vendedor in vendedoresObjetivo)
        {
            var ventasVendedor = ventasFiltradas
                .Where(v => v.VendedorId == vendedor.VendedorId)
                .ToList();

            var totalVentas = ventasVendedor.Sum(v => v.Monto);

            // Regla aplicable: mayor MontoMinimo que no supere el total acumulado del vendedor
            var reglaAplicada = reglasOrdenadas
                .FirstOrDefault(r => totalVentas >= r.MontoMinimo);

            var porcentaje = reglaAplicada?.Porcentaje ?? 0m;
            var comision = Math.Round(totalVentas * porcentaje, 2, MidpointRounding.AwayFromZero);

            resultados.Add(new ComisionVendedorDto
            {
                VendedorId = vendedor.VendedorId,
                NombreVendedor = vendedor.Nombre,
                CantidadVentas = ventasVendedor.Count,
                TotalVentas = totalVentas,
                ReglaAplicadaId = reglaAplicada?.ReglaId,
                MontoMinimoRegla = reglaAplicada?.MontoMinimo,
                PorcentajeComision = porcentaje,
                ComisionCalculada = comision
            });
        }

        return new FiltroComisionesViewModel
        {
            FechaInicio = inicio,
            FechaFin = fechaFin.Date,
            VendedorId = vendedorId,
            VendedoresDisponibles = todosVendedores,
            Resultados = resultados,
            VentasFiltradas = ventasFiltradas,
            ReglasDisponibles = reglas.OrderBy(r => r.MontoMinimo).ToList()
        };
    }

    public async Task<TablasViewModel> ObtenerTablasAsync()
    {
        var vendedores = await _context.Vendedores
            .AsNoTracking()
            .OrderBy(v => v.VendedorId)
            .ToListAsync();

        var ventas = await _context.Ventas
            .AsNoTracking()
            .Include(v => v.Vendedor)
            .OrderBy(v => v.FechaVenta)
            .ThenBy(v => v.VentaId)
            .ToListAsync();

        var reglas = (await _context.Reglas
            .AsNoTracking()
            .ToListAsync())
            .OrderBy(r => r.ReglaId)
            .ToList();

        return new TablasViewModel
        {
            Vendedores = vendedores,
            Ventas = ventas,
            Reglas = reglas
        };
    }
}
