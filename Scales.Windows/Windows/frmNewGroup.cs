using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;
using System.Configuration;
using Scales.Helper;
using Newtonsoft.Json;

namespace Scales.Windows.Windows
{
    public partial class frmNewGroup : Telerik.WinControls.UI.RadForm
    {
        public frmNewGroup()
        {
            InitializeComponent();
        }
        private void frmNewGroup_Load(object sender, EventArgs e)
        {

            CargarUltimo();

        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Guardar() > 0)
                {
                    Imprimir();
                    CargarUltimo();
                    cBase.MostrarMensaje("Se genero el Grupo: " + NU_GRUPO, cBase.TipMensaje.Info);
                }
                else
                {
                    throw new ArgumentException(_MensajeError);
                }

            }
            catch (Exception ex)
            {
                //cBase.MostrarMensaje(ex.Message, cBase.TipMensaje.Error);
                throw ex;
            }     
        }
        private string NU_GRUPO;
        private string _MensajeError;
        public Int32 Guardar()
        {
            try
            {
                SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();
                SCALES_WCF.BE_SCALE _Scale = new SCALES_WCF.BE_SCALE();
                _Scale.CO_EMPR = cBase.CO_EMPR;
                _Scale.NO_USER_CREA = cBase.CO_USER_LOGIN;
                _Scale.CO_NEGO = cBase.CO_NEGO;

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("InsertNull",
                    new Dictionary<string, string> { { "_Scale", JsonConvert.SerializeObject(_Scale) } }
                );
                var _Result = _Eject.InsertNull(_Scale);
                ElasticInstance.LogEndTransaction();

                if (_Result.Value == "1")
                {
                    NU_GRUPO = _Result.Message;
                    return Convert.ToInt32(_Result.Value);
                }
                else
                {
                    _MensajeError = _Result.Message;
                    return Convert.ToInt32(_Result.Value);
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        public void Imprimir()
        {
            try
            {

                printDocument1.Print();
                return;
            }
            catch(Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        public void CargarUltimo()
        {
            SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();
            /*##### WCF #####*/
            ElasticInstance.LogStartTransaction("Get_Ultimo_Grupo",
                new Dictionary<string, string> { { "cBase.CO_EMPR", cBase.CO_EMPR } }
            );
            var _Result = _Eject.Get_Ultimo_Grupo(cBase.CO_EMPR);
            ElasticInstance.LogEndTransaction();

            txtNU_GROU.Text = _Result.Message;

        }
        private static Font printFont;
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            string PrintNew = ConfigurationManager.AppSettings["PrintNew"];
            if (PrintNew != "SI")
            {
                return;
            }
            string Letra = ConfigurationManager.AppSettings["FontFamily"];
            Int32 Size =Convert.ToInt32(ConfigurationManager.AppSettings["FontSize"]);
            Int32 X = Convert.ToInt32(ConfigurationManager.AppSettings["PrintX"]);
            Int32 Y = Convert.ToInt32(ConfigurationManager.AppSettings["PrintY"]);


            String TextPrint=ConfigurationManager.AppSettings["TextPrint"];
            string TextSeparator=ConfigurationManager.AppSettings["TextSeparator"];
            Int32 FontSizeText=Convert.ToInt32(ConfigurationManager.AppSettings["FontSizeText"]);

            string FontFamilyText = ConfigurationManager.AppSettings["FontFamilyText"];

            float yPos = 0f;
            int count = 0;
            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;

            printFont = new System.Drawing.Font(FontFamilyText, FontSizeText);
            yPos = topMargin + 0 * printFont.GetHeight(e.Graphics);
           

            e.Graphics.DrawString(TextPrint, printFont, Brushes.Black, leftMargin, yPos);
            yPos = topMargin + 1 * printFont.GetHeight(e.Graphics);
            e.Graphics.DrawString(TextSeparator, printFont, Brushes.Black, leftMargin, yPos);
            yPos = topMargin + 2 * printFont.GetHeight(e.Graphics);
            e.Graphics.DrawString("*"+NU_GRUPO+"*", new Font(Letra, Size, FontStyle.Regular), Brushes.Black, leftMargin, yPos);

          
            //e.Graphics.DrawString(NU_GRUPO, new Font("C39HrP24DhTt", 36, FontStyle.Regular), Brushes.Black, 0, 0);
        }

       
    }
}
