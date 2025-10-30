using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.Data;
using System.IO;

namespace WebAppAsi2.Views
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        public class Miembro
        {
            public string Nombre { get; set; }
            public DateTime FechaNacimiento { get; set; }
            public int Edad => DateTime.Now.Year - FechaNacimiento.Year - (DateTime.Now.DayOfYear < FechaNacimiento.DayOfYear ? 1 : 0);
            public int Peso { get; set; }
            public int Altura { get; set; }
        }

        private static List<Miembro> miembros = new List<Miembro>();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                miembros.Clear();
            }
        }

        protected void btnLeer_Click(object sender, EventArgs e)
        {
            if (fileUpload.HasFile)
            {
                using (var reader = new StreamReader(fileUpload.PostedFile.InputStream))
                {
                    string xmlContenido = reader.ReadToEnd();
                    XDocument xmlDoc = XDocument.Parse(xmlContenido);

                    miembros.Clear();

                    var familias = xmlDoc.Element("Familias")?.Elements("Familia");
                    if (familias != null)
                    {
                        foreach (var familia in familias)
                        {
                            var madre = familia.Element("Madre");
                            if (madre != null)
                            {
                                miembros.Add(new Miembro
                                {
                                    Nombre = madre.Element("Nombre")?.Value ?? "Sin nombre",
                                    FechaNacimiento = DateTime.TryParse(madre.Element("FechaNacimiento")?.Value, out DateTime fn) ? fn : DateTime.MinValue,
                                    Peso = int.TryParse(madre.Element("Peso")?.Value, out int peso) ? peso : 0,
                                    Altura = int.TryParse(madre.Element("Altura")?.Value, out int altura) ? altura : 0
                                });
                            }

                            var padre = familia.Element("Padre");
                            if (padre != null)
                            {
                                miembros.Add(new Miembro
                                {
                                    Nombre = padre.Element("Nombre")?.Value ?? "Sin nombre",
                                    FechaNacimiento = DateTime.TryParse(padre.Element("FechaNacimiento")?.Value, out DateTime fn) ? fn : DateTime.MinValue,
                                    Peso = int.TryParse(padre.Element("Peso")?.Value, out int peso) ? peso : 0,
                                    Altura = int.TryParse(padre.Element("Altura")?.Value, out int altura) ? altura : 0
                                });
                            }

                            var hijos = familia.Element("Hijos")?.Elements("Hijo");
                            if (hijos != null)
                            {
                                foreach (var hijo in hijos)
                                {
                                    miembros.Add(new Miembro
                                    {
                                        Nombre = hijo.Element("Nombre")?.Value ?? "Sin nombre",
                                        FechaNacimiento = DateTime.TryParse(hijo.Element("FechaNacimiento")?.Value, out DateTime fn) ? fn : DateTime.MinValue,
                                        Peso = int.TryParse(hijo.Element("Peso")?.Value, out int peso) ? peso : 0,
                                        Altura = int.TryParse(hijo.Element("Altura")?.Value, out int altura) ? altura : 0
                                    });
                                }
                            }
                        }
                    }

                    gvFamilia.DataSource = miembros;
                    gvFamilia.DataBind();
                }
            }
        }


        protected void btnOrdenEdad_Click(object sender, EventArgs e)
        {
            gvFamilia.DataSource = miembros.OrderBy(m => m.Edad).ToList();
            gvFamilia.DataBind();
        }

        protected void btnOrdenNombre_Click(object sender, EventArgs e)
        {
            gvFamilia.DataSource = miembros.OrderBy(m => m.Nombre).ToList();
            gvFamilia.DataBind();
        }
    }
}