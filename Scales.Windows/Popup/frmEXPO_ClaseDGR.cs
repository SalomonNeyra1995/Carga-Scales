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
    public partial class frmEXPO_ClaseDGR : Telerik.WinControls.UI.RadForm
    {
        public frmEXPO_ClaseDGR()
        {
            InitializeComponent();
        }
        public String TipClase;
        public String Edit;
        private void rboClase_1_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipClase = rboClase_1.Text;
            this.Close();
        }

        private void rboClase_02_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipClase = rboClase_02.Text;
            this.Close();
        }

        private void rboClase_03_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipClase = rboClase_03.Text;
            this.Close();
        }

        private void rboClase_04_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipClase = rboClase_04.Text;
            this.Close();
        }

        private void rboClase_05_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipClase = rboClase_05.Text;
            this.Close();
        }

        private void rboClase_6_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipClase = rboClase_6.Text;
            this.Close();
        }

        private void rboClase_7_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipClase = rboClase_7.Text;
            this.Close();
        }

        private void rboClase_8_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipClase = rboClase_8.Text;
            this.Close();
        }

        private void rboClase_9_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            if (Edit.Length > 0)
            {
                Edit = "";
                return;
            }
            TipClase = rboClase_9.Text;
            this.Close();
        }

    

        private void frmEXPO_ClaseDGR_Load(object sender, EventArgs e)
        {
            if (TipClase != null && TipClase.Length > 0)
            {
                SelectTipoClase();
            }
            if (Edit == null)
            {
                Edit = "";
            }
        }
        private void SelectTipoClase()
        {
            if (TipClase == "Clase 1")
                rboClase_1.Select();
            if (TipClase == "Clase 2")
                rboClase_02.Select();
            if (TipClase == "Clase 3")
                rboClase_03.Select();
            if (TipClase == "Clase 4")
                rboClase_04.Select();
            if (TipClase == "Clase 5")
                rboClase_05.Select();
            if (TipClase == "Clase 6")
                rboClase_6.Select();
            if (TipClase == "Clase 7")
                rboClase_7.Select();
            if (TipClase == "Clase 8")
                rboClase_8.Select();
            if (TipClase == "Clase 9")
                rboClase_9.Select();
            
        }
    }
}
