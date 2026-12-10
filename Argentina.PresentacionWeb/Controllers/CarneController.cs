using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using Argentina.LogicaNegocio;

namespace Argentina.PresentacionWeb.Controllers
{
    [Authorize(Roles="Secretaria,Alumno")]
    [OutputCache(NoStore=true, Duration=0, VaryByParam="*")]
    public class CarneController : Controller
    {
        private CarneBLL Servicio { get { return new CarneBLL(int.Parse(User.Identity.Name)); } }
        public ActionResult Index(int id=0)
        {
            ViewData["Campana"]=id;
            if (User.IsInRole("Secretaria"))
            {
                ViewData["Periodos"]=Servicio.Periodos();
                ViewData["Bandeja"]=Servicio.Bandeja(id);
            }
            return View(Servicio.Listado());
        }
        private ActionResult Guardar(Action guardar,int id)
        {
            try { guardar(); TempData["Aviso"]="Cambios guardados."; }
            catch (Exception ex) { TempData["Aviso"]=new AcademicoBLL().Mensaje(ex); }
            return RedirectToAction("Index",new { id=id });
        }
        [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Secretaria")]
        public ActionResult Abrir(int periodo, DateTime inicio, DateTime fin,string referencia)
        {
            if(!ModelState.IsValid) return new HttpStatusCodeResult(400);
            return Guardar(()=>Servicio.Abrir(periodo,inicio,fin,referencia),0);
        }
        [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Alumno")]
        public ActionResult Enviar(int id,HttpPostedFileBase foto)
        {
            return Guardar(()=>Servicio.Enviar(id,foto==null?null:foto.InputStream,foto==null?0:foto.ContentLength),id);
        }
        [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Secretaria")]
        public ActionResult Resolver(int id,int campana,string version,bool aprobar,string detalle)
        {
            return Guardar(()=>Servicio.Resolver(id,version,aprobar,detalle),campana);
        }
        [Authorize(Roles="Secretaria")]
        public ActionResult Imagen(int id)
        {
            var filas=Servicio.Imagen(id).Rows;
            if(filas.Count==0) return HttpNotFound();
            return File((byte[])filas[0]["Imagen"],"image/jpeg");
        }
        private static string Segmento(object valor)
        {
            return Regex.Replace(Convert.ToString(valor),@"[^\p{L}\p{N} -]","_");
        }
        [HttpPost,ValidateAntiForgeryToken,Authorize(Roles="Secretaria")]
        public ActionResult Exportar(int id)
        {
            var filas=Servicio.Lote(id).Rows;
            if(filas.Count==0) { TempData["Aviso"]="Aún no hay fotografías aprobadas para este lote."; return RedirectToAction("Index",new { id=id }); }
            using(var ms=new MemoryStream())
            {
                using(var zip=new ZipArchive(ms,ZipArchiveMode.Create,true))
                foreach(DataRow r in filas)
                {
                    string ruta=string.Join("/",Segmento(r["Carrera"]),Segmento(r["Turno"]),"Ciclo-"+Segmento(r["Ciclo"]),"Seccion-"+Segmento(r["Seccion"]),Segmento(r["Dni"])+".jpg");
                    byte[] datos=(byte[])r["Imagen"];
                    using(var st=zip.CreateEntry(ruta,CompressionLevel.NoCompression).Open()) st.Write(datos,0,datos.Length);
                }
                return File(ms.ToArray(),"application/zip","Carne-convocatoria-"+id+".zip");
            }
        }
    }
}
