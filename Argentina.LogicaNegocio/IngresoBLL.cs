using System.Data;
using System.Data.SqlClient;
using Argentina.AccesoDatos;
namespace Argentina.LogicaNegocio
{
    public class IngresoBLL
    {
        private readonly int actor;
        public IngresoBLL(int actor) { this.actor=actor; }
        public void GuardarRespaldo(string dni, Argentina.Entidades.Archivo archivo)
        {
            archivo=AcademicoBLL.ValidarArchivo(archivo,false);
            AcademicoBLL.Exigir(System.Text.RegularExpressions.Regex.IsMatch(dni ?? "",@"\A[0-9]{8}\z"),"Indica un DNI de ocho dígitos.");
            SqlHelper.Ejecutar(Repositorio.Cadena,"dbo.RespaldoGuardar",new SqlParameter("@Actor",actor),new SqlParameter("@Dni",dni),
                new SqlParameter("@Nombre",archivo.Nombre),Repositorio.P("@Contenido",SqlDbType.VarBinary,archivo.Contenido,-1));
        }
        public Argentina.Entidades.Archivo RespaldoPropio()
        {
            var t=SqlHelper.Consultar(Repositorio.Cadena,"dbo.RespaldoPropio",new SqlParameter("@Actor",actor));
            return t.Rows.Count==0 ? null : new Argentina.Entidades.Archivo { Nombre=(string)t.Rows[0]["Nombre"],Contenido=(byte[])t.Rows[0]["Contenido"] };
        }
        public DataTable Oferta(int id)
        {
            return SqlHelper.Consultar(Repositorio.Cadena,"dbo.CargaOferta",new SqlParameter("@Actor",actor),new SqlParameter("@Id",id));
        }
        public void Ajustar(int id,int[] unidades,string motivo)
        {
            AcademicoBLL.Exigir(unidades!=null && unidades.Length>0 && !string.IsNullOrWhiteSpace(motivo) && motivo.Length<=240,"Indica unidades y sustento académico.");
            var carga=new System.Xml.Linq.XElement("carga");
            foreach(int unidad in unidades) carga.Add(new System.Xml.Linq.XElement("ud",unidad));
            SqlHelper.Ejecutar(Repositorio.Cadena,"dbo.CargaAjustar",new SqlParameter("@Actor",actor),new SqlParameter("@Id",id),
                Repositorio.P("@Unidades",SqlDbType.Xml,carga.ToString()),new SqlParameter("@Motivo",motivo.Trim()));
        }
        public DataTable Listar()
        {
            return SqlHelper.Consultar(Repositorio.Cadena,"dbo.IngresoLista",new SqlParameter("@Actor",actor));
        }
        public void Verificar(int estudiante,int periodo,string padron,string escolar,bool identidad)
        {
            AcademicoBLL.Exigir(identidad,"Coteja la identidad antes de habilitar el expediente.");
            AcademicoBLL.Exigir(!string.IsNullOrWhiteSpace(padron) && padron.Length<=160 &&
                !string.IsNullOrWhiteSpace(escolar) && escolar.Length<=160,"Indica las referencias del padrón y del documento escolar.");
            SqlHelper.Ejecutar(Repositorio.Cadena,"dbo.IngresoVerificar",new SqlParameter("@Actor",actor),
                new SqlParameter("@Estudiante",estudiante),new SqlParameter("@Periodo",periodo),
                new SqlParameter("@Padron",padron.Trim()),new SqlParameter("@Escolar",escolar.Trim()));
        }
    }
}
