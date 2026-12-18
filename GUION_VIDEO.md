# Guion Exacto para Video Explicativo (~5 minutos)

**Velocidad recomendada:** Lectura tranquila y pausada (~140 palabras por minuto = ~5 minutos).  
**Antes de grabar:** Ten abierto tu editor con el proyecto local y otra ventana del navegador con la app desplegada ya cargada en `https://minicore-comisiones-mvc.onrender.com`.

---

## [0:00 – 0:45] Introducción y Patrón MVC
>
> **En pantalla:** Muestra el explorador de archivos del proyecto `MiniCoreComisiones` y abre brevemente `MiniCoreComisiones.csproj`.

**Di exactamente esto:**
> "Hola, qué tal. En este video voy a explicar paso a paso cómo está estructurado y programado nuestro proyecto **Mini-Core de cálculo de comisiones**, desarrollado en **ASP.NET Core MVC con .NET 8**, **Entity Framework Core** y **SQLite**.  
> El objetivo del ejercicio es trabajar con tres tablas relacionadas en la base de datos —**Vendedores**, **Ventas** y **Reglas**— y construir la funcionalidad principal, que consiste en filtrar las ventas dentro de un rango de fechas, acumular lo vendido por cada vendedor y calcular automáticamente su comisión según el umbral de regla alcanzado.  
> Como pueden ver en la estructura de carpetas, aplicamos el patrón **Modelo–Vista–Controlador**: en `Models` están nuestras entidades y ViewModels, en `Data` está el contexto de Entity Framework, en `Services` aislamos la lógica de negocio, en `Controllers` recibimos las peticiones web y en `Views` renderizamos la interfaz con Razor y Bootstrap."

---

## [0:45 – 1:50] Las 3 Tablas Relacionadas (`Models`)
>
> **En pantalla:** Abre `Models/Vendedor.cs`, luego `Models/Venta.cs` y después `Models/Regla.cs`.

**Di exactamente esto:**
> "Empecemos revisando el modelo de datos.  
> Primero, en `Models/Vendedor.cs`, tenemos la clase `Vendedor` con su clave primaria `VendedorId`, la propiedad `Nombre` con validación `[Required]` y una colección de navegación `ICollection<Venta> Ventas`, porque un vendedor puede tener muchas ventas.  
> Segundo, en `Models/Venta.cs`, definimos la entidad `Venta` con `VentaId`, `FechaVenta`, el campo decimal `Monto`, y la clave foránea `VendedorId` junto con la propiedad de navegación `Vendedor` que conecta cada venta con su vendedor correspondiente.  
> Tercero, en `Models/Regla.cs`, tenemos la tabla `Reglas`, que define `ReglaId`, `Porcentaje` —por ejemplo `0.06` para el seis por ciento— y `MontoMinimo`, que representa el monto acumulado necesario para alcanzar esa comisión."

---

## [1:50 – 2:45] `AppDbContext`, Relaciones y Seed Data (`Data/AppDbContext.cs` y `Program.cs`)
>
> **En pantalla:** Abre `Data/AppDbContext.cs` (muestra `OnModelCreating` y `HasData`) y luego `Program.cs`.

**Di exactamente esto:**
> "Ahora pasamos a `Data/AppDbContext.cs`, donde declaramos los tres `DbSet`: `Vendedores`, `Ventas` y `Reglas`.  
> Dentro de `OnModelCreating`, configuramos explícitamente la relación uno a muchos entre `Venta` y `Vendedor` mediante `HasOne`, `WithMany` y `HasForeignKey(v => v.VendedorId)`.  
> Justo debajo usamos `HasData` para precargar los datos semilla directamente en la base de datos: cuatro vendedores —Perico P, Zoila Baca, Aquiles C y Johny M—, seis ventas repartidas entre mayo y junio de 2025, y cuatro reglas con montos mínimos de quinientos, seiscientos, ochocientos y mil dólares, con porcentajes del ocho, seis, diez y quince por ciento.  
> Si abrimos `Program.cs`, vemos que registramos `AppDbContext` con `UseSqlite`, inyectamos `IComisionService` y al arrancar la aplicación ejecutamos `db.Database.EnsureCreated()`, lo que crea automáticamente la base SQLite y carga todas las tablas sin necesidad de pasos manuales."

---

## [2:45 – 3:55] Lógica del Mini-Core (`Services/ComisionService.cs` y `Controllers/ComisionesController.cs`)
>
> **En pantalla:** Abre `Services/ComisionService.cs` (enfoca `CalcularComisionesAsync`) y luego `Controllers/ComisionesController.cs`.

**Di exactamente esto:**
> "La lógica central del mini-core está en `Services/ComisionService.cs`, dentro del método `CalcularComisionesAsync`.  
> Este método recibe `fechaInicio`, `fechaFin` y un `vendedorId` opcional. Primero toma el límite inferior inclusivo y calcula `finExclusivo = fechaFin.Date.AddDays(1)` para incluir todas las ventas del último día seleccionado. Luego consulta en SQLite las ventas filtradas en ese rango usando `Include(v => v.Vendedor)`.  
> Después, recorre los vendedores y para cada uno suma el total vendido dentro del rango. Para decidir qué regla aplicar, ordena las reglas de mayor a menor `MontoMinimo` y busca la primera regla donde `totalVentas >= r.MontoMinimo`. Si el vendedor supera al menos una regla, multiplica `totalVentas * porcentaje` y lo redondea a dos decimales; si no alcanza el mínimo, su comisión queda en cero.  
> En `ComisionesController.cs`, el método `Index` toma por defecto el rango del 2 al 26 de junio de 2025, valida que la fecha inicial no sea mayor a la fecha final y envía el `FiltroComisionesViewModel` a la vista."

---

## [3:55 – 5:00] Demostración en Vivo (Proyecto Desplegado en Render)

> **En pantalla:** Cambia al navegador en `https://minicore-comisiones-mvc.onrender.com`.

**Di exactamente esto mientras haces clic:**
> "Finalmente, veamos la aplicación funcionando en vivo desde el enlace desplegado en Render.  
> Al cargar la página con el rango por defecto, del **2 de junio al 26 de junio de 2025**, el sistema muestra un total vendido de mil novecientos dólares y ciento setenta dólares en comisiones:  
> — **Perico P** tiene dos ventas en el rango, de trescientos y quinientos dólares, que suman ochocientos; alcanza la Regla 3 del diez por ciento y gana **ochenta dólares** de comisión. La venta de mayo por cuatrocientos dólares queda fuera del filtro.  
> — **Zoila Baca** solo registra doscientos dólares en junio, por lo que no alcanza el mínimo de quinientos y su comisión es **cero**.  
> — **Aquiles C** vende novecientos dólares, aplica el diez por ciento y obtiene **noventa dólares**.  
> — Y **Johny M** no tiene ventas, quedando en **cero**.  
> Si ahora ampliamos el filtro desde el **1 de mayo de 2025** hasta el **30 de junio de 2025** y presionamos **Filtrar y Calcular** *(haz clic en Filtrar y Calcular)*, vemos cómo se recalculan automáticamente los montos: ahora Perico acumula mil doscientos dólares, sube a la regla del quince por ciento y su comisión pasa a **ciento ochenta dólares**, mientras que Zoila sube a ochocientos dólares y alcanza **ochenta dólares** de comisión.  
> También podemos filtrar por un vendedor específico *(selecciona Perico P y filtra)*, validar rangos incorrectos o entrar a la pestaña **Tablas BD** *(haz clic en Tablas BD)* para revisar los registros originales de `Vendedores`, `Ventas` y `Reglas`.  
> Con esto queda demostrado el proyecto completo en ASP.NET Core MVC. El repositorio en GitHub, el enlace desplegado y los recursos de referencia quedan adjuntos en el documento. Muchas gracias."
