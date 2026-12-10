<%@ Page Language="C#" MasterPageFile="~/Sitio.Master" AutoEventWireup="true" CodeBehind="Tramites.aspx.cs" Inherits="Argentina.PresentacionWeb.Tramites" %>
<asp:Content ID="Main" ContentPlaceHolderID="Contenido" runat="server">
<h1>Trámites y pagos</h1>
<asp:Label ID="Mensaje" runat="server"/>
<% if (!Argentina.PresentacionWeb.Models.PanelModelo.DemostracionAula && User.IsInRole("Alumno")) { %>
<section><h2>Solicitudes por Mesa de Partes virtual</h2><p>Prepara tu FUT y los requisitos del procedimiento. Conserva el cargo que emite Mesa de Partes.</p>
<ul><li>Reserva de matrícula y licencia de estudios.</li><li>Reingreso, traslado y convalidación de estudios.</li><li>Evaluación extraordinaria.</li><li>Certificación parcial, total o modular y constancia de egresado.</li><li>Titulación y duplicado de título, en las etapas documentales previstas.</li></ul>
<p>Para el cotejo de originales, exámenes y entrega, sigue las indicaciones del procedimiento.</p>
<a class="button" href="https://istpargentina.edu.pe/mesa-partes/">Ir a Mesa de Partes del instituto</a></section><% } %>
<asp:Panel ID="Nuevo" runat="server">
<details id="Alta" runat="server">
<summary>Simular una solicitud de aula</summary>
<section>
<h2>Nueva solicitud TUPA</h2>
<p>Si necesitas fraccionamiento o media beca, resuélvelo antes de iniciar tu matrícula.</p>
<asp:Label runat="server" AssociatedControlID="Concepto" Text="Procedimiento"/>
<asp:DropDownList ID="Concepto" runat="server" AutoPostBack="true" OnSelectedIndexChanged="Elegir"/>
<asp:Literal ID="Requisitos" runat="server"/>
<asp:Label runat="server" AssociatedControlID="Adjunto">Cuando corresponda, adjunta un PDF con los requisitos, hasta 5 MB</asp:Label>
<asp:FileUpload ID="Adjunto" runat="server" accept=".pdf"/>
<asp:CheckBox ID="Declaracion" runat="server" Text="Adjunto los requisitos indicados para este procedimiento"/>
<asp:Button ID="Crear" runat="server" Text="Presentar solicitud" OnClick="Presentar"/>
</section>
</details>
<p>Para iniciar tu expediente académico, abre <a href="Solicitud.aspx">Nueva matrícula</a>.</p>
</asp:Panel>
<section>
<div class="filters">
<div>
<asp:Label runat="server" AssociatedControlID="Estado">Estado</asp:Label>
<asp:DropDownList ID="Estado" runat="server"/>
</div>
<div>
<asp:Label runat="server" AssociatedControlID="Buscar">Trámite o solicitante</asp:Label>
<asp:TextBox ID="Buscar" runat="server" MaxLength="150"/>
</div>
</div>
<asp:Button runat="server" Text="Buscar" OnClick="Filtrar"/> <a href="Tramites.aspx">Limpiar filtros</a>
</section>
<section class="grid">
<asp:GridView ID="Grilla" runat="server" AutoGenerateColumns="false" AllowPaging="true" PageSize="12" OnPageIndexChanging="Paginar" EmptyDataText="No hay solicitudes en esta bandeja.">
<Columns>
<asp:BoundField DataField="Id" HeaderText="N.º"/>
<asp:BoundField DataField="Nombre" HeaderText="Solicitante"/>
<asp:BoundField DataField="Concepto" HeaderText="Trámite"/>
<asp:BoundField DataField="Monto" HeaderText="Importe (S/)" DataFormatString="{0:N2}"/>
<asp:TemplateField HeaderText="Etapa"><ItemTemplate><%#: Convert.ToString(Eval("Estado")) == "Tesoreria" ? "Voucher por validar" : Eval("Estado") %></ItemTemplate></asp:TemplateField>
<asp:BoundField DataField="Entrada" HeaderText="Entrada a cola (Perú)" DataFormatString="{0:dd/MM HH:mm}"/>
<asp:BoundField DataField="Vence" HeaderText="Vencimiento" DataFormatString="{0:dd/MM/yyyy}"/>
<asp:HyperLinkField Text="Abrir" DataNavigateUrlFields="Id" DataNavigateUrlFormatString="Tramite.aspx?id={0}"/>
</Columns>
</asp:GridView>
</section>
</asp:Content>
