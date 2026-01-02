<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="HeaderHome.ascx.cs" Inherits="Scales.WebSetup.Common.HeaderHome" %>



<script language="javascript" type="text/javascript">
    function OpenTalma(page) {
        window.location = page;
    }
    function OpenManifiesto() {
        window.location = "../page/frmManifiesto.aspx";
    }
    function OpenGuia() {
        window.location = "../page/frmGuia.aspx";
    }
    function OpenVolantea() {
        window.location = "../page/frmVolante.aspx";
    }
    function OpenFacturacion() {
        window.location = "../page/frmFacturacion.aspx";
    }
    function Credenciales() {
        alert('Lo Sentimos su Perfil no tiene Acceso a esta opción');

    }
</script>
<style type="text/css">
    .munecoInfo
    {
        float: right;
        top: 25px;
        z-index: 300000000;
        margin-right: 16px;
    }
    .HeaderBoton
    {
        top: 5px;
        font-family: "Helvetica Neue" , "Lucida Grande" , "Segoe UI" , Arial, Helvetica, Verdana, sans-serif;      
        color: White;
        margin-top: 6px
    }
    .HeaderTextP
    {
        font-family: "Helvetica Neue" , "Lucida Grande" , "Segoe UI" , Arial, Helvetica, Verdana, sans-serif;
        font-size: 10px;
        color:#ccc;
      
    }
    .HeaderTextG
    {
        font-family: "Helvetica Neue" , "Lucida Grande" , "Segoe UI" , Arial, Helvetica, Verdana, sans-serif;
        font-size: 16px;
        color:#ccc;
        font-weight: bold;
        text-transform: uppercase;
    }
    .HeaderTextP:hover
    {
        font-family: "Helvetica Neue" , "Lucida Grande" , "Segoe UI" , Arial, Helvetica, Verdana, sans-serif;
        font-size: 10px;
       color: White;
    }
    .HeaderTextG:hover
    {
        font-family: "Helvetica Neue" , "Lucida Grande" , "Segoe UI" , Arial, Helvetica, Verdana, sans-serif;
        font-size: 16px;        
        font-weight: bold;
        text-transform: uppercase;
          color: White;
    }
</style>
     

<div class="qsfClear">


<span id="Span1" class="radLogo" runat="server">Talma Controls</span>
 <a href="http://www.talma.com.pe/" title="visit Talma website" class="telLogo" onclick="OpenTalma(this)">visit Talma website</a>

    <ul class="suites qsfClear">
        
        
        <li class="HeaderBoton" >
            &nbsp;&nbsp;
            <asp:Label ID="label1" runat="server" Text="Instalador de" CssClass="HeaderTextP"></asp:Label><br />
            &nbsp;&nbsp; <asp:Label ID="lblAlmacen" runat="server" Text="Sistema de Control y captura de Pesos" CssClass="HeaderTextG"></asp:Label>
        
        </li>
  
      
    </ul>
</div>
   <div id="PopupMensaje" style="display: none">
   </div>
