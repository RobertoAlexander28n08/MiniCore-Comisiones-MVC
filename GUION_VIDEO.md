# Guion para Video Explicativo (Loom o YouTube Público)

Duración recomendada: **4 a 6 minutos**.  
Objetivo: Explicar en detalle cómo está estructurada y programada la solución en **ASP.NET Core MVC (.NET 8)** y demostrar el funcionamiento del **Mini-Core** (filtrado por fechas y cálculo de comisiones).

---

## Parte 1: Presentación y Estructura MVC (0:00 – 1:00)
**Qué mostrar en pantalla:** Explorador de archivos del proyecto (`Controllers`, `Data`, `Models`, `Services`, `Views`, `Program.cs`).

**Qué explicar:**
> "Hola, en este video presento el ejercicio Mini-Core desarrollado en **ASP.NET Core MVC con .NET 8** y **Entity Framework Core + SQLite**.  
> La aplicación sigue el patrón Modelo–Vista–Controlador: en `Models` definimos nuestras entidades, en `Data/AppDbContext.cs` configuramos las relaciones y datos semilla, en `Services/ComisionService.cs` aislamos la lógica de filtrado y cálculo, en `Controllers/ComisionesController.cs` gestionamos las peticiones HTTP y en `Views/Comisiones` renderizamos la interfaz con Razor y Bootstrap."

---

## Parte 2: Las 3 Tablas Relacionadas y Seed Data (1:00 – 2:15)
**Qué mostrar en pantalla:** Abrir `Models/Vendedor.cs`, `Models/Venta.cs`, `Models/Regla.cs` y luego `Data/AppDbContext.cs`.

**Qué explicar:**
> "En la base de datos tenemos tres tablas relacionadas:
> 1. **`Vendedores`**: almacena `VendedorId` y `Nombre` (Perico P, Zoila Baca, Aquiles C y Johny M), con una relación 1 a muchos hacia `Ventas`.
> 2. **`Ventas`**: almacena `VentaId`, `FechaVenta`, `Monto` y la clave foránea `VendedorId` conectada con `Vendedores`.
> 3. **`Reglas`**: almacena `ReglaId`, `Porcentaje` (`0.06`, `0.08`, `0.10`, `0.15`) y `MontoMinimo` (`600`, `500`, `800`, `1000`).
>
> En `AppDbContext.cs`, dentro de `OnModelCreating`, configuramos la clave foránea con `HasOne().WithMany().HasForeignKey()` y precargamos los datos iniciales mediante `HasData(...)`. En `Program.cs`, al arrancar la app, `db.Database.EnsureCreated()` crea el archivo `MiniCoreComisiones.db` y siembra las 3 tablas automáticamente."

---

## Parte 3: Lógica de Filtrado y Cálculo de Comisiones (2:15 – 3:30)
**Qué mostrar en pantalla:** Abrir `Services/ComisionService.cs` y `Controllers/ComisionesController.cs`.

**Qué explicar:**
> "La lógica principal está en `ComisionService.CalcularComisionesAsync`:
> - Recibe `fechaInicio`, `fechaFin` y un `vendedorId` opcional.
> - Filtra en SQL las ventas cuyo `FechaVenta` esté dentro del rango inclusivo `[inicio, fin]` usando `Include(v => v.Vendedor)`.
> - Para cada vendedor suma el monto de sus ventas en el período (`TotalVentas`).
> - Luego ordena las reglas de mayor a menor `MontoMinimo` y toma la primera regla cuyo umbral sea menor o igual al total vendido (`FirstOrDefault(r => totalVentas >= r.MontoMinimo)`).
> - Finalmente multiplica `totalVentas * porcentaje` para obtener la comisión.
>
> En `ComisionesController.Index` validamos que la fecha de inicio no sea mayor a la fecha fin y enviamos el ViewModel a la vista."

---

## Parte 4: Vista Razor y Demostración en Vivo (3:30 – 5:30)
**Qué mostrar en pantalla:** Ejecutar `dotnet run`, abrir la aplicación en el navegador (local o desplegada).

**Pasos a demostrar en vivo:**
1. **Vista inicial (`02/06/2025` al `26/06/2025`)**:
   - Mostrar que **Perico P** suma `$300 + $500 = $800`, aplica Regla #3 (`10%`) y obtiene **`$80.00`**.
   - Mostrar que **Zoila Baca** solo tiene la venta del `03/06/2025` (`$200`), no alcanza el mínimo de `$500` y obtiene **`$0.00`**.
   - Mostrar que **Aquiles C** vende `$900`, aplica Regla #3 (`10%`) y obtiene **`$90.00`**.
   - Mostrar que **Johny M** no tiene ventas y obtiene **`$0.00`**, dando un total de **`$170.00`**.
2. **Cambiar el rango de fechas (ej. `01/05/2025` al `30/06/2025`)** y presionar **Filtrar y Calcular**:
   - Mostrar cómo ahora se incluyen las ventas de mayo (`Perico P` sube a `$1,200` → Regla #4 del `15%` → **`$180.00`**; `Zoila Baca` sube a `$800` → **`$80.00`**; total **`$350.00`**).
3. **Filtrar por un vendedor específico** (ej. `Perico P`) y probar una fecha inválida (`Inicio > Fin`) para mostrar la validación.
4. **Ir a la pestaña `Tablas BD` (`/Comisiones/Tablas`)**:
   - Mostrar las 3 tablas cargadas desde SQLite (`Vendedores`, `Ventas`, `Reglas`).

**Cierre:**
> "El código fuente completo, el README explicativo y el enlace desplegado quedan compartidos en el repositorio de GitHub y en el documento de entrega. ¡Gracias!"
