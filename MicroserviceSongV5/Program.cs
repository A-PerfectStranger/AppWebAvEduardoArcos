using System.Reflection;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Acceso a datos: cadena de conexión y DbContext de EF Core
// ---------------------------------------------------------------------------
// La cadena se lee de appsettings.json (ConnectionStrings:SongConnection).
// Si falta, se falla al iniciar con un mensaje claro en lugar de un error tardío.
var connectionString = builder.Configuration.GetConnectionString("SongConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'SongConnection' en la configuración.");

// AddDbContext registra SongDbContext con ciclo de vida Scoped: se crea una
// instancia por petición HTTP y se libera al finalizarla.
builder.Services.AddDbContext<SongDbContext>(options =>
    options.UseSqlServer(connectionString));

// El repositorio también es Scoped porque depende de un DbContext Scoped.
// Se programa contra la interfaz para facilitar pruebas y bajo acoplamiento.
builder.Services.AddScoped<ISongRepository, SongRepository>();

// ---------------------------------------------------------------------------
// 2. Controladores, manejo de errores y documentación Swagger/OpenAPI
// ---------------------------------------------------------------------------
builder.Services.AddControllers();

// Estandariza las respuestas de error (400, 404 y 500) como ProblemDetails.
builder.Services.AddProblemDetails();

// Necesario para que ApiExplorer descubra los endpoints y Swagger los documente.
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "PoliMusic - Microservicio de Canciones",
        Version = "v1",
        Description = "API REST mínima para gestionar el CRUD de canciones sobre la base de datos BDD_PoliMusic_Song."
    });

    // Incluye los comentarios XML de clases y acciones (generados por el .csproj)
    // para enriquecer la documentación visible en Swagger UI.
    var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFileName);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// 3. Pipeline HTTP (estilo de API mínima con instrucciones de nivel superior)
// ---------------------------------------------------------------------------
// Convierte excepciones no controladas en respuestas 500 con formato ProblemDetails.
app.UseExceptionHandler();

// Swagger UI disponible en /swagger (documento JSON en /swagger/v1/swagger.json).
// En un entorno productivo real conviene restringir o deshabilitar esta interfaz.
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "PoliMusic Song API v1");
    options.RoutePrefix = "swagger";
    options.DocumentTitle = "PoliMusic - Microservicio de Canciones";
});

// En producción se redirige HTTP a HTTPS; en desarrollo se omite para poder
// probar Swagger UI directamente con el perfil HTTP sin advertencias de puerto.
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Mapea las rutas declaradas con atributos en SongController (/api/songs).
app.MapControllers();

// Pequeño endpoint minimalista: la raíz redirige a Swagger UI para facilitar las pruebas.
app.MapGet("/", () => Results.Redirect("/swagger"))
    .ExcludeFromDescription();

app.Run();
