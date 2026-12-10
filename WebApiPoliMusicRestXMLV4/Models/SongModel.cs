using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace WebApiPoliMusicRestXMLV4.Models
{
    /// <summary>
    /// Modelo (contrato) que expone la Web API para una canción.
    /// Se serializa tanto en JSON como en XML, y es el que valida los datos
    /// de entrada. La clase <see cref="Song"/> queda como entidad de persistencia
    /// utilizada por <c>SongRepository</c>.
    /// </summary>
    [DataContract(Name = "Song", Namespace = "")]
    [XmlRoot("Song")]
    public class SongModel
    {
        /// <summary>Prefijo virtual con el que se guardan los archivos en la base de datos.</summary>
        public const string SongFilesVirtualRoot = "~/songFiles/";

        /// <summary>Identificador de la canción (clave primaria ID_SONG).</summary>
        [DataMember(Order = 1)]
        [Range(0, int.MaxValue, ErrorMessage = "El identificador no puede ser negativo.")]
        public int Id { get; set; }

        /// <summary>Nombre de la canción (SONG_NAME).</summary>
        [DataMember(Order = 2)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "El nombre de la canción es obligatorio.")]
        [StringLength(200, MinimumLength = 1, ErrorMessage = "El nombre debe tener entre 1 y 200 caracteres.")]
        public string Name { get; set; }

        /// <summary>Ruta del archivo de audio (SONG_PATH), por ejemplo <c>~/songFiles/bensound-dreams.mp3</c>.</summary>
        [DataMember(Order = 3)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "La ruta del archivo es obligatoria.")]
        [StringLength(500, MinimumLength = 1, ErrorMessage = "La ruta debe tener entre 1 y 500 caracteres.")]
        public string Path { get; set; }

        /// <summary>Número de reproducciones (PLAYS). Puede ser nulo.</summary>
        [DataMember(Order = 4)]
        [Range(0, int.MaxValue, ErrorMessage = "El número de reproducciones no puede ser negativo.")]
        public int? Plays { get; set; }

        /// <summary>
        /// Ruta resuelta a partir de <see cref="Path"/>, lista para usar desde el cliente:
        /// convierte <c>~/songFiles/x.mp3</c> en <c>/songFiles/x.mp3</c>.
        /// Es calculada: el valor que llegue en una petición se ignora.
        /// </summary>
        [DataMember(Order = 5)]
        public string Url
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Path))
                {
                    return null;
                }

                string path = Path.Trim();

                // "~/songFiles/x.mp3" -> "/songFiles/x.mp3"
                if (path.StartsWith("~/", StringComparison.Ordinal))
                {
                    return path.Substring(1);
                }

                // "songFiles/x.mp3" -> "/songFiles/x.mp3"
                if (!path.StartsWith("/", StringComparison.Ordinal))
                {
                    return "/" + path;
                }

                return path;
            }

            // DataContractSerializer exige un método "set" para los DataMember,
            // aunque la propiedad sea calculada.
            private set { }
        }

        /// <summary>Nombre del archivo de audio, sin carpetas. Calculada.</summary>
        [DataMember(Order = 6)]
        public string FileName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(Path))
                {
                    return null;
                }

                int index = Path.LastIndexOfAny(new[] { '/', '\\' });
                return index >= 0 ? Path.Substring(index + 1) : Path;
            }

            private set { }
        }

        /// <summary>
        /// Convierte el modelo en la entidad que entiende <c>SongRepository</c>.
        /// </summary>
        public Song ToEntity()
        {
            return new Song
            {
                Id = this.Id,
                Name = this.Name,
                Path = this.Path,
                Plays = this.Plays
            };
        }

        /// <summary>
        /// Copia los datos del modelo sobre una entidad existente
        /// (útil en las actualizaciones, para no crear objetos nuevos).
        /// </summary>
        public void CopyTo(Song song)
        {
            if (song == null)
            {
                throw new ArgumentNullException("song");
            }

            song.Id = this.Id;
            song.Name = this.Name;
            song.Path = this.Path;
            song.Plays = this.Plays;
        }

        /// <summary>
        /// Crea el modelo a partir de una entidad. Devuelve <c>null</c> si la entidad es <c>null</c>.
        /// </summary>
        public static SongModel FromEntity(Song song)
        {
            if (song == null)
            {
                return null;
            }

            return new SongModel
            {
                Id = song.Id,
                Name = song.Name,
                Path = song.Path,
                Plays = song.Plays
            };
        }

        /// <summary>
        /// Convierte una colección de entidades en una lista de modelos.
        /// Nunca devuelve <c>null</c>.
        /// </summary>
        public static List<SongModel> FromEntities(IEnumerable<Song> songs)
        {
            if (songs == null)
            {
                return new List<SongModel>();
            }

            return songs.Where(song => song != null)
                        .Select(FromEntity)
                        .ToList();
        }

        /// <summary>Representación de texto, útil para depurar.</summary>
        public override string ToString()
        {
            return string.Format("{0} - {1} ({2} reproducciones)", Id, Name, Plays.HasValue ? Plays.Value : 0);
        }
    }
}
