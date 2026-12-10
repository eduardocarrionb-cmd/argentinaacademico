using System.Collections.Generic;
using System.Data;

namespace Argentina.PresentacionWeb.Models
{
    public class PanelModelo
    {
        public string Nombre { get; set; }
        public string Rol { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public string Mensaje { get; set; }
        public DataTable Resumen { get; set; }
        public List<AccesoPanel> Accesos { get; set; } = new List<AccesoPanel>();

        public static bool DemostracionAula { get { return string.Equals(System.Configuration.ConfigurationManager.AppSettings["DemostracionAula"], "true", System.StringComparison.OrdinalIgnoreCase); } }

        public static string NombreRol(string rol)
        {
            switch (rol)
            {
                case "Secretaria": return "Secretaría Académica";
                case "Tesoreria": return "Tesorería";
                case "Direccion": return "Dirección";
                case "Administracion": return "Administración";
                case "Administrador": return "Administrador del sistema";
                case "Alumno": return "Estudiante";
                default: return rol;
            }
        }
        public void CargarAccesos(string rol)
        {
            var modelo = this;
                switch (rol)
                {
                    case "Alumno":
                        modelo.Titulo = "Mi matrícula y mis trámites";
                        modelo.Descripcion = "Consulta tus envíos y continúa el paso que tienes pendiente.";
                        Agregar(modelo, "Campañas de carné", "Consulta la convocatoria, presenta tu fotografía y revisa observaciones.", "Carne");
                        Agregar(modelo, "Mi matrícula", "Consulta el estado, corrige observaciones y revisa tus unidades asignadas.", "Inicio.aspx");
                        if (DemostracionAula) Agregar(modelo, "Simular matrícula", "Presenta tu boleta de notas o documento de ingreso.", "Solicitud.aspx");
                        Agregar(modelo, "Trámites y beneficios", "Consulta los procedimientos con presentación virtual documentada.", "Tramites.aspx");
                        break;
                    case "Tesoreria":
                        modelo.Titulo = "Validación de pagos";
                        modelo.Descripcion = "Coteja vouchers del Banco de la Nación y habilita el siguiente paso del expediente.";
                        Agregar(modelo, "Cola de pagos de matrícula", "Coteja los comprobantes y registra el resultado.", "Inicio.aspx");
                        Agregar(modelo, "Pagos y trámites TUPA", "Coteja vouchers de otros trámites y atiende fraccionamientos y duplicados de recibo.", "Tramites.aspx");
                        break;
                    case "Secretaria":
                        Agregar(modelo, "Alertas y soporte", "Consulta vencimientos y registra incidencias.", "Gestion.aspx");
                        modelo.Titulo = "Secretaría académica";
                        modelo.Descripcion = "Confirma matrículas, revisa fotografías de carné y resuelve trámites académicos.";
                        Agregar(modelo, "Bandeja de matrículas", "Confirma, observa o rechaza solicitudes con pago validado.", "Inicio.aspx");
                        Agregar(modelo, "Ingresantes", "Coteja identidad, padrón y estudios antes de habilitar el expediente.", "Ingreso");
                        Agregar(modelo, "Campañas de carné", "Abre convocatorias, verifica identidad y exporta las fotos aprobadas.", "Carne");
                        Agregar(modelo, "Trámites académicos", "Atiende constancias, traslados y demás procedimientos TUPA.", "Tramites.aspx");
                        Agregar(modelo, "Padrón de estudiantes", "Consulta por carrera, turno o DNI.", "Estudiantes.aspx");
                        break;
                    case "Direccion":
                        Agregar(modelo, "Reportes y alertas", "Consulta los reportes de matrícula y las alertas pendientes.", "Gestion.aspx");
                        modelo.Titulo = "Dirección";
                        modelo.Descripcion = "Evalúa becas y trámites que requieren resolución administrativa.";
                        Agregar(modelo, "Becas y resoluciones", "Evalúa requisitos y adjunta la resolución correspondiente.", "Tramites.aspx");
                        Agregar(modelo, "Seguimiento de matrículas", "Consulta estados sin modificar pagos ni decisiones de Secretaría.", "Inicio.aspx");
                        break;
                    case "Administracion":
                        modelo.Titulo = "Administración";
                        modelo.Descripcion = "Consulta reportes de matrícula y avance de expedientes.";
                        Agregar(modelo, "Reportes de matrícula", "Filtra por año, carrera y turno, y exporta el resultado.", "Gestion.aspx");
                        Agregar(modelo, "Seguimiento de expedientes", "Consulta el avance general.", "Inicio.aspx");
                        break;
                    case "Administrador":
                        modelo.Titulo = "Administración del sistema";
                        modelo.Descripcion = "Gestiona cuentas, importa alumnos y configura el calendario institucional.";
                        Agregar(modelo, "Cuentas e importaciones", "Previsualiza listas de alumnos y administra accesos.", "Gestion.aspx");
                        Agregar(modelo, "Periodo y tarifa", "Configura las fechas del periodo activo y la tarifa base.", "Configuracion.aspx");
                        Agregar(modelo, "Padrón de estudiantes", "Consulta por carrera, turno o DNI.", "Estudiantes.aspx");
                        break;
                    case "Soporte":
                        modelo.Titulo = "Mesa de soporte";
                        modelo.Descripcion = "Atiende incidencias técnicas sin acceso a documentos académicos.";
                        Agregar(modelo, "Atender incidencias", "Consulta los casos abiertos y registra la respuesta.", "Gestion.aspx");
                        break;
                    default:
                        modelo.Titulo = "Panel";
                        modelo.Descripcion = "Accesos disponibles para tu cuenta.";
                        break;
                }

            if (rol == "Alumno" || rol == "Tesoreria")
                Agregar(modelo, "Soporte técnico", "Registra una incidencia y consulta su respuesta.", "Gestion.aspx");
            Agregar(modelo, "Mi cuenta", "Actualiza tu contraseña y tu correo de recuperación.", "Clave.aspx");
        }
        private static void Agregar(PanelModelo modelo, string nombre, string descripcion, string pagina)
        {
            modelo.Accesos.Add(new AccesoPanel { Nombre = nombre, Descripcion = descripcion, Pagina = pagina });
        }
    }

    public class AccesoPanel
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string Pagina { get; set; }
    }
}
