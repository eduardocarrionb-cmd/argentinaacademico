using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using Argentina.LogicaNegocio;
using Argentina.Entidades;

namespace Argentina.PresentacionWeb
{
    public partial class Tramites : PaginaBase
    {
        protected global::System.Web.UI.WebControls.Label Mensaje;
        protected global::System.Web.UI.WebControls.Panel Nuevo;
        protected global::System.Web.UI.WebControls.DropDownList Concepto;
        protected global::System.Web.UI.WebControls.Literal Requisitos;
        protected global::System.Web.UI.WebControls.FileUpload Adjunto;
        protected global::System.Web.UI.WebControls.CheckBox Declaracion;
        protected global::System.Web.UI.WebControls.Button Crear;
        protected global::System.Web.UI.WebControls.GridView Grilla;
        protected System.Web.UI.HtmlControls.HtmlGenericControl Alta;
        protected DropDownList Estado;
        protected TextBox Buscar;
        protected void Page_Load(object s, EventArgs e)
        {
            try
            {
                Solo("Alumno", "Tesoreria", "Secretaria", "Direccion");
                Nuevo.Visible = Cuenta.Rol == "Alumno" && Models.PanelModelo.DemostracionAula;
                if (!IsPostBack)
                {
                    Nuevo.Visible = Nuevo.Visible && Models.PanelModelo.DemostracionAula;
                    if (Nuevo.Visible)
                    {
                        var catalogo=bll.Panel(Cuenta.Id,"Catalogo");
                        var admitidos=catalogo.AsEnumerable().Where(r => AcademicoBLL.AdmiteSolicitudVirtual((string)r["Codigo"]));
                        Concepto.DataSource=admitidos.Any()?admitidos.CopyToDataTable():catalogo.Clone();
                        Concepto.DataTextField = "Nombre";
                        Concepto.DataValueField = "Codigo";
                        Concepto.DataBind();
                        Elegir(null, null);
                    }

                    Estado.Items.Add(new ListItem("Todos", ""));
                    foreach (var estado in bll.ListaTramites(Cuenta.Id).AsEnumerable().Select(r => r["Estado"].ToString()).Distinct())
                        Estado.Items.Add(estado);
                    if (Cuenta.Rol == "Tesoreria")
                    {
                        var pendiente = Estado.Items.FindByValue("Tesoreria");
                        if (pendiente != null) pendiente.Text = "Vouchers por validar";
                        Grilla.EmptyDataText = "Sin coincidencias. Los vouchers aparecen cuando el alumno los envía. También se muestran los trámites asignados a Tesorería.";
                    }
                    Cargar();
                }
            }
            catch (Exception ex)
            {
                Nuevo.Visible = false;
                Avisar(Mensaje, ex);
            }
        }

        void Cargar()
        {
            var datos = bll.ListaTramites(Cuenta.Id);
            var filas = datos.AsEnumerable().Where(r => (Estado.SelectedValue == "" || r["Estado"].ToString() == Estado.SelectedValue) && (Buscar.Text.Trim() == "" || (r["Concepto"] + " " + r["Nombre"]).IndexOf(Buscar.Text.Trim(), StringComparison.OrdinalIgnoreCase) >= 0));
            datos = filas.Any() ? filas.CopyToDataTable() : datos.Clone();
            foreach (DataRow fila in datos.Rows)
                fila["Entrada"] = ((DateTime)fila["Entrada"]).AddHours(-5);
            Grilla.DataSource = datos;
            Grilla.DataBind();
        }

        protected void Filtrar(object sender, EventArgs e)
        {
            try
            {
                Grilla.PageIndex = 0;
                Cargar();
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }

        protected void Elegir(object s, EventArgs e)
        {
            if (IsPostBack) Alta.Attributes["open"] = "open";
            var rows = bll.Panel(Cuenta.Id, "Catalogo").Select("Codigo='" + Concepto.SelectedValue.Replace("'", "''") + "'");
            if (rows.Length == 0)
                return;
            var x = rows[0];
            var hoy = DateTime.UtcNow.AddHours(-5).Date;
            bool conFecha = x["Limite"] != DBNull.Value;
            bool habil = conFecha ? (DateTime)x["Limite"] >= hoy : x["Dias"] != DBNull.Value;
            bool futura = x["Apertura"] != DBNull.Value && (DateTime)x["Apertura"] > hoy;
            if (futura) habil = false;
            string codigo = Concepto.SelectedValue;
            decimal importe = Convert.ToDecimal(x["Importe"]);
            string costo = importe == 0 ? "Gratuito" : "S/ " + importe.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
            string plazo = x["Dias"] == DBNull.Value ? "Según cronograma" : E(x["Dias"]) + (Convert.ToInt32(x["Dias"]) == 1 ? " día hábil" : " días hábiles");
            string modalidad = (codigo == "13.1" || codigo == "14.1" || codigo == "14.2") ? "Canje y entrega física en Tesorería. Conserva tu recibo." : codigo == "7.1" || codigo == "21.1" ? "Solicitud en línea y cotejo presencial de originales." : "Presentación del expediente en línea. Consulta las indicaciones de la oficina para la entrega.";
            string cierre = conFecha ? "Recepción hasta el " + ((DateTime)x["Limite"]).ToString("dd/MM/yyyy") + "." : "Pendiente de publicación del cronograma.";
            if (futura) cierre = "La recepción abre el " + ((DateTime)x["Apertura"]).ToString("dd/MM/yyyy") + ". " + cierre;
            else if (conFecha && !habil) cierre = "Recepción cerrada desde el " + ((DateTime)x["Limite"]).AddDays(1).ToString("dd/MM/yyyy") + ".";
            Requisitos.Text = "<dl class='facts'><div><dt>Importe</dt><dd>" + costo + "</dd></div><div><dt>Plazo de atención</dt><dd>" + plazo + "</dd></div><div><dt>Oficina</dt><dd>" + E(Models.PanelModelo.NombreRol(x["Oficina"].ToString())) + "</dd></div></dl><p><strong>Cómo se atiende</strong><br>" + modalidad + "</p><p><strong>Requisitos</strong><br>" + E(x["Requisitos"]) + "</p>"
                + (importe > 0 ? "<p>El pago se realiza en el Banco de la Nación. Revisa el estado de la solicitud antes de depositar.</p>" : "")
                + (conFecha || !habil ? "<p class='message'>" + cierre + "</p>" : "");
            bool carpeta = (codigo == "13.1" || codigo == "14.1" || codigo == "14.2");
            Adjunto.Visible = !carpeta;
            Declaracion.Text = carpeta ? "Solicito la carpeta para recojo en Tesorería" : "Adjunto los requisitos indicados";
            Crear.Enabled = habil;
        }

        protected void Presentar(object s, EventArgs e)
        {
            try
            {
                Alta.Attributes["open"] = "open";
                AcademicoBLL.Exigir(Models.PanelModelo.DemostracionAula, "Presenta la solicitud mediante la Mesa de Partes institucional.");
                int id = bll.NuevoTramite(Cuenta.Id, Concepto.SelectedValue, Leer(Adjunto), Declaracion.Checked);
                Response.Redirect("Tramite.aspx?id=" + id, false);
                Context.ApplicationInstance.CompleteRequest();
                Nuevo.Visible = false;
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }

        protected void Paginar(object s, GridViewPageEventArgs e)
        {
            try
            {
                Grilla.PageIndex = e.NewPageIndex;
                Cargar();
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }
    }
}
