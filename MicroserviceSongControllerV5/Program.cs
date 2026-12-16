using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Registro de controladores (estilo Controladores, no API mínima) y OpenAPI
// ---------------------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ---------------------------------------------------------------------------
// 2. Configuración de Entity Framework Core con SQL Server
//    La cadena de conexión se lee de appsettings.json (ConnectionStrings).
// ---------------------------------------------------------------------------
var cadenaConexion = builder.Configuration.GetConnectionString("PoliMusicSongConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'PoliMusicSongConnection' en la configuración.");

builder.Services.AddDbContext<PoliMusicSongDbContext>(options =>
    options.UseSqlServer(cadenaConexion));

// ---------------------------------------------------------------------------
// 3. Inyección de dependencias del repositorio
//    AddScoped: se crea una instancia por petición HTTP, compartiendo el mismo
//    DbContext durante toda la solicitud. El controlador la recibe por constructor.
// ---------------------------------------------------------------------------
builder.Services.AddScoped<ICancionRepositorio, CancionRepositorio>();

var app = builder.Build();

// ---------------------------------------------------------------------------
// 4. Pipeline de la aplicación
// ---------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    // Documento OpenAPI en /openapi/v1.json
    app.MapOpenApi();

    // Interfaz gráfica (Scalar) para probar los endpoints CRUD desde el navegador: /scalar/v1
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// Mapea las rutas definidas con atributos en los controladores ([Route], [HttpGet], ...).
app.MapControllers();

app.Run();
