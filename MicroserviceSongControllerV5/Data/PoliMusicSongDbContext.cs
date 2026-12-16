using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// Contexto de Entity Framework Core que representa la base de datos BDD_PoliMusic_Song.
/// Es el punto de entrada para consultar y persistir las entidades del microservicio.
/// </summary>
public class PoliMusicSongDbContext : DbContext
{
    /// <summary>
    /// Recibe las opciones (cadena de conexión, proveedor SQL Server, etc.)
    /// configuradas en Program.cs a través de AddDbContext.
    /// </summary>
    public PoliMusicSongDbContext(DbContextOptions<PoliMusicSongDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Conjunto de canciones. EF Core lo traduce a la tabla dbo.TBL_SONG.
    /// </summary>
    public DbSet<Cancion> Canciones => Set<Cancion>();

    /// <summary>
    /// Configura el mapeo objeto-relacional entre la clase Cancion y la tabla TBL_SONG.
    /// Se usa Fluent API para que el modelo permanezca limpio y el mapeo explícito.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cancion>(entity =>
        {
            // Nombre real de la tabla en la base de datos.
            entity.ToTable("TBL_SONG");

            // Clave primaria y nombre real de la restricción.
            entity.HasKey(c => c.IdCancion).HasName("PK_TBL_SONG_MS");

            // ID_SONG es IDENTITY(1,1): la base de datos genera el valor al insertar.
            entity.Property(c => c.IdCancion)
                  .HasColumnName("ID_SONG")
                  .ValueGeneratedOnAdd();

            // SONG_NAME es varchar(50) NOT NULL (IsUnicode(false) => varchar, no nvarchar).
            entity.Property(c => c.Nombre)
                  .HasColumnName("SONG_NAME")
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .IsRequired();

            // SONG_PATH es varchar(255) NOT NULL.
            entity.Property(c => c.Ruta)
                  .HasColumnName("SONG_PATH")
                  .HasMaxLength(255)
                  .IsUnicode(false)
                  .IsRequired();

            // PLAYS es int NULL, por eso la propiedad es int? (nullable).
            entity.Property(c => c.Reproducciones)
                  .HasColumnName("PLAYS");
        });
    }
}
