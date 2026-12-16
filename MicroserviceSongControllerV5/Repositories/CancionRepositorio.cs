using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Repositories;

/// <summary>
/// Implementación del repositorio de canciones usando Entity Framework Core.
/// Se registra en el contenedor de dependencias con AddScoped, por lo que el
/// DbContext inyectado vive durante toda la petición HTTP.
/// </summary>
public class CancionRepositorio : ICancionRepositorio
{
    private readonly PoliMusicSongDbContext _context;

    /// <summary>
    /// El DbContext se inyecta por constructor gracias a la configuración de AddDbContext.
    /// </summary>
    public CancionRepositorio(PoliMusicSongDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<Cancion>> ObtenerTodasAsync()
    {
        // AsNoTracking: consulta de solo lectura, más eficiente porque no rastrea cambios.
        return await _context.Canciones
            .AsNoTracking()
            .OrderBy(c => c.IdCancion)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<Cancion?> ObtenerPorIdAsync(int id)
    {
        return await _context.Canciones
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.IdCancion == id);
    }

    /// <inheritdoc />
    public async Task<Cancion> AgregarAsync(Cancion cancion)
    {
        // Add marca la entidad como nueva; SaveChanges genera el INSERT y
        // SQL Server devuelve el IDENTITY, que EF Core asigna a IdCancion.
        _context.Canciones.Add(cancion);
        await _context.SaveChangesAsync();
        return cancion;
    }

    /// <inheritdoc />
    public async Task<bool> ActualizarAsync(Cancion cancion)
    {
        // Se busca primero el registro rastreado para actualizar solo las columnas
        // permitidas y evitar errores de seguimiento de entidades.
        var existente = await _context.Canciones
            .FirstOrDefaultAsync(c => c.IdCancion == cancion.IdCancion);

        if (existente is null)
        {
            return false;
        }

        existente.Nombre = cancion.Nombre;
        existente.Ruta = cancion.Ruta;
        existente.Reproducciones = cancion.Reproducciones;

        // SaveChanges genera el UPDATE únicamente si hubo cambios.
        await _context.SaveChangesAsync();
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> EliminarAsync(int id)
    {
        var existente = await _context.Canciones
            .FirstOrDefaultAsync(c => c.IdCancion == id);

        if (existente is null)
        {
            return false;
        }

        // Remove marca la entidad para eliminación; SaveChanges ejecuta el DELETE.
        _context.Canciones.Remove(existente);
        await _context.SaveChangesAsync();
        return true;
    }
}
