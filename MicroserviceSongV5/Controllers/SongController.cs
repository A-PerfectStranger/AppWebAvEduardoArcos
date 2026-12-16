using MicroserviceSongV5.Models;
using MicroserviceSongV5.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongV5.Controllers;

/// <summary>
/// Controlador REST para gestionar las canciones de PoliMusic.
/// Expone las operaciones CRUD bajo la ruta base <c>/api/songs</c>.
/// </summary>
[ApiController]
[Route("api/songs")]
public class SongController : ControllerBase
{
    private readonly ISongRepository _songRepository;

    /// <summary>
    /// Inicializa el controlador con el repositorio de canciones inyectado.
    /// </summary>
    /// <param name="songRepository">Repositorio registrado en el contenedor de dependencias.</param>
    public SongController(ISongRepository songRepository)
    {
        _songRepository = songRepository;
    }

    /// <summary>
    /// Lista todas las canciones registradas.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente aborta la petición.</param>
    /// <returns>Colección de canciones ordenada por identificador.</returns>
    /// <response code="200">Devuelve la lista de canciones (puede estar vacía).</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Song>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Song>>> GetAll(CancellationToken cancellationToken)
    {
        var songs = await _songRepository.GetAllAsync(cancellationToken);
        return Ok(songs);
    }

    /// <summary>
    /// Obtiene una canción por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente aborta la petición.</param>
    /// <returns>La canción solicitada o un error 404.</returns>
    /// <response code="200">Devuelve la canción encontrada.</response>
    /// <response code="404">No existe una canción con el identificador indicado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Song), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> GetById(int id, CancellationToken cancellationToken)
    {
        var song = await _songRepository.GetByIdAsync(id, cancellationToken);

        if (song is null)
        {
            return SongNotFound(id);
        }

        return Ok(song);
    }

    /// <summary>
    /// Registra una nueva canción.
    /// </summary>
    /// <param name="song">Datos de la canción. El identificador siempre lo genera la base de datos.</param>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente aborta la petición.</param>
    /// <returns>La canción creada junto con la cabecera <c>Location</c>.</returns>
    /// <response code="201">Canción creada correctamente.</response>
    /// <response code="400">Los datos enviados no cumplen las validaciones del modelo.</response>
    [HttpPost]
    [ProducesResponseType(typeof(Song), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Song>> Create([FromBody] Song song, CancellationToken cancellationToken)
    {
        // ID_SONG es IDENTITY: se ignora cualquier valor enviado por el cliente para
        // garantizar que SQL Server genere el identificador.
        song.IdSong = 0;

        var createdSong = await _songRepository.CreateAsync(song, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = createdSong.IdSong }, createdSong);
    }

    /// <summary>
    /// Actualiza por completo una canción existente.
    /// </summary>
    /// <param name="id">Identificador de la canción a actualizar (tomado de la ruta).</param>
    /// <param name="song">Datos nuevos de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente aborta la petición.</param>
    /// <returns>La canción actualizada o un error 404.</returns>
    /// <response code="200">Canción actualizada correctamente.</response>
    /// <response code="400">Los datos enviados no cumplen las validaciones del modelo.</response>
    /// <response code="404">No existe una canción con el identificador indicado.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Song), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Song>> Update(int id, [FromBody] Song song, CancellationToken cancellationToken)
    {
        // El identificador de la ruta es la fuente de verdad; se ignora el IdSong del cuerpo.
        var updatedSong = await _songRepository.UpdateAsync(id, song, cancellationToken);

        if (updatedSong is null)
        {
            return SongNotFound(id);
        }

        return Ok(updatedSong);
    }

    /// <summary>
    /// Elimina una canción por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la canción a eliminar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación si el cliente aborta la petición.</param>
    /// <returns>Respuesta sin contenido si la eliminación fue exitosa.</returns>
    /// <response code="204">Canción eliminada correctamente.</response>
    /// <response code="404">No existe una canción con el identificador indicado.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _songRepository.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return SongNotFound(id);
        }

        return NoContent();
    }

    /// <summary>
    /// Construye una respuesta 404 uniforme (ProblemDetails) cuando una canción no existe.
    /// </summary>
    /// <param name="id">Identificador buscado.</param>
    /// <returns>Resultado HTTP 404 con detalle del recurso no encontrado.</returns>
    private NotFoundObjectResult SongNotFound(int id)
    {
        return NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Canción no encontrada",
            Detail = $"No existe una canción con el identificador {id}.",
            Instance = HttpContext.Request.Path
        });
    }
}
