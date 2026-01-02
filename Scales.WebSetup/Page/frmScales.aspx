<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="frmScales.aspx.cs" Inherits="Scales.WebSetup.Page.frmScales" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>.:: TALMA ::.</title>
    <link type="image/x-icon" href="favicon.ico" rel="icon" />
    <link type="image/x-icon" href="favicon.ico" rel="shortcut icon" />
    <link href="../App_Themes/Mex/dialog_box.css" rel="stylesheet" type="text/css" />
    <link href="../App_Themes/Mex/General.css" rel="stylesheet" type="text/css" />



    <style type="text/css">

 p.MsoNormal
	{margin-top:0cm;
	margin-right:0cm;
	margin-bottom:8.0pt;
	margin-left:0cm;
	line-height:107%;
	font-size:11.0pt;
	font-family:"Calibri","sans-serif";
	}
	.HeaderTable
	{
	      font-size: 14px;
  font-weight: bold;
  color: #7DCD40;
  text-transform: uppercase;
	    }
	    .rowTable
	{
	    font-size: 12px;
	    height:25px
	    }
	
    </style>
    <script language="javascript"  type="text/javascript">
        function Descarga(desc) {
            if (desc == '1') {
            downloadURI("../Folder/prueba.zip","prueba");
            }
            if (desc == '2') {

            }
            if (desc == '3') {

            }
            if (desc == '4') {

            }
            if (desc == '5') {

            }
        }
        function downloadURI(uri, name) {
            var link = document.createElement("a");
            link.download = name;
            link.href = uri;
            link.click();
        }

    </script>

</head>
<body class="body">
    <form id="form1" runat="server">
    <div>
        <div id="Desenfocado">
         
            <div id="cabecera">
                <div id="Titulo" class="Titulo">
                    Instalador de Scales - Hermes
                </div>
                <div id="TituloModulo" class="TituloModulo">
                    Instruccion 
                    de Instalación</div>
                <div id="Contenedor" class="ContenedorPrincipal">
                    <div class="ContenedorSecun2">
                        <table width="100%" class="ContenedorTable2">
                            <tr>
                                <td class="CampoDesc celltd_top_left" style="width:170px !important ">
                                    Pre requisitos :</td>
                                <td class="label celltd_Normal">
                                    &nbsp; TEner instalado los sguientes programas</td>
                            </tr>
                            <tr>
                                <td class="CampoDesc celltd_Normal">
                                    &nbsp;</td>
                                <td class="label celltd_Normal">
                                    &nbsp; - .net framework 4.0 o superiror.<br />
&nbsp; - configurado el telnet.<br />
&nbsp; - Liberar el pueto 8989.<br />
&nbsp; - configurar la ip de la pc en hermes . &nbsp;</td>
                            </tr>
                            <tr>
                                <td class="CampoDesc celltd_Normal">
                                    &nbsp;configuracion carpetas :</td>
                                <td class="label celltd_Normal">
                                    DEscargar el item 3 y ejecutar el .bat, esto creara la estructura de carpetas 
                                    necesarias</td>
                            </tr>
                            <tr>
                                <td class="CampoDesc celltd_Normal">
                                    Configuracio Hermes :
                                </td>
                                <td class="label celltd_Normal">    
                                    descargar el item 4 y configurar la siguiente carpeta en la maquina local.
                                </td>
                            </tr>
                            <tr>
                                <td class="CampoDesc celltd_Normal">
                                </td>
                                <td class="label celltd_Normal">
                                    &nbsp;&nbsp;-	C:/SCALES/ adentro de esta ruta copiar el contenido del .zip.
                                    <br />
&nbsp; -	A este archivo copiado editar.<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; var host = &quot;[IP local]&quot;,
                                    <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; port = &quot;8989&quot;,
                                    <br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; thisServerUrl = &quot;http://&quot; + host + &quot;:&quot; + port;<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; var scales_local_path = &quot;C:\\Talma\\Scales.Windows\\&quot;;<br />
&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; var command_path = scales_local_path + &quot;Scales.Windows.exe&quot;;</td>
                            </tr>
                            <tr>
                                <td class="CampoDesc celltd_Normal">
                                    aplicativo balanza&nbsp;:</td>
                                <td class="label celltd_Normal">
                                    Descargar el item 5 e Instalar el aplicativo de balanza.</td>
                            </tr>
                            <tr>
                                <td class="CampoDesc celltd_Normal">
                                    URL Prueba SErvice :</td>
                                <td class="label celltd_Normal">
                                    Descargar el item 6 en el archivo descargado remplazar la ip con la ip con la 
                                    cual se hace la prueba, y ejecutarlo en un explorados</td>
                            </tr>
                            <tr>
                                <td class="CampoDesc celltd_bottom_left">
                                    &nbsp;</td>
                                <td class="label celltd_bottom_right">
                                    Si todos los pasos descritos se realizaron sin problema esto ejecutara el 
                                    aplicativo sin problema.</td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
            <div id="detalle">
                <div class="TituloModulo">
                    Lista de items a instalar.
                </div>
                <div class="ContenedorPrincipal">
                    <div style="height: 200px; overflow-x: hidden" class="ContenedorGrid">
                        <table style=" width:100%;  background-color: #0e2f44">
                            <tr style="background-color: rgba(10, 6, 6, 0.36);"  >
                                <td style="text-align: center;" class="HeaderTable">
                                    item
                                </td>
                                <td class="HeaderTable">
                                    Descripción
                                </td>
                                <td style="text-align: center;" class="HeaderTable">
                                    Fecha publi.</td>
                                <td style="text-align: center;" class="HeaderTable">
                                    Version
                                </td>
                                <td style="text-align: center;" class="HeaderTable">
                                    Descarga 
                                </td >
                                <td  style="text-align: center;" class="HeaderTable">
                                Documentación
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: center;"  class="rowTable">
                                    1</td>
                                <td class="rowTable">
                                    .Net Framework
                                </td>
                                <td style="text-align: center;" class="rowTable">
                                    28/04/2015</td>
                                <td style="text-align: center;" class="rowTable">
                                    4.0</td>
                                <td style="text-align: center;"  class="rowTable" >
                                    <a href="../Folder/DOTNETFX40_FULL_X86_X64.zip">Descargar Aqui</a></td>
                                <td class="rowTable">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td style="text-align: center;" class="rowTable">
                                    2</td>
                                <td class="rowTable">
                                    .Net Framework</td>
                                <td style="text-align: center;" class="rowTable">
                                    28/04/2015</td>
                                <td style="text-align: center;" class="rowTable">
                                    4.5</td>
                                <td style="text-align: center;" class="rowTable">
                                    <a href="../Folder/dotNetFx45_Full_x86_x64.zip">Descargar Aqui</a></td>
                                <td style="text-align: center;" class="rowTable">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td  style="text-align: center;" class="rowTable">
                                    3</td>
                                <td class="rowTable">
                                    Bat de creacion de carpetas</td>
                                <td style="text-align: center;" class="rowTable">
                                    28/04/2015</td>
                                <td style="text-align: center;" class="rowTable">
                                    1.0</td>
                                <td style="text-align: center;" class="rowTable">
                                    <a href="../Folder/Eject.zip">Descargar Aqui</a></td>
                                <td style="text-align: center;" class="rowTable">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td style="text-align: center;" class="rowTable">
                                    4</td>
                                <td class="rowTable">
                                    Scales HERMES</td>
                                <td style="text-align: center;" class="rowTable">
                                    28/04/2015</td>
                                <td style="text-align: center;" class="rowTable">
                                    1.0</td>
                                <td style="text-align: center;" class="rowTable">
                                    <a href="../Folder/SCALES.zip">Descargar Aqui</a></td>
                                <td style="text-align: center;" class="rowTable">
                                    <asp:ImageButton ID="ImageButton6" runat="server" 
                                        ImageUrl="~/Page/Mobile-Me-icon.png" Width="25px" />
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: center;" class="rowTable">
                                    5</td>
                                <td class="rowTable">
                                    Aplicativo Balnanza</td>
                                <td  style="text-align: center;" class="rowTable">
                                    28/04/2015</td>
                                <td  style="text-align: center;" class="rowTable">
                                    5.0.0.1</td>
                                <td style="text-align: center;" class="rowTable">
                                    <a href="../Folder/Scales.Windows.Install.zip">Descargar Aqui</a></td>
                                <td style="text-align: center;" class="rowTable">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td style="text-align: center;" class="rowTable">
                                    6</td>
                                <td class="rowTable">
                                    Archivo de verificacion</td>
                                <td  style="text-align: center;" class="rowTable">
                                    28/04/2015</td>
                                <td  style="text-align: center;" class="rowTable">
                                    1.0</td>
                                <td style="text-align: center;" class="rowTable">
                                    <a href="../Folder/URL.txt">Descargar Aqui</a></td>
                                <td style="text-align: center;" class="rowTable">
                                    &nbsp;</td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;</td>
                                <td>
                                    &nbsp;</td>
                                <td>
                                    &nbsp;</td>
                                <td>
                                    &nbsp;</td>
                                <td>
                                    &nbsp;</td>
                                <td>
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </div>
                    <div class="ContendoreMemsaje">
                        <table style="width: 100%" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="center">
                                </td>
                                <td>
                                </td>
                            </tr>
                            <tr>
                                <td style="vertical-align: top;" align="left" id="blink">
                                    &nbsp;</td>
                                <td>
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
            <div id="footer" class="Footer">
                <table style="width: 100%" cellspacing="0" cellpadding="0">
                    <tr>
                        <td colspan="3" style="background-color: #a5b3c5; height: 1.5px;">
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" style="height: 2.5px;">
                        </td>
                    </tr>
                    <tr>
                        <td style="vertical-align: top; padding-left: 20px;" align="left">
                            <b>LA INFORMACIÓN CONSULTADA ES DE USO EXLUSIVO PARA CLIENTES DE TALMA.&nbsp;&nbsp;&nbsp;&nbsp;
                              </b>
                        </td>
                        <td style="vertical-align: top;" align="right">
                            <b>Todos Los Derechos Recervados - Talma Servicios Aeroportuarios &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            </b>
                        </td>
                        <td>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="3" style="height: 2.5px;">
                        </td>
                    </tr>
                </table>
            </div>
        </div>
        <div id="PopupMensaje" style="display: none">
        </div>
    </div>
    </form>
</body>
</html>
