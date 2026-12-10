<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RecuperarPassword.aspx.cs" Inherits="Argentina.PresentacionWeb.RecuperarPassword" %>
<!doctype html>
<html lang="es">
<head runat="server">
<meta charset="utf-8"/>
<meta name="viewport" content="width=device-width,initial-scale=1"/>
<title>Recuperar acceso</title>
<link href="estilos.css" rel="stylesheet"/>
</head>
<body class="login-body">
<main class="login-card recovery">
<h1>Recupera tu acceso</h1><p>Solicita un código con el usuario y el correo que registraste. Tendrás 15 minutos para elegir una nueva contraseña.</p>
<form runat="server">
<asp:Label ID="Mensaje" runat="server" EnableViewState="false" CssClass="message"/>
<asp:Label runat="server" AssociatedControlID="Usuario">Usuario</asp:Label>
<asp:TextBox ID="Usuario" runat="server" MaxLength="80" CssClass="form-control"/>
<asp:Label runat="server" AssociatedControlID="Correo">Correo registrado</asp:Label>
<asp:TextBox ID="Correo" runat="server" MaxLength="254" CssClass="form-control"/>
<asp:Button runat="server" Text="Solicitar código" OnClick="Solicitar" CssClass="btn btn-primary"/>
<h2>Ya tengo mi código</h2>
<asp:Label runat="server" AssociatedControlID="Codigo">Código recibido</asp:Label>
<asp:TextBox ID="Codigo" runat="server" MaxLength="64" CssClass="form-control"/>
<asp:Label runat="server" AssociatedControlID="Nueva">Nueva contraseña</asp:Label>
<asp:TextBox ID="Nueva" runat="server" TextMode="Password" MaxLength="100" CssClass="form-control"/>
<asp:Label runat="server" AssociatedControlID="Confirmar">Repetir contraseña</asp:Label>
<asp:TextBox ID="Confirmar" runat="server" TextMode="Password" MaxLength="100" CssClass="form-control"/>
<p class="muted">Al menos 12 caracteres, con letras y números.</p>
<asp:Button runat="server" Text="Guardar contraseña" OnClick="Guardar" CssClass="btn btn-primary"/>
<p><a href="Login.aspx">Volver al inicio de sesión</a></p>
</form>
</main>
</body>
</html>
