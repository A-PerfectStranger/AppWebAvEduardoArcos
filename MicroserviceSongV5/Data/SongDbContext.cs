using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Data;

/// <summary>
/// Contexto de Entity Framework Core para la base de datos BDD_PoliMusic_Song.
/// Centraliza el mapeo entre el modelo <see cref="Song"/> y la tabla <c>dbo.TBL_SONG</c>.
/// </summary>
public class SongDbContext : DbContext
{
    /// <summary>
    /// Inicializa el contexto con las opciones configuradas por la inyección de dependencias
    /// (cadena de conexión de SQL Server, proveedor, etc.).
    /// </summary>
    /// <param name="options">Opciones del contexto proporcionadas por el contenedor de servicios.</param>
    public SongDbContext(DbContextOptions<SongDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Conjunto de canciones sobre el que se ejecutan las consultas y operaciones CRUD.
    /// </summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configura mediante Fluent API el mapeo exacto hacia la tabla existente creada por
    /// el script SQL, sin modificar su esquema (nombres de columnas, tipos y longitudes).
    /// </summary>
    /// <param name="modelBuilder">Constructor del modelo de EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(entity =>
        {
            // Tabla y clave primaria definidas en BDD_PoliMusic_Song.sql.
            entity.ToTable("TBL_SONG");
            entity.HasKey(song => song.IdSong).HasName("PK_TBL_SONG_MS");

            // ID_SONG es una columna IDENTITY(1,1): EF Core la genera al insertar.
            entity.Property(song => song.IdSong)
                .HasColumnName("ID_SONG")
                .ValueGeneratedOnAdd();

            // SONG_NAME es varchar(50) NOT NULL (no Unicode para coincidir con el script).
            entity.Property(song => song.SongName)
                .HasColumnName("SONG_NAME")
                .HasColumnType("varchar(50)")
                .HasMaxLength(50)
                .IsUnicode(false)
                .IsRequired();

            // SONG_PATH es varchar(255) NOT NULL.
            entity.Property(song => song.SongPath)
                .HasColumnName("SONG_PATH")
                .HasColumnType("varchar(255)")
                .HasMaxLength(255)
                .IsUnicode(false)
                .IsRequired();

            // PLAYS es int NULL: una canción puede no tener reproducciones registradas.
            entity.Property(song => song.Plays)
                .HasColumnName("PLAYS")
                .HasColumnType("int");
        });
    }
}
