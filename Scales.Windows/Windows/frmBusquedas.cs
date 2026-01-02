using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Telerik.WinControls;
using System.Configuration;
using TE = Telerik.WinControls.UI;
using Scales.Helper;
using System.Collections.Generic;

namespace Scales.Windows.Windows
{
    public partial class frmBusquedas : Telerik.WinControls.UI.RadForm
    {
        public frmBusquedas()
        {
            InitializeComponent();

        }
        
        private TE.RadContextMenu contextMenu;

        private void frmBusquedas_Load(object sender, EventArgs e)
        {
            EsVisibleFechas(false);
            txtRangIni.MaxLength = 14;
            txtRangFin.MaxLength = 14;
            txtRangIni.Focus();

            
            contextMenu = new TE.RadContextMenu();
            TE.RadMenuItem menuItem1 = new TE.RadMenuItem("Vista Previa");
            menuItem1.Click += new EventHandler(vistaPreviaToolStripMenuItem_Click);
            TE.RadMenuItem menuItem2 = new TE.RadMenuItem("Imprimir");
            menuItem2.Click += new EventHandler(imprimirToolStripMenuItem_Click);
            TE.RadMenuItem menuItem3 = new TE.RadMenuItem("Editar Etiqueta");
            menuItem3.Click += new EventHandler(editarEtiquetasToolStripMenuItem_Click);
            TE.RadMenuItem menuItem4 = new TE.RadMenuItem("Ver Historial");
            menuItem4.Click += new EventHandler(historialImpresionToolStripMenuItem_Click);
            contextMenu.Items.Add(menuItem1);
            contextMenu.Items.Add(menuItem2);
            contextMenu.Items.Add(menuItem3);
            contextMenu.Items.Add(menuItem4);

            if (cBase.CO_NEGO.Equals("IMP"))
            {
                rgvDatos.Columns[14].IsVisible = false;
            }
        }

        public String Filtros;
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Cursor.Show();

            String TI_FILTRO = "";
            String RANG_INI = "";
            String RANG_FIN = "";

            if (rboGrupo.IsChecked)
            {

                TI_FILTRO = "NU_GROUP";
                RANG_INI = txtRangIni.Text.Trim().ToUpper();
                RANG_FIN = txtRangFin.Text.Trim().ToUpper();
                Filtros = "por Nro Grupos de: " + RANG_INI + " a " + RANG_FIN;
            }
            if (rboMaster.IsChecked)
            {
                TI_FILTRO = "NU_GUIA_MADR";
                RANG_INI = txtRangIni.Text.Trim().ToUpper();
                RANG_FIN = txtRangFin.Text.Trim().ToUpper();
                Filtros = "por Nro Guia Master de: " + RANG_INI + " a " + RANG_FIN;
            }
            if (rboHouse.IsChecked)
            {
                TI_FILTRO = "NU_GUIA";
                RANG_INI = txtRangIni.Text.Trim().ToUpper();
                RANG_FIN = txtRangFin.Text.Trim().ToUpper();
                Filtros = "por Nro Guia House de: " + RANG_INI + " a " + RANG_FIN;
            }
            if (rboManifiesto.IsChecked)
            {
                TI_FILTRO = "NU_MANI";
                RANG_INI = txtRangIni.Text.Trim().ToUpper();
                RANG_FIN = txtRangFin.Text.Trim().ToUpper();
                Filtros = "por Nro Manifiesto de: " + RANG_INI + " a " + RANG_FIN;
            }
            if (rboFeCreacion.IsChecked)
            {
                TI_FILTRO = "FE_CREA";
                RANG_INI = rdtFechaIni.Value.ToString("yyyyMMdd");
                RANG_FIN = rdtFechaFin.Value.ToString("yyyyMMdd");
                Filtros = "por Fecha de Creación de: " + rdtFechaIni.Value.ToString("dd/MM/yyyy") + " a " + rdtFechaFin.Value.ToString("dd/MM/yyyy");
            }

            Buscar(TI_FILTRO, RANG_INI, RANG_FIN);
            Cursor.Current = Cursors.Default;
            Cursor.Show();

        }
        public void EsVisibleFechas(bool EsVisible)
        {
            if (EsVisible == true)
            {
                rdtFechaIni.Visible = true;
                rdtFechaFin.Visible = true;

                rdtFechaIni.Value = DateTime.Now;
                rdtFechaFin.Value = DateTime.Now;
                txtRangIni.Visible = false;
                txtRangFin.Visible = false;
                rdtFechaIni.Focus();
            }
            else
            {
                rdtFechaIni.Visible = false;
                rdtFechaFin.Visible = false;

                txtRangIni.Visible = true;
                txtRangFin.Visible = true;
                txtRangIni.Text = "";
                txtRangFin.Text = "";
                txtRangIni.Focus();
            }
        }
        private object Report;
        public void Buscar(String TI_FILTRO, String RANG_INI, String RANG_FIN)
        {



            String Mensaje = "";

            if (RANG_INI.Length == 0)
                Mensaje = "- Ingrese el Rango Inicial.\n";
            if (RANG_FIN.Length == 0)
                Mensaje = Mensaje + "- Ingrese el Rango Final.";

            if (Mensaje.Length > 0)
            {
                cBase.MostrarMensaje(Mensaje, cBase.TipMensaje.Error);
                return;
            }


            SCALES_WCF.BE_SCALE _Filtros = new SCALES_WCF.BE_SCALE();
            SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();
            SCALES_WCF.DbResult _Result = new SCALES_WCF.DbResult();
            String CO_NEGO = cBase.CO_NEGO;// (cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES ? "IMP" : "EXP");

            //var _Lista = _Eject.Get_Scales_ALL(cBase.CO_EMPR,CO_NEGO, TI_FILTRO, RANG_INI, RANG_FIN);

            /*##### WCF #####*/
            ElasticInstance.LogStartTransaction("Get_Scales_ALL_2",
                new Dictionary<string, string> {
                    { "cBase.CO_EMPR", cBase.CO_EMPR } , { "CO_NEGO", CO_NEGO } , { "TI_FILTRO", TI_FILTRO } ,
                    { "RANG_INI", RANG_INI } , { "RANG_FIN", RANG_FIN }
                }
            );
            var _Lista = _Eject.Get_Scales_ALL_2(cBase.CO_EMPR, CO_NEGO, TI_FILTRO, RANG_INI, RANG_FIN, out _Result);
            ElasticInstance.LogEndTransaction();

            if (_Result.Value == "-1")
            {
                cBase.MostrarMensaje(_Result.Message, cBase.TipMensaje.Exclamation);
                return;
            }

            if (_Lista.Length == 0)
            {
                cBase.MostrarMensaje("No se encontró registros", cBase.TipMensaje.Exclamation);
                return;
            }
            rgvDatos.DataSource = _Lista;
            Report = _Lista;
        }
        public void SelectRbo()
        {
            if (rboGrupo.IsChecked)
            {
                EsVisibleFechas(false);
                txtRangIni.MaxLength = 14;
                txtRangFin.MaxLength = 14;
            }
            if (rboMaster.IsChecked)
            {
                EsVisibleFechas(false);
                txtRangIni.MaxLength = 12;
                txtRangFin.MaxLength = 12;
            }
            if (rboHouse.IsChecked)
            {
                EsVisibleFechas(false);
                txtRangIni.MaxLength = 18;
                txtRangFin.MaxLength = 18;
            }
            if (rboManifiesto.IsChecked)
            {
                EsVisibleFechas(false);
                txtRangIni.MaxLength = 15;
                txtRangFin.MaxLength = 15;
            }
            if (rboFeCreacion.IsChecked)
            {
                EsVisibleFechas(true);

            }
        }
        private void rboGrupo_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            SelectRbo();
        }


        private void rboMaster_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            SelectRbo();
        }

        private void rboHouse_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            SelectRbo();
        }

        private void rboManifiesto_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            SelectRbo();
        }

        private void rboFeCreacion_ToggleStateChanged(object sender, Telerik.WinControls.UI.StateChangedEventArgs args)
        {
            SelectRbo();
        }

        private void rgvDatos_DoubleClick(object sender, EventArgs e)
        {
            Telerik.WinControls.RadMessageBox.SetThemeName(cBase.ThemeAlert);
            String Estado = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[13].Value);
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
                //LA BUSQUEDA POR ID YA OBTIENE EL EXPORTADOR EN EL SERVICIO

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
                    fe_creacion = result_fe.Message;  //Usu, Add by MHR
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
                            SCALES_WCF.BE_EXPO exp = _Eject.Get_Data_Expo(_Result.CO_EMPR, _Result.CO_NEGO, _Result.NU_GUIA_MADR, _Result.NU_GUIA);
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
                        _Result.TP_CARG = "TDGR";
                }

                cBase.Imprimir(_Result.NU_GROUP, _Result.NU_GUIA_MADR, _Result.NU_GUIA, _Result.DI_DEST, _Result.NU_MANI,
                                _Result.NU_BULT.ToString(), _Result.KG_RECI.ToString(), title,
                                _Result.TP_CARG, _Result.ST_CARG, _Result.TP_PARI, (_Result.CO_ENTI_LINE == null ? _Result.DE_OBSE_0001 : _Result.CO_ENTI_LINE),
                                _Result.CO_PARI, cantCopias, _Result.TI_CARG, fe_creacion, 
                                cantImpresiones, motivoImpresion, _Result.TI_RANGO);

            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {




            SaveFileDialog oSave = new SaveFileDialog();

            oSave.FileName = "Export_Balanza";
            oSave.Filter = "Archivo Excel 2003 (*.xls)|*.xls";
            oSave.FilterIndex = 1;
            oSave.InitialDirectory = Application.StartupPath;

            DialogResult _ResultDialog = oSave.ShowDialog();

            if (_ResultDialog == DialogResult.OK)
            {

                HMS_UTIL_SC.UTIL.UTL_IO oExport = new HMS_UTIL_SC.UTIL.UTL_IO();
                String Titulo = "";
                String SubTitulo = "";
                String Ruta = oSave.FileName;
                String Rango1 = "";
                String Rango2 = "";
                String FileName = oSave.FileName;
                String PiePaguina = "";
                String sImagen = cBase.ObtenerRutaImagen();



                DataTable obj = Lista_to_Datatable((SCALES_WCF.BE_SCALE[])Report);

                Titulo = ConfigurationManager.AppSettings["DE_EMPR"].ToString();
                SubTitulo = "Exportación de Archivo";
                Rango1 = "Busqueda " + Filtros;
                Rango2 = "";
                PiePaguina = ConfigurationManager.AppSettings["DE_PIE_EXCEL"].ToString();
                string TI_EXPO_EXCEL = ConfigurationManager.AppSettings["TI_EXPO_EXCEL"].ToString();

                if (TI_EXPO_EXCEL == "0")
                {
                    oExport.GenerarExcel_localHost(obj, Titulo, SubTitulo, Rango1, Rango2, PiePaguina, sImagen, Ruta, null);
                }
                else
                {
                    oExport.GenerarExcelTodoCadena_LocalHost(Ruta, null, "Export", obj, Titulo, SubTitulo, Rango1, Rango2, PiePaguina);
                }



                //abrimos el archivo
                try
                {
                    System.Diagnostics.Process.Start(Ruta);
                }
                catch(Exception ex)
                {
                    ElasticInstance.LogException(ex);
                }
            }

            //"SIOP", oTabla, NombreEmpresa, "FORMATO AA", Rango1, ConfigurationManager.AppSettings("Pie_Pagina").ToString())
        }
        public DataTable Lista_to_Datatable(SCALES_WCF.BE_SCALE[] _lista)
        {

            DataTable _ResultTabla = new DataTable();
            DataColumn col1 = new DataColumn("Nro Grupo");
            DataColumn col2 = new DataColumn("Manifiesto");
            DataColumn col3 = new DataColumn("Guia Master");
            DataColumn col4 = new DataColumn("Guia House");
            DataColumn col5 = new DataColumn("Bultos");
            DataColumn col6 = new DataColumn("Kilos Reales");
            DataColumn col7 = new DataColumn("Kilos Tara");

            DataColumn col8 = new DataColumn("Guia Referencial");
            DataColumn col9 = new DataColumn("Tip. Tara");
            DataColumn col10 = new DataColumn("Tip. Carga");
            DataColumn col11 = new DataColumn("Est. Carga");
            DataColumn col12 = new DataColumn("Tip. Parihuela");
            DataColumn col13 = new DataColumn("Ip Conputadora");
            DataColumn col14 = new DataColumn("Nro Balanza");
            DataColumn col15 = new DataColumn("Es Paqueteria");
            DataColumn col16 = new DataColumn("Estado");

            DataColumn col17 = new DataColumn("HAWB Trans");

            _ResultTabla.Columns.Add(col1);
            _ResultTabla.Columns.Add(col2);
            _ResultTabla.Columns.Add(col3);
            _ResultTabla.Columns.Add(col4);
            _ResultTabla.Columns.Add(col5);
            _ResultTabla.Columns.Add(col6);
            _ResultTabla.Columns.Add(col7);
            _ResultTabla.Columns.Add(col8);
            _ResultTabla.Columns.Add(col9);
            _ResultTabla.Columns.Add(col10);
            _ResultTabla.Columns.Add(col11);
            _ResultTabla.Columns.Add(col12);
            _ResultTabla.Columns.Add(col13);
            _ResultTabla.Columns.Add(col14);
            _ResultTabla.Columns.Add(col15);
            _ResultTabla.Columns.Add(col16);
            _ResultTabla.Columns.Add(col17);

            foreach (var _Items in _lista)
            {
                cBase.newFilaRow(_ResultTabla, "Nro Grupo|Manifiesto|Guia Master|Guia House|HAWB Trans|Bultos|Kilos Reales|Kilos Tara|Guia Referencial|Tip. Tara|"
                                    + "Tip. Carga|Est. Carga|Tip. Parihuela|Ip Conputadora|Nro Balanza|Es Paqueteria|Estado", _Items.NU_GROUP + "|" + _Items.NU_MANI + "|" + _Items.NU_GUIA_MADR + "|" + _Items.NU_GUIA + "|" + _Items.NU_GUIA_TRANS + "|" + _Items.NU_BULT + "|" +
                                                    _Items.KG_RECI + "|" + _Items.KG_TARA + "|" + _Items.NU_GUIA_REF + "|" + _Items.TP_TARA + "|" + _Items.TP_CARG + "|" +
                                                    _Items.ST_CARG + "|" + _Items.TP_PARI + "|" + _Items.IP_BALZ + "|" + _Items.NU_PUER_COM + "|" + _Items.ES_PAQUE + "|" + _Items.ST_REGI
                , '|');
            }




            return _ResultTabla;
        }

        private void vistaPreviaToolStripMenuItem_Click(object sender, EventArgs e)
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

                            frm.DE_CONS = exp.NO_EXPO;
                        }
                        catch (Exception ex)
                        {
                            ElasticInstance.LogException(ex);
                        }
                    }
                    frm.ShowDialog();
                }
            }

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

                /*
                 * if (!frmValImpr.Acceso)
                 *  RadMessageBox.Show(this, "validacion no correcta", "MENSAJE DE ALERTA", MessageBoxButtons.OK, RadMessageIcon.Error);
                 *  
                 */
                 
            }
            else {                
                usuarioValido = true;
            }
            return usuarioValido;
        }
        private void imprimirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            String Estado = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[13].Value);
            if (Estado.Trim().ToUpper() == "ANU")
            {
                Telerik.WinControls.RadMessageBox.Show(this, "No se puede Re-Imprimir el nro de Grupo porque esta Anulado", "MENSAJE DE ALERTA", MessageBoxButtons.OK, RadMessageIcon.Error);
                return;
            }

            string _NU_GRUPO = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[0].Value);
            if (_NU_GRUPO.Length > 4)
            {
                //validacion de impresiones libres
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

                SCALES_WCF.DbResult result_fe = _Eject.Get_fecha_Impr(cBase.CO_EMPR, _NU_GRUPO, cBase.CO_NEGO, _Result.NU_MANI, _Result.NU_GUIA_MADR, _Result.NU_GUIA);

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
                //Si es expo y no es transito, traer el nombre del exportador
                if (cBase.CO_NEGO == "EXP")
                {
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
                        _Result.TP_CARG = "TDGR";
                }

                cBase.Imprimir(_Result.NU_GROUP, _Result.NU_GUIA_MADR, _Result.NU_GUIA, _Result.DI_DEST, _Result.NU_MANI,
                                _Result.NU_BULT.ToString(), _Result.KG_RECI.ToString(), title,
                                _Result.TP_CARG, _Result.ST_CARG, _Result.TP_PARI, (_Result.CO_ENTI_LINE == null ? _Result.DE_OBSE_0001 : _Result.CO_ENTI_LINE),
                                _Result.CO_PARI, cantCopias, _Result.TI_CARG, fe_creacion, cantImpresiones, motivoImpresion, _Result.TI_RANGO);
            }
        }

        private void txtRangIni_TextChanging(object sender, TextChangingEventArgs e)
        {
            if (txtRangIni.Text.Trim().Length > 0)
            {
                txtRangFin.Text = txtRangIni.Text;
                //txtGuiaFin.Focus();
            }
        }
        private TE.GridViewDataColumn changedColumn = null;
        private TE.RadOffice2007ScreenTipElement screenTip = new TE.RadOffice2007ScreenTipElement();
        private void rgvDatos_CellFormatting(object sender, Telerik.WinControls.UI.CellFormattingEventArgs e)
        {
            /*  if (e.CellElement.ColumnInfo.Name == "FirstName" && e.CellElement.RowInfo is TE.GridViewDataRowInfo)
             {
                 e.CellElement.BackColor = columnInfo.Name == "Estado" ? Color.Blue : Color.PaleGoldenrod;
                 e.CellElement.GradientStyle = GradientStyles.Solid; e.CellElement.DrawFill = true;
             }*/

            /*
            TE.GridCellElement cellElement = e.CellElement;
            TE.GridViewDataColumn columnInfo = e.CellElement.ColumnInfo as TE.GridViewDataColumn;

            if (cellElement is TE.GridCheckBoxCellElement) 
            {
            }
            if (columnInfo != null && !cellElement.RowInfo.IsCurrent && !cellElement.RowInfo.IsSelected && cellElement.RowElement.RowVisualState != TE.GridRowElement.RowVisualStates.Hovered && (columnInfo.Name == "Estado" && Object.Equals(cellElement.Text, columnInfo.NullValue) || columnInfo == changedColumn)) {
                e.CellElement.BackColor = columnInfo.Name == "Estado" ? Color.Blue : Color.PaleGoldenrod;
                e.CellElement.GradientStyle = GradientStyles.Solid; e.CellElement.DrawFill = true;
            } 
            else { 
                e.CellElement.ResetValue(TE.LightVisualElement.BackColorProperty, ValueResetFlags.Local); 
                e.CellElement.ResetValue(TE.LightVisualElement.GradientStyleProperty, ValueResetFlags.Local); 
                e.CellElement.ResetValue(TE.LightVisualElement.DrawFillProperty, ValueResetFlags.Local); 
            } */
        }

        private void rgvDatos_RowFormatting(object sender, TE.RowFormattingEventArgs e)
        {
            //object Estado = e.RowElement.RowInfo.Cells["Estado"].Value;
            object Estado = e.RowElement.RowInfo.Cells[14].Value;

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

        private void editarEtiquetasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string _HIR = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[0].Value);

            Popup.frmEditarEtiqueta frm = new Popup.frmEditarEtiqueta();
            frm.NU_HIR = _HIR;
            frm.StartPosition = FormStartPosition.CenterScreen;
            //frm.ShowDialog();
            if (frm.ShowDialog(this) == DialogResult.OK)
            {
                btnBuscar_Click(null, null);
            }
        }

        private void historialImpresionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //string _HIR = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[0].Value);
            string NU_GROUP = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[0].Value);
            string NU_MANI = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[1].Value);
            string NU_GUIA_MADR = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[2].Value);
            string NU_GUIA = Convert.ToString(rgvDatos.Rows[rgvDatos.CurrentCell.RowIndex].Cells[3].Value);

            Popup.frmHistorialImpresion frm = new Popup.frmHistorialImpresion();
            frm.NU_GROUP = NU_GROUP;
            frm.NU_MANI = NU_MANI;
            frm.NU_GUIA_MADR = NU_GUIA_MADR;
            frm.NU_GUIA = NU_GUIA;
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.ShowDialog();
            //if (frm.ShowDialog(this) == DialogResult.OK)
            //{
            //    btnBuscar_Click(null, null);
            //}
        }

        //No estaba este codigo



        private void rgvDatos_ContextMenuOpening(object sender, TE.ContextMenuOpeningEventArgs e)
        {
            TE.GridDataCellElement cell = e.ContextMenuProvider as TE.GridDataCellElement;
            if (cell == null)
            {
                return;
            }
            else
            {
                e.ContextMenu = contextMenu.DropDown;
            }
        }
    }
}
