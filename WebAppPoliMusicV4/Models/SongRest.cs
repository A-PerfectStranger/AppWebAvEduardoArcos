namespace WebAppPoliMusicV4.Models
{
    /// <summary>
    /// Modelo con la forma en la que el servicio REST (WebApiPoliMusicRestXMLV4)
    /// entrega cada canción.
    /// Los nombres de las propiedades son, a propósito, los encabezados que se
    /// muestran en el GridView de la página Song.aspx.
    /// </summary>
    public class SongRest
    {
        /// <summary>Identificador de la canción (elemento &lt;Id&gt; del XML).</summary>
        public int IdSong { get; set; }

        /// <summary>Nombre de la canción (elemento &lt;Name&gt; del XML).</summary>
        public string SongName { get; set; }

        /// <summary>Ruta del archivo de audio (elemento &lt;Path&gt; del XML).</summary>
        public string SongPath { get; set; }

        /// <summary>Número de reproducciones (elemento &lt;Plays&gt; del XML).</summary>
        public int Plays { get; set; }
    }
}
