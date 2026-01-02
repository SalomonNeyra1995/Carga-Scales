using System;
using System.Windows.Forms;
using System.Xml;
using System.Configuration;

namespace Scales.Windows
{
    public partial class frmConfiguracion : Telerik.WinControls.UI.RadForm
    {
        public frmConfiguracion()
        {
            InitializeComponent();
        }

        private void frmConfiguracion_Load(object sender, EventArgs e)
        {
           LeerXML();
        }
        public void LeerXML()
        { 
            XmlDocument xDoc = new XmlDocument();
             String path= Application.StartupPath;
             string Archivo = path + "\\Scales.Windows.exe.config";
            xDoc.Load(Archivo);
            XmlNodeList _configuration = xDoc.GetElementsByTagName("configuration");
            XmlNodeList lista = ((XmlElement)_configuration[0]).GetElementsByTagName("appSettings"); 
            XmlNodeList xlista = ((XmlElement)lista[0]).GetElementsByTagName("add"); 

            string FileTemp="";
            string WindowsIni="";
            string FileTempImpr="";
            string IDAplicacion="";
            string TextPrint="";
            string TextSeparator="";
            string FontSizeText="";
            string FontFamilyText="";
            string PrintNew="";
            string FontFamily="";
            string FontSize="";
            string PrintX="";
            string PrintY="";
            string Negocio="";
            string Text="";
 
            foreach (XmlElement nodo in xlista)
            {
                Text= nodo.GetAttribute("key");

                FileTemp=(Text=="FileTemp"?nodo.GetAttribute("value"):FileTemp);
                WindowsIni=(Text=="WindowsIni"?nodo.GetAttribute("value"):WindowsIni);
                FileTempImpr=(Text=="FileTempImpr"?nodo.GetAttribute("value"):FileTempImpr);
                IDAplicacion=(Text=="IDAplicacion"?nodo.GetAttribute("value"):IDAplicacion);
                TextPrint=(Text=="TextPrint"?nodo.GetAttribute("value"):TextPrint);
                TextSeparator=(Text=="TextSeparator"?nodo.GetAttribute("value"):TextSeparator);
                FontSizeText=(Text=="FontSizeText"?nodo.GetAttribute("value"):FontSizeText);
                FontFamilyText=(Text=="FontFamilyText"?nodo.GetAttribute("value"):FontFamilyText);
                PrintNew=(Text=="PrintNew"?nodo.GetAttribute("value"):PrintNew);
                FontFamily=(Text=="FontFamily"?nodo.GetAttribute("value"):FontFamily);
                FontSize=(Text=="FontSize"?nodo.GetAttribute("value"):FontSize);
                PrintX=(Text=="PrintX"?nodo.GetAttribute("value"):PrintX);
                PrintY=(Text=="PrintY"?nodo.GetAttribute("value"):PrintY);
                Negocio=(Text=="Negocio"?nodo.GetAttribute("value"):Negocio);     
            }


            txtFileTemp.Text= FileTemp;
            txtWindowsIni.Text=WindowsIni;
            txtFileTempImpe.Text=FileTempImpr;
            txtIDAplication.Text=IDAplicacion;
            txtTextPrint.Text= TextPrint;
            txtSeparator.Text=TextSeparator;
            txtFontSizeText.Text=FontSizeText;
            txtFontFamilyText.Text=FontFamilyText;
            txtPrintNew.Text= PrintNew;
            txtFontFamilyBarcode.Text= FontFamily;
            txtFontSizeBarcode.Text=FontSize;
            txtPrintX.Text= PrintX;
            txtPrintY.Text= PrintY;
            txtCO_EMPR.Text = ConfigurationManager.AppSettings["CO_EMPR"];
            txtDE_EMPR.Text = ConfigurationManager.AppSettings["DE_EMPR"];
            txtCO_TERM.Text = ConfigurationManager.AppSettings["CO_TERM"];

            //ddlNegocio.SelectedIndex = ConfigurationManager.AppSettings["Negocio"] == "IMPORTACIONES" ? 0 : 1;
            ddlNegocio.SelectedIndex = Negocio.Equals("IMPORTACIONES") ? 0 : 1;
            ddlFormatoExcel.SelectedIndex = ConfigurationManager.AppSettings["TI_EXPO_EXCEL"] == "0"? 0:1 ;
            txtPieExcel.Text = ConfigurationManager.AppSettings["DE_PIE_EXCEL"];

            ddlGenTextExit.SelectedIndex = ConfigurationManager.AppSettings["IO_TEXT_EXIT"] == "SI" ? 0 : 1;
            txtTextExitError.Text = ConfigurationManager.AppSettings["IO_TEXT_ERROR_EXIT"];

        }
        
        private void btnGrabar_Click(object sender, EventArgs e)
        {
            try
            {

                UpdateConfig(txtFileTemp.Text, txtWindowsIni.Text, txtFileTempImpe.Text, txtIDAplication.Text, txtTextPrint.Text, txtSeparator.Text,
                        txtFontSizeText.Text, txtFontFamilyText.Text, txtPrintNew.Text, txtFontFamilyBarcode.Text, txtFontSizeBarcode.Text, txtPrintX.Text, txtPrintY.Text, ddlNegocio.SelectedItem.ToString(),
                        txtCO_EMPR.Text, txtCO_TERM.Text, txtDE_EMPR.Text, txtPieExcel.Text, ddlFormatoExcel.SelectedItem.ToString().Substring(0,1),
                        ddlGenTextExit.SelectedItem.ToString(),  txtTextExitError.Text);

                cBase.MostrarMensaje("Los parametros fueron actualizados.\nDeberá salir de la aplicación e ingresar nuevamente para que los cambios sean aplicados", 
                    cBase.TipMensaje.Info);
                cBase.CO_EMPR = ConfigurationManager.AppSettings["CO_EMPR"];

            }
            catch (Exception ex)
            {
                //cBase.MostrarMensaje(ex.Message, cBase.TipMensaje.Error);
                throw ex;
            }


            
        }
        public void UpdateConfig(string FileTemp, string WindowsIni, string FileTempImpr, string IDAplicacion, string TextPrint, string TextSeparator,
                    string FontSizeText, string FontFamilyText, string PrintNew, string FontFamily, string FontSize, string PrintX, string PrintY, string Negocio,
            string CO_EMPR, string CO_TERM, string DE_EMPR, String PieExcel, String FormatoExcel, String IO_TEXT_EXIT,  String IO_TEXT_ERROR_EXIT)
        {
            XmlDocument doc = new XmlDocument();
            try
            {
                doc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
                foreach (XmlElement elem in doc.DocumentElement)
                {
                    if (elem.Name == "appSettings")
                    {
                        foreach (XmlNode node in elem.ChildNodes)
                        {
                            if (node.Attributes != null) {
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FileTemp" ? FileTemp : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "WindowsIni" ? WindowsIni : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FileTempImpr" ? FileTempImpr : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "IDAplicacion" ? IDAplicacion : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "TextPrint" ? TextPrint : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "TextSeparator" ? TextSeparator : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FontSizeText" ? FontSizeText : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FontFamilyText" ? FontFamilyText : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "PrintNew" ? PrintNew : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FontFamily" ? FontFamily : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FontSize" ? FontSize : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "PrintX" ? PrintX : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "PrintY" ? PrintY : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "Negocio" ? Negocio : node.Attributes[1].Value);

                                node.Attributes[1].Value = (node.Attributes[0].Value == "CO_EMPR" ? CO_EMPR : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "DE_EMPR" ? DE_EMPR : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "CO_TERM" ? CO_TERM : node.Attributes[1].Value);


                                node.Attributes[1].Value = (node.Attributes[0].Value == "DE_PIE_EXCEL" ? PieExcel : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "TI_EXPO_EXCEL" ? FormatoExcel : node.Attributes[1].Value);

                                node.Attributes[1].Value = (node.Attributes[0].Value == "IO_TEXT_EXIT" ? IO_TEXT_EXIT : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "IO_TEXT_ERROR_EXIT" ? IO_TEXT_ERROR_EXIT : node.Attributes[1].Value);
                            }

                        }
                    }
                }
                doc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
            }
            catch (Exception ex)
            {
                //cBase.MostrarMensaje(ex.Message, cBase.TipMensaje.Error);
                throw ex;
            }

        }

        private void btnRestablecer_Click(object sender, EventArgs e)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
                string FileTemp = @"C:\ImpresionAlmacen\";
                string WindowsIni = "Captura";
                string FileTempImpr = @"C:\ImpresionAlmacen\";
                string IDAplicacion = "17";
                string TextPrint = "Escanear Grupo Para Adicionar a Hermes";
                string TextSeparator = "=====================================";
                string FontSizeText = "12";
                string FontFamilyText = "Arial";
                string PrintNew = "SI";
                string FontFamily = "C39HrP24DhTt";
                string FontSize = "36";
                string PrintX = "0";
                string PrintY = "0";

                string Negocio = "IMPORTACIONES";
                string DE_EMPR = "TALMA SERVICIOS AEROPUERTUARIOS";
                string CO_EMPR = "02";
                string CO_TERM = "3507";


                string IO_TEXT_EXIT = "SI";
                String IO_TEXT_ERROR_EXIT = "CANCEL||0|0";


                foreach (XmlElement elem in doc.DocumentElement)
                {
                    if (elem.Name == "appSettings")
                    {
                        foreach (XmlNode node in elem.ChildNodes)
                        {
                            if (node.Attributes != null)
                            {
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FileTemp" ? FileTemp : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "WindowsIni" ? WindowsIni : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FileTempImpr" ? FileTempImpr : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "IDAplicacion" ? IDAplicacion : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "TextPrint" ? TextPrint : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "TextSeparator" ? TextSeparator : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FontSizeText" ? FontSizeText : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FontFamilyText" ? FontFamilyText : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "PrintNew" ? PrintNew : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FontFamily" ? FontFamily : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "FontSize" ? FontSize : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "PrintX" ? PrintX : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "PrintY" ? PrintY : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "Negocio" ? Negocio : node.Attributes[1].Value);

                                node.Attributes[1].Value = (node.Attributes[0].Value == "CO_EMPR" ? CO_EMPR : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "DE_EMPR" ? DE_EMPR : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "CO_TERM" ? CO_TERM : node.Attributes[1].Value);

                                node.Attributes[1].Value = (node.Attributes[0].Value == "DE_PIE_EXCEL" ? "- Talma -" : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "TI_EXPO_EXCEL" ? "0" : node.Attributes[1].Value);

                                node.Attributes[1].Value = (node.Attributes[0].Value == "IO_TEXT_EXIT" ? IO_TEXT_EXIT : node.Attributes[1].Value);
                                node.Attributes[1].Value = (node.Attributes[0].Value == "IO_TEXT_ERROR_EXIT" ? IO_TEXT_ERROR_EXIT : node.Attributes[1].Value);
                            }
                        }
                    }
                }
                doc.Save(AppDomain.CurrentDomain.SetupInformation.ConfigurationFile);
                cBase.CO_EMPR = ConfigurationManager.AppSettings["CO_EMPR"];                
                cBase.MostrarMensaje("Los Parametros Fueron Re-Establecidos.\nDeberá salir de la aplicación e ingresar nuevamente para que los cambios sean aplicados",
                    cBase.TipMensaje.Info);
            }
            catch (Exception ex)
            {
                throw ex;
                //cBase.MostrarMensaje(ex.Message, cBase.TipMensaje.Error);
            }
        }


    }
}
