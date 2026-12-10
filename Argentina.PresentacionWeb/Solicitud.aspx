<%@ Page Title="Nueva solicitud" Language="C#" MasterPageFile="~/Sitio.Master" AutoEventWireup="true" CodeBehind="Solicitud.aspx.cs" Inherits="Argentina.PresentacionWeb.Solicitud" %>
<asp:Content ID="Main" ContentPlaceHolderID="Contenido" runat="server">
<h1>Nueva solicitud</h1>
<asp:Label ID="Mensaje" runat="server" CssClass="message"/>
<section>
<asp:Wizard ID="Asistente" runat="server" DisplaySideBar="false" CssClass="wizard" StartNextButtonText="Continuar" FinishPreviousButtonText="Volver" FinishCompleteButtonText="Presentar solicitud" OnFinishButtonClick="Presentar">
<WizardSteps>
<asp:WizardStep ID="PerfilPaso" runat="server" Title="Perfil">
<h2>1. Comprueba tu perfil</h2>
<asp:Literal ID="PerfilTexto" runat="server"/>
<p>Primero presenta tu documento académico. Después podrás adjuntar el voucher del depósito.</p>
</asp:WizardStep>
<asp:WizardStep ID="DocumentoPaso" runat="server" Title="Documento" StepType="Finish">
<h2>2. Documento académico</h2>
<asp:Label runat="server" AssociatedControlID="Boleta">Si Secretaría ya incorporó tu documento, continúa sin adjuntar. En otro caso presenta la boleta o documento de ingreso en PDF de hasta 5 MB.</asp:Label>
<asp:FileUpload ID="Boleta" runat="server" accept=".pdf"/>
<p>Al validar el pago se asignan las unidades de tu carrera y ciclo para revisión de Secretaría.</p>
<asp:CheckBox ID="Consentimiento" runat="server" Text="Autorizo el uso de estos documentos para evaluar mi solicitud."/>
</asp:WizardStep>
</WizardSteps>
</asp:Wizard>
</section>
</asp:Content>