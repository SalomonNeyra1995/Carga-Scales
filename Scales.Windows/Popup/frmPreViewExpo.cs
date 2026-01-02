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
    public partial class frmPreViewExpo : Telerik.WinControls.UI.RadForm
    {
        public frmPreViewExpo()
        {
            InitializeComponent();
        }

        public string NU_GROUP;
        public string NU_GUIA_MADR;
        public string NU_GUIA;
        public string DI_DEST;
        public string NU_MANI;
        public string NU_BULT;
        public string KG_RECI;
        public string DE_CONS;
        public string TP_CARG;
        public string ST_CARG;
        public string TP_PARI;
        public string CO_ENTI_LINE;
        public string CO_PARI;
        public string TI_CARG;



        private void frmPreViewExpo_Load(object sender, EventArgs e)
        {
            lblConsignatario.Text =DE_CONS;
            lblGrupo.Text = NU_GROUP;
            lblGuiaMaster.Text = NU_GUIA_MADR.Substring(NU_GUIA_MADR.Length - 8, 8);
            lblGuiaHouse.Text = NU_GUIA.Substring(NU_GUIA_MADR.Length - 8, 8);
            lblSHC.Text = TP_CARG;
            lblEstaCArga.Text = ST_CARG;
            lblBultos.Text =NU_BULT;
            lblKilos.Text = KG_RECI;
            lblTipAlma.Text = TI_CARG;
            lblFooter.Text = "FECHA: " + System.DateTime.Now.ToString("dd/MM/yyyy") + " " + System.DateTime.Now.ToString("HH:mm") + " - MANIF: " + NU_MANI; ;

            lblLineaAerea.Text = CO_ENTI_LINE;
            lblParihuela.Text = CO_PARI;
        }

    }
}
