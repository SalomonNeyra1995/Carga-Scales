using System;

namespace Scales.Windows.Popup
{
    //@01-02-208
    //ES SOLO USADO PARA EL CASO DE EXPO
    //REVISAR EL TIPO DE CARGA (TI_CARG), DEBERIA ENVIARSE EN DESCRIPCION. ESTO DEBE HACERSE AL MISMO TIEMPO CON EL CAMBIO EN EL PROCEDURE
    //PKG_GRUPO_HERMES.USP_INS_GRUPO_HERMES
    public partial class frmEXPO_Generales : Telerik.WinControls.UI.RadForm
    {
        public frmEXPO_Generales()
        {
            InitializeComponent();
        }
        public String TipCarga;
        
        public String Edit;

        private void frmEXPO_Generales_Load(object sender, EventArgs e)
        {
            if (Edit == null)
            {
                Edit = "";
            }
            if (TipCarga != null && TipCarga.Length > 0)
            {
                SelectTipoEnvio(TipCarga);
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
            switch (tipo)
            {
                case "OPS":
                    rboORT.Select();
                    break;
                default:
                    break;
            }

        }

        public String SelectTipCarga(String tipo)
        {
            switch (tipo)
            {
                case "OPS":
                    return "10";
                default:
                    return "G";
            }
        }

        private void rboORT_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipCarga = "10";
            this.Close();
        }

     
    }
}
