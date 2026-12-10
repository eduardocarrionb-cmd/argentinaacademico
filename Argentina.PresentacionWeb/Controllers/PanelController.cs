using System;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using Argentina.LogicaNegocio;
using Argentina.PresentacionWeb.Models;

namespace Argentina.PresentacionWeb.Controllers
{
    [Authorize]
    public class PanelController : Controller
    {
        public ActionResult Index()
        {
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            int id;
            if (!int.TryParse(User.Identity.Name, out id))
            {
                FormsAuthentication.SignOut();
                return Redirect("~/Login.aspx");
            }

            var negocio = new AcademicoBLL();
            var modelo = new PanelModelo();
            try
            {
                var cuenta = negocio.Actual(id);
                if (negocio.ClavePendiente(id))
                    return Redirect("~/Clave.aspx");
                modelo.Nombre = cuenta.Nombre;
                modelo.Rol = cuenta.Rol;
                modelo.CargarAccesos(cuenta.Rol);
                modelo.Resumen = negocio.Panel(id, "Resumen");
            }
            catch (Exception ex)
            {
                modelo.Mensaje = negocio.Mensaje(ex);
            }

            return View(modelo);
        }

        [Authorize(Roles = "Tesoreria")]
        public ActionResult Entrega(int id)
        {
            int usuario = int.Parse(User.Identity.Name);
            var negocio = new AcademicoBLL();
            var tramite = negocio.VerTramite(usuario, id);
            if (((string)tramite["Codigo"] != "13.1" && (string)tramite["Codigo"] != "14.1" && (string)tramite["Codigo"] != "14.2") || (string)tramite["Estado"] != "Revisión final")
                return Redirect("~/Tramite.aspx?id=" + id);
            return View(tramite);
        }

        [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Tesoreria")]
        public ActionResult Entregar(int id)
        {
            int usuario = int.Parse(User.Identity.Name);
            var negocio = new AcademicoBLL();
            var tramite = negocio.VerTramite(usuario, id);
            if (((string)tramite["Codigo"] == "13.1" || (string)tramite["Codigo"] == "14.1" || (string)tramite["Codigo"] == "14.2") && (string)tramite["Estado"] == "Revisión final")
                negocio.AccionTramite(usuario, id, "Entregar", "Entrega física registrada.", "", null, 0, null);
            return Redirect("~/Tramite.aspx?id=" + id);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Salir()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return Redirect("~/Login.aspx");
        }
    }
}
