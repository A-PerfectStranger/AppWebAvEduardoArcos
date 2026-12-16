using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Repositories;

/// <summary>
/// Implementación de <see cref="ISongRepository"/> usando Entity Framework Core.
/// El <see cref="SongDbContext"/> se inyecta por constructor y su ciclo de vida
/// (scoped) es administrado por el contenedor de dependencias de ASP.NET Core.
/// </summary>
public class SongRepository : ISongRepository
{
    private readonly SongDbContext _context;

    /// <summary>
    /// Inicializa el repositorio con el contexto de base de datos.
    /// </summary>
    /// <param name="context">Contexto de EF Core para BDD_PoliMusic_Song.</param>
    public SongRepository(SongDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Song>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking evita cargar el change tracker en consultas de solo lectura.
        return await _context.Songs
            .AsNoTracking()
            .OrderBy(song => song.IdSong)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Song?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Songs
            .AsNoTracking()
            .FirstOrDefaultAsync(song => song.IdSong == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<Song> CreateAsync(Song song, CancellationToken cancellationToken = default)
    {
        // Add marca la entidad como Added; SaveChanges genera el INSERT y propaga ID_SONG.
        _context.Songs.Add(song);
        await _context.SaveChangesAsync(cancellationToken);

        return song;
    }

    /// <inheritdoc />
    public async Task<Song?> UpdateAsync(int id, Song song, CancellationToken cancellationToken = default)
    {
        // Se carga la entidad rastreada para actualizar solo las columnas editables
        // y evitar que un cliente modifique la clave primaria o columnas de auditoría.
        var existingSong = await _context.Songs
            .FirstOrDefaultAsync(current => current.IdSong == id, cancellationToken);

        if (existingSong is null)
        {
            return null;
        }

        existingSong.SongName = song.SongName;
        existingSong.SongPath = song.SongPath;
        existingSong.Plays = song.Plays;

        await _context.SaveChangesAsync(cancellationToken);

        return existingSong;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var song = await _context.Songs
            .FirstOrDefaultAsync(current => current.IdSong == id, cancellationToken);

        if (song is null)
        {
            return false;
        }

        _context.Songs.Remove(song);
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}
