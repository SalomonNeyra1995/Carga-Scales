using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;

namespace Scales.Windows.Popup
{
    public partial class frmEXPO_RangoTemp : Telerik.WinControls.UI.RadForm
    {
        public frmEXPO_RangoTemp()
        {
            InitializeComponent();
        }

        public String TipRango;
        public String Edit;
        public String TipCarga;

        private void rboClase_1_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            //TipRango = rboClase_1.Text; 
            TipRango = "PHA S/C";
            this.Close();
        }

        private void rboClase_02_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            //TipRango = rboClase_02.Text;
            TipRango = "PHA 15 A 25";
            this.Close();
        }

        private void rboClase_03_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            //TipRango = rboClase_03.Text;
            TipRango = "PHA 02 A 08";
            this.Close();
        }

        private void rboClase_04_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            //TipRango = rboClase_04.Text;
            TipRango = "PHA -10 A -20";
            this.Close();
        }    

        private void frmEXPO_ClaseDGR_Load(object sender, EventArgs e)
        {
            if (Edit == null)
            {
                Edit = "";
            }
            if (TipRango != null && TipRango.Length > 0)
            {
                SelectTipoClase();
            }
        }
        private void SelectTipoClase()
        {
            if (TipRango == "PHA S/C")
                rboClase_1.Select();
            if (TipRango == "PHA 15 A 25")
                rboClase_02.Select();
            if (TipRango == "PHA 02 A 08")
                rboClase_03.Select();
            if (TipRango == "PHA -10 A -20")
                rboClase_04.Select();
        }
    }
}
