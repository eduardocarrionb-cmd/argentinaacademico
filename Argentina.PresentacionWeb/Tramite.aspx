<%@ Page Language="C#" MasterPageFile="~/Sitio.Master" AutoEventWireup="true" CodeBehind="Tramite.aspx.cs" Inherits="Argentina.PresentacionWeb.Tramite" %>
<asp:Content ID="Main" ContentPlaceHolderID="Contenido" runat="server">
<h1>Detalle del trámite</h1>
<a href="Tramites.aspx">Volver a mi bandeja</a>
<asp:Label ID="Mensaje" runat="server"/>
<asp:Literal ID="Cabecera" runat="server"/>
<section>
<h2>Documentos</h2>
<asp:Repeater ID="Docs" runat="server">
<ItemTemplate>
<p>
<a href='TramiteArchivo.aspx?id=<%# Eval("TramiteId") %>&amp;archivo=<%# Eval("Id") %>'>
<%#: Eval("Clase") %> · <%#: Eval("Nombre") %>
</a>
</p>
</ItemTemplate>
</asp:Repeater>
</section>
<asp:Panel ID="Pago" runat="server">
<section>
<h2>Presentar voucher</h2>
<asp:Label runat="server" AssociatedControlID="Operacion">Operación bancaria</asp:Label>
<asp:TextBox ID="Operacion" inputmode="numeric" pattern="[0-9]+" runat="server" MaxLength="40"/>
<asp:Label runat="server" AssociatedControlID="FechaDeposito">Fecha del depósito</asp:Label>
<asp:TextBox ID="FechaDeposito" runat="server" TextMode="Date"/>
<asp:Label runat="server" AssociatedControlID="ImportePago">Importe depositado</asp:Label>
<asp:TextBox ID="ImportePago" runat="server"/>
<asp:Label runat="server" AssociatedControlID="Voucher">Voucher PDF</asp:Label>
<asp:FileUpload ID="Voucher" runat="server" accept=".pdf"/>
<asp:Button runat="server" Text="Enviar voucher" CommandArgument="Voucher" OnClick="Actuar"/>
</section>
</asp:Panel>
<asp:Panel ID="Correccion" runat="server">
<section>
<h2>Subsanar observación</h2>
<p>Adjunta el documento completo corregido. Las versiones previas se conservan.</p>
<asp:FileUpload ID="Subsanacion" runat="server" accept=".pdf"/>
<asp:Button runat="server" Text="Enviar corrección" CommandArgument="Corregir" OnClick="Actuar"/>
</section>
</asp:Panel>
<asp:Panel ID="Revision" runat="server">
<section>
<h2>Resolver solicitud</h2>
<asp:Label runat="server" AssociatedControlID="Motivo">Resultado de revisión o motivo</asp:Label>
<asp:TextBox ID="Motivo" runat="server" TextMode="MultiLine" MaxLength="1000"/>
<asp:Label runat="server" AssociatedControlID="Resultado">Resultado o resolución PDF · cuando el trámite requiera resolución</asp:Label>
<asp:FileUpload ID="Resultado" runat="server" accept=".pdf"/>
<asp:CheckBox ID="Revisado" runat="server" Text="He cotejado los requisitos y, si corresponde, el pago o los originales"/>
<asp:Panel ID="DatosCanje" runat="server"><asp:Label runat="server" AssociatedControlID="ReciboCanje">Serie y número del recibo de Tesorería</asp:Label><asp:TextBox runat="server" ID="ReciboCanje" MaxLength="40"/></asp:Panel>
<asp:Button runat="server" Text="Aprobar esta etapa" CommandArgument="Aceptar" OnClick="Actuar"/>
<asp:Button runat="server" Text="Observar" CommandArgument="Observar" OnClick="Actuar"/>
<asp:Button runat="server" Text="Rechazar" CommandArgument="Rechazar" OnClick="Actuar"/>
</section>
</asp:Panel>
<section class="grid">
<h2>Historial</h2>
<asp:GridView ID="Historia" runat="server"/>
</section>
</asp:Content>
