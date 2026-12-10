<%@ Page Language="C#" MasterPageFile="~/Sitio.Master" AutoEventWireup="true" CodeBehind="Clave.aspx.cs" Inherits="Argentina.PresentacionWeb.Clave" %>
<asp:Content ID="Main" ContentPlaceHolderID="Contenido" runat="server">
<h1>Cambia tu contraseña</h1>
<asp:Label ID="Mensaje" runat="server"/>
<section>
<p><a href="Correo.aspx">Administrar mi correo de recuperación</a></p>
<asp:Label runat="server" AssociatedControlID="Anterior">Contraseña actual</asp:Label>
<asp:TextBox ID="Anterior" runat="server" TextMode="Password"/>
<asp:Label runat="server" AssociatedControlID="NuevaClave">Nueva contraseña</asp:Label>
<asp:TextBox ID="NuevaClave" runat="server" TextMode="Password"/>
<asp:Label runat="server" AssociatedControlID="Confirmar">Repite la nueva contraseña</asp:Label>
<asp:TextBox ID="Confirmar" runat="server" TextMode="Password"/>
<p>Usa al menos 12 caracteres, con letras y números. No se exige símbolo. Si no aparece la confirmación de guardado, tu contraseña anterior sigue vigente.</p>
<asp:Button runat="server" Text="Guardar contraseña" OnClick="Guardar"/>
</section>
</asp:Content>
