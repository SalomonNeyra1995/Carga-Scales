using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;

namespace Scales.Windows
{
    public partial class RadForm1 : Telerik.WinControls.UI.RadForm
    {
        public RadForm1()
        {
            InitializeComponent();
        }


        private void rboSHCPeligrosa_ToggleStateChanging(object sender, Telerik.WinControls.UI.StateChangingEventArgs args)
        {
            if ((rboSHCPeligrosa.IsChecked && rboSHCRefrigerada.IsChecked) || (rboSHCPeligrosa.IsChecked && rboSHCCongelada.IsChecked))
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

    }
}
