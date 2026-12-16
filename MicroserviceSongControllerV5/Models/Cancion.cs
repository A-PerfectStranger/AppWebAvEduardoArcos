using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Clase modelo que representa una canción almacenada en la tabla dbo.TBL_SONG
/// de la base de datos BDD_PoliMusic_Song.
/// </summary>
/// <remarks>
/// El mapeo de cada propiedad a su columna real (ID_SONG, SONG_NAME, SONG_PATH, PLAYS)
/// se configura en <see cref="Data.PoliMusicSongDbContext"/> mediante Fluent API.
/// Las anotaciones de datos se utilizan para validar automáticamente el cuerpo
/// de las peticiones HTTP (el atributo [ApiController] devuelve 400 si son inválidas).
/// </remarks>
public class Cancion
{
    /// <summary>
    /// Identificador único de la canción. Corresponde a la columna ID_SONG (IDENTITY).
    /// </summary>
    public int IdCancion { get; set; }

    /// <summary>
    /// Nombre de la canción. Corresponde a la columna SONG_NAME (varchar(50) NOT NULL).
    /// </summary>
    [Required(ErrorMessage = "El nombre de la canción es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre de la canción no puede superar los 50 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    /// <summary>
    /// Ruta relativa del archivo de audio. Corresponde a la columna SONG_PATH (varchar(255) NOT NULL).
    /// </summary>
    [Required(ErrorMessage = "La ruta del archivo de la canción es obligatoria.")]
    [StringLength(255, ErrorMessage = "La ruta del archivo no puede superar los 255 caracteres.")]
    public string Ruta { get; set; } = string.Empty;

    /// <summary>
    /// Número de reproducciones de la canción. Corresponde a la columna PLAYS (int NULL).
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "El número de reproducciones no puede ser negativo.")]
    public int? Reproducciones { get; set; }
}
