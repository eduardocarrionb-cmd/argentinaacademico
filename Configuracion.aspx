<%@ Page Title="Periodo académico" Language="C#" MasterPageFile="~/Sitio.Master" AutoEventWireup="true" CodeBehind="Configuracion.aspx.cs" Inherits="Argentina.PresentacionWeb.Configuracion" %>
<asp:Content ID="Main" ContentPlaceHolderID="Contenido" runat="server">
<h1>Periodo académico</h1>
<asp:Label ID="Mensaje" runat="server" CssClass="message"/>
<section>
<asp:Label runat="server" AssociatedControlID="Inicio">Inicio</asp:Label>
<asp:TextBox ID="Inicio" runat="server" TextMode="Date"/>
<asp:Label runat="server" AssociatedControlID="Fin">Cierre</asp:Label>
<asp:TextBox ID="Fin" runat="server" TextMode="Date"/>
<asp:Label runat="server" AssociatedControlID="Tarifa">Tarifa de matrícula (S/)</asp:Label>
<asp:TextBox ID="Tarifa" runat="server"/>
<asp:Label runat="server" AssociatedControlID="Disposicion">Referencia de la disposición que aprueba las fechas y la tarifa</asp:Label><asp:TextBox runat="server" ID="Disposicion" MaxLength="160"/>
<asp:Button ID="Guardar" runat="server" Text="Guardar" OnClick="Guardar_Click"/>
</section>
</asp:Content>