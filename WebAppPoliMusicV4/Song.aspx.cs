using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.UI;
using System.Xml.Linq;
using WebAppPoliMusicV4.Models;

namespace WebAppPoliMusicV4
{
    /// <summary>
    /// Página que consume las tres fuentes de datos de la solución:
    /// 1) El servicio REST (WebApiPoliMusicRestXMLV4) que responde en XML.
    /// 2) El servicio SOAP (WebServicePoliMusicV4) método Read, que devuelve entidades.
    /// 3) El servicio SOAP método ReadDataSet, que devuelve un DataSet.
    /// </summary>
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Las dos llamadas SOAP son sincrónicas: se resuelven antes de dibujar la página.
                LoadSongsSoap();
                LoadSongsSoapDataSet();

                // La llamada REST es asíncrona: se registra para que ASP.NET espere
                // a que termine antes de generar el HTML (la página tiene Async="true").
                RegisterAsyncTask(new PageAsyncTask(LoadSongsRestXml));
            }
        }

        /// <summary>
        /// Llama al método Read del servicio SOAP y enlaza el arreglo de canciones.
        /// El GridView genera las columnas Id, Name, Path y Plays.
        /// </summary>
        private void LoadSongsSoap()
        {
            try
            {
                ServiceReferenceSong.WebServiceSongSoapClient client = new ServiceReferenceSong.WebServiceSongSoapClient();
                try
                {
                    ServiceReferenceSong.Song[] songs = client.Read();
                    if (songs != null && songs.Length > 0)
                    {
                        gridViewSong.DataSource = songs;
                        gridViewSong.DataBind();
                    }
                }
                finally
                {
                    CloseQuietly(client);
                }
            }
            catch (Exception ex)
            {
                litSoapError.Text = BuildError(
                    "No se pudo leer el servicio SOAP (WebServicePoliMusicV4). " +
                    "Comprueba que el proyecto WebServicePoliMusicV4 esté en ejecución.",
                    ex);
            }
        }

        /// <summary>
        /// Llama al método ReadDataSet del servicio SOAP y enlaza la primera tabla.
        /// </summary>
        private void LoadSongsSoapDataSet()
        {
            try
            {
                ServiceReferenceSong.WebServiceSongSoapClient client = new ServiceReferenceSong.WebServiceSongSoapClient();
                try
                {
                    System.Data.DataTable dtSong = client.ReadDataSet().Tables[0];
                    if (dtSong != null && dtSong.Rows.Count > 0)
                    {
                        gridViewSong1.DataSource = dtSong;
                        gridViewSong1.DataBind();
                    }
                }
                finally
                {
                    CloseQuietly(client);
                }
            }
            catch (Exception ex)
            {
                litSoapError.Text += BuildError(
                    "No se pudo leer el DataSet del servicio SOAP (WebServicePoliMusicV4).",
                    ex);
            }
        }

        /// <summary>
        /// Llama al servicio REST pidiendo explícitamente XML y enlaza las canciones.
        /// </summary>
        private async Task LoadSongsRestXml()
        {
            string apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"];

            if (string.IsNullOrEmpty(apiSongUrl))
            {
                litRestError.Text = "<p class=\"text-danger\">Falta la clave <code>ApiSongUrl</code> en el Web.config de WebAppPoliMusicV4.</p>";
                return;
            }

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.Timeout = TimeSpan.FromSeconds(30);

                    // El servicio responde en JSON y en XML; aquí se pide XML.
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));

                    using (HttpResponseMessage response = await client.GetAsync(apiSongUrl))
                    {
                        response.EnsureSuccessStatusCode();

                        string xml = await response.Content.ReadAsStringAsync();

                        gridViewSongRestXml.DataSource = ParseSongs(xml);
                        gridViewSongRestXml.DataBind();
                    }
                }
            }
            catch (Exception ex)
            {
                litRestError.Text = BuildError(
                    "No se pudo leer el servicio REST (" + apiSongUrl + "). " +
                    "Comprueba que el proyecto WebApiPoliMusicRestXMLV4 esté en ejecución.",
                    ex);
            }
        }

        /// <summary>
        /// Convierte el XML del servicio REST en una lista de <see cref="SongRest"/>.
        /// Se buscan los elementos por nombre local para no depender del prefijo ni del namespace.
        /// </summary>
        private static List<SongRest> ParseSongs(string xml)
        {
            List<SongRest> songs = new List<SongRest>();

            if (string.IsNullOrWhiteSpace(xml))
            {
                return songs;
            }

            XDocument document = XDocument.Parse(xml);

            IEnumerable<XElement> nodes = document.Descendants()
                .Where(node => node.Name.LocalName == "Song");

            foreach (XElement node in nodes)
            {
                songs.Add(new SongRest
                {
                    IdSong = ReadInt32(node, "Id"),
                    SongName = ReadString(node, "Name"),
                    SongPath = ReadString(node, "Path"),
                    Plays = ReadInt32(node, "Plays")
                });
            }

            return songs;
        }

        private static string ReadString(XElement parent, string name)
        {
            XElement child = parent.Elements().FirstOrDefault(element => element.Name.LocalName == name);
            return child == null ? string.Empty : child.Value;
        }

        private static int ReadInt32(XElement parent, string name)
        {
            int value;
            return int.TryParse(ReadString(parent, name), NumberStyles.Integer, CultureInfo.InvariantCulture, out value)
                ? value
                : 0;
        }

        /// <summary>
        /// Cierra el proxy SOAP sin enmascarar el error original: si el canal quedó
        /// en estado fallido se aborta en lugar de cerrarlo.
        /// </summary>
        private static void CloseQuietly(ServiceReferenceSong.WebServiceSongSoapClient client)
        {
            try
            {
                client.Close();
            }
            catch
            {
                client.Abort();
            }
        }

        /// <summary>
        /// Devuelve un párrafo de error con el mensaje de la excepción ya codificado en HTML.
        /// </summary>
        private string BuildError(string message, Exception ex)
        {
            return "<p class=\"text-danger\">" + Server.HtmlEncode(message) +
                   " <strong>Detalle:</strong> " + Server.HtmlEncode(ex.Message) + "</p>";
        }
    }
}
