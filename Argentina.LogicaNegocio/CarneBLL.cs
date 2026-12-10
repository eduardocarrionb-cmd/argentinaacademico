using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using Argentina.AccesoDatos;

namespace Argentina.LogicaNegocio
{
    public class CarneBLL
    {
        private readonly int actor;
        public CarneBLL(int actor) { this.actor = actor; }
        private DataTable Consultar(string nombre, params SqlParameter[] parametros)
        {
            var args = new[] { new SqlParameter("@Actor", actor) }.Concat(parametros).ToArray();
            return SqlHelper.Consultar(Repositorio.Cadena, "dbo.Carne" + nombre, args);
        }
        public DataTable Listado() { return Consultar("Listado"); }
        public DataTable Periodos() { return Consultar("Periodos"); }
        public DataTable Bandeja(int id) { return Consultar("Bandeja", new SqlParameter("@Campana", id)); }
        public DataTable Lote(int id) { return Consultar("Lote", new SqlParameter("@Campana", id)); }
        public DataTable Imagen(int id) { return Consultar("Imagen", new SqlParameter("@Id", id)); }
        public void Abrir(int periodo, DateTime inicio, DateTime fin, string referencia)
        {
            AcademicoBLL.Exigir(!string.IsNullOrWhiteSpace(referencia) && referencia.Length <= 160, "Indica el comunicado institucional.");
            Consultar("Abrir", new SqlParameter("@Periodo", periodo), new SqlParameter("@Inicio", inicio),
                new SqlParameter("@Fin", fin), new SqlParameter("@Referencia", referencia.Trim()));
        }
        public void Resolver(int id,string version,bool aprobar,string detalle)
        {
            AcademicoBLL.Exigir(!string.IsNullOrWhiteSpace(detalle) && detalle.Length <= 240, "Describe el cotejo de identidad o la corrección requerida.");
            Consultar("Resolver",new SqlParameter("@Id",id),new SqlParameter("@Version",version ?? ""),
                new SqlParameter("@Aprobar",aprobar),new SqlParameter("@Detalle",detalle.Trim()));
        }
        public void Enviar(int id, Stream archivo, int longitud)
        {
            AcademicoBLL.Exigir(archivo != null && longitud > 0 && longitud <= 2097152, "Selecciona un JPEG de hasta 2 MB.");
            byte[] datos;
            using (var original = Image.FromStream(archivo, true, true))
            using (var salida = new MemoryStream())
            {
                AcademicoBLL.Exigir(original.RawFormat.Guid == ImageFormat.Jpeg.Guid &&
                    (long)original.Width * original.Height <= 12000000, "Usa un JPEG de hasta 12 megapíxeles.");
                using (var limpia = new Bitmap(original)) limpia.Save(salida, ImageFormat.Jpeg);
                datos = salida.ToArray();
            }
            Consultar("Enviar", new SqlParameter("@Campana", id), Repositorio.P("@Imagen",SqlDbType.VarBinary,datos,-1));
        }
    }
}
