using Microsoft.EntityFrameworkCore;
using MiniCoreComisiones.Data;
using MiniCoreComisiones.Services;

var builder = WebApplication.CreateBuilder(args);

// Registro de servicios MVC, DbContext SQLite y servicio de cálculo de comisiones
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IComisionService, ComisionService>();

var app = builder.Build();

// Crear la base de datos y cargar datos iniciales (seed) automáticamente al iniciar
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Comisiones}/{action=Index}/{id?}");

app.Run();
