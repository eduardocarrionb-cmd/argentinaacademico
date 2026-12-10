using System;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;
using Argentina.Entidades;
using Argentina.LogicaNegocio;

namespace Argentina.PresentacionWeb
{
    public partial class Expediente : PaginaBase
    {
        protected Button Reenviar;
        protected TextBox ConstanciaOficial;
        protected HyperLink EnlaceCarga;
        protected void Page_Load(object s, EventArgs e)
        {
            try
            {
                Cargar();
            }
            catch (Exception ex)
            {
                Ficha.Visible = false;
                Avisar(Mensaje, ex);
            }
        }

        void Cargar()
        {
            var x = bll.Ver(Cuenta.Id, IdExp);
            string estado = (string)x["Estado"];
            bool alumno = Cuenta.Rol == "Alumno", tes = Cuenta.Rol == "Tesoreria", sec = Cuenta.Rol == "Secretaria";
            PagoForm.Visible = alumno && (estado == "Pendiente de voucher" || estado == "Observado por Tesorería");
            TesForm.Visible = tes && estado == "En revisión de Tesorería";
            SecForm.Visible = sec && estado == "En revisión de Secretaría";
            CorregirForm.Visible = alumno && estado == "Observado por Secretaría";
            Reenviar.Visible = alumno && estado == "Observado por Secretaría";
            
            Cierre.Visible = estado == "Matriculado" && (alumno || sec);
            ReferenciaForm.Visible = sec && estado == "Matriculado" && x["Referencia"] == DBNull.Value;
            EnlaceCarga.NavigateUrl="~/Ingreso/Carga?id="+IdExp;
            Cargo.NavigateUrl = "Cargo.aspx?id=" + IdExp;
            Cabecera.Text = "<p><strong>EXP-" + IdExp.ToString("00000") + " · " + E(x["Nombre"]) + "</strong></p><p>" + E(x["Carrera"]) + " · Ciclo " + E(x["Ciclo"]) + " · " + E(x["Seccion"]) + " · " + E(x["Turno"]) + "</p><p class='badge'>" + E(estado) + "</p><p>Importe del pago directo: S/ " + ((decimal)x["Monto"]).ToString("N2") + (string.IsNullOrWhiteSpace(Convert.ToString(x["Operacion"])) ? "" : " · Operación: " + E(x["Operacion"])) + "</p>";
            if ((decimal)x["SaldoFraccionado"] > 0)
                Cabecera.Text += "<p class='message'>Saldo de matrícula: S/ " + E(x["SaldoFraccionado"]) + ". Presenta el segundo pago en <a href='Tramites.aspx'>Trámites TUPA</a>.</p>";
            if (!string.IsNullOrWhiteSpace(Convert.ToString(x["Motivo"])))
                Cabecera.Text += "<p class='message'>" + E(x["Motivo"]) + "</p>";
            if (alumno)
            {
                string paso;
                switch (estado)
                {
                    case "Pendiente de voucher": paso = "Adjunta el comprobante del Banco de la Nación e ingresa el número de operación."; break;
                    case "En revisión de Tesorería": paso = "Tesorería está revisando tu comprobante. Consulta aquí el resultado."; break;
                    case "Observado por Tesorería": paso = "Lee la observación de Tesorería y vuelve a presentar el comprobante corregido."; break;
                    case "Matrícula habilitada": paso = "Consulta a Secretaría para actualizar tu expediente anterior."; break;
                    case "En revisión de Secretaría": paso = "Secretaría Académica está revisando tus documentos y unidades asignadas."; break;
                    case "Observado por Secretaría": paso = "Lee la observación, adjunta la corrección y vuelve a enviar el expediente."; break;
                    case "Matriculado": paso = x["Referencia"] == DBNull.Value ? "Descarga tu cargo interno. Secretaría tiene pendiente consignar la referencia de REGISTRA." : "Descarga tu cargo. Referencia registrada por Secretaría: " + E(x["Referencia"]); break;
                    default: paso = "Consulta el historial y el motivo de la decisión."; break;
                }
                Cabecera.Text += "<p class='message'><strong>Siguiente paso</strong><br>" + paso + "</p>";
            }
            if (Cuenta.Rol != "Administracion" && Cuenta.Rol != "Direccion")
            {
                var docs = bll.Archivos(Cuenta.Id, IdExp);
                Documentos.DataSource = docs;
                Documentos.DataBind();
                Visores.Text = "";
                VistaFoto.Text = "";
                foreach (DataRow f in docs.Rows)
                {
                    if (tes && (string)f["Clase"] != "Foto")
                        Visores.Text += "<details><summary>" + E(f["Clase"]) + "</summary><iframe title='Documento PDF' src='Archivo.aspx?id=" + f["Id"] + "'></iframe></details>";
                    if ((string)f["Clase"] == "Foto")
                        VistaFoto.Text = "<p><img class='foto' alt='Fotografía presentada' src='Archivo.aspx?id=" + f["Id"] + "'/></p><p>" + ((bool)x["FotoValidada"] ? "Foto validada" : "Foto pendiente de revisión") + "</p>";
                }
            }

            Seleccion.DataSource = bll.Seleccion(Cuenta.Id, IdExp);
            Seleccion.DataBind();
            Historial.DataSource = bll.Historial(Cuenta.Id, IdExp);
            Historial.DataBind();
            if (!IsPostBack)
            {
                Monto.Text = ((decimal)x["Monto"]).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

            }
        }

        protected void Voucher_Click(object s, EventArgs e)
        {
            try
            {
                bll.Voucher(Cuenta.Id, IdExp, Operacion.Text, Fecha(FechaDeposito.Text), Importe(Monto.Text), Canal.SelectedValue, Leer(VoucherPdf));
                VolverDetalle();
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }

        protected void Validar_Click(object s, EventArgs e)
        {
            try
            {
                bll.Validar(Cuenta.Id, IdExp, ((Button)s).CommandArgument == "1", MotivoPago.Text, Cotejo.Checked, BoletaRevisada.Checked);
                VolverDetalle();
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }

        protected void Resolver_Click(object s, EventArgs e)
        {
            try
            {
                bll.Resolver(Cuenta.Id, IdExp, ((Button)s).CommandArgument, MotivoAcademico.Text, DocumentosOk.Checked, AcademicoOk.Checked, ConstanciaOficial.Text);
                VolverDetalle();
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }

        protected void Corregir_Click(object s, EventArgs e)
        {
            try
            {
                bll.Corregir(Cuenta.Id, IdExp, ClaseCorreccion.SelectedValue, Leer(Correccion));
                VolverDetalle();
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }

        protected void Reenviar_Click(object sender, EventArgs e)
        {
            try
            {
                bll.ReenviarCorrecciones(Cuenta.Id, IdExp);
                VolverDetalle();
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }

        protected void Referencia_Click(object s, EventArgs e)
        {
            try
            {
                bll.Referencia(Cuenta.Id, IdExp, Referencia.Text);
                VolverDetalle();
            }
            catch (Exception ex)
            {
                Avisar(Mensaje, ex);
            }
        }
    }
}
