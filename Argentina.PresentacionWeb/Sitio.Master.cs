using System;
using System.Web.Security;
using System.Web.UI;

namespace Argentina.PresentacionWeb
{
    public partial class Sitio : MasterPage
    {
        protected void Page_Load(object s, EventArgs e)
        {
            var u = ((PaginaBase)Page).Cuenta;
            var menu = new Models.PanelModelo();
            menu.CargarAccesos(u.Rol);
            Enlaces.DataSource = menu.Accesos;
            Enlaces.DataBind();
            Identidad.Text = Server.HtmlEncode(u.Nombre + " · " + Models.PanelModelo.NombreRol(u.Rol));
        }

        protected System.Web.UI.WebControls.Repeater Enlaces;
        protected string Activa(object pagina)
        {
            return Request.Path.EndsWith("/" + pagina, StringComparison.OrdinalIgnoreCase) ? "page" : "false";
        }
        protected void CerrarSesion(object s, System.Web.UI.WebControls.LoginCancelEventArgs e)
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
        }
    }
}
