using MicroserviceSongControllerV5.Models;
using MicroserviceSongControllerV5.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// Controlador REST del microservicio de canciones. Expone las operaciones CRUD
/// sobre el recurso "api/canciones" y delega el acceso a datos al repositorio,
/// que se recibe por inyección de dependencias en el constructor.
/// </summary>
[ApiController]
[Route("api/canciones")]
[Produces("application/json")]
public class CancionesController : ControllerBase
{
    private readonly ICancionRepositorio _repositorio;
    private readonly ILogger<CancionesController> _logger;

    /// <summary>
    /// El contenedor de dependencias resuelve ICancionRepositorio (registrado con
    /// AddScoped) y el logger de la categoría del controlador.
    /// </summary>
    public CancionesController(ICancionRepositorio repositorio, ILogger<CancionesController> logger)
    {
        _repositorio = repositorio;
        _logger = logger;
    }

    /// <summary>
    /// GET: api/canciones
    /// Devuelve la lista completa de canciones.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Cancion>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Cancion>>> ObtenerTodas()
    {
        _logger.LogInformation("Consultando todas las canciones.");
        var canciones = await _repositorio.ObtenerTodasAsync();
        return Ok(canciones);
    }

    /// <summary>
    /// GET: api/canciones/{id}
    /// Devuelve una canción por su identificador o 404 si no existe.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Cancion), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Cancion>> ObtenerPorId(int id)
    {
        var cancion = await _repositorio.ObtenerPorIdAsync(id);

        if (cancion is null)
        {
            return NotFound(ConstruirNoEncontrado(id));
        }

        return Ok(cancion);
    }

    /// <summary>
    /// POST: api/canciones
    /// Registra una nueva canción. El ID es generado por la base de datos (IDENTITY).
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Cancion), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Cancion>> Crear([FromBody] Cancion cancion)
    {
        // Se fuerza 0 para que EF Core nunca intente insertar un ID enviado por el cliente.
        cancion.IdCancion = 0;

        var creada = await _repositorio.AgregarAsync(cancion);

        _logger.LogInformation("Canción creada con ID {IdCancion}.", creada.IdCancion);

        // 201 Created con la cabecera Location apuntando al recurso recién creado.
        return CreatedAtAction(nameof(ObtenerPorId), new { id = creada.IdCancion }, creada);
    }

    /// <summary>
    /// PUT: api/canciones/{id}
    /// Actualiza una canción existente. Devuelve 404 si el ID no existe.
    /// </summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Actualizar(int id, [FromBody] Cancion cancion)
    {
        // El identificador válido es siempre el de la ruta, no el del cuerpo.
        cancion.IdCancion = id;

        var actualizada = await _repositorio.ActualizarAsync(cancion);

        if (!actualizada)
        {
            return NotFound(ConstruirNoEncontrado(id));
        }

        _logger.LogInformation("Canción actualizada con ID {IdCancion}.", id);
        return NoContent();
    }

    /// <summary>
    /// DELETE: api/canciones/{id}
    /// Elimina una canción existente. Devuelve 404 si el ID no existe.
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        var eliminada = await _repositorio.EliminarAsync(id);

        if (!eliminada)
        {
            return NotFound(ConstruirNoEncontrado(id));
        }

        _logger.LogInformation("Canción eliminada con ID {IdCancion}.", id);
        return NoContent();
    }

    /// <summary>
    /// Respuesta estándar (ProblemDetails) cuando el recurso solicitado no existe.
    /// </summary>
    private static ProblemDetails ConstruirNoEncontrado(int id) => new()
    {
        Status = StatusCodes.Status404NotFound,
        Title = "Canción no encontrada",
        Detail = $"No existe una canción con el identificador {id}.",
        Instance = $"urn:polimusic:song:{id}"
    };
}
