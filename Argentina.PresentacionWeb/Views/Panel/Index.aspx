<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<Argentina.PresentacionWeb.Models.PanelModelo>" %>
<%@ Import Namespace="System.Web.Mvc.Html" %>
<!doctype html>
<html lang="es">
<head>
<meta charset="utf-8"/>
<meta name="viewport" content="width=device-width,initial-scale=1"/>
<title>Panel · IESTP Argentina</title>
<link rel="stylesheet" href="<%: Url.Content("~/estilos.css") %>"/>
</head>
<body>
<header class="site-header">
  <div class="brand">
    <img src="<%: Url.Content("~/escudo.png") %>" alt="IESTP Argentina" class="logo"/>
    <div class="brand-text">
      <strong>IESTP Argentina</strong>
      <small>Portal académico</small>
    </div>
  </div>
  <nav class="main-nav" aria-label="Menú principal"><a aria-current="page" href="<%: Url.Content("~/Panel") %>">Mi panel</a>
  <% foreach (var acceso in Model.Accesos) { %><a href="<%: Url.Content("~/" + acceso.Pagina) %>"><%: acceso.Nombre %></a><% } %>
  </nav>
  <div class="user-box">
    <span class="user-name"><%: Model.Nombre %> · <%: Argentina.PresentacionWeb.Models.PanelModelo.NombreRol(Model.Rol) %></span>
    <form method="post" action="<%: Url.Action("Salir","Panel") %>"><%= Html.AntiForgeryToken() %><button class="logout" type="submit">Salir</button></form>
  </div>
</header>
<main class="site-main">
  <div class="page-hero">
    <div>
      <h1><%: Model.Titulo %></h1>
      <p class="lead"><%: Model.Descripcion %></p>
    </div>

  </div>
  <% if (!string.IsNullOrEmpty(Model.Mensaje)) { %><p class="message"><%: Model.Mensaje %></p><% } %>
  <div class="metrics">
  <% if (Model.Resumen != null) foreach (System.Data.DataRow fila in Model.Resumen.Rows) { %>
    <section class="metric">
      <strong><%: fila["Cantidad"] %></strong>
      <span><%: fila["Estado"] %></span>
    </section>
  <% } %>
  </div>
  <div class="dashboard" data-rol="<%:Model.Rol%>">
  <% foreach (var acceso in Model.Accesos) { %>
    <section class="action-card">
      <h2><%: acceso.Nombre %></h2>
      <p><%: acceso.Descripcion %></p>
      <a class="button" href="<%: Url.Content("~/" + acceso.Pagina) %>" aria-label="Abrir <%: acceso.Nombre %>">Abrir <span aria-hidden="true">→</span></a>
    </section>
  <% } %>
  </div>
</main>
<footer class="site-footer">
  <span>IESTP Público «Argentina» · Secretaría Académica y Tesorería</span>
</footer>
</body>
</html>
