using System.Collections.Generic;
using System.Net;
using System.Web.Http;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    /// <summary>
    /// Servicio REST para la gestión de canciones (TBL_SONG).
    /// Publica y acepta <see cref="SongModel"/>; el repositorio trabaja con la entidad <see cref="Song"/>.
    /// </summary>
    public class SongController : ApiController
    {
        private readonly SongRepository songRepository;

        public SongController()
        {
            this.songRepository = new SongRepository();
        }

        // GET api/song
        public IEnumerable<SongModel> Get()
        {
            return SongModel.FromEntities(songRepository.GetSongs());
        }

        // GET api/song/{id}
        public IHttpActionResult Get(int id)
        {
            SongModel song = SongModel.FromEntity(songRepository.GetSongById(id));

            if (song == null)
            {
                return NotFound();
            }

            return Ok(song);
        }

        // POST api/song
        public IHttpActionResult Post([FromBody] SongModel song)
        {
            if (song == null)
            {
                return BadRequest("El cuerpo de la petición no contiene una canción válida.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            int newId = songRepository.AddSong(song.ToEntity());
            song.Id = newId; // Se devuelve el ID generado por la base de datos

            // 201 Created + cabecera Location apuntando al recurso creado
            return CreatedAtRoute("DefaultApi", new { controller = "Song", id = song.Id }, song);
        }

        // PUT api/song/{id}
        public IHttpActionResult Put(int id, [FromBody] SongModel song)
        {
            if (song == null)
            {
                return BadRequest("El cuerpo de la petición no contiene una canción válida.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Si el cuerpo no trae Id se asume el de la ruta.
            if (song.Id == 0)
            {
                song.Id = id;
            }

            if (id != song.Id)
            {
                return BadRequest("El identificador de la ruta no coincide con el identificador del cuerpo.");
            }

            int rowsAffected = songRepository.UpdateSong(song.ToEntity());

            if (rowsAffected > 0)
            {
                return StatusCode(HttpStatusCode.NoContent);
            }

            return NotFound();
        }

        // DELETE api/song/{id}
        public IHttpActionResult Delete(int id)
        {
            int rowsAffected = songRepository.DeleteSong(id);

            if (rowsAffected > 0)
            {
                return Ok();
            }

            return NotFound();
        }
    }
}
