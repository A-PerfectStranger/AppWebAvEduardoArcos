using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using WebApiPoliMusicRestXMLV4.Models;

namespace WebApiPoliMusicRestXMLV4.Repositories
{
    public class SongRepository
    {
        private const string ConnectionStringName = "BDD_PoliMusicConnectionString";

        private readonly string connectionString;

        public SongRepository()
        {
            // Retrieve connection string from configuration
            ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionStringName];

            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "No se encontró la cadena de conexión '" + ConnectionStringName + "' en el archivo Web.config.");
            }

            connectionString = settings.ConnectionString;
        }

        public IEnumerable<Song> GetSongs()
        {
            List<Song> songs = new List<Song>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("SELECT [ID_SONG],[SONG_NAME],[SONG_PATH],[PLAYS] FROM [TBL_SONG] ORDER BY [ID_SONG]", connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        songs.Add(MapSong(reader));
                    }
                }
            }

            return songs;
        }

        public Song GetSongById(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM TBL_SONG WHERE ID_SONG = @Id", connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return MapSong(reader);
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Inserta la canción y devuelve el ID generado por la base de datos.
        /// </summary>
        public int AddSong(Song song)
        {
            if (song == null)
            {
                throw new ArgumentNullException("song");
            }

            const string sql =
                "INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH, PLAYS) VALUES (@SongName, @SongPath, @Plays);" +
                " SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@SongName", (object)song.Name ?? DBNull.Value);
                command.Parameters.AddWithValue("@SongPath", (object)song.Path ?? DBNull.Value);
                command.Parameters.AddWithValue("@Plays", (object)song.Plays ?? DBNull.Value);

                connection.Open();

                object result = command.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                {
                    return 0;
                }

                return Convert.ToInt32(result);
            }
        }

        public int UpdateSong(Song song)
        {
            if (song == null)
            {
                throw new ArgumentNullException("song");
            }

            const string sql = "UPDATE TBL_SONG SET SONG_NAME = @SongName, SONG_PATH = @SongPath, PLAYS = @Plays WHERE ID_SONG = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", song.Id);
                command.Parameters.AddWithValue("@SongName", (object)song.Name ?? DBNull.Value);
                command.Parameters.AddWithValue("@SongPath", (object)song.Path ?? DBNull.Value);
                command.Parameters.AddWithValue("@Plays", (object)song.Plays ?? DBNull.Value);

                connection.Open();

                return command.ExecuteNonQuery();
            }
        }

        public int DeleteSong(int id)
        {
            const string sql = "DELETE FROM TBL_SONG WHERE ID_SONG = @Id";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                connection.Open();

                return command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Convierte la fila actual del lector en un <see cref="Song"/>,
        /// contemplando los valores NULL de la base de datos.
        /// </summary>
        private static Song MapSong(SqlDataReader reader)
        {
            return new Song
            {
                Id = Convert.ToInt32(reader["ID_SONG"]),
                Name = reader["SONG_NAME"] == DBNull.Value ? null : Convert.ToString(reader["SONG_NAME"]),
                Path = reader["SONG_PATH"] == DBNull.Value ? null : Convert.ToString(reader["SONG_PATH"]),
                Plays = reader["PLAYS"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["PLAYS"])
            };
        }
    }
}
