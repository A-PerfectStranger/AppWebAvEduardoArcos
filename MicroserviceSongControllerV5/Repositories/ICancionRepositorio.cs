using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>
/// Contrato del repositorio de canciones. Define las operaciones CRUD disponibles
/// sin exponer los detalles de acceso a datos (Entity Framework Core).
/// El controlador depende de esta abstracción y no de la implementación concreta.
/// </summary>
public interface ICancionRepositorio
{
    /// <summary>
    /// Obtiene todas las canciones registradas, ordenadas por identificador.
    /// </summary>
    Task<IReadOnlyList<Cancion>> ObtenerTodasAsync();

    /// <summary>
    /// Obtiene una canción por su identificador o null si no existe.
    /// </summary>
    Task<Cancion?> ObtenerPorIdAsync(int id);

    /// <summary>
    /// Registra una nueva canción y devuelve la entidad con el ID generado por la base de datos.
    /// </summary>
    Task<Cancion> AgregarAsync(Cancion cancion);

    /// <summary>
    /// Actualiza los datos de una canción existente. Devuelve false si el ID no existe.
    /// </summary>
    Task<bool> ActualizarAsync(Cancion cancion);

    /// <summary>
    /// Elimina una canción por su identificador. Devuelve false si el ID no existe.
    /// </summary>
    Task<bool> EliminarAsync(int id);
}
