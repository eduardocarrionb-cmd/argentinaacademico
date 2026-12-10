using System;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;
using Argentina.Entidades;
using Argentina.LogicaNegocio;

namespace Argentina.PresentacionWeb
{
    public partial class Solicitud : PaginaBase
    {
        protected void Page_Load(object s, EventArgs e)
        {
            try
            {
                Solo("Alumno");
                if (!Models.PanelModelo.DemostracionAula) { Asistente.Visible = false; Mensaje.Text = "La matrícula y su ratificación se formalizan presencialmente en Secretaría Académica."; return; }
                if (!IsPostBack)
                {
                    var periodo = bll.Periodo(Cuenta.Id);
                    if (periodo.Rows.Count == 1)
                    {
                        var prev = bll.Bandeja(Cuenta.Id, new Filtro());
                        foreach (DataRow row in prev.Rows)
                            if ((int)row["PeriodoId"] == (int)periodo.Rows[0]["Id"])
                            {
                                Response.Redirect("Expediente.aspx?id=" + row["Id"], false);
                                Context.ApplicationInstance.CompleteRequest();
                                Asistente.Visible = false;
                                return;
                            }
                    }

                    var hoy = DateTime.UtcNow.AddHours(-5).Date;
                    if (periodo.Rows.Count != 1 || hoy < (DateTime)periodo.Rows[0]["Inicio"] || hoy > (DateTime)periodo.Rows[0]["Fin"])
                    {
                        Asistente.Visible = false;
                        Mensaje.Text = "La recepción de matrículas está cerrada. Consulta el calendario de Secretaría Académica.";
                        return;
                    }
                    var t = bll.Perfil(Cuenta.Id);
                    AcademicoBLL.Exigir(t.Rows.Count == 1, "Perfil no disponible.");
                    var x = t.Rows[0];
                    PerfilTexto.Text = "<p>" + E(x["Nombre"]) + " · DNI " + E(x["Dni"]) + "</p><p>" + E(x["Carrera"]) + " · Ciclo " + E(x["Ciclo"]) + ", sección " + E(x["Seccion"]) + " · " + E(x["Turno"]) + "</p><p>Periodo " + E(periodo.Rows[0]["Nombre"]) + " · Tarifa base S/ " + ((decimal)periodo.Rows[0]["Tarifa"]).ToString("0.00") + ". Recepción hasta el " + ((DateTime)periodo.Rows[0]["Fin"]).ToString("dd/MM/yyyy") + ".</p>";
                }
            }
            catch (Exception ex)
            {
                Asistente.Visible = false;
                Avisar(Mensaje, ex);
            }
        }

        protected void Presentar(object s, WizardNavigationEventArgs e)
        {
            try
            {
                AcademicoBLL.Exigir(Models.PanelModelo.DemostracionAula, "La matrícula se atiende presencialmente.");
                var documento=new IngresoBLL(Cuenta.Id).RespaldoPropio() ?? Leer(Boleta);
                int id = bll.Crear(Cuenta.Id, documento, Consentimiento.Checked);
                Response.Redirect("Expediente.aspx?id=" + id, false);
                Context.ApplicationInstance.CompleteRequest();
                Asistente.Visible = false;
            }
            catch (Exception ex)
            {
                e.Cancel = true;
                Avisar(Mensaje, ex);
            }
        }
    }
}
