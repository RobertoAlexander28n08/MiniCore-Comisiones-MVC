using Microsoft.EntityFrameworkCore;
using MiniCoreComisiones.Models;

namespace MiniCoreComisiones.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Vendedor> Vendedores => Set<Vendedor>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<Regla> Reglas => Set<Regla>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Vendedor>(entity =>
        {
            entity.ToTable("Vendedores");
            entity.HasKey(v => v.VendedorId);
            entity.Property(v => v.Nombre).IsRequired().HasMaxLength(100);
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.ToTable("Ventas");
            entity.HasKey(v => v.VentaId);
            entity.Property(v => v.Monto).HasPrecision(18, 2);

            entity.HasOne(v => v.Vendedor)
                  .WithMany(vend => vend.Ventas)
                  .HasForeignKey(v => v.VendedorId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Regla>(entity =>
        {
            entity.ToTable("Reglas");
            entity.HasKey(r => r.ReglaId);
            entity.Property(r => r.Porcentaje).HasPrecision(5, 4);
            entity.Property(r => r.MontoMinimo).HasPrecision(18, 2);
        });

        // Seed inicial basado en el ejemplo del video de Loom (MiniCoreEjer2025)
        modelBuilder.Entity<Vendedor>().HasData(
            new Vendedor { VendedorId = 1, Nombre = "Perico P" },
            new Vendedor { VendedorId = 2, Nombre = "Zoila Baca" },
            new Vendedor { VendedorId = 3, Nombre = "Aquiles C" },
            new Vendedor { VendedorId = 4, Nombre = "Johny M" }
        );

        modelBuilder.Entity<Venta>().HasData(
            new Venta { VentaId = 1, FechaVenta = new DateTime(2025, 5, 21), VendedorId = 1, Monto = 400.00m },
            new Venta { VentaId = 2, FechaVenta = new DateTime(2025, 5, 29), VendedorId = 2, Monto = 600.00m },
            new Venta { VentaId = 3, FechaVenta = new DateTime(2025, 6, 3),  VendedorId = 2, Monto = 200.00m },
            new Venta { VentaId = 4, FechaVenta = new DateTime(2025, 6, 9),  VendedorId = 1, Monto = 300.00m },
            new Venta { VentaId = 5, FechaVenta = new DateTime(2025, 6, 11), VendedorId = 3, Monto = 900.00m },
            new Venta { VentaId = 6, FechaVenta = new DateTime(2025, 6, 24), VendedorId = 1, Monto = 500.00m }
        );

        modelBuilder.Entity<Regla>().HasData(
            new Regla { ReglaId = 1, Porcentaje = 0.06m, MontoMinimo = 600.00m },
            new Regla { ReglaId = 2, Porcentaje = 0.08m, MontoMinimo = 500.00m },
            new Regla { ReglaId = 3, Porcentaje = 0.10m, MontoMinimo = 800.00m },
            new Regla { ReglaId = 4, Porcentaje = 0.15m, MontoMinimo = 1000.00m }
        );
    }
}
