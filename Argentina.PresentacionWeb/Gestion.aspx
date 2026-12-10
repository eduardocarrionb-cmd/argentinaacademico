<%@ Page Language="C#" MasterPageFile="~/Sitio.Master" AutoEventWireup="true" CodeBehind="Gestion.aspx.cs" Inherits="Argentina.PresentacionWeb.Gestion" %>
<asp:Content ID="Main" ContentPlaceHolderID="Contenido" runat="server">
<h1>
<asp:Literal ID="Titulo" runat="server"/>
</h1>
<asp:Label ID="Mensaje" runat="server"/>
<asp:Panel ID="Reportes" runat="server">
<section>
<h2>Reporte de matrículas</h2>
<p>Los importes corresponden a pagos directos de matrícula. Los beneficios TUPA se registran por separado; este reporte no es un cierre de caja.</p>
<div class="filters">
<div>
<asp:Label runat="server" AssociatedControlID="AnioReporte">Año</asp:Label>
<asp:DropDownList ID="AnioReporte" runat="server"/>
</div>
<div>
<asp:Label runat="server" AssociatedControlID="CarreraReporte">Carrera</asp:Label>
<asp:DropDownList ID="CarreraReporte" runat="server"/>
</div>
<div>
<asp:Label runat="server" AssociatedControlID="TurnoReporte">Turno</asp:Label>
<asp:DropDownList ID="TurnoReporte" runat="server">
<asp:ListItem Value="">Ambos</asp:ListItem>
<asp:ListItem>Diurno</asp:ListItem>
<asp:ListItem>Nocturno</asp:ListItem>
</asp:DropDownList>
</div>
</div>
<asp:Button runat="server" Text="Filtrar reporte" OnClick="FiltrarGestion"/>
<asp:Button runat="server" Text="Exportar CSV" OnClick="ExportarReporte"/>
<asp:GridView ID="Reporte" runat="server" EmptyDataText="Todavía no hay matrículas para estos filtros."/>
</section>
</asp:Panel>
<asp:Panel ID="Admin" runat="server">
<section>
<h2>Importar alumnos</h2>
<p>
<a href="plantilla_alumnos.csv">Descargar plantilla CSV</a> · Usuario: a + DNI. Contraseña temporal con cambio obligatorio al ingresar.</p>
<asp:FileUpload ID="Csv" runat="server" accept=".csv"/>
<asp:Button runat="server" Text="Previsualizar" OnClick="Previsualizar"/>
<asp:GridView EmptyDataText="No hay registros para mostrar." ID="Vista" runat="server"/>
<asp:Button ID="Confirmar" runat="server" Text="Confirmar importación" OnClick="Importar" Visible="false"/>
<asp:Button ID="Credenciales" runat="server" Text="Descargar accesos temporales" OnClick="Descargar" Visible="false"/>
</section>
<section>
<h2>Administrar cuenta</h2>
<asp:Label runat="server" AssociatedControlID="ConsultaCuenta" Text="Buscar por usuario, nombre o rol"/>
<asp:TextBox ID="ConsultaCuenta" runat="server" MaxLength="100"/>
<asp:Button runat="server" Text="Buscar cuenta" OnClick="BuscarCuenta"/>
<asp:Label runat="server" AssociatedControlID="UsuarioId">Usuario seleccionado en la tabla</asp:Label>
<asp:TextBox ID="UsuarioId" runat="server" ReadOnly="true"/>
<asp:DropDownList ID="AccionCuenta" runat="server">
<asp:ListItem>Activar</asp:ListItem>
<asp:ListItem>Desactivar</asp:ListItem>
<asp:ListItem>Tesoreria</asp:ListItem>
<asp:ListItem>Secretaria</asp:ListItem>
<asp:ListItem>Direccion</asp:ListItem>
<asp:ListItem>Administrador</asp:ListItem>
<asp:ListItem>Soporte</asp:ListItem>
<asp:ListItem>Administracion</asp:ListItem>
</asp:DropDownList>
<asp:Button runat="server" Text="Aplicar a la cuenta" OnClick="CuentaCambiar"/>
<asp:Button runat="server" Text="Emitir contraseña temporal" OnClick="Restablecer"/>
<asp:GridView EmptyDataText="No hay registros para mostrar." ID="Usuarios" runat="server" DataKeyNames="Id" AutoGenerateSelectButton="true" OnSelectedIndexChanged="ElegirUsuario" AllowPaging="true" PageSize="15" OnPageIndexChanging="PaginarUsuarios"/>
</section>
</asp:Panel>
<asp:Panel ID="Calendario" runat="server">
<section>
<h2>Calendario institucional</h2>
<asp:GridView ID="FechasCatalogo" runat="server"/>
<asp:Label runat="server" AssociatedControlID="Codigo">Código TUPA para cronograma, o FERIADO</asp:Label>
<asp:TextBox ID="Codigo" runat="server" MaxLength="10"/>
<asp:Label runat="server" AssociatedControlID="Apertura">Apertura del trámite (opcional)</asp:Label><asp:TextBox ID="Apertura" runat="server" TextMode="Date"/>
<asp:Label runat="server" AssociatedControlID="Dia">Fecha límite o día no laborable</asp:Label>
<asp:TextBox ID="Dia" runat="server" TextMode="Date"/>
<asp:Label runat="server" AssociatedControlID="DescripcionDia">Descripción del día no laborable</asp:Label>
<asp:TextBox ID="DescripcionDia" runat="server" MaxLength="100"/>
<asp:Button runat="server" Text="Guardar fecha" OnClick="GuardarFecha"/>
</section>
</asp:Panel>
<asp:Panel ID="Seguimiento" runat="server">
<section>
<h2>Alertas por vencimiento</h2>
<p>Se muestran alertas registradas. Consulta el estado actual desde la bandeja del trámite.</p>
<asp:GridView EmptyDataText="No hay registros para mostrar." ID="Alertas" runat="server" AllowPaging="true" PageSize="15" OnPageIndexChanging="PaginarAlertas"/>
</section>
</asp:Panel>
<section>
<h2>Soporte técnico</h2>
<asp:Label runat="server" AssociatedControlID="EstadoIncidencia">Estado de incidencia</asp:Label>
<asp:DropDownList ID="EstadoIncidencia" runat="server" AutoPostBack="true" OnSelectedIndexChanged="FiltrarGestion">
<asp:ListItem Value="Abierta">Abiertas</asp:ListItem>
<asp:ListItem Value="Resuelta">Resueltas</asp:ListItem>
<asp:ListItem Value="">Todas</asp:ListItem>
</asp:DropDownList>
<asp:Label runat="server" AssociatedControlID="Asunto">Asunto</asp:Label>
<asp:TextBox ID="Asunto" runat="server" MaxLength="150"/>
<asp:Label runat="server" AssociatedControlID="Detalle">Descripción · no incluyas contraseñas ni documentos</asp:Label>
<asp:TextBox ID="Detalle" runat="server" TextMode="MultiLine" MaxLength="1000"/>
<asp:Button runat="server" Text="Registrar incidencia" OnClick="Incidencia"/>
<asp:Panel ID="Atender" runat="server">
<asp:Label runat="server" AssociatedControlID="IncidenciaId">Incidencia seleccionada en la tabla</asp:Label>
<asp:TextBox ID="IncidenciaId" runat="server" ReadOnly="true"/>
<asp:Label runat="server" AssociatedControlID="Respuesta">Solución aplicada</asp:Label>
<asp:TextBox ID="Respuesta" runat="server" MaxLength="1000"/>
<asp:Button runat="server" Text="Cerrar incidencia" OnClick="Cerrar"/>
</asp:Panel>
<asp:GridView EmptyDataText="No hay registros para mostrar." ID="Incidencias" runat="server" DataKeyNames="Id" AutoGenerateSelectButton="true" OnSelectedIndexChanged="ElegirIncidencia" AllowPaging="true" PageSize="15" OnPageIndexChanging="PaginarIncidencias"/>
</section>
<asp:Panel ID="Audit" runat="server">
<section>
<h2>Auditoría de administración</h2>
<asp:GridView EmptyDataText="No hay registros para mostrar." ID="Auditoria" runat="server" AllowPaging="true" PageSize="15" OnPageIndexChanging="PaginarAuditoria"/>
</section>
</asp:Panel>
</asp:Content>
