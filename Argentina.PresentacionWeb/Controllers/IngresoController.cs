using System;
using System.Web.Mvc;
using Argentina.LogicaNegocio;

namespace Argentina.PresentacionWeb.Controllers
{
    [Authorize(Roles="Secretaria"), OutputCache(NoStore=true,Duration=0,VaryByParam="*")]
    public class IngresoController : Controller
    {
        private IngresoBLL Servicio { get { return new IngresoBLL(int.Parse(User.Identity.Name)); } }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Respaldo(string dni,System.Web.HttpPostedFileBase documento)
        {
            try
            {
                AcademicoBLL.Exigir(documento!=null && documento.ContentLength>0 && documento.ContentLength<=5242880,"Adjunta un PDF de hasta 5 MB.");
                using(var ms=new System.IO.MemoryStream()){
                    documento.InputStream.CopyTo(ms);
                    Servicio.GuardarRespaldo(dni,new Argentina.Entidades.Archivo { Nombre=documento.FileName,Contenido=ms.ToArray() });
                }
                TempData["Aviso"]="Documento disponible para el siguiente expediente del periodo.";
            }
            catch(Exception ex){ TempData["Aviso"]=new AcademicoBLL().Mensaje(ex); }
            return RedirectToAction("Index");
        }
        public ActionResult Carga(int id)
        {
            ViewData["Id"]=id;
            return View(Servicio.Oferta(id));
        }
        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Ajustar(int id,int[] unidades,string motivo)
        {
            try { Servicio.Ajustar(id,unidades,motivo); }
            catch(Exception ex){ TempData["Aviso"]=new AcademicoBLL().Mensaje(ex);return RedirectToAction("Carga",new { id=id }); }
            return Redirect("~/Expediente.aspx?id="+id);
        }
        public ActionResult Index() { return View(Servicio.Listar()); }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Verificar(int estudiante,int periodo,string padron,string escolar,bool identidad=false)
        {
            try
            {
                Servicio.Verificar(estudiante,periodo,padron,escolar,identidad);
                TempData["Aviso"]="Ingreso cotejado para este periodo y carrera.";
            }
            catch(Exception ex) { TempData["Aviso"]=new AcademicoBLL().Mensaje(ex); }
            return RedirectToAction("Index");
        }
    }
}
