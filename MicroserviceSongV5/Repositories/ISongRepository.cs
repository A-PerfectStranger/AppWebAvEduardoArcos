using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Repositories;

/// <summary>
/// Contrato del repositorio de canciones. Desacopla la capa de presentación
/// (controlador) de los detalles de persistencia con Entity Framework Core.
/// </summary>
public interface ISongRepository
{
    /// <summary>
    /// Obtiene todas las canciones registradas, ordenadas por identificador.
    /// </summary>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>Lista de solo lectura con las canciones encontradas.</returns>
    Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca una canción por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>La canción encontrada o <c>null</c> si no existe.</returns>
    Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Inserta una nueva canción y devuelve la entidad con el identificador generado.
    /// </summary>
    /// <param name="song">Canción a registrar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>La canción creada.</returns>
    Task<Song> CreateAsync(Song song, CancellationToken cancellationToken = default);

    /// <summary>
    /// Actualiza los datos de una canción existente.
    /// </summary>
    /// <param name="id">Identificador de la canción a modificar.</param>
    /// <param name="song">Datos nuevos de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns>La canción actualizada o <c>null</c> si no existe.</returns>
    Task<Song?> UpdateAsync(int id, Song song, CancellationToken cancellationToken = default);

    /// <summary>
    /// Elimina una canción por su identificador.
    /// </summary>
    /// <param name="id">Identificador de la canción a eliminar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asíncrona.</param>
    /// <returns><c>true</c> si se eliminó; <c>false</c> si la canción no existía.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
