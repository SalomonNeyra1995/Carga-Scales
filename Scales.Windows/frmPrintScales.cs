using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Windows.Forms;
using Scales.Helper;
using System.Collections.Generic;
using Newtonsoft.Json;
using Telerik.WinControls;

namespace Scales.Windows
{
    public partial class frmPrintScales : Telerik.WinControls.UI.RadForm
    {
        bool clickPesado;
        //private static readonly log4net.ILog logger = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public frmPrintScales()
        {
            InitializeComponent();
            this.Shown += frmPrintScales_Shown;
        }
        public string ObtenerIP()
        {
            IPHostEntry host;
            string localIP = "";
            host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in host.AddressList)
            {
                if (ip.AddressFamily.ToString() == "InterNetwork")
                {
                    localIP = ip.ToString();
                }
            }
            return localIP;

        }

        private string NU_GRUPO, MASTER, HOUSE, DESTINO, MANIFIESTO, RUTA, FILE, PIESAS, KILOS, DE_CONS, NU_PUER_COM;
        private string TimeBase = "6000";
        private string _CO_ENTI_LINE;
        private string TipClaseExpo;
        private string TipCarga;
        private string TipRango;
        private Int32 NroCopiasImpre;
        private String VariableTemp;
        private bool KilosEditados = false;
        private bool farmaceutico = false;
        private bool bloqueoIRM = false;
        private bool farma = false;
        private bool farma_courier = false;
        private bool farma_courier_dhl = false;

        private bool CargaPerecederos = false;
        private bool CargaPerec = false;
        /// <summary>
        /// Igual que el aplicativo Scales.Console
        /// </summary>
        public string Load_Console()
        {
            lblVersion.Text = cBase.AssemblyVersion;//Assembly.GetExecutingAssembly().GetName().Version.ToString();

            string[] cmdLineParams = Environment.GetCommandLineArgs();
            //string[] cmdLineParams = { "", @"00000000000@014506017126@00LIM0047277@LIM@\\taprcprd\Hermes4Share\HL\Scales\@hermes.scl@0001@GENERAL ELECTRIC INTERNATIONAL INC@2015-16093@COM4@0" };//Environment.GetCommandLineArgs();
            //string[] cmdLineParams = { "", @"20180001040155@014506017126@00LIM0047277@LIM@\\taprcprd\Hermes4Share\HL\Scales\@hermes.scl@0001@GENERAL ELECTRIC INTERNATIONAL INC@2015-16093@COM4@15.50" };//Environment.GetCommandLineArgs();
            //string[] cmdLineParams = { "", @"20190000353629@023099592824@000000005011@LIM@\\taprcprd\Hermes4Share\HL\Scales\@hermes.scl@0001@TRAZZO ILUMINACION S.A.C.@2019 - 21762@COM4@0" };
            //string[] cmdLineParams = { "", @"202200000066698@007457460723@000QWERTY666@LIM@\\taprcprd\Hermes4Share\HL\Scales\@hermes.scl@0001@TRAZZO ILUMINACION S.A.C.@2022 - 66698@COM4@0" };
            //string[] cmdLineParams = { "", @"20220000344259@054929898455@054929898455@LIM@\\taprcprd\Hermes4Share\HL\Scales\@hermes.scl@0001@TRAZZO ILUMINACION S.A.C.@2022 - 344259@COM4@0" };
            //string[] cmdLineParams = { "", @"00000000000@4543876501@00LIM0047277@LIM@\\taprcprd\Hermes4Share\HL\Scales\@hermes.scl@0001@GENERAL ELECTRIC INTERNATIONAL INC@2023-24217@COM4@0" }; //PRUEBA YAIW

            if (cmdLineParams.Length > 1)
            {
                string Temp;
                Temp = cmdLineParams[1];
                if (Temp == "?")
                {
                    cBase.MostrarMensaje(Ayuda(), cBase.TipMensaje.Question);
                    return "";
                }
                string[] ParametrosSplit;

                for (int i = 1; i <= cmdLineParams.Length - 1; i++)
                {
                    VariableTemp = VariableTemp + cmdLineParams[i].ToString() + " ";
                }


                VariableTemp = VariableTemp.Substring(0, VariableTemp.Length - 1);
                ParametrosSplit = VariableTemp.Split('@');

                string _HIR = (ParametrosSplit[0].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[0].Trim());
                string _Master = (ParametrosSplit[1].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[1].Trim());
                string _Guia = (ParametrosSplit[2].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[2].Trim());
                string _Destino = (ParametrosSplit[3].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[3].Trim());
                string _ruta = (ParametrosSplit[4].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[4].Trim());
                string _FileName = (ParametrosSplit[5].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[5].Trim());
                string _Piezas = (ParametrosSplit[6].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[6].Trim());
                string _Consignatario = (ParametrosSplit[7].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[7].Trim());
                string _Manifiesto = (ParametrosSplit[8].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[8].Trim());
                string _PuertoCOM = (ParametrosSplit[9].ToString().ToUpper().Trim() == "" ? String.Empty : ParametrosSplit[9].Trim());

                _Master = _Master.PadLeft(12, '0');
                _Guia = _Guia.Length > 0 ? _Guia.PadLeft(12, '0') : _Guia;

                string VaribalesSend;
                VaribalesSend = _HIR + "@" + _Master + "@" + _Guia + "@" + _Destino + "@" + _ruta + "@" + _FileName + "@" +
                    _Piezas + "@" + _Consignatario + "@" + _Manifiesto + "@" + _PuertoCOM;

                VaribalesSend = VaribalesSend + "@" + "0";

                return VaribalesSend;
            }
            else
            {
                cBase.MostrarMensaje("Hermes no envía ningún parámetro a ejecutar.", cBase.TipMensaje.Question);
                return "";
            }
        }

        public String Ayuda()
        {
            string Msg = "";
            Msg = Msg + "Uso : BalanzaVB.exe [Numero Grupo]@[Master]@[House]@[Destino]@[Ruta]@[Nombre Archivo.scl]@[bultos]@[Consignatario]@[Manifiesto]@[puerto]\n";
            Msg = Msg + "\n";
            Msg = Msg + "Opciones :\n";
            Msg = Msg + "Group number             Hoja de identificacion rapida\n";
            Msg = Msg + "AWB number               Nro de la guia Master si no se envia enviar NULL\n";
            Msg = Msg + "HAWB number              Nro de la Guia House si no se envia enviar NULL\n";
            Msg = Msg + "Destination              Destino del vuelo si no envia enviar NULL\n";
            Msg = Msg + "Return file – Path       Direccion donde se Generara los Archivos de la balanza\n";
            Msg = Msg + "                         Ejemplo: C:\\Talma\\LecturasBalanza\n";
            Msg = Msg + "Return file – Filename   Puerto de Lectura de la Balanza\n";
            Msg = Msg + "Pieces                   Cantidad de piezas.\n";
            Msg = Msg + "Consignee                condignatario de la guia\n";
            Msg = Msg + "Manifest number.         Numero de manifiesto\n";
            Msg = Msg + "COM number.              Puerto de Lectura de la Balanza\n";
            Msg = Msg + "                         Los puertos pueden ser COM1, COM2, COM3, etc\n";

            return Msg;

        }
        private void frmPrintScales_Load(object sender, EventArgs e)
        {
            try
            {

                if (this.WindowState != FormWindowState.Normal)
                {
                    this.WindowState = FormWindowState.Normal;
                    this.Activate();
                }

                this.Text = " . . : : CAPTURA DE PESO - NEGOCIO : " + ConfigurationManager.AppSettings["Negocio"].ToString() + " : : . .";
                cBase.CO_EMPR = ConfigurationManager.AppSettings["CO_EMPR"].ToString();
                SetVisiblePeso(0);

                if (cBase.GetNegocio() == cBase.TipNegocio.EXPORTACIONES)
                {
                    rboGuiaRefrencial.Text = "CODIGO PARIHUELA";
                    txtNU_GUIA_REF.Visible = false;
                    txtCodParihuela.Visible = true;
                    rboSHCPharma.Visible = true;
                    radGroupBox8.Visible = false;
                    txtNU_GUIA_Trans.Visible = false;
                    txtNU_GUIA.Width = 321;
                    lblHAWB_Trans.Visible = false; 

                }
                else
                {
                    txtNU_GUIA_REF.Visible = true;
                    txtCodParihuela.Visible = false;
                }
                /* PUNTOS HA REALIZAR
                 * 1.- Leer una ruta temporal de los datos de Inicio
                 */
                VariableTemp = Load_Console();

                if (VariableTemp.Length == 0)
                {
                    return;
                }
                /*
                string[] cmdLineParams = Environment.GetCommandLineArgs();

                if (cmdLineParams.Length == 0)
                {
                    this.Close();
                    return;
                }

                for(int x=1;x<=cmdLineParams.Length-1;x++)
                {
                    VariableTemp=VariableTemp+cmdLineParams[x].ToString()+" ";
                }
                VariableTemp=VariableTemp.Substring(0,VariableTemp.Length-1);
                */
                //201500000012@MASTER00012@HOUSE123622@LIM@C:\SCALES@temp.scl@3@CONSIGNATARIO PERU@MANIFIESTO@COM1

                string[] ParametrosSplit;

                ParametrosSplit = VariableTemp.Split('@');// cmdLineParams[1].Split('@');

                ParametrosSplit[0] = (ParametrosSplit[0] == "" ? null : ParametrosSplit[0].Trim());

                ParametrosSplit[0] = (ParametrosSplit[0] == null ? null : (Convert.ToInt64(ParametrosSplit[0]) == 0 ? null : ParametrosSplit[0].Trim()));

                NU_GRUPO = (ParametrosSplit[0] == null ? null : ParametrosSplit[0].ToString().Trim());

                MASTER = (ParametrosSplit[1] == null ? null : ParametrosSplit[1].ToString().Trim());
                HOUSE = (ParametrosSplit[2] == null ? null : ParametrosSplit[2].ToString().Trim());
                DESTINO = (ParametrosSplit[3] == null ? null : ParametrosSplit[3].ToString().Trim());
                //HASTA EL 24/01/2018 ES \\192.168.130.150\Hermes4Share\HL\Scales
                RUTA = (ParametrosSplit[4] == null ? null : ParametrosSplit[4].ToString().Trim());
                //HASTA EL 24/01/2018 ES UN *.SCL CORRELATIVO
                FILE = (ParametrosSplit[5] == null ? null : ParametrosSplit[5].ToString().Trim());
                PIESAS = (ParametrosSplit[6] == null ? null : ParametrosSplit[6].ToString().Trim());
                DE_CONS = (ParametrosSplit[7] == null ? null : ParametrosSplit[7].ToString().Trim());
                MANIFIESTO = (ParametrosSplit[8] == null ? null : ParametrosSplit[8].ToString().Trim());
                NU_PUER_COM = (ParametrosSplit[9] == null ? null : ParametrosSplit[9].ToString().Trim());
                KILOS = (ParametrosSplit[10] == null ? null : ParametrosSplit[10].ToString().Trim());
                txtNU_GROU.Text = NU_GRUPO;
                NU_GRUPO = txtNU_GROU.Text;//¿?
                txtNU_MANI.Text = MANIFIESTO;
                txtDE_DEST.Text = DESTINO;
                txtNU_GUIA_MADR.Text = MASTER;
                txtNU_GUIA.Text = HOUSE;
                txtKG_RECI.Text = KILOS;
                txtNU_BULT.Text = PIESAS;
                                
                SCALES_WCF.SCALES_WCFClient _Ejecutar = new SCALES_WCF.SCALES_WCFClient();
                SCALES_WCF.BE_INIC _Resultado = new SCALES_WCF.BE_INIC();
                SCALES_WCF.BE_INIC _Loading_Ini = new SCALES_WCF.BE_INIC();

                                                                                             
                _Loading_Ini.CO_EMPR = cBase.CO_EMPR;
                _Loading_Ini.NU_GUIA_MADR = MASTER;
                _Loading_Ini.NU_GUIA = HOUSE;
                _Loading_Ini.CO_NEGO = cBase.CO_NEGO;
                _Loading_Ini.IP = ObtenerIP(); // para pruebas "172.16.29.32";    "172.16.29.32"; // 
                _Loading_Ini.COM = NU_PUER_COM;
                _Resultado = _Ejecutar.CargaInicial(_Loading_Ini);

                var guia = _Ejecutar.Get_Data_GUIA(cBase.CO_EMPR, cBase.CO_NEGO, MANIFIESTO, MASTER, HOUSE);

                rlblBloqueoIRM.Visible = false;
                RdbOU_SI.Enabled = guia == null;
                RdbOU_NO.Enabled = guia == null;

                RdbOU_SI.IsChecked = guia != null && guia.BLOQUEO_IRM.Equals("SI");

                if (guia != null && guia.BLOQUEO_IRM.Equals("SI"))
                {
                    rlblBloqueoIRM.Visible = true;
                    bloqueoIRM = true;
                }

                if (cBase.CO_NEGO == "IMP")
                {
                    TimeBase = _Resultado.TI_CLOSE_IMPO.ToString();
                    if (_Resultado.NU_MANI != null && _Resultado.NU_MANI.Length > 0)
                    {
                        if (MANIFIESTO != _Resultado.NU_MANI)
                        {
                            MANIFIESTO = _Resultado.NU_MANI;
                            txtNU_MANI.Text = MANIFIESTO;
                        }

                        if (_Resultado.TI_CARG == "4")
                        {
                            farmaceutico = true;
                            farma = true;
                            lblFarmaceutico.Visible = true;
                            TipCarga = "4";

                            lblProdPerecederos.Visible = false;
                        }

                        if (_Resultado.TI_CARG == "8")
                        {
                            farmaceutico = true;
                            farma_courier = true;
                            lblFarmaceutico.Visible = true;
                            TipCarga = "8";

                            lblProdPerecederos.Visible = false;
                        } 

                        if (_Resultado.TI_CARG == "9")
                        {
                            farmaceutico = true;
                            farma_courier_dhl = true;
                            lblFarmaceutico.Visible = true;
                            TipCarga = "9";

                            lblProdPerecederos.Visible = false;
                        }

                        //Carga perecederos
                        if (_Resultado.TI_CARG == "6")
                        {
                            farmaceutico = false;
                            farma_courier_dhl = false;
                            lblFarmaceutico.Visible = false;

                            CargaPerecederos = true;
                            lblProdPerecederos.Visible = true;
                            CargaPerec = true;
                            TipCarga = "6";                            
                        }




                        try
                        {
                            var guiaTrans = _Ejecutar.Get_Data_GUIA_TRANS(cBase.CO_EMPR, cBase.CO_NEGO, MANIFIESTO, MASTER, HOUSE);
                            txtNU_GUIA_Trans.Text = guiaTrans.NU_GUIA_TRANS.ToString();
                        }
                        catch (Exception ex)
                        {
                            //cBase.MostrarMensaje(ex.Message, cBase.TipMensaje.Error);
                        }

                    }

                    NroCopiasImpre = _Resultado.NU_COPIAS_IMPO;
                }
                else
                {
                    lblBalanza.Visible = true;
                    lblBalanza.Text = _Resultado.BALANZA;
                    TimeBase = _Resultado.TI_CLOSE_EXPO.ToString();
                    NroCopiasImpre = _Resultado.NU_COPIAS_EXPO;
                }

                if (_Resultado.NU_VERSION != cBase.AssemblyVersion)
                {
                    cBase.MostrarMensaje("ALERTA.\n" +
                    "Su Sistema esta Desactualizado,\n" +
                    "Puede que esto ocasione algún problema de compatibilidad.\n" +
                    "Por favor actualizar su sistema.\n" +
                    "Versión Instalada : " + cBase.AssemblyVersion.ToString() + "\n" +
                    "Versión Actualizada : " + _Resultado.NU_VERSION + "\n" +
                    "Para mayor detalle puede comuníquese con Soporte Técnico."
                    , cBase.TipMensaje.Exclamation);
                }

                if (_Resultado.GUIA_BLO == "SI")
                {
                    lblEstadoGuia.Text = _Resultado.MSG_BLO;

                }
                else { lblEstadoGuia.Text = ""; }
                btnRePesado_Click(null, null);
                //para pruebas
                //txtKG_RECI.Text = "100";
                //KILOS = "100";
                //clickPesado = true;
            }
            catch (Exception ex)
            {
                //logger.Error(ex.Message + " : " + ex.StackTrace);
                //cBase.MostrarMensaje(ex.Message, cBase.TipMensaje.Error);
                throw ex;
            }
        }

    public class SpanishRadMessageLocalizationProvider : RadMessageLocalizationProvider
    {
        public override string GetLocalizedString(string id)
        {
            switch (id)
            {
                case RadMessageStringID.AbortButton: return "Abortar";
                case RadMessageStringID.CancelButton: return "Cancelar";
                case RadMessageStringID.IgnoreButton: return "Ignorar";
                case RadMessageStringID.NoButton: return "No";
                case RadMessageStringID.OKButton: return "Aceptar";
                case RadMessageStringID.RetryButton: return "Reintentar";
                case RadMessageStringID.YesButton: return "Sí";
                default: return base.GetLocalizedString(id);
            }
        }
    }

    private void frmPrintScales_Shown(object sender, EventArgs e)
        {
            //INI YAIW - VALIDACION ULTIMOS DIGITOS REPETIDOS EN GUIAS
            string NU_MANI_FORMAT = MANIFIESTO.Replace("-", "");
            string NU_MANI1 = NU_MANI_FORMAT == "" ? "" : (NU_MANI_FORMAT.Substring(0, 4) + NU_MANI_FORMAT.Substring(4, NU_MANI_FORMAT.Length - 4).PadLeft(11, '0'));

            SCALES_WCF.SCALES_WCFClient _srvValida = new SCALES_WCF.SCALES_WCFClient();

            SCALES_WCF.BE_SCALE _inValida = new SCALES_WCF.BE_SCALE();
            _inValida.CO_EMPR = cBase.CO_EMPR;
            _inValida.CO_TERM = ConfigurationManager.AppSettings["CO_TERM"].ToString();
            _inValida.NU_MANI = NU_MANI1;
            _inValida.NU_GUIA_MADR = MASTER;
            _inValida.NU_GUIA = HOUSE;
            _inValida.NO_USER_CREA = "CPU: " + System.Environment.MachineName + "|User SO: " + System.Environment.UserDomainName + "/" + Environment.UserName + "|IP: " + ObtenerIP();

            SCALES_WCF.DbResult _outValida = _srvValida.ValidacionBD(_inValida);

            if (_outValida.Value != "1") //1 = Exito (sin validacion)
            {
                if (_outValida.Value == "10") //Requiere confirmacion
                {
                    Telerik.WinControls.RadMessageBox.SetThemeName("TelerikMetroTouch");
                    RadMessageLocalizationProvider.CurrentProvider = new SpanishRadMessageLocalizationProvider();

                    DialogResult resultado = Telerik.WinControls.RadMessageBox.Show(
                        _outValida.Message,
                        "CONFIRMACIÓN",
                        MessageBoxButtons.YesNo,
                        Telerik.WinControls.RadMessageIcon.Question
                    );

                    string de_respuesta = resultado.ToString();
                    string de_comentario = "4 ULTIMOS DIGITOS DE AWB REPETIDOS POR MANIFIESTO";
                    _srvValida.InsertLogValidacion(_inValida, de_respuesta, de_comentario);

                    if (resultado != DialogResult.Yes)
                    {
                        btnImprimir.Enabled = false;
                        return;
                    }
                }
                else
                {
                    cBase.MostrarMensaje(_outValida.Message, cBase.TipMensaje.Error);
                    return;
                }
            }
            //FIN YAIW - VALIDACION ULTIMOS DIGITOS REPETIDOS EN GUIAS
        }
        public string SelectPaqueteria()
        {
            if (rboPQ_SI.IsChecked)
                return "SI";
            if (rboPQ_NO.IsChecked)
                return "NO";

            return "NO";
        }
        public string SelectTara()
        {
            if (rboSinTara.IsChecked)
                return "SN";
            if (rbo30.IsChecked)
                return "TT3";
            if (rbo37.IsChecked)
                return "TT2";
            if (rbo80.IsChecked)
                return "TT1";
            if (rboManual.IsChecked)
                return "PM";

            return null;
        }
        public string KilosTara()
        {
            if (rboSinTara.IsChecked)
                return "0";
            if (rbo80.IsChecked)
            {

                if (txtPeso1.Text.Trim() == "")
                {
                    throw new ArgumentException("No Ingreso el Peso de la tara");
                }
                Double kilos = 0;
                try
                {
                    kilos = Convert.ToDouble(txtPeso1.Text.Trim());
                }
                catch
                {
                    txtPeso1.Select();
                    throw new ArgumentException("El peso de la tara no es Correcto");
                }
                if (kilos >= 33 && kilos <= 80)
                    return kilos.ToString();
                else
                {
                    txtPeso1.Select();
                    throw new ArgumentException("El Peso de La Tara no esta en el Rango.");
                }

            }
            if (rbo37.IsChecked)
            {

                if (txtPeso2.Text.Trim() == "")
                {
                    throw new ArgumentException("No Ingreso el Peso de la tara");
                }
                double kilos = 0;
                try
                {
                    kilos = Convert.ToDouble(txtPeso2.Text.Trim());

                }
                catch
                {
                    txtPeso2.Select();
                    throw new ArgumentException("El peso de la tara no es Correcto");
                }
                if (kilos >= 30.5 && kilos <= 37.2)
                    return kilos.ToString();
                else
                {
                    txtPeso2.Select();
                    throw new ArgumentException("El Peso de La Tara no esta en el Rango.");

                }
            }
            if (rbo30.IsChecked)
            {

                if (txtPeso3.Text.Trim() == "")
                {
                    throw new ArgumentException("No Ingreso el Peso de la tara");
                }
                Double kilos;
                try
                {
                    kilos = Convert.ToDouble(txtPeso3.Text.Trim());
                }
                catch
                {
                    txtPeso3.Select();
                    throw new ArgumentException("El peso de la tara no es Correcto");
                }
                if (kilos >= 0 && kilos <= 30)
                    return kilos.ToString();
                else
                {
                    txtPeso3.Select();
                    throw new ArgumentException("El Peso de La Tara no esta en el Rango.");

                }

            }
            if (rboManual.IsChecked)
            {

                if (txtPesoTara.Text.Trim() == "")
                {
                    throw new ArgumentException("No Ingreso el Peso de la tara");
                }
                try
                {
                    double kilos = Convert.ToDouble(txtPesoTara.Text.Trim());

                    return kilos.ToString();
                }
                catch
                {
                    txtPesoTara.Select();

                    throw new ArgumentException("El peso de la tara no es Correcto");
                }
            }


            return null;
        }
        public string SelectSHC(string GrabaOrEtiqueta = "G")
        {
            if (rboSHCPeligrosa.IsChecked && rboSHCRefrigerada.IsChecked)
                if (GrabaOrEtiqueta == "G")
                {
                    return "DGR,REF";
                }
                else
                {
                    return "RDGR";
                }

            if (rboSHCPeligrosa.IsChecked && rboSHCCongelada.IsChecked)
                if (GrabaOrEtiqueta == "G")
                {
                    return "DGR,CON";
                }
                else
                {
                    return "CDGR";
                }
            if (rboSHCPeligrosa.IsChecked && rboTControlada.IsChecked)
                if (GrabaOrEtiqueta == "G")
                {
                    return "DGR,CRT";
                }
                else
                {
                    return "TDGR";
                }
            if (rboSHCGeneral.IsChecked)
            {
                if (TipCarga == "10")
                    return ConfigurationManager.AppSettings["SHC"];
                return "GEN";

            }
 
            if (rboSHCPeligrosa.IsChecked)
                return "DGR";
            if (rboSHCRefrigerada.IsChecked)
                return "REF";
            if (rboSHCCongelada.IsChecked)
                return "CON";
            if (rboSHCValorada.IsChecked)
                return "VAL";
            if (rboAnimalVivo.IsChecked)
                return "AVI";
            if (rboTControlada.IsChecked)
                return "CRT";
            if (rboSHCPharma.IsChecked)
                return "PIL";
            return "X";
        }
        public string SelectEstadoCarga()
        {
            if (rboBuenos.IsChecked)
                return "B";
            if (rboMalos.IsChecked)
                return "M";

            return "X";
        }
        public string SelectTipoParihu()
        {
            if (rboParT1.IsChecked)
                return "PA-TP1";
            if (rboParT2.IsChecked)
                return "PA-TP2";
            if (rboParT3.IsChecked)
                return "PA-TP3";
            if (rboParSD.IsChecked)
                return "PA-SDI";

            return "X";
        }
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            var linea = "0";

            if (!clickPesado && cBase.CO_NEGO.Equals("EXP") && txtKG_RECI.ReadOnly)
            {
                cBase.MostrarMensaje("Debe hacer clic en 'Pesar'", cBase.TipMensaje.Info);
            }
            else
            {
                
                //VALIDA EL PESO ESTIMADO Y EL PESO RECIBIDO

                string _mensajeAlerta = ValidacionPesoEstimadoRecibido();
                if (_mensajeAlerta.Length > 0)
                {
                    NU_GRUPO = "0";
                    //HOUSE = "00000000";
                    //MASTER = "00000000";
                    //cBase.MostrarMensaje(_mensajeAlerta, cBase.TipMensaje.Question);
                    //return;
                }
                if (MANIFIESTO == null)
                {
                    MANIFIESTO = "";
                }
                if (TipCarga == null)
                {
                    TipCarga = "";
                }
                //NU_GRUPO = "0";
                //HOUSE = "00000000";
                //MASTER = "00000000";

                //OBTENER LOS DATOS DEL EXPORTADOR
                //MLUYO
                string title = DE_CONS;
                if (cBase.CO_NEGO.Equals("EXP") && DE_CONS != null && !DE_CONS.Equals("TRANSITO"))
                {
                    try
                    {
                        SCALES_WCF.SCALES_WCFClient _Ejecutar = new SCALES_WCF.SCALES_WCFClient();
                        SCALES_WCF.BE_EXPO _Resultado = new SCALES_WCF.BE_EXPO();
                        _Resultado = _Ejecutar.Get_Data_Expo(cBase.CO_EMPR, cBase.CO_NEGO, MASTER, HOUSE);
                        if (_Resultado != null && _Resultado.NO_EXPO != null)
                        {
                            title = _Resultado.NO_EXPO;
                        }
                    }
                    catch (Exception ex)
                    {
                        ElasticInstance.LogException(ex);
                        //logger.Error(ex.Message + " : " + ex.StackTrace);
                    }
                    linea = "01";
                }

                double KILOS_HER = Convert.ToDouble(txtKG_RECI.Text.Trim());
                try
                {
                    if (farmaceutico && (farma && TipCarga != "4"))
                    {
                        cBase.MostrarMensaje("Carga Farmaceutica. Por favor seleccionar los campos correctos", cBase.TipMensaje.Error);
                        return;
                    }

                    if (farmaceutico && (farma_courier && TipCarga != "8"))
                    {
                        cBase.MostrarMensaje("Carga Courier Farmaceutico. Por favor seleccionar los campos correctos", cBase.TipMensaje.Error);
                        return;
                    }

                    if (farmaceutico && (farma_courier_dhl && TipCarga != "9"))
                    {
                        cBase.MostrarMensaje("Carga Courier Farmaceutico DHL. Por favor seleccionar los campos correctos", cBase.TipMensaje.Error);
                        return;
                    }

                    if (CargaPerec && (CargaPerecederos && TipCarga != "6"))
                    {
                        cBase.MostrarMensaje("Carga Perecederos. Por favor seleccionar los campos correctos", cBase.TipMensaje.Error);
                        return;
                    }



                    string _error = Validacion();
                    if (_error.Length > 0)
                    {
                        cBase.MostrarMensaje(_error, cBase.TipMensaje.Error);
                        return;
                    }

                    /*
                        Si ya cuenta con un número de GRUPO, luego ACTUALIZAR e imprimir; 
                        de lo contrario, GUARDAR e imprimir.
                     */
                    linea = "02";

                    

                    if (NU_GRUPO.Length > 5)
                    {
                        if (!Update())
                        {
                            throw new ArgumentException(_MensajeError);
                        }
                    }
                    else
                    {
                        if (!Guardar()) //mluyo
                        {
                            NU_GRUPO = txtNU_GROU.Text.Trim().ToUpper();
                            throw new ArgumentException(_MensajeError);
                        }
                    }

                    linea = "03";
                    //GUARDO O ACTUALIZO CON EXITO, CONTINUA HACIENDO LO SGTE
                    if (cBase.CO_NEGO.Equals("IMP"))
                    {
                        //OBTENER EL DATO DEL USUARIO QUE GRABO
                        SCALES_WCF.SCALES_WCFClient _Ejecutar = new SCALES_WCF.SCALES_WCFClient();

                        /*##### WCF #####*/
                        ElasticInstance.LogStartTransaction("Get_Usuario_Hermes",
                            new Dictionary<string, string> {
                                { "CO_EMPR", cBase.CO_EMPR } , { "CO_NEGO", cBase.CO_NEGO }, { "MANIFIESTO", MANIFIESTO },
                                { "MASTER", MASTER } , { "HOUSE", HOUSE }, { "NU_GRUPO", NU_GRUPO }, { "ObtenerIP", ObtenerIP() },
                                { "NU_PUER_COM" , NU_PUER_COM }
                            }
                        );
                        SCALES_WCF.BE_USER _Resultado = _Ejecutar.Get_Usuario_Hermes(cBase.CO_EMPR, cBase.CO_NEGO, MANIFIESTO, MASTER, HOUSE, NU_GRUPO, ObtenerIP(), NU_PUER_COM);
                        ElasticInstance.LogEndTransaction();

                        if (_Resultado != null && _Resultado.CO_USER != null)
                        {
                            cBase.CO_USER_LOGIN = _Resultado.CO_USER;
                        }
                    }
                    linea = "04";
                    var fecha = DateTime.Now.ToString("dd/MM/yyyy") + " " + System.DateTime.Now.ToString("HH:mm");
                    var fechaCreacion = "Ingr/Impr: " + fecha;

                    cBase.Imprimir(NU_GRUPO, MASTER, HOUSE, DESTINO, MANIFIESTO, PIESAS,
                        (cBase.GetKilos(Convert.ToDecimal(KILOS_HER), KilosEditados) - cBase.GetTara(Convert.ToDecimal(KilosTara()))).ToString(),
                        title, SelectSHC("E"), SelectEstadoCarga(), SelectTipoParihu(), _CO_ENTI_LINE, txtCodParihuela.Text, NroCopiasImpre, TipCarga,
                        fechaCreacion, 0, "", TipRango);
                    linea = "05";
                    CrearArchivoHermes();
                    linea = "06";
                    Salir();
                }
                catch (Exception ex)
                {
                    NU_GRUPO = txtNU_GROU.Text.Trim().ToUpper();
                    ElasticInstance.LogException(ex);
                    //logger.Error(ex.Message + " : " + ex.StackTrace);
                    //cBase.MostrarMensaje(linea + ex.Message, cBase.TipMensaje.Error);
                    throw ex;
                }
            }

        }

        #region Metodos de impresion
        private string _MensajeError;
        private String Validacion()
        {
            String Mensaje = "";
            try
            {
                if (SelectSHC() == "X")
                {
                    Mensaje = Mensaje + "-Seleccione un tipo de Almacenamiento.";
                }

                if (txtKG_RECI.Text.Trim().Length == 0)
                    Mensaje = Mensaje + "-El peso de la carga no puede estar vacio.";
                if (Convert.ToDouble(txtKG_RECI.Text.Trim()) == 0)
                    Mensaje = Mensaje + "-El peso de la carga no puede ser 0.";

                if (Convert.ToDouble(txtKG_RECI.Text) < Convert.ToDouble(KilosTara()))
                {
                    Mensaje = Mensaje + "-El peso de la Tara no puede ser mayor que el Peso de la Carga.";
                }
            }
            catch (Exception ex)
            {
                //logger.Error(ex.Message + " : " + ex.StackTrace);
                ElasticInstance.LogException(ex);
                Mensaje = Mensaje + ex.Message;
            }
            return Mensaje;
        }
        public bool Guardar()
        {
            try
            {
                SCALES_WCF.BE_SCALE _BE_SCALE = new SCALES_WCF.BE_SCALE();
                String TempMani = MANIFIESTO.Replace("-", "");
                _BE_SCALE.CO_EMPR = cBase.CO_EMPR;
                _BE_SCALE.NU_GUIA_MADR = MASTER.PadLeft(12, '0');
                _BE_SCALE.NU_GUIA = (HOUSE == null || HOUSE == "" ? MASTER : HOUSE).PadLeft(12, '0');
                _BE_SCALE.DI_DEST = DESTINO;
                _BE_SCALE.DE_FILE = FILE;
                _BE_SCALE.DE_PATH = RUTA;
                _BE_SCALE.NU_BULT = Convert.ToInt32(PIESAS);
                _BE_SCALE.DE_CONS = DE_CONS;


                _BE_SCALE.NU_MANI = TempMani == "" ? "" : (TempMani.Substring(0, 4) + TempMani.Substring(4, TempMani.Length - 4).PadLeft(11, '0')); //@mluyo + "|" + MASTER + "/" + HOUSE);
                _BE_SCALE.DE_PUER = DESTINO;
                _BE_SCALE.KG_RECI = Convert.ToDecimal(txtKG_RECI.Text);
                _BE_SCALE.TP_TARA = SelectTara();
                _BE_SCALE.TP_CARG = SelectSHC();
                _BE_SCALE.ST_CARG = SelectEstadoCarga();
                _BE_SCALE.TP_PARI = SelectTipoParihu();
                _BE_SCALE.NO_USER_CREA = cBase.CO_USER_LOGIN;
                _BE_SCALE.NU_PUER_COM = NU_PUER_COM;

                _BE_SCALE.KG_TARA = KilosTara();
                _BE_SCALE.NU_GUIA_REF = (txtNU_GUIA_REF.Text.Trim() == "" ? "-" : txtNU_GUIA_REF.Text.Trim().ToUpper());
                _BE_SCALE.ES_PAQUE = SelectPaqueteria();
                _BE_SCALE.IP_BALZ = "CPU: " + System.Environment.MachineName + "|User SO: " + System.Environment.UserDomainName + "/" + Environment.UserName + "|IP: " + ObtenerIP();// Dns.GetHostAddresses(Environment.MachineName)[0].ToString();

                _BE_SCALE.CO_NEGO = cBase.CO_NEGO;// (cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES ? "IMP" : "EXP");
                _BE_SCALE.CO_TERM = ConfigurationManager.AppSettings["CO_TERM"].ToString();
                _BE_SCALE.CO_PARI = txtCodParihuela.Text.Trim().ToUpper();
                _BE_SCALE.CO_ENTI_LINE = "";
                _BE_SCALE.DE_ENTI_LINE = "";
                _BE_SCALE.TI_CLAS_EXPO = TipClaseExpo;

                if (TipCarga.Length > 1)
                {                    
                    _BE_SCALE.TI_CARG = TipCarga.Substring(0, 1);
                }
                else
                {
                    _BE_SCALE.TI_CARG = TipCarga;
                }

                
                _BE_SCALE.ES_TRAN_BORD = (rboTrasbordoSi.IsChecked == true ? "SI" : "NO");
                _BE_SCALE.TI_RANGO = TipRango;

                _BE_SCALE.BLOQUEO_IRM = RdbOU_SI.IsChecked ? "SI" : "NO";

                //INI - REQ Simplificacion de Transmisiones 4 - RASC
                _BE_SCALE.SIN_ETI_HOU = rboSEH_SI.IsChecked ? "SI" : "NO";
                //FIN - REQ Simplificacion de Transmisiones 4 - RASC

                SCALES_WCF.DbResult _Result;
                SCALES_WCF.SCALES_WCFClient _eject = new SCALES_WCF.SCALES_WCFClient();

                /*Guid g = Guid.NewGuid();
                logger.Debug("## INI "+  g + " ##");
                logger.Debug("NU_GUIA_MADR= " + _BE_SCALE.NU_GUIA_MADR + " |NU_GUIA= " + _BE_SCALE.NU_GUIA 
                    + " |KG_RECI= " + _BE_SCALE.KG_RECI + " |IP_BALZ= " + _BE_SCALE.IP_BALZ);*/

                SCALES_WCF.DbResult res = new SCALES_WCF.DbResult();

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("Insert",
                    new Dictionary<string, string> { { "_BE_SCALE", JsonConvert.SerializeObject(_BE_SCALE) } }
                );
                _Result = _eject.Insert(_BE_SCALE);
                ElasticInstance.LogEndTransaction();

                //logger.Debug("## FIN " + g + " ##");
                if (_Result.Value.Equals("1"))
                {
                    string[] _sResult = _Result.Message.Split('|');
                    _CO_ENTI_LINE = _sResult[1].ToString();
                    NU_GRUPO = _sResult[0].ToString();
                    /* logger.Debug("NU_GUIA_MADR= " + _BE_SCALE.NU_GUIA_MADR + " |NU_GUIA= " + _BE_SCALE.NU_GUIA
                         + " |KG_RECI= " + _BE_SCALE.KG_RECI + " |IP_BALZ= " + _BE_SCALE.IP_BALZ
                         + " |_CO_ENTI_LINE= " + _CO_ENTI_LINE + " |NU_GRUPO= " + NU_GRUPO);*/
                    return true;
                }
                else
                {
                    _CO_ENTI_LINE = "";
                    NU_GRUPO = "";
                    _MensajeError = _Result.Message;

                    /*logger.Debug("NU_GUIA_MADR= " + _BE_SCALE.NU_GUIA_MADR + " |NU_GUIA= " + _BE_SCALE.NU_GUIA
                        + " |KG_RECI= " + _BE_SCALE.KG_RECI + " |IP_BALZ= " + _BE_SCALE.IP_BALZ
                        + " |RESULT.Message= " + _Result.Message );*/

                    return false;
                }
            }
            catch (Exception ex)
            {
                //logger.Error(ex.Message + " : " + ex.StackTrace);
                throw new ArgumentException(ex.Message);
            }

        }
        public bool Update()
        {
            try
            {
                String TempMani = MANIFIESTO.Replace("-", "");
                SCALES_WCF.BE_SCALE _BE_SCALE = new SCALES_WCF.BE_SCALE();
                _BE_SCALE.NU_GROUP = NU_GRUPO;
                _BE_SCALE.CO_EMPR = cBase.CO_EMPR;
                _BE_SCALE.NU_GUIA_MADR = MASTER.PadLeft(12, '0');
                //EN UPDATE HERMES NO JALA LA GUIA HIJA, impo no se queja de este punto
                //
                if (cBase.CO_NEGO == "EXP")
                {
                    _BE_SCALE.NU_GUIA = (HOUSE == null ? "" : HOUSE.PadLeft(12, '0'));
                }
                else
                {
                    _BE_SCALE.NU_GUIA = (HOUSE == null || HOUSE == "" ? MASTER : HOUSE).PadLeft(12, '0');//impo no ha reportado inconvenientes
                }
                _BE_SCALE.DI_DEST = DESTINO;
                _BE_SCALE.DE_FILE = FILE;
                _BE_SCALE.DE_PATH = RUTA;
                _BE_SCALE.NU_BULT = Convert.ToInt32(PIESAS);
                _BE_SCALE.DE_CONS = DE_CONS;
                _BE_SCALE.NU_MANI = TempMani == "" ? "" : (TempMani.Substring(0, 4) + TempMani.Substring(4, TempMani.Length - 4).PadLeft(11, '0'));
                _BE_SCALE.DE_PUER = DESTINO;
                _BE_SCALE.KG_RECI = cBase.GetKilos(Convert.ToDecimal(txtKG_RECI.Text), KilosEditados);
                _BE_SCALE.TP_TARA = SelectTara();
                _BE_SCALE.TP_CARG = SelectSHC();
                _BE_SCALE.ST_CARG = SelectEstadoCarga();
                _BE_SCALE.TP_PARI = SelectTipoParihu();
                _BE_SCALE.NO_USER_MODI = cBase.CO_USER_LOGIN;
                _BE_SCALE.NU_PUER_COM = NU_PUER_COM;


                _BE_SCALE.KG_TARA = cBase.GetTara(Convert.ToDecimal(KilosTara())).ToString();
                _BE_SCALE.NU_GUIA_REF = (txtNU_GUIA_REF.Text.Trim() == "" ? "-" : txtNU_GUIA_REF.Text.Trim().ToUpper());
                _BE_SCALE.ES_PAQUE = SelectPaqueteria();

                _BE_SCALE.IP_BALZ = "CPU: " + System.Environment.MachineName + "|User SO: " + System.Environment.UserDomainName + "/" + Environment.UserName + "|IP: " + ObtenerIP();// Dns.GetHostAddresses(Environment.MachineName)[0].ToString();
                _BE_SCALE.CO_NEGO = cBase.CO_NEGO;// (cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES ? "IMP" : "EXP");
                _BE_SCALE.CO_TERM = ConfigurationManager.AppSettings["CO_TERM"].ToString();
                _BE_SCALE.CO_PARI = txtCodParihuela.Text.Trim().ToUpper();
                _BE_SCALE.CO_ENTI_LINE = "";
                _BE_SCALE.DE_ENTI_LINE = "";
                _BE_SCALE.TI_CLAS_EXPO = TipClaseExpo;
                _BE_SCALE.TI_CARG = TipCarga;
                _BE_SCALE.ES_TRAN_BORD = (rboTrasbordoSi.IsChecked == true ? "SI" : "NO");
                _BE_SCALE.TI_RANGO = TipRango;

                _BE_SCALE.BLOQUEO_IRM = RdbOU_SI.IsChecked ? "SI" : "NO";

                //INI - REQ Simplificacion de Transmisiones 4 - RASC
                _BE_SCALE.SIN_ETI_HOU = rboSEH_SI.IsChecked ? "SI" : "NO";
                //FIN - REQ Simplificacion de Transmisiones 4 - RASC

                SCALES_WCF.DbResult _Result;
                SCALES_WCF.SCALES_WCFClient _eject = new SCALES_WCF.SCALES_WCFClient();

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("Update",
                    new Dictionary<string, string> { { "_BE_SCALE", JsonConvert.SerializeObject(_BE_SCALE) } }
                );
                _Result = _eject.Update(_BE_SCALE);
                ElasticInstance.LogEndTransaction();

                if (_Result.Value == "1")
                {
                    string[] _sResult = _Result.Message.Split('|');
                    _CO_ENTI_LINE = _sResult[1].ToString();
                    return true;
                }
                else
                {
                    _MensajeError = _Result.Message;
                    return false;
                }
            }
            catch (Exception ex)
            {
                // logger.Error(ex.Message + " : " + ex.StackTrace);
                throw new ArgumentException(ex.Message);
            }
        }
        public void Salir()
        {
            try
            {
                this.Dispose();
                Application.Exit();
            }
            catch (Exception ex)
            {
                ElasticInstance.LogException(ex);
                Application.Exit();
            }
        }
        public void CrearArchivoHermes()
        {
            string str = RUTA + "\\" + FILE;
            //logger.Debug("CrearArchivoHermes() -> " + str);
            StreamWriter sw = new StreamWriter(str);

            sw.WriteLine("OK" + "|" + NU_GRUPO + "|" + cBase.GetKilos(Convert.ToDecimal(txtKG_RECI.Text), KilosEditados).ToString().PadLeft(9, '0') + "|" + cBase.GetTara(Convert.ToDecimal(KilosTara())).ToString().PadLeft(7, '0'));
            sw.Close();

        }

        private string ValidacionPesoEstimadoRecibido() 
        {
            string Mensaje = "";
            try
            {
                if (cBase.CO_NEGO.Equals("EXP"))
                {
                    if (!txtKG_RECI.ReadOnly)
                        return Mensaje;
                    if (HOUSE.Trim() == "")
                        HOUSE = MASTER;

                    SCALES_WCF.SCALES_WCFClient _Ejecutar = new SCALES_WCF.SCALES_WCFClient();
                    SCALES_WCF.BE_ESTIMADO _Resultado = _Ejecutar.Get_Data_Estimado(MASTER, HOUSE);
                    SCALES_WCF.BE_SCALE[] _ListaGrupoHermes = _Ejecutar.Get_Scales_ALL(cBase.CO_EMPR, cBase.CO_NEGO, "NU_GUIA_MADR", MASTER, MASTER);

                    if (_Resultado != null)
                    {
                        int porciertoLimite = Convert.ToInt32(ConfigurationManager.AppSettings["PorcentajePesoEsperado"]);
                        double TotalPesoEstimado = _Resultado.PESO_ESPERADO;
                        double TotalPesoReal = Convert.ToDouble(txtKG_RECI.Text.Trim());

                        int TotalCantBultosEstimado = _Resultado.BULTO_ESPERADO;
                        int TotalCantBultosReales = Convert.ToInt32(PIESAS);

                        if (_ListaGrupoHermes.Length > 0)
                        {
                            foreach (var item in _ListaGrupoHermes) {
                                if (item.NU_GUIA == HOUSE) 
                                {
                                    if (item.ST_REGI == "NOR")
                                    {
                                        TotalPesoReal += Convert.ToDouble(item.KG_RECI);
                                        TotalCantBultosReales += item.NU_BULT;
                                    }
                                }
                            }
                        }

                        double resultado = ((TotalPesoReal - TotalPesoEstimado) / TotalPesoEstimado) * 100;
                        //Mensaje = Mensaje + "TotalPesoReal: " + TotalPesoReal.ToString() + " TotalPesoEstimado: " + TotalPesoEstimado.ToString() + " ::: ";
                        //Mensaje = Mensaje + "((TotalPesoReal - TotalPesoEstimado) / TotalPesoEstimado) * 100:::::";
                        if (TotalCantBultosReales != TotalCantBultosEstimado)
                        {
                            if (TotalPesoReal > TotalPesoEstimado) // +5 -5
                                Mensaje = Mensaje + "Los kilos difieren al porcenjate esperado +- " + porciertoLimite + " %  (" + Math.Round(resultado, 2) + "%)";
                        }
                        else 
                        {
                            if (Math.Abs(resultado)  > porciertoLimite) // +5 -5
                                Mensaje = Mensaje + "Los kilos difieren al porcenjate esperado +- " + porciertoLimite + " %  (" + Math.Round(resultado, 2) + "%)";
                        }
                    }
                }
                
            }
            catch (Exception ex)
            {
                //logger.Error(ex.Message + " : " + ex.StackTrace);
                ElasticInstance.LogException(ex);
                Mensaje = Mensaje + ex.Message;
            }
            return Mensaje;

        }
        #endregion


        public void SetVisiblePeso(Int32 Peso)
        {
            if (Peso == 0)
            {
                txtPeso1.Visible = false;
                txtPeso2.Visible = false;
                txtPeso3.Visible = false;
                txtPesoTara.Visible = false;
            }
            txtPeso1.Visible = (Peso == 1 ? true : false);
            txtPeso2.Visible = (Peso == 2 ? true : false);
            txtPeso3.Visible = (Peso == 3 ? true : false);
            txtPesoTara.Visible = (Peso == 4 ? true : false);
        }
        private void rboSinTara_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            txtPesoTara.ReadOnly = true;
            SetVisiblePeso(0);
        }
        private void rbo80_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            txtPesoTara.ReadOnly = true;
            SetVisiblePeso(1);
            txtPeso1.Focus();
        }
        private void rbo37_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            txtPesoTara.ReadOnly = true;
            SetVisiblePeso(2);
            txtPeso2.Focus();
        }
        private void rbo30_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            txtPesoTara.ReadOnly = true;
            SetVisiblePeso(3);
            txtPeso3.Focus();
        }
        private void rboManual_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            txtPesoTara.ReadOnly = false;
            SetVisiblePeso(4);
            txtPesoTara.Focus();
        }

        public int tiempo;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (tiempo >= Convert.ToInt32(TimeBase))
            {
                CloseHermes();
            }
            tiempo = tiempo + 1;

            lblTiemp.Text = Convert.ToString(Convert.ToInt32(TimeBase) - tiempo);
            if (tiempo % 2 == 0)
            {
                if (farmaceutico) lblFarmaceutico.Visible = true;

                if (bloqueoIRM) rlblBloqueoIRM.Visible = false;

                lblEstadoGuia.Visible = true;

                if (CargaPerecederos) lblProdPerecederos.Visible = true;



            }
            else
            {
                if (farmaceutico) lblFarmaceutico.Visible = false;

                if (bloqueoIRM) rlblBloqueoIRM.Visible = true;

                lblEstadoGuia.Visible = false;

                if (CargaPerecederos) lblProdPerecederos.Visible = false;
 
            }

        }

        private void btnEditKG_Click(object sender, EventArgs e)
        {

            if (cBase.CO_NEGO == "EXP")
            {

                frmLoginExp frm = new frmLoginExp();
                frm.FormularioValidate = frmLoginExp.formulario.CambioPeso;
                frm.getLogin = false;
                frm.ShowDialog();

                if (frm.AccesFrom == true)
                {
                    txtKG_RECI.ReadOnly = false;
                    txtKG_RECI.Focus();
                    btnEditKG.Enabled = false;
                    KilosEditados = true;
                }
                else
                {
                    txtKG_RECI.ReadOnly = true;
                    KilosEditados = false;
                }

            }
            else if ((cBase.CO_NEGO == "IMP"))
            {
                frmLogin frm = new frmLogin();
                frm.FormularioValidate = frmLogin.formulario.CambioPeso;
                frm.getLogin = false;
                frm.ShowDialog();

                if (frm.AccesFrom == true)
                {
                    txtKG_RECI.ReadOnly = false;
                    txtKG_RECI.Focus();
                    btnEditKG.Enabled = false;
                    KilosEditados = true;
                }
                else
                {
                    txtKG_RECI.ReadOnly = true;
                    KilosEditados = false;
                }
            }

        }

        private void btnRePesado_Click(object sender, EventArgs e)
        {
            try
            {
                Scales.ReadPort.ReadScale oCaptura = new ReadPort.ReadScale();

                //CapturaManual oCaptura = new CapturaManual(NU_PUER_COM);
                String Result = oCaptura.ReadPort(NU_PUER_COM);// oCaptura.CapturaPeso();
                try
                {
                    //logger.Info("[NU_GRUPO] " + NU_GRUPO.ToString() + " [NU_GUIA_MADR] " + MASTER.PadLeft(12, '0') + " [PESO] " + Result);
                    //logger.Info("[NU_GRUPO] " + NU_GRUPO.ToString() + " [PESO_CONVERT] " + cBase.GetKilos(Convert.ToDecimal(txtKG_RECI.Text), KilosEditados).ToString());
                }
                catch (Exception ex)
                {
                    ElasticInstance.LogException(ex);
                    //TO REMOVE AFTER CHECK PESO XD
                }
                if (Result == "No Rec.")
                {
                    cBase.MostrarMensaje("Puerto no Reconocido -" + Result, cBase.TipMensaje.Question);
                }
                else
                {
                    txtKG_RECI.Text = Result;
                    KILOS = Result;
                    if (sender != null)
                    {
                        clickPesado = true;
                    }
                }

            }
            catch (Exception ex)
            {
                clickPesado = false;
                throw ex;
                //cBase.MostrarMensaje(ex.Message, cBase.TipMensaje.Error);
            }
        }

        #region "Close Hermes"
        public void CloseHermes()
        {
            try
            {
                //BORRA LA LINEA DEL ARCHIVO CREADO PREVIAMENTE
                StreamWriter sw = new StreamWriter(RUTA + "\\" + FILE);
                sw.Close();
                Application.Exit();
            }
            catch (Exception ex)
            {
                ElasticInstance.LogException(ex);
                this.Dispose();
                Application.Exit();
            }
        }
        #endregion

        private void btnSalir_Click(object sender, EventArgs e)
        {
            CloseHermes();
        }

        private void txtPesoTara_KeyUp(object sender, KeyEventArgs e)
        {
            if (cBase.CO_NEGO.Equals("EXP"))
            {
                Double peso = Convert.ToDouble(this.txtPesoTara.Text.Trim());
                if (peso > 30)
                {
                    this.txtPesoTara.Text = "0";
                    cBase.MostrarMensaje("El Peso Tara Manual no debe superar los 30 Kg.", cBase.TipMensaje.Info);
                }
            }
        }

        private void rboSHCPharma_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rboSHCPharma.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.EXPORTACIONES)
            {
                Popup.frmEXPO_RangoTemp frm = new Popup.frmEXPO_RangoTemp();
                frm.ShowDialog();
                TipRango = frm.TipRango;
                //DescTipCarga = frm.DesTipCarga;

            }
        }

        private void rboSHCPeligrosa_ToggleStateChanging(object sender, Telerik.WinControls.UI.StateChangingEventArgs args)
        {
            if ((rboSHCPeligrosa.IsChecked && rboSHCRefrigerada.IsChecked) || (rboSHCPeligrosa.IsChecked && rboSHCCongelada.IsChecked) || (rboSHCPeligrosa.IsChecked && rboTControlada.IsChecked))
                args.Cancel = true;
        }

        private void rboSHCRefrigerada_ToggleStateChanging(object sender, Telerik.WinControls.UI.StateChangingEventArgs args)
        {
            if (rboSHCPeligrosa.IsChecked && !rboSHCRefrigerada.IsChecked)
                args.Cancel = false;
        }

        private void rboSHCCongelada_ToggleStateChanging(object sender, Telerik.WinControls.UI.StateChangingEventArgs args)
        {
            if (rboSHCPeligrosa.IsChecked && !rboSHCCongelada.IsChecked)
                args.Cancel = false;
        }

        private void rboTControlada_ToggleStateChanging(object sender, Telerik.WinControls.UI.StateChangingEventArgs args)
        {
            if (rboSHCPeligrosa.IsChecked && !rboTControlada.IsChecked)
                args.Cancel = false;
        }

        private void radGroupBox6_Click(object sender, EventArgs e)
        {

        }

        private void btnEditSEH_Click(object sender, EventArgs e)
        {
            if (cBase.CO_NEGO == "EXP")
            {

                frmLoginExp frm = new frmLoginExp();
                frm.FormularioValidate = frmLoginExp.formulario.SinEtiquetaHouse;
                frm.getLogin = false;
                frm.ShowDialog();

                if (frm.AccesFrom == true)
                {
                    txtKG_RECI.ReadOnly = false;
                    txtKG_RECI.Focus();
                    btnEditKG.Enabled = false;
                    rboTrasbordoNo.ReadOnly = false;
                    rboTrasbordoSi.ReadOnly = false;
                }
                else
                {
                    txtKG_RECI.ReadOnly = true;
                    rboTrasbordoNo.ReadOnly = true;
                    rboTrasbordoSi.ReadOnly = true;
                }

            }
            else if ((cBase.CO_NEGO == "IMP"))
            {
                frmLogin frm = new frmLogin();
                frm.FormularioValidate = frmLogin.formulario.SinEtiquetaHouse;
                frm.getLogin = false;
                frm.ShowDialog();

                if (frm.AccesFrom == true)
                {
                    rboSEH_SI.Enabled = true;
                    rboSEH_NO.Enabled = true;
                    rboSEH_SI.Focus();
                    btnEditSEH.Enabled = false;
                }
                else
                {
                    rboSEH_SI.Enabled = false;
                    rboSEH_NO.Enabled = false;
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void rboSHCGeneral_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rboSHCGeneral.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {

                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                if (TipCarga == "4" || TipCarga == "8" || TipCarga == "9" || TipCarga == "1")
                {
                    frm.TipCarga = TipCarga;
                    frm.Edit = "SI";
                }

                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;

            }
            else if (rboSHCGeneral.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.EXPORTACIONES)
            {
                SCALES_WCF.SCALES_WCFClient _Ejecutar = new SCALES_WCF.SCALES_WCFClient();
                SCALES_WCF.BE_ESTIMADO _be = _Ejecutar.Get_Data_SHC(MASTER, HOUSE);
                if (_be != null) 
                {
                    if (_be.SHC != "") 
                    {
                        Popup.frmEXPO_Generales frm = new Popup.frmEXPO_Generales();
                        frm.ShowDialog();
                        TipCarga = frm.TipCarga;
                    }
                }
            }

        }

        private void rboSHCPeligrosa_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rboSHCPeligrosa.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.EXPORTACIONES)
            {
                Popup.frmEXPO_ClaseDGR frm = new Popup.frmEXPO_ClaseDGR();
                frm.ShowDialog();
                TipClaseExpo = frm.TipClase;
            }
            if (rboSHCPeligrosa.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                if (TipCarga == "4" || TipCarga == "8" || TipCarga == "9" || TipCarga == "1")
                {
                    frm.TipCarga = TipCarga;
                    frm.Edit = "SI";
                }
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboSHCRefrigerada_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rboSHCRefrigerada.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                if (TipCarga == "4" || TipCarga == "8" || TipCarga == "9" || TipCarga == "1")
                {
                    frm.TipCarga = TipCarga;
                    frm.Edit = "SI";
                }
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboSHCValorada_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rboSHCValorada.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                if (TipCarga == "4" || TipCarga == "8" || TipCarga == "9" || TipCarga == "1")
                {
                    frm.TipCarga = TipCarga;
                    frm.Edit = "SI";
                }
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboSHCCongelada_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rboSHCCongelada.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                if (TipCarga == "4" || TipCarga == "8" || TipCarga == "9" || TipCarga == "1")
                {
                    frm.TipCarga = TipCarga;
                    frm.Edit = "SI";
                }
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboAnimalVivo_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rboAnimalVivo.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                if (TipCarga == "4" || TipCarga == "8" || TipCarga == "9" || TipCarga == "1")
                {
                    frm.TipCarga = TipCarga;
                    frm.Edit = "SI";
                }
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboTControlada_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (rboTControlada.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                if (TipCarga == "4" || TipCarga == "8" || TipCarga == "9" || TipCarga == "1")
                {
                    frm.TipCarga = TipCarga;
                    frm.Edit = "SI";
                }
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        public string LogProceso = "";

        public void WriteLog()
        {

            LogProceso = "..:: LOG DEL PROCESO DE IMPRESION FECHA ::..";
            LogProceso = LogProceso + "@Copyright (c) 2014, 2014,   All rights reserved. ";
            LogProceso = LogProceso + "@=======================================================";
            LogProceso = LogProceso + "@Fecha : " + System.DateTime.Now.ToString();
            LogProceso = LogProceso + "@Equipo que ejecuta: " + System.Environment.MachineName;
            LogProceso = LogProceso + "@Usuario que Ejecuta: " + System.Environment.UserName;
            LogProceso = LogProceso + "@Nombre del Dominio: " + System.Environment.UserDomainName;
            LogProceso = LogProceso + "@=======================================================";
            LogProceso = LogProceso + "@comando enviados por HERMES: " + VariableTemp.ToString().Replace('@', '|');
            LogProceso = LogProceso + "@=======================================================";

            if (System.IO.File.Exists(@"C:\ImpresionAlmacen\logProceso.log") == true)
            {
                File.Delete(@"C:\ImpresionAlmacen\logProceso.log");
            }
            System.IO.StreamWriter logArchivo = new StreamWriter(@"C:\ImpresionAlmacen\logProceso.log");
            String[] LineasLog;
            LineasLog = LogProceso.Split('@');
            foreach (string ch in LineasLog)
            {
                logArchivo.WriteLine(ch);
            }
            logArchivo.Close();
        }

        private void rboParT3_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {

        }

    }

    public class CapturaManual
    {
        public CapturaManual(String PuertosIni)
        {
            PuertoCOM = PuertosIni;
        }

        System.IO.Ports.SerialPort serialPort = new System.IO.Ports.SerialPort();
        System.IO.Ports.SerialPort serialPort2 = new System.IO.Ports.SerialPort();
        System.IO.Ports.SerialPort serialPort3 = new System.IO.Ports.SerialPort();
        System.IO.Ports.SerialPort serialPort4 = new System.IO.Ports.SerialPort();
        System.IO.Ports.SerialPort serialPort5 = new System.IO.Ports.SerialPort();
        System.IO.Ports.SerialPort serialPort6 = new System.IO.Ports.SerialPort();
        System.IO.Ports.SerialPort serialPort7 = new System.IO.Ports.SerialPort();
        System.IO.Ports.SerialPort serialPort8 = new System.IO.Ports.SerialPort();

        string[] Ports;
        public string PuertoCOM { get; set; }

        public string CapturaPeso()
        {
            Ports = System.IO.Ports.SerialPort.GetPortNames();

            try
            {
                conectarSerialPort(Ports);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error En lectura de Puertos");
            }

            return ReadPuerto();

        }
        private string ReadPuerto()
        {
            String Peso_Cap = "0.00";
            Int32 i, cantidad;
            cantidad = Ports.Length > 8 ? 8 : Ports.Length;



            for (i = 0; i < cantidad - 1; i++)
            {
                switch (i)
                {
                    case 0:
                        if (Ports[i].ToString() == PuertoCOM)
                            Peso_Cap = LecturaPuerto(serialPort.ReadExisting(), i);
                        break;
                    case 1:
                        if (Ports[i].ToString() == PuertoCOM)
                            Peso_Cap = LecturaPuerto(serialPort2.ReadExisting(), i);
                        break;
                    case 2:
                        if (Ports[i].ToString() == PuertoCOM)
                            Peso_Cap = LecturaPuerto(serialPort3.ReadExisting(), i);
                        break;
                    case 3:
                        if (Ports[i].ToString() == PuertoCOM)
                            Peso_Cap = LecturaPuerto(serialPort4.ReadExisting(), i);
                        break;
                    case 4:
                        if (Ports[i].ToString() == PuertoCOM)
                            Peso_Cap = LecturaPuerto(serialPort5.ReadExisting(), i);
                        break;
                    case 5:
                        if (Ports[i].ToString() == PuertoCOM)
                            Peso_Cap = LecturaPuerto(serialPort6.ReadExisting(), i);
                        break;
                    case 6:
                        if (Ports[i].ToString() == PuertoCOM)
                            Peso_Cap = LecturaPuerto(serialPort7.ReadExisting(), i);
                        break;
                    case 7:
                        if (Ports[i].ToString() == PuertoCOM)
                            Peso_Cap = LecturaPuerto(serialPort8.ReadExisting(), i);
                        break;
                }
            }
            return Peso_Cap;
        }
        private string LecturaPuerto(string bufferllegada, Int32 posicion)
        {
            try
            {

                String datos2008human, datos2008bytes;
                datos2008bytes = bufferllegada;
                datos2008human = "";
                String Datos;
                String DatosHex;
                Int32 DatosDec;
                Int32 asc;

                for (Int32 intAux = 0; intAux < datos2008bytes.Length; intAux++)
                {
                    Datos = datos2008bytes.Substring(intAux, 1);
                    asc = (char)Convert.ToChar(Datos);
                    DatosHex = asc.ToString("x");//hex            

                    DatosDec = Convert.ToInt32(DatosHex, 16);

                    datos2008human = datos2008human + (DatosDec > 15 ? Convert.ToString(DatosHex) : "0" + Convert.ToString(DatosHex));
                }
                string Result;

                Result = formato_entero(datos2008human);

                return Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        private String formato_entero(string Cadena)
        {
            Int32 negativo, positivo, indice_decimal;
            String lecturacadena, construccionpeso, cadena_retorno;
            Decimal conv_decimal;
            String _separadorDecimal;

            _separadorDecimal = System.Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator;

            positivo = Cadena.ToUpper().IndexOf("B");
            negativo = Cadena.ToUpper().IndexOf("D");
            if (positivo > 0)
            {
                lecturacadena = Cadena.Substring(positivo + 1, 24);
            }
            else
            {
                if (negativo > 0)
                    lecturacadena = Cadena.Substring(negativo + 1, 24);
                else
                    return "No Rec.";
            }
            construccionpeso = lecturacadena.Substring(3, 1) +
                            lecturacadena.Substring(5, 1) +
                            lecturacadena.Substring(7, 1) +
                            lecturacadena.Substring(9, 1) +
                            _separadorDecimal + lecturacadena.Substring(11, 1) +
                            lecturacadena.Substring(15, 1);

            conv_decimal = Convert.ToDecimal(construccionpeso);
            cadena_retorno = conv_decimal.ToString();
            cadena_retorno = cadena_retorno.Replace(',', '.');

            indice_decimal = cadena_retorno.IndexOf(".");
            if (indice_decimal == -1)
            {
                cadena_retorno = cadena_retorno + ".0";
            }
            if (negativo > 0)
                cadena_retorno = "-" + cadena_retorno;

            cadena_retorno = cadena_retorno.Substring(0, cadena_retorno.Length - 1);


            return cadena_retorno;

        }
        private void conectarSerialPort(string[] Puertos)
        {
            Int32 i = 0;
            Int32 cantidad = 0;
            cantidad = (Puertos.Length > 8 ? 8 : Puertos.Length);
            string puertoleido = "";
            try
            {
                for (i = 0; i < cantidad - 1; i++)
                {
                    switch (i)
                    {
                        case 0:
                            serialPort.PortName = Puertos[i];
                            serialPort.BaudRate = 9600;
                            serialPort.Parity = System.IO.Ports.Parity.None;
                            serialPort.DataBits = 8;
                            serialPort.StopBits = System.IO.Ports.StopBits.One;

                            puertoleido = Puertos[i];
                            // Arbre el puerto
                            serialPort.Open();
                            // Cierra el puerto
                            serialPort.DiscardInBuffer();

                            break;
                        case 1:
                            serialPort2.PortName = Puertos[i];
                            serialPort2.BaudRate = 9600;
                            serialPort2.Parity = System.IO.Ports.Parity.None;
                            serialPort2.DataBits = 8;
                            serialPort2.StopBits = System.IO.Ports.StopBits.One;

                            puertoleido = Puertos[i];
                            // Arbre el puerto
                            serialPort2.Open();
                            // Cierra el puerto
                            serialPort2.DiscardInBuffer();

                            break;
                        case 2:
                            serialPort3.PortName = Puertos[i];
                            serialPort3.BaudRate = 9600;
                            serialPort3.Parity = System.IO.Ports.Parity.None;
                            serialPort3.DataBits = 8;
                            serialPort3.StopBits = System.IO.Ports.StopBits.One;

                            puertoleido = Puertos[i];
                            // Arbre el puerto
                            serialPort3.Open();
                            // Cierra el puerto
                            serialPort3.DiscardInBuffer();

                            break;

                        case 3:
                            serialPort4.PortName = Puertos[i];
                            serialPort4.BaudRate = 9600;
                            serialPort4.Parity = System.IO.Ports.Parity.None;
                            serialPort4.DataBits = 8;
                            serialPort4.StopBits = System.IO.Ports.StopBits.One;

                            puertoleido = Puertos[i];
                            // Arbre el puerto
                            serialPort4.Open();
                            // Cierra el puerto
                            serialPort4.DiscardInBuffer();

                            break;
                        case 4:
                            serialPort5.PortName = Puertos[i];
                            serialPort5.BaudRate = 9600;
                            serialPort5.Parity = System.IO.Ports.Parity.None;
                            serialPort5.DataBits = 8;
                            serialPort5.StopBits = System.IO.Ports.StopBits.One;

                            puertoleido = Puertos[i];
                            // Arbre el puerto
                            serialPort5.Open();
                            // Cierra el puerto
                            serialPort5.DiscardInBuffer();

                            break;
                        case 5:

                            serialPort6.PortName = Puertos[i];
                            serialPort6.BaudRate = 9600;
                            serialPort6.Parity = System.IO.Ports.Parity.None;
                            serialPort6.DataBits = 8;
                            serialPort6.StopBits = System.IO.Ports.StopBits.One;

                            puertoleido = Puertos[i];
                            // Arbre el puerto
                            serialPort6.Open();
                            // Cierra el puerto
                            serialPort6.DiscardInBuffer();

                            break;
                        case 6:
                            serialPort7.PortName = Puertos[i];
                            serialPort7.BaudRate = 9600;
                            serialPort7.Parity = System.IO.Ports.Parity.None;
                            serialPort7.DataBits = 8;
                            serialPort7.StopBits = System.IO.Ports.StopBits.One;

                            puertoleido = Puertos[i];
                            // Arbre el puerto
                            serialPort7.Open();
                            // Cierra el puerto
                            serialPort7.DiscardInBuffer();

                            break;
                        case 7:
                            serialPort8.PortName = Puertos[i];
                            serialPort8.BaudRate = 9600;
                            serialPort8.Parity = System.IO.Ports.Parity.None;
                            serialPort8.DataBits = 8;
                            serialPort8.StopBits = System.IO.Ports.StopBits.One;

                            puertoleido = Puertos[i];
                            // Arbre el puerto
                            serialPort8.Open();
                            // Cierra el puerto
                            serialPort8.DiscardInBuffer();
                            break;

                    }

                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error de lectura de puerto " + puertoleido);
            }
        }

    }
}

