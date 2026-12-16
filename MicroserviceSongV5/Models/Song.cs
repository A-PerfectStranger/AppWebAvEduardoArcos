using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongV5.Models;

/// <summary>
/// Modelo de dominio que representa una canción de PoliMusic.
/// Se corresponde con la tabla <c>dbo.TBL_SONG</c> del script BDD_PoliMusic_Song.sql.
/// </summary>
public class Song
{
    /// <summary>
    /// Identificador único de la canción (columna <c>ID_SONG</c>, clave primaria identity).
    /// </summary>
    public int IdSong { get; set; }

    /// <summary>
    /// Nombre visible de la canción (columna <c>SONG_NAME</c>, varchar(50) NOT NULL).
    /// </summary>
    [Required(ErrorMessage = "El nombre de la canción es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre de la canción no puede superar los 50 caracteres.")]
    public string SongName { get; set; } = string.Empty;

    /// <summary>
    /// Ruta relativa del archivo de audio (columna <c>SONG_PATH</c>, varchar(255) NOT NULL).
    /// </summary>
    [Required(ErrorMessage = "La ruta del archivo de la canción es obligatoria.")]
    [StringLength(255, ErrorMessage = "La ruta del archivo de la canción no puede superar los 255 caracteres.")]
    public string SongPath { get; set; } = string.Empty;

    /// <summary>
    /// Número de reproducciones acumuladas (columna <c>PLAYS</c>, int NULL).
    /// </summary>
    [Range(0, int.MaxValue, ErrorMessage = "El número de reproducciones no puede ser negativo.")]
    public int? Plays { get; set; }
}
