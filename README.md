# Tutorial Filtrado por Fechas - MiniCore Comisiones (ASP.NET Core MVC .NET 8)

Proyecto desarrollado en **ASP.NET Core MVC (.NET 8)** con **Entity Framework Core** y **SQLite**. Implementa el ejercicio **Mini-Core** con **3 tablas relacionadas** en base de datos (`Vendedores`, `Ventas` y `Reglas`) para filtrar ventas dentro de un rango de fechas y calcular automáticamente la comisión correspondiente a cada vendedor.

---

## Video Explicativo

- **Link del Video (Loom / YouTube):** `[COMPLETAR: Pegar aquí el enlace público de Loom o YouTube]`

> En el video se explica paso a paso la arquitectura MVC del proyecto, el diseño relacional de las 3 tablas en Entity Framework Core, la carga inicial de datos (seed), el filtrado por rango de fechas y la lógica de cálculo de comisiones.

---

## Enlace del Proyecto Desplegado

- **URL de la aplicación en producción:** `[COMPLETAR: Pegar aquí el enlace deployado, ej. https://tu-app.onrender.com o http://usuario-001-site1.itempurl.com]`

---

## Estructura de la Solución (Patrón MVC)

```text
MiniCoreComisiones/
├── Controllers/
│   └── ComisionesController.cs        # Recibe FechaInicio, FechaFin y VendedorId; invoca al servicio
├── Data/
│   └── AppDbContext.cs                # DbContext EF Core, relaciones FK y datos semilla (HasData)
├── Models/
│   ├── Vendedor.cs                    # Entidad Vendedor (1 -> N Ventas)
│   ├── Venta.cs                       # Entidad Venta (FechaVenta, Monto, FK VendedorId)
│   ├── Regla.cs                       # Entidad Regla (Porcentaje, MontoMinimo)
│   └── ViewModels/
│       └── ComisionesViewModel.cs     # ViewModels para resultados, filtro y vista de tablas
├── Services/
│   └── ComisionService.cs             # Lógica de negocio: filtro por fechas y cálculo de comisión
├── Views/
│   ├── Comisiones/
│   │   ├── Index.cshtml               # Formulario de filtro por fechas, resumen, comisiones y detalle
│   │   └── Tablas.cshtml              # Visualización de las 3 tablas almacenadas en SQLite
│   └── Shared/_Layout.cshtml          # Plantilla base Bootstrap 5
├── Program.cs                         # Registro de servicios, SQLite y EnsureCreated()
└── Dockerfile                         # Contenedor listo para despliegue en Render / Railway / Fly.io
```

---

## Modelo de Base de Datos (3 Tablas Relacionadas)

```mermaid
erDiagram
    VENDEDORES ||--o{ VENTAS : realiza
    VENDEDORES {
        int VendedorId PK
        string Nombre
    }
    VENTAS {
        int VentaId PK
        datetime FechaVenta
        decimal Monto
        int VendedorId FK
    }
    REGLAS {
        int ReglaId PK
        decimal Porcentaje
        decimal MontoMinimo
    }
```

### Datos iniciales (Seed)
Al iniciar la aplicación (`Program.cs`), `db.Database.EnsureCreated()` genera la base `MiniCoreComisiones.db` con los siguientes registros:

1. **Vendedores**: `Perico P`, `Zoila Baca`, `Aquiles C`, `Johny M`.
2. **Ventas**:
   - `21/05/2025` — Perico P — `$400.00`
   - `29/05/2025` — Zoila Baca — `$600.00`
   - `03/06/2025` — Zoila Baca — `$200.00`
   - `09/06/2025` — Perico P — `$300.00`
   - `11/06/2025` — Aquiles C — `$900.00`
   - `24/06/2025` — Perico P — `$500.00`
3. **Reglas**:
   - Regla #1: `>= $600.00` → `6%` (`0.06`)
   - Regla #2: `>= $500.00` → `8%` (`0.08`)
   - Regla #3: `>= $800.00` → `10%` (`0.10`)
   - Regla #4: `>= $1,000.00` → `15%` (`0.15`)

---

## Lógica del Mini-Core (Cálculo por Rango de Fechas)

Dado un rango `[FechaInicio, FechaFin]`:
1. Se filtran las ventas cuya `FechaVenta` esté dentro del rango (inclusive).
2. Se suma el `Monto` vendido por cada vendedor en ese período.
3. Se busca en `Reglas` la regla con el **mayor `MontoMinimo` alcanzado** (`TotalVendido >= MontoMinimo`).
4. Se calcula `Comisión = TotalVendido * Porcentaje`.

### Ejemplo por defecto (`02/06/2025` al `26/06/2025`)

| Vendedor | Ventas en rango | Total Vendido | Regla Aplicada | % | Comisión |
| :--- | :---: | :---: | :---: | :---: | :---: |
| Perico P | 2 (`$300 + $500`) | `$800.00` | Regla #3 (`>= $800`) | 10% | **`$80.00`** |
| Zoila Baca | 1 (`$200`) | `$200.00` | No alcanza mínimo | 0% | **`$0.00`** |
| Aquiles C | 1 (`$900`) | `$900.00` | Regla #3 (`>= $800`) | 10% | **`$90.00`** |
| Johny M | 0 | `$0.00` | No alcanza mínimo | 0% | **`$0.00`** |

---

## Ejecución Local

Requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet restore
dotnet run
```

Abrir en el navegador `http://localhost:5026` (o `https://localhost:7167`).

---

## Información Base del MVC (Documentación y Videos de Referencia)

- **Documentación oficial de ASP.NET Core MVC (Microsoft Learn):**  
  https://learn.microsoft.com/en-us/aspnet/core/mvc/overview
- **Tutorial oficial paso a paso ASP.NET Core MVC (Microsoft Learn):**  
  https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/start-mvc
- **Documentación oficial de Entity Framework Core (Microsoft Learn):**  
  https://learn.microsoft.com/en-us/ef/core
- **Serie oficial de videos de Entity Framework Core (Microsoft):**  
  https://aka.ms/ef-core-videos
- **Curso en video ASP.NET Core MVC & EF Core:**  
  https://www.youtube.com/watch?v=XErJewj7ykU
- **Tutorial completo ASP.NET Core MVC para principiantes:**  
  https://www.youtube.com/watch?v=bRM_WR0yscI

---

## Contactos

- **Nombre:** Roberto Paolo Alexander Jarrín
- **Correo institucional:** roberto.alexander@udla.com
- **Correo personal:** altisimoroberto@gmail.com
