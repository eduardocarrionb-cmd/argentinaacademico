<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Argentina.PresentacionWeb.Login" %>
<!doctype html>
<html lang="es">
<head runat="server">
<meta charset="utf-8"/>
<meta name="viewport" content="width=device-width,initial-scale=1"/>
<title>Ingresar · IESTP Argentina</title>
<link href="estilos.css" rel="stylesheet"/>
</head>
<body class="login-body">
<main class="access-layout"><aside class="cover"><span>IESTP ARGENTINA</span><h2>Secretaría<br>Académica</h2><p>Matrícula, pagos y seguimiento de trámites.</p><div class="seal"><img src="escudo.png" alt=""/></div></aside><div class="login-card">
  <div class="login-brand">
    <img src="escudo.png" alt="Escudo del IESTP Argentina"/>
    <h1>Ingresa al portal</h1>
    <p>Usa tu cuenta institucional.</p>
  </div>
  <form runat="server">
    <asp:Login ID="Acceso" runat="server" RenderOuterTable="false" OnAuthenticate="Autenticar" OnLoggedIn="Ingresado" DestinationPageUrl="~/Panel" FailureText="Credenciales no válidas o cuenta bloqueada temporalmente.">
      <LayoutTemplate>
        <label for="UserName">Usuario</label>
        <asp:TextBox ID="UserName" runat="server" ClientIDMode="Static" MaxLength="80" autocomplete="username" CssClass="form-control"/>
        <label for="Password">Contraseña</label>
        <asp:TextBox ID="Password" runat="server" ClientIDMode="Static" TextMode="Password" MaxLength="200" autocomplete="current-password" CssClass="form-control"/>
        <p class="login-error" role="alert"><asp:Literal ID="FailureText" runat="server"/></p>
        <asp:Button ID="Entrar" runat="server" CommandName="Login" Text="Ingresar" CssClass="btn-login"/>
      </LayoutTemplate>
    </asp:Login>
    <p class="login-help"><a href="RecuperarPassword.aspx">¿Olvidaste tu contraseña?</a></p>
  </form>
</div></main>
</body>
</html>
