using System.Web.Optimization;

namespace WebApiPoliMusicRestXMLV4
{
    public class BundleConfig
    {
        // Para obtener más información sobre las uniones, visite https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            // Utilice la versión de desarrollo de Modernizr para desarrollar y obtener información. De este modo, estará
            // para la producción, use la herramienta de compilación disponible en https://modernizr.com para seleccionar solo las pruebas que necesite.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            // Bootstrap 5: se usa el paquete "bundle" porque ya incluye Popper,
            // necesario para los desplegables y tooltips.
            // OJO: debe ser "Bundle" y NO "ScriptBundle". El minificador (Microsoft.Ajax.Utilities /
            // WebGrease) no entiende la sintaxis ES6 de Bootstrap 5 y lanza NullReferenceException
            // al renderizar la vista.
            bundles.Add(new Bundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.bundle.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/Site.css"));
        }
    }
}
