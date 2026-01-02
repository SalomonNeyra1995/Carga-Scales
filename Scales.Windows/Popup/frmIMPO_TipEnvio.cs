using System;
using System.Windows.Forms;

namespace Scales.Windows.Popup
{
    //@01-02-208
    //ES SOLO USADO PARA EL CASO DE IMPO
    //REVISAR EL TIPO DE CARGA (TI_CARG), DEBERIA ENVIARSE EN DESCRIPCION. ESTO DEBE HACERSE AL MISMO TIEMPO CON EL CAMBIO EN EL PROCEDURE
    //PKG_GRUPO_HERMES.USP_INS_GRUPO_HERMES
    public partial class frmIMPO_TipEnvio : Telerik.WinControls.UI.RadForm
    {

        //Logica para permitir seleccionar Transito y Lithium
        int Transito = 0;

        public frmIMPO_TipEnvio()
        {
            InitializeComponent();
        }
        public String TipCarga;
        //public String DesTipCarga;//REVISAR SI ES UTIL
        public String Edit;
        private void frmIMPO_TipEnvio_Load(object sender, EventArgs e)
        {

            Transito = 0;

            //SE CUMPLE AL EDITAR
            if (TipCarga != null && TipCarga.Length > 0)
            {
                //DesTipCarga = TipCarga;
                //TipCarga = TipCarga.Substring(0, 1);// REVISAR, NO SIEMPRE ES EL PRIMER DIGITO
                if (TipCarga.Length == 1)
                {
                    SelectTipoEnvio(TipCarga);
                }
                else
                {
                    SelectTipCarga(TipCarga);
                } 
            }

            if (Edit == null)
            {
                Edit = "";
            }

        }

        /**
         * @MLUYO
         * @01-02-2018
         * @PACKAGE PKG_GRUPO_HERMES.USP_INS_GRUPO_HERMES
         * @REVISAR QUE EN DICHO PROCEDURE SE REGISTRE EL TIPO DE CARGA ENVIADO PARA LA TABLA HERMES. CONSIDERAR QUE SI ES IMPO SE INSERTA TAMBIEN EN LA SIGUIENTE TABLA
         * TLMIMPO.TDMANI_IMPO [TI_CARG CHAR(1)]; TM_HERMES_GRUPO [TI_CARG VARCHAR2(50)]
         * ***/
        private void SelectTipoEnvio(String tipo)
        {
           /* string[] valor = tipo.ToString().Split('|');
           
            foreach (var item in valor)
            {
                if (item == "T")
                {
                    rboTransito.Select();
                }

                if (item == "Z")
                {
                    rboLithium.Select();
                }
            }
            */



            switch (tipo)
            {
                case "C":
                    rboComat.Select();
                    break;
                case "D":
                    rboDiplomado.Select();
                    break;
                case "P":
                    rboPostal.Select();
                    break;
                case "H":
                    rboPostalDHL.Select();
                    break;
                case "G":
                    rboGeneral.Select();
                    break;
                case "T":
                    rboTransito.Select();
                    break;
                case "4":
                    rboFarmaceutico.Select();
                    break;
                case "5":
                    rboDispositivos.Select();
                    break;
                case "6":
                    rboSanitarios.Select();
                    break;
                case "8":
                    rboCourierFarma.Select();
                    break;
                case "9":
                    rboCourierFarmaDHL.Select();
                    break;
                case "1":
                    rboTransitoFarma.Select();
                    break;

                case "2":
                    rbTransPerecedero.Select();
                    break;

                case "Z":
                    rboLithium.Select();
                    break;
                case "Ñ":
                    rboLithium.Select();
                    rboTransito.Select();
                    break;

                default:
                    break;
            }

        }

        public String SelectTipCarga(String tipo)
        {
 
            switch (tipo)
            {
                case "COMMAT":
                    return "C";
                case "DIPLOMA":
                    return "D";
                case "POSTAL":
                    return "P";
                case "PO_DHL":
                    return "H";
                case "GENERAL":
                    return "G";
                case "TRANSI":
                    return "T";
                case "FARMAC":
                    return "4";
                case "DISPOS":
                    return "5";
                case "SANITA":
                    return "6";
                case "PHARMA":
                    return "F";
                case "COURIER_FARMA":
                    return "8";
                case "COURIER_FARMA_DHL":
                    return "9";
                case "TRANSITO_FARMA":
                    return "1";
                case "TRANSITO_LITHIUM":
                    return "Ñ";
                case "LITHIUM":
                    return "Z";
                default:
                    return "G";
            }
        }

        private void rboComat_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "C";
            //DesTipCarga = rboComat.Text.ToUpper();
            this.Close();
        }

        private void rboDiplomado_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "D";
            //DesTipCarga = rboDiplomado.Text.ToUpper();
            this.Close();
        }

        private void rboPostal_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "P";
            //DesTipCarga = rboPostal.Text.ToUpper();
            this.Close();
        }

        private void rboPostalDHL_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "H";
            //DesTipCarga = rboPostalDHL.Text.ToUpper();
            this.Close();
        }

        private void rboGeneral_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "G";
            //DesTipCarga = rboGeneral.Text.ToUpper();
            this.Close();
        }


     
      

        private void rboFarmaceutico_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "4";
            //DesTipCarga = rboFarmaceutico.Text.ToUpper();
            this.Close();
        }

        private void rboDispositivos_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "5";
            //DesTipCarga = rboDispositivos.Text.ToUpper();
            this.Close();
        }

        private void rboSanitarios_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "6";
            //DesTipCarga = rboSanitarios.Text.ToUpper();
            this.Close();
        }

        private void rboCourierFarma_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "8";
            //DesTipCarga = rboSanitarios.Text.ToUpper();
            this.Close();
        }

        private void rboTransitoFarma_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "1";

            this.Close();
        }

        private void rboCourierFarmaDHL_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "9";
            //DesTipCarga = rboSanitarios.Text.ToUpper();
            this.Close();
        }


        private void rboTransito_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";                
                return;
            }

            TipCarga = "T";
  
                Transito = 1;                
                btnAceptarTransito.Visible = true;
           
            //    this.Close();
           
        }


        private void rboLithium_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            if (TipCarga=="" || TipCarga==null || TipCarga == "G")
            {
                TipCarga = "Z";   
            }
            else
            {
                TipCarga = "Ñ"; //TipCarga + "|" + "Z";
            }
            this.Close();
        }

        private void btnAceptarTransito_Click(object sender, EventArgs e)
        {          
            if (rboTransito.ToggleState.ToString() == "On" )
            {
                this.Close();
            }
             
        }

        int  Validacion()
        {
            int valor = 0;
            if (Transito==1)
            {
                btnAceptarTransito.Visible = false;
                cBase.MostrarMensaje("Solo esta Permitido para Lithium y Transito. El ultimo Tipo Carga seleccionado se tomara en Cuenta.", cBase.TipMensaje.Error); 
                valor = 0;
            }

            return valor;
        }

        private void rbTransPerecedero_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Validacion() == 1)
            {
                return;
            }

            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "2";

            this.Close();
        }
    }
}
