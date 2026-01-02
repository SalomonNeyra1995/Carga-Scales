using Scales.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;
using TE = Telerik.WinControls.UI;

namespace Scales.Windows.Windows
{
    public partial class frmReImpresion : Telerik.WinControls.UI.RadForm
    {
        public frmReImpresion()
        {
            InitializeComponent();
        }



        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Cursor.Show();
            String NU_GUIA_INI, NU_GUIA_FIN;
            NU_GUIA_INI = txtGuiaIni.Text.Trim().ToUpper();
            NU_GUIA_FIN = txtGuiaFin.Text.Trim().ToUpper();

            String Mensaje = "";
            if (NU_GUIA_INI.Length == 0)
                Mensaje = "- Ingrese el Nro de Guia Incial.\n";
            if (NU_GUIA_FIN.Length == 0)
                Mensaje = Mensaje + "- Ingrese el Nro de Guia Final.";

            if (Mensaje.Length > 0)
            {
                cBase.MostrarMensaje(Mensaje, cBase.TipMensaje.Error);
                return;
            }
            Buscar();

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void txtGuiaFin_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtGuiaIni_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtGuiaFin.Text = txtGuiaIni.Text;
                txtGuiaFin.Focus();
            }
        }

        private void txtGuiaFin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnBuscar_Click(null, null);
            }
        }
        public void Buscar()
        {
            SCALES_WCF.BE_SCALE _Filtros = new SCALES_WCF.BE_SCALE();
            SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();
            String CO_NEGO = cBase.CO_NEGO;

            /*##### WCF #####*/
            ElasticInstance.LogStartTransaction("Get_Scales_ALL",
                new Dictionary<string, string> {
                    { "cBase.CO_EMPR", cBase.CO_EMPR } , { "CO_NEGO", CO_NEGO } , { "NU_GUIA", "NU_GUIA<-ENDURO" } ,
                    { "txtGuiaIni.Text.Trim().ToUpper()", txtGuiaIni.Text.Trim().ToUpper() } ,
                    { "txtGuiaFin.Text.Trim().ToUpper()", txtGuiaFin.Text.Trim().ToUpper() }
                }
            );
            var _Lista = _Eject.Get_Scales_ALL(cBase.CO_EMPR, CO_NEGO, "NU_GUIA", txtGuiaIni.Text.Trim().ToUpper(), txtGuiaFin.Text.Trim().ToUpper());
            ElasticInstance.LogEndTransaction();

            if (_Lista.Length == 0)
            {
                cBase.MostrarMensaje("No se encontro registros", cBase.TipMensaje.Exclamation);
                return;
            }

            rgvDatos.DataSource = _Lista;



        }
        private bool ValidarCantidadImpresos(out int cantImpresiones, out string motivoImpresion, out int cantCopias)
        {
            cantImpresiones = 0;
            motivoImpresion = "";
            cantCopias = 1;
            string NU_GROUP = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[0].Value);
            string NU_MANI = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[1].Value);
            string NU_GUIA_MADR = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[2].Value);
            string NU_GUIA = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[3].Value);
            String CO_NEGO = cBase.CO_NEGO;

            var _Eject = new SCALES_WCF.SCALES_WCFClient();
            SCALES_WCF.DbResult _Result = new SCALES_WCF.DbResult();

            /*##### WCF #####*/
            ElasticInstance.LogStartTransaction("Get_Historial_Impresion",
                new Dictionary<string, string> {
                    { "cBase.CO_EMPR", cBase.CO_EMPR } , { "CO_NEGO", CO_NEGO } , { "NU_GROUP", NU_GROUP } ,
                    { "NU_GUIA_MADR", NU_GUIA_MADR } , { "NU_GUIA", NU_GUIA } , { "NU_MANI", NU_MANI }
                }
            );
            var _Lista = _Eject.Get_Historial_Impresion(cBase.CO_EMPR, CO_NEGO, NU_GROUP, NU_GUIA_MADR, NU_GUIA, NU_MANI, out _Result);
            ElasticInstance.LogEndTransaction();

            if (_Result.Value == "-1")
            {
                cBase.MostrarMensaje("Error al obtener historial :" + _Result.Message, cBase.TipMensaje.Exclamation);
                return false;
            }
            var usuarioValido = false;
            cantImpresiones = _Lista.Length;
            var cantMaxImpr = int.Parse(ConfigurationManager.AppSettings["NumFreeImpre"].ToString());

            if (_Lista.Length == 0) cantCopias = 2;
            if (_Lista.Length >= cantMaxImpr)
            {
                var frmValImpr = new Popup.frmValidaImpresion();
                frmValImpr.CantImpresiones = _Lista.Length;
                frmValImpr.ShowDialog();
                usuarioValido = frmValImpr.Acceso;
                motivoImpresion = frmValImpr.MotivoImpresion;
                cantCopias = frmValImpr.CantCopias;
                if (!frmValImpr.Acceso)
                    RadMessageBox.Show(this, "validacion no correcta", "MENSAJE DE ALERTA", MessageBoxButtons.OK, RadMessageIcon.Error);
            }
            else { usuarioValido = true; }
            return usuarioValido;
        }
        private void rgvDatos_DoubleClick(object sender, EventArgs e)
        {
            Telerik.WinControls.RadMessageBox.SetThemeName(cBase.ThemeAlert);

            String Estado = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[6].Value);
            if (Estado.Trim().ToUpper() == "ANU")
            {
                Telerik.WinControls.RadMessageBox.Show(this, "No se puede Re-Imprimir el nro de Grupo porque esta Anulado", "MENSAJE DE ALERTA", MessageBoxButtons.OK, RadMessageIcon.Error);
                return;
            }

            //var re=Telerik.WinControls.RadMessageBox.Show(this,"Esta Seguro que desea Imprimir este Registro", "MENSAJE DE ALERTA", MessageBoxButtons.YesNo,RadMessageIcon.Exclamation);
            if (Telerik.WinControls.RadMessageBox.Show(this, "Esta Seguro que desea Imprimir este Registro", "MENSAJE DE ALERTA", MessageBoxButtons.YesNo, RadMessageIcon.Exclamation) == System.Windows.Forms.DialogResult.Yes)
            {
                string _NU_GRUPO = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[0].Value);

                var cantImpresiones = 0;
                var motivoImpresion = "";
                var cantCopias = 1;
                if (cBase.CO_NEGO == "IMP")
                {
                    if (!ValidarCantidadImpresos(out cantImpresiones, out motivoImpresion, out cantCopias)) return;
                    else cantImpresiones++;//suma la impresion actual
                }
                SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("Get_Scales_ID",
                    new Dictionary<string, string> {
                        { "cBase.CO_EMPR", cBase.CO_EMPR } , { "_NU_GRUPO", _NU_GRUPO } , { "cBase.CO_NEGO", cBase.CO_NEGO }
                    }
                );
                var _Result = _Eject.Get_Scales_ID(cBase.CO_EMPR, _NU_GRUPO, cBase.CO_NEGO);
                ElasticInstance.LogEndTransaction();

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("Get_fecha_Impr",
                    new Dictionary<string, string> {
                        { "cBase.CO_EMPR", cBase.CO_EMPR } , { "_NU_GRUPO", _NU_GRUPO } , { "cBase.CO_NEGO", cBase.CO_NEGO } ,
                        { "_Result.NU_MANI", _Result.NU_MANI } , { "_Result.NU_GUIA_MADR", _Result.NU_GUIA_MADR } , { "_Result.NU_GUIA", _Result.NU_GUIA } ,
                    }
                );
                SCALES_WCF.DbResult result_fe = _Eject.Get_fecha_Impr(cBase.CO_EMPR, _NU_GRUPO, cBase.CO_NEGO, _Result.NU_MANI, _Result.NU_GUIA_MADR, _Result.NU_GUIA);
                ElasticInstance.LogEndTransaction();

                string fe_creacion = string.Empty;
                string title = _Result.DE_CONS;
                //if (cBase.CO_NEGO == "IMP")
                //{
                if (result_fe.Value == "-1")
                {
                    Telerik.WinControls.RadMessageBox.Show(this, result_fe.Message, "MENSAJE DE ALERTA", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }
                else
                {
                    fe_creacion = result_fe.Message;
                }
                //}
                //else
                //{
                if (cBase.CO_NEGO == "EXP")
                {
                    //Si es expo y no es transito, traer el nombre del exportador
                    if (_Result.DE_CONS != null && !_Result.DE_CONS.Equals("TRANSITO"))
                    {
                        try
                        {
                            /*##### WCF #####*/
                            ElasticInstance.LogStartTransaction("Get_Data_Expo",
                                new Dictionary<string, string> {
                                    { "_Result.CO_EMPR", _Result.CO_EMPR } , { "_Result.CO_NEGO", _Result.CO_NEGO } ,
                                    { "_Result.NU_GUIA_MADR", _Result.NU_GUIA_MADR } , { "_Result.NU_GUIA", _Result.NU_GUIA } 
                                }
                            );
                            SCALES_WCF.BE_EXPO exp = _Eject.Get_Data_Expo(_Result.CO_EMPR, _Result.CO_NEGO, _Result.NU_GUIA_MADR, _Result.NU_GUIA);
                            ElasticInstance.LogEndTransaction();

                            title = exp.NO_EXPO;
                        }
                        catch (Exception ex)
                        {
                            ElasticInstance.LogException(ex);
                        }
                    }
                }
                //}

                if (cBase.CO_NEGO == "IMP")
                {
                    if (_Result.TP_CARG == "DGR,REF")
                        _Result.TP_CARG = "RDGR";
                    if (_Result.TP_CARG == "DGR,CON")
                        _Result.TP_CARG = "CDGR";
                    if (_Result.TP_CARG == "DGR,CRT")
                        _Result.TP_CARG = "ADGR";
                }

                cBase.Imprimir(_Result.NU_GROUP, _Result.NU_GUIA_MADR, _Result.NU_GUIA, _Result.DI_DEST, _Result.NU_MANI,
                                _Result.NU_BULT.ToString(), _Result.KG_RECI.ToString(), title, _Result.TP_CARG, _Result.ST_CARG, 
                                _Result.TP_PARI, _Result.CO_ENTI_LINE, _Result.TP_PARI, cantCopias, _Result.TP_CARG, fe_creacion,
                                cantImpresiones, motivoImpresion,_Result.TI_RANGO);
            }
        }

        private void rgvDatos_Click(object sender, EventArgs e)
        {

        }

        private void txtGuiaIni_TextChanging(object sender, TextChangingEventArgs e)
        {
            if (txtGuiaIni.Text.Trim().Length > 0)
            {
                txtGuiaFin.Text = txtGuiaIni.Text;
                //txtGuiaFin.Focus();
            }
        }
        private void txtGuiaIni_TextChanged(object sender, EventArgs e)
        {

        }

        private void preVisualizarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string _NU_GRUPO = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[0].Value);

            if (_NU_GRUPO.Length > 4)
            {

                SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("Get_Scales_ID",
                    new Dictionary<string, string> {
                        { "cBase.CO_EMPR", cBase.CO_EMPR } , { "_NU_GRUPO", _NU_GRUPO } , { "cBase.CO_NEGO", cBase.CO_NEGO }
                    }
                );
                var _Result = _Eject.Get_Scales_ID(cBase.CO_EMPR, _NU_GRUPO, cBase.CO_NEGO);
                ElasticInstance.LogEndTransaction();

                if (cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES)
                {
                    Popup.frmPreView frm = new Popup.frmPreView();
                    frm.NU_GROUP = _Result.NU_GROUP;
                    frm.NU_GUIA_MADR = _Result.NU_GUIA_MADR;
                    frm.NU_GUIA = _Result.NU_GUIA;
                    frm.DI_DEST = _Result.DI_DEST;
                    frm.NU_MANI = _Result.NU_MANI;
                    frm.NU_BULT = _Result.NU_BULT.ToString();
                    frm.KG_RECI = _Result.KG_RECI.ToString();
                    frm.DE_CONS = _Result.DE_CONS;
                    frm.TP_CARG = _Result.TP_CARG;
                    frm.ST_CARG = _Result.ST_CARG;
                    frm.TP_PARI = _Result.TP_PARI;
                    frm.CO_ENTI_LINE = _Result.CO_ENTI_LINE;
                    frm.CO_PARI = _Result.CO_PARI;
                    frm.TI_CARG = _Result.TI_CARG;
                    frm.ShowDialog();
                }
                else
                {
                    Popup.frmPreViewExpo frm = new Popup.frmPreViewExpo();
                    frm.NU_GROUP = _Result.NU_GROUP;
                    frm.NU_GUIA_MADR = _Result.NU_GUIA_MADR;
                    frm.NU_GUIA = _Result.NU_GUIA;
                    frm.DI_DEST = _Result.DI_DEST;
                    frm.NU_MANI = _Result.NU_MANI;
                    frm.NU_BULT = _Result.NU_BULT.ToString();
                    frm.KG_RECI = _Result.KG_RECI.ToString();
                    frm.DE_CONS = _Result.DE_CONS;
                    frm.TP_CARG = _Result.TP_CARG;
                    frm.ST_CARG = _Result.ST_CARG;
                    frm.TP_PARI = _Result.TP_PARI;
                    frm.CO_ENTI_LINE = _Result.CO_ENTI_LINE;
                    frm.CO_PARI = _Result.CO_PARI;
                    frm.TI_CARG = _Result.TI_CARG;
                    frm.ShowDialog();
                }
            }
        }

        private void imprimirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String Estado = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[6].Value);
            if (Estado.Trim().ToUpper() == "ANU")
            {
                Telerik.WinControls.RadMessageBox.Show(this, "No se puede Re-Imprimir el nro de Grupo porque esta Anulado", "MENSAJE DE ALERTA", MessageBoxButtons.OK, RadMessageIcon.Error);
                return;
            }

            string _NU_GRUPO = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[0].Value);
            if (_NU_GRUPO.Length > 4)
            {

                SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("Get_Scales_ID",
                    new Dictionary<string, string> {
                        { "cBase.CO_EMPR", cBase.CO_EMPR } , { "_NU_GRUPO", _NU_GRUPO } , { "cBase.CO_NEGO", cBase.CO_NEGO }
                    }
                );
                var _Result = _Eject.Get_Scales_ID(cBase.CO_EMPR, _NU_GRUPO, cBase.CO_NEGO);
                ElasticInstance.LogEndTransaction();

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("Get_fecha_Impr",
                    new Dictionary<string, string> {
                        { "cBase.CO_EMPR", cBase.CO_EMPR } , { "_NU_GRUPO", _NU_GRUPO } , { "cBase.CO_NEGO", cBase.CO_NEGO } ,
                        { "_Result.NU_MANI", _Result.NU_MANI } , { "_Result.NU_GUIA_MADR", _Result.NU_GUIA_MADR } , { "_Result.NU_GUIA", _Result.NU_GUIA }
                    }
                );
                SCALES_WCF.DbResult result_fe = _Eject.Get_fecha_Impr(cBase.CO_EMPR, _NU_GRUPO, cBase.CO_NEGO, _Result.NU_MANI, _Result.NU_GUIA_MADR, _Result.NU_GUIA);
                ElasticInstance.LogEndTransaction();

                string fe_creacion = string.Empty;
                string title = _Result.DE_CONS;
                //if (cBase.CO_NEGO == "IMP")
                //{
                if (result_fe.Value == "-1")
                {
                    Telerik.WinControls.RadMessageBox.Show(this, result_fe.Message, "MENSAJE DE ALERTA", MessageBoxButtons.OK, RadMessageIcon.Error);
                    return;
                }
                else
                {
                    fe_creacion = result_fe.Message;
                }
                //}
                //else
                //{
                if (cBase.CO_NEGO == "EXP")
                {
                    //Si es expo y no es transito, traer el nombre del exportador
                    if (_Result.DE_CONS != null && !_Result.DE_CONS.Equals("TRANSITO"))
                    {
                        try
                        {
                            /*##### WCF #####*/
                            ElasticInstance.LogStartTransaction("Get_Data_Expo",
                                new Dictionary<string, string> {
                                    { "_Result.CO_EMPR", _Result.CO_EMPR } , { "_Result.CO_NEGO", _Result.CO_NEGO } ,
                                    { "_Result.NU_GUIA_MADR", _Result.NU_GUIA_MADR } , { "_Result.NU_GUIA", _Result.NU_GUIA }
                                }
                            );
                            SCALES_WCF.BE_EXPO exp = _Eject.Get_Data_Expo(_Result.CO_EMPR, _Result.CO_NEGO, _Result.NU_GUIA_MADR, _Result.NU_GUIA);
                            ElasticInstance.LogEndTransaction();

                            title = exp.NO_EXPO;
                        }
                        catch (Exception ex)
                        {
                            ElasticInstance.LogException(ex);
                        }
                    }
                }
                //fe_creacion = string.Empty;
                //}

                if (cBase.CO_NEGO == "IMP")
                {
                    if (_Result.TP_CARG == "DGR,REF")
                        _Result.TP_CARG = "RDGR";
                    if (_Result.TP_CARG == "DGR,CON")
                        _Result.TP_CARG = "CDGR";
                    if (_Result.TP_CARG == "DGR,CRT")
                        _Result.TP_CARG = "ADGR";
                }

                cBase.Imprimir(_Result.NU_GROUP, _Result.NU_GUIA_MADR, _Result.NU_GUIA, _Result.DI_DEST, _Result.NU_MANI,
                                _Result.NU_BULT.ToString(), _Result.KG_RECI.ToString(), title,
                                _Result.TP_CARG, _Result.ST_CARG, _Result.TP_PARI, (_Result.CO_ENTI_LINE == null ? _Result.DE_OBSE_0001 : _Result.CO_ENTI_LINE), _Result.CO_PARI, 1, _Result.TI_CARG, fe_creacion,0,"", _Result.TI_RANGO);
            }
        }

        private void rgvDatos_RowFormatting(object sender, Telerik.WinControls.UI.RowFormattingEventArgs e)
        {
            object Estado = e.RowElement.RowInfo.Cells[6].Value;

            if (Estado.ToString().Trim().ToUpper() == "ANU")
            {

                e.RowElement.BackColor = Color.Beige;
                e.RowElement.ForeColor = Color.Blue;
                e.RowElement.DrawFill = true;
            }
            else
            {
                e.RowElement.ResetValue(TE.LightVisualElement.FontProperty, ValueResetFlags.Local);
                e.RowElement.ResetValue(TE.LightVisualElement.BackColorProperty, ValueResetFlags.Local);
                e.RowElement.ResetValue(TE.LightVisualElement.ForeColorProperty, ValueResetFlags.Local);
                e.RowElement.ResetValue(TE.LightVisualElement.DrawFillProperty, ValueResetFlags.Local);
            }
        }

    }
}
