namespace WebApiPoliMusicRestXMLV4.Models
{
    /// <summary>
    /// Entidad de persistencia que representa una fila de la tabla TBL_SONG.
    /// No se expone directamente en la API: para eso está <see cref="SongModel"/>,
    /// que añade las validaciones y las propiedades calculadas.
    /// </summary>
    public class Song
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public int? Plays { get; set; }
    }
}
