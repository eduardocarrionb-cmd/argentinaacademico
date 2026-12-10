using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web.UI.WebControls;
using Argentina.LogicaNegocio;
using Argentina.Entidades;

namespace Argentina.PresentacionWeb
{
    public partial class Tramite : PaginaBase
    {
        protected Panel DatosCanje;
        protected TextBox ReciboCanje;
        protected global::System.Web.UI.WebControls.Label Mensaje;
        protected global::System.Web.UI.WebControls.Literal Cabecera;
        protected global::System.Web.UI.WebControls.Repeater Docs;
        protected global::System.Web.UI.WebControls.Panel Pago, Correccion, Revision;
        protected global::System.Web.UI.WebControls.TextBox Operacion, FechaDeposito, ImportePago, Motivo;
        protected global::System.Web.UI.WebControls.FileUpload Voucher, Subsanacion, Resultado;
        protected global::System.Web.UI.WebControls.CheckBox Revisado;
        protected global::System.Web.UI.WebControls.GridView Historia;
        protected void Page_Load(object s, EventArgs e)
        {
            try
            {
                Cargar();
            }
            catch (Exception ex)
            {
                Pago.Visible = Correccion.Visible = Revision.Visible = false;
                Avisar(Mensaje, ex);
            }
        }

        void Cargar()
        {
            var x = bll.VerTramite(Cuenta.Id, IdExp);
            string estado = (string)x["Estado"];
            DatosCanje.Visible=Cuenta.Rol=="Tesoreria" && estado=="Tesoreria";
            bool voucherObservado = estado == "Observado" && Convert.ToString(x["Retorno"]) == "Tesoreria";
            Pago.Visible = Cuenta.Rol == "Alumno" && (estado == "Pendiente de voucher" || voucherObservado);
            Correccion.Visible = Cuenta.Rol == "Alumno" && estado == "Observado" && !voucherObservado;
            Revision.Visible = (Cuenta.Rol == "Tesoreria" && estado == "Tesoreria") || (Cuenta.Rol == (string)x["Oficina"] && (estado == "Evaluación previa" || estado == "Revisión final"));
            Cabecera.Text = "<section><h2>" + E(x["Concepto"]) + "</h2><p>" + E(x["Nombre"]) + " · " + E(estado) + "</p><p>Importe: S/ " + E(x["Monto"]) + " · Vencimiento: " + (x["Vence"] == DBNull.Value ? "Por programar" : ((DateTime)x["Vence"]).ToString("dd/MM/yyyy")) + "</p><p>" + E(x["Requisitos"]) + "</p><p>" + E(x["Motivo"]) + "</p></section>";
            if (Convert.ToString(x["Codigo"])=="4.8" && estado=="Revisión final") Cabecera.Text += "<p>" + ((string)x["Oficina"]=="Secretaria" ? "Adjunta el informe para remitir la reserva a Dirección." : "Adjunta la resolución firmada para cerrar la reserva.") + "</p>";
            if (Cuenta.Rol == "Tesoreria" && estado == "Tesoreria")
            {
                Cabecera.Text += "<section><h2>Cotejo del voucher</h2><p>Operación bancaria: <strong>" + E(x["Operacion"]) + "</strong> · Fecha de depósito: " + Convert.ToDateTime(x["FechaPago"]).ToString("dd/MM/yyyy") + "</p><p>Compara estos datos y el importe con el depósito bancario. Al validar, la solicitud pasa a la siguiente etapa a cargo de " + E(Models.PanelModelo.NombreRol(x["Oficina"].ToString())) + ".</p></section>";
            }
            if ((Convert.ToString(x["Codigo"]) == "13.1" || Convert.ToString(x["Codigo"]) == "14.1" || Convert.ToString(x["Codigo"]) == "14.2") && estado == "Revisión final")
            {
                Cabecera.Text += "<section><h2>Entrega de carpeta</h2><p>Pago validado. Tesorería registra la entrega cuando el estudiante recibe la carpeta sellada.</p></section>";
                Revision.Visible = false;
                if (Cuenta.Rol == "Tesoreria")
                    Cabecera.Text += "<p><a class='btn' href='" + ResolveUrl("~/Panel/Entrega/" + IdExp) + "'>Registrar entrega física</a></p>";
                Resultado.Visible = false;
                Revisado.Text = "Confirmo que entregué la carpeta al estudiante";
            }
            if (voucherObservado && Pago.Visible && !IsPostBack)
            {
                Operacion.Text = Convert.ToString(x["Operacion"]);
                FechaDeposito.Text = Convert.ToDateTime(x["FechaPago"]).ToString("yyyy-MM-dd");
            }
            var d = bll.DocumentosTramite(Cuenta.Id, IdExp);
            d.Columns.Add("TramiteId", typeof(int));
            foreach (DataRow row in d.Rows)
                row["TramiteId"] = IdExp;
            Docs.DataSource = d;
            Docs.DataBind();
            Historia.DataSource = bll.HistoriaTramite(Cuenta.Id, IdExp);
            Historia.DataBind();
            if (!IsPostBack)
                ImportePago.Text = Convert.ToDecimal(x["Monto"]).ToString("0.00");
        }

        protected void Actuar(object s, EventArgs e)
        {
            try
            {
                string a = ((Button)s).CommandArgument;
                DateTime? fecha = null;
                decimal monto = 0;
                Archivo f = null;
                if (a == "Voucher")
                {
                    fecha = Fecha(FechaDeposito.Text);
                    monto = Importe(ImportePago.Text);
                    f = Leer(Voucher);
                }
                else if (a == "Corregir")
                    f = Leer(Subsanacion);
                else
                {
                    if (a == "Aceptar")
                        AcademicoBLL.Exigir(Revisado.Checked, "Confirma el cotejo de requisitos.");
                    f = Leer(Resultado);
                }

                bll.AccionTramite(Cuenta.Id, IdExp, a, Motivo.Text, a=="Aceptar" && DatosCanje.Visible ? ReciboCanje.Text : Operacion.Text, fecha, monto, f);
                Response.Redirect(Cuenta.Rol == "Alumno" ? "Tramite.aspx?id=" + IdExp : "Tramites.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }
    }
}
