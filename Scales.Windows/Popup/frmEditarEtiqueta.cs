using System;
using System.Windows.Forms;
using System.Configuration;
using Scales.Helper;
using System.Collections.Generic;
using Newtonsoft.Json;
using Telerik.WinControls.UI;

namespace Scales.Windows.Popup
{
    public partial class frmEditarEtiqueta : Telerik.WinControls.UI.RadForm
    {
        public frmEditarEtiqueta()
        {
            InitializeComponent();
        }
        public String NU_HIR;
        private string TipCarga;
        private string TipClaseExpo;
        private string TipRango;
        private string TP_CARG;
        private Int32 IniControl = 0;
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmEditarEtiqueta_Load(object sender, EventArgs e)
        {
            SCALES_WCF.BE_SCALE _Filtros = new SCALES_WCF.BE_SCALE();
            SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();
            String CO_NEGO = cBase.CO_NEGO;

            /*##### WCF #####*/
            ElasticInstance.LogStartTransaction("Get_Scales_ID",
                new Dictionary<string, string> {
                    { "cBase.CO_EMPR", cBase.CO_EMPR } ,
                    { "NU_HIR", NU_HIR } ,
                    { "CO_NEGO", CO_NEGO } 
                }
            );
            var _Result=_Eject.Get_Scales_ID(cBase.CO_EMPR, NU_HIR, CO_NEGO);
            ElasticInstance.LogEndTransaction();

            txtNU_GROU.Text = NU_HIR;
            txtKG_RECI.Text = _Result.KG_RECI.ToString();
            txtNU_BULT.Text = _Result.NU_BULT.ToString();
            txtNU_MANI.Text = esNulo(_Result.NU_MANI);
            txtDE_DEST.Text = esNulo(_Result.DE_PUER);
            txtNU_GUIA_MADR.Text = esNulo(_Result.NU_GUIA_MADR);
            txtNU_GUIA.Text = esNulo(_Result.NU_GUIA);


            if (_Result.ES_TRAN_BORD == "NO")
            {
                rboTrasbordoNo.IsChecked = true;
            }
            else if (_Result.ES_TRAN_BORD == "SI")
            {
                rboTrasbordoSi.IsChecked = true;
            }else
            {
                rboTrasbordoNo.ReadOnly = true;
                rboTrasbordoSi.ReadOnly = true;
            }
            txtPesoTara.Text = _Result.KG_TARA;
            EsPaqueteria(esNulo(_Result.ES_PAQUE));
            SelectTipoParihu(esNulo(_Result.TP_PARI));
            SelectEstadoCarga(esNulo(_Result.ST_CARG));
            SelectSHC(esNulo(_Result.TP_CARG));
            TP_CARG = _Result.TP_CARG;
            TipRango = _Result.TI_RANGO;
            txtCodParihuela.Text = esNulo(_Result.CO_PARI);
            txtNU_GUIA_REF.Text = esNulo(_Result.NU_GUIA_REF);
            TipCarga = esNulo(_Result.TI_CARG);
            TipClaseExpo = esNulo(_Result.TI_CLAS_EXPO);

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

                var guiaTrans = _Eject.Get_Data_GUIA_TRANS(cBase.CO_EMPR, cBase.CO_NEGO, esNulo(_Result.NU_MANI), esNulo(_Result.NU_GUIA_MADR), esNulo(_Result.NU_GUIA));
                txtNU_GUIA_Trans.Text = guiaTrans.NU_GUIA_TRANS == null ? "": guiaTrans.NU_GUIA_TRANS.ToString();
            }

            MarcarSI_NO(RdbOU_SI, RdbOU_NO, esNulo(_Result.BLOQUEO_IRM));
            //FIN - REQ Simplificacion de Transmisiones 4 - RASC
            MarcarSI_NO(rboSEH_SI, rboSEH_NO, esNulo(_Result.SIN_ETI_HOU));
            //INI - REQ Simplificacion de Transmisiones 4 - RASC

        }
        public String esNulo(string valor)
        { 
            if(valor==null)
            return "";
            else
            return valor;
        }
        private void MarcarSI_NO(RadRadioButton rdbSI, RadRadioButton rdbNO, string _select)
        {
            if (_select.Equals("SI"))
                rdbSI.Select();
            else
                rdbNO.Select();
        }
        private void EsPaqueteria(string _Select)
        {
            if (_Select == "SI")
                rboPQ_SI.Select();
            else
                rboPQ_NO.Select();
        }
        private void SelectTipoParihu(string _Select)
        {
            if (_Select == "PA-TP1")
                rboParT1.Select();
            if (_Select == "PA-TP2")
                rboParT2.Select();
            if (_Select == "PA-TP3")
                rboParT3.Select();
            if (_Select == "PA-SDI")
                rboParSD.Select();

        }
        private void SelectEstadoCarga(string _Select)
        {
            if (_Select=="B")
                rboBuenos.Select();
            else
                rboMalos.Select();
        }
        private void SelectSHC(string _Select)
        {
            if (_Select.IndexOf(',') > 0)
            {
                if (_Select.Split(',')[0] == "DGR" && _Select.Split(',')[1] == "REF")
                {
                    rboSHCPeligrosa.Select();
                    IniControl = 0;
                    rboSHCRefrigerada.Select();
                }
                if (_Select.Split(',')[0] == "DGR" && _Select.Split(',')[1] == "CON")
                {
                    rboSHCPeligrosa.Select();
                    IniControl = 0;
                    rboSHCCongelada.Select();
                }
                if (_Select.Split(',')[0] == "DGR" && _Select.Split(',')[1] == "CRT")
                {
                    rboSHCPeligrosa.Select();
                    IniControl = 0;
                    rboTControlada.Select();
                }
            }
            if (_Select == "GEN")
                rboSHCGeneral.Select();
            if (_Select == "DGR")
                rboSHCPeligrosa.Select();
            if (_Select == "REF")
                rboSHCRefrigerada.Select();
            if (_Select == "CON")
                rboSHCCongelada.Select();
            if (_Select == "VAL")
                rboSHCValorada.Select();
            if (_Select == "AVI")
                rboAnimalVivo.Select();
            if (_Select == "CRT")
                rboTControlada.Select();
            if (_Select == "PIL")
                rboSHCPharma.Select();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            Update();

        }
        public Int32 Update()
        {
            try
            {
                //String TempMani = MANIFIESTO.Replace("-", "");
                SCALES_WCF.BE_SCALE _BE_SCALE = new SCALES_WCF.BE_SCALE();
                _BE_SCALE.NU_GROUP = txtNU_GROU.Text;
                _BE_SCALE.CO_EMPR = cBase.CO_EMPR;
                _BE_SCALE.NU_GUIA_MADR = txtNU_GUIA_MADR.Text.PadLeft(12, '0');
                _BE_SCALE.NU_GUIA = (txtNU_GUIA.Text == null || txtNU_GUIA.Text == "" ? txtNU_GUIA_MADR.Text : txtNU_GUIA.Text).PadLeft(12, '0');
                _BE_SCALE.DI_DEST = txtDE_DEST.Text;
                _BE_SCALE.DE_FILE = "";
                _BE_SCALE.DE_PATH = "";
                _BE_SCALE.NU_BULT = Convert.ToInt32(txtNU_BULT.Text);
                _BE_SCALE.DE_CONS = "";
                _BE_SCALE.NU_MANI = txtNU_MANI.Text;

                _BE_SCALE.DE_PUER = txtDE_DEST.Text; ;
                _BE_SCALE.KG_RECI = cBase.GetKilos(Convert.ToDecimal(txtKG_RECI.Text),true);
                _BE_SCALE.TP_TARA = "SN";
                _BE_SCALE.TP_CARG = SelectSHC();
                _BE_SCALE.ST_CARG = SelectEstadoCarga();
                _BE_SCALE.TP_PARI = SelectTipoParihu();
                _BE_SCALE.NO_USER_MODI = cBase.CO_USER_LOGIN;
                _BE_SCALE.NU_PUER_COM = "";
                _BE_SCALE.ES_TRAN_BORD = (rboTrasbordoSi.IsChecked == true ? "SI" : "NO");

                _BE_SCALE.KG_TARA = cBase.GetTara(Convert.ToDecimal(txtPesoTara.Text)).ToString();
                _BE_SCALE.NU_GUIA_REF = (txtNU_GUIA_REF.Text.Trim() == "" ? "-" : txtNU_GUIA_REF.Text.Trim().ToUpper());
                _BE_SCALE.ES_PAQUE = SelectPaqueteria();

                _BE_SCALE.IP_BALZ = "";
                _BE_SCALE.CO_NEGO = cBase.CO_NEGO;// (cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES ? "IMP" : "EXP");
                _BE_SCALE.CO_TERM = ConfigurationManager.AppSettings["CO_TERM"].ToString();
                _BE_SCALE.CO_PARI = txtCodParihuela.Text.Trim().ToUpper();
                _BE_SCALE.CO_ENTI_LINE = "";
                _BE_SCALE.DE_ENTI_LINE = "";
                _BE_SCALE.TI_CLAS_EXPO = TipClaseExpo;

                if (cBase.GetNegocio() == cBase.TipNegocio.EXPORTACIONES)
                    _BE_SCALE.TI_CARG = (TipCarga != null && TipCarga.Length > 1 ? new frmEXPO_Generales().SelectTipCarga(TipCarga) : TipCarga);//DEBE SER UN DIGITO
                else
                    _BE_SCALE.TI_CARG = (TipCarga != null && TipCarga.Length > 1 ? new frmIMPO_TipEnvio().SelectTipCarga(TipCarga) : TipCarga);//DEBE SER UN DIGITO
                
                _BE_SCALE.TI_RANGO = TipRango;
                
                _BE_SCALE.BLOQUEO_IRM = RdbOU_SI.IsChecked ? "SI" : "NO";

                //INI - REQ Simplificacion de Transmisiones 4 - RASC
                _BE_SCALE.SIN_ETI_HOU = rboSEH_SI.IsChecked ? "SI" : "NO";
                //FIN - REQ Simplificacion de Transmisiones 4 - RASC

                SCALES_WCF.DbResult _Result;
                SCALES_WCF.SCALES_WCFClient _eject = new SCALES_WCF.SCALES_WCFClient();

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("Update",
                    new Dictionary<string, string> {
                        { "_BE_SCALE", JsonConvert.SerializeObject(_BE_SCALE) } 
                    }
                );
                _Result = _eject.Update(_BE_SCALE);
                ElasticInstance.LogEndTransaction();

                if (_Result.Value.Equals("1"))
                {
                    string[] _sResult = _Result.Message.Split('|');
                    string _CO_ENTI_LINE = _sResult[1].ToString();
                    cBase.MostrarMensaje("Se actualizo la información del grupo con exito", cBase.TipMensaje.Info);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                    return Convert.ToInt32(_Result.Value);
                }
                else
                {
                    //_MensajeError = _Result.Message;
                    cBase.MostrarMensaje(_Result.Message, cBase.TipMensaje.Error);
                    return Convert.ToInt32(_Result.Value);
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        private void rboSHCPeligrosa_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (IniControl == 0)
            {
                IniControl = IniControl + 1;
                return;
            }
            if (rboSHCPeligrosa.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.EXPORTACIONES)
            {
                Popup.frmEXPO_ClaseDGR frm = new Popup.frmEXPO_ClaseDGR();
                frm.TipClase = TipClaseExpo;
                frm.Edit = "SI";
                frm.ShowDialog();
                TipClaseExpo = frm.TipClase;
            }
            if (rboSHCPeligrosa.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                frm.TipCarga = TipCarga;
                frm.Edit = "SI";
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboSHCRefrigerada_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (IniControl == 0)
            {
                IniControl = IniControl + 1;
                return;
            }
            if (rboSHCRefrigerada.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                frm.TipCarga = TipCarga;
                frm.Edit = "SI";
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboSHCGeneral_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (IniControl == 0)
            {
                IniControl = IniControl + 1;
                return;
            }
            if (rboSHCGeneral.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                frm.TipCarga = TipCarga;
                frm.Edit = "SI";
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;

            }
            else if (rboSHCGeneral.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.EXPORTACIONES)
            {
                SCALES_WCF.SCALES_WCFClient _Ejecutar = new SCALES_WCF.SCALES_WCFClient();
                SCALES_WCF.BE_ESTIMADO _be = _Ejecutar.Get_Data_SHC(txtNU_GUIA_MADR.Text, txtNU_GUIA.Text);
                if (_be != null)
                {
                    if (_be.SHC != "")
                    {
                        Popup.frmEXPO_Generales frm = new Popup.frmEXPO_Generales();

                        if (TipCarga == ConfigurationManager.AppSettings["SHC"])
                        {
                            frm.TipCarga = TipCarga;
                            frm.Edit = "SI";
                        }

                        frm.ShowDialog();
                        TipCarga = frm.TipCarga;
                    }
                }
            }
        }

        private void rboSHCValorada_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (IniControl == 0)
            {
                IniControl = IniControl + 1;
                return;
            }
            if (rboSHCValorada.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                frm.TipCarga = TipCarga;
                frm.Edit = "SI";
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboSHCCongelada_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (IniControl == 0)
            {
                IniControl = IniControl + 1;
                return;
            }
            if (rboSHCCongelada.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                frm.TipCarga = TipCarga;
                frm.Edit = "SI";
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboAnimalVivo_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (IniControl == 0)
            {
                IniControl = IniControl + 1;
                return;
            }
            if (rboAnimalVivo.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                frm.TipCarga = TipCarga;
                frm.Edit = "SI";
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        private void rboTControlada_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (IniControl == 0)
            {
                IniControl = IniControl + 1;
                return;
            }
            if (rboTControlada.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
            {
                Popup.frmIMPO_TipEnvio frm = new Popup.frmIMPO_TipEnvio();
                frm.TipCarga = TipCarga;
                frm.Edit = "SI";
                frm.ShowDialog();
                TipCarga = frm.TipCarga;
                //DescTipCarga = frm.DesTipCarga;
            }
        }

        public string SelectPaqueteria()
        {
            if (rboPQ_SI.IsChecked)
                return "SI";
            if (rboPQ_NO.IsChecked)
                return "NO";

            return "NO";
        }
        public string SelectSHC()
        {
            if (rboSHCPeligrosa.IsChecked && rboSHCRefrigerada.IsChecked)
                return "DGR,REF";
            if (rboSHCPeligrosa.IsChecked && rboSHCCongelada.IsChecked)
                return "DGR,CON";
            if (rboSHCPeligrosa.IsChecked && rboTControlada.IsChecked)
                return "DGR,CRT";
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
            else if ((cBase.CO_NEGO == "IMP"))//Solicitud de Expo, no se valido con Impo 11/12/2018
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
                }
                else
                {
                    txtKG_RECI.ReadOnly = true;
                }
            }
        }

        private void rboSHCPharma_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (IniControl == 0)
            {
                IniControl = IniControl + 1;
                return;
            }
            if (rboSHCPharma.IsChecked && cBase.GetNegocio() == cBase.TipNegocio.EXPORTACIONES)
            {
                Popup.frmEXPO_RangoTemp frm = new Popup.frmEXPO_RangoTemp();
                frm.TipCarga = TipCarga;
                frm.TipRango = TipRango;
                if (TP_CARG == "PIL") {
                    frm.Edit = "SI";
                }
                //frm.Edit = "SI";
                frm.ShowDialog();
                TipRango = frm.TipRango;
                //TipCarga = "F";//frm.TipCarga;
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

        //INI - REQ Simplificacion de Transmisiones 4 - RASC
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
                    //rboSEH_SI.Focus();
                    btnEditSEH.Enabled = false;
                }
                else
                {
                    rboSEH_SI.Enabled = false;
                    rboSEH_NO.Enabled = false;
                }
            }
        }
               
        //FIN - REQ Simplificacion de Transmisiones 4 - RASC
    }
}
