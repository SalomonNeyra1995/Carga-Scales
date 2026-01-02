using Scales.Helper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using Telerik.WinControls;

namespace Scales.Windows
{

    //@Angel - les recomiendo este visor para realizar priuebas de diseño de la etiqueta en programacion ZPL http://labelary.com/viewer.html
    

    public static class cBase
    {
        public static string AssemblyVersion
        {
            get
            {
                return Assembly.GetExecutingAssembly().GetName().Version.ToString();
            }
        }

        public static string CO_EMPR;
        public static string CO_USER_LOGIN = "";
        public static string ThemeAlert = "TelerikMetroTouch";
        public static string CO_ROL;
        public static string BALANZA;
        public static string CAPTURADOR;
        public static string ADMINISTRADOR;

        public static string CO_NEGO
        {
            get
            {
                return (GetNegocio() == TipNegocio.IMPORTACIONES ? "IMP" : "EXP");
            }
        }
        public static void MostrarMensaje(string Mensaje, TipMensaje pTipMensaje)
        {
            try
            {
                Telerik.WinControls.RadMessageBox.SetThemeName(ThemeAlert);
                Telerik.WinControls.RadMessageBox.Show(Mensaje, "MENSAJE DE ALERTA", MessageBoxButtons.OK, TipoMensaje(pTipMensaje));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            //MessageBox.Show(Mensaje, @"MENSAJE DE ALERTA",null,MessageBoxButtons.OK);
        }
        public enum TipNegocio
        {
            IMPORTACIONES = 1,
            EXPORTACIONES = 2
        }
        public enum TipBusqueda
        {
            GUIA = 1,
            GUIA_MADRE = 2,
            NU_MANI = 3,
            GROUPO = 4,
            FE_IMPRE = 5,
            FE_LLEGA = 6
        }
        public enum TipMensaje
        {
            Info = 1,
            Question = 2,
            Exclamation = 3,
            Error = 4
        }
        public enum TipoDestino
        {
            Transito = 1,
            Final = 2
        }
        private static RadMessageIcon TipoMensaje(TipMensaje pTipMensaje)
        {
            switch (pTipMensaje)
            {
                case TipMensaje.Info: return RadMessageIcon.Info;
                case TipMensaje.Question: return RadMessageIcon.Question;
                case TipMensaje.Exclamation: return RadMessageIcon.Exclamation;
                case TipMensaje.Error: return RadMessageIcon.Error;
            }
            return RadMessageIcon.None;
        }
        public static void newFilaRow(DataTable oTabla, String Column, String Texto)
        {
            DataRow oFila = oTabla.NewRow();
            oFila[Column] = Texto;
            oTabla.Rows.Add(oFila);
            oFila = oTabla.NewRow();
        }
        public static void newFilaRow(DataTable oTabla, String Column, String Texto, char Sepa)
        {
            DataRow oFila = oTabla.NewRow();
            String[] newColum = Column.Split(Sepa);
            String[] newText = Texto.Split(Sepa);
            for (int i = 0; i < newColum.Length - 1; i++)
            {
                oFila[newColum[i]] = newText[i];
            }
            oTabla.Rows.Add(oFila);
            oFila = oTabla.NewRow();
        }
        public static string ObtenerRutaImagen()
        {
            String path = Application.StartupPath;
            return string.Format("{0}{1}", path, "\\EmpresaImg.png");
        }
        public static TipNegocio GetNegocio()
        {
            try
            {
                return ConfigurationManager.AppSettings["Negocio"].ToString().Substring(0, 3) == "EXP"
                    ? TipNegocio.EXPORTACIONES
                    : TipNegocio.IMPORTACIONES;
            }
            catch (Exception ex)
            {
                ElasticInstance.LogException(ex);
                return TipNegocio.IMPORTACIONES;
            }
        }

        private static DataTable newTabla = new DataTable();

        public static void Imprimir(string NU_GRUPO, string MASTER, string HOUSE, string DESTINO, string MANIFIESTO,
            string PIESAS, string KILOS, string HEADER_TITLE, String SelectSHC, String SelectEstadoCarga,
            String SelectTipoParihu, String CO_ENTI_LINEA, string TIP_PARI_EXPO, Int32 NroCopias, String TipCarga, string fe_Creacion,
            int numImpresion = 0, string motivoImpresion = "", string TIPO_RANGO = "")
        {
            newTabla = new DataTable();
            DataColumn column = new DataColumn("texto");
            newTabla.Columns.Add(column);
            var nu_impr = numImpresion > 1 ? numImpresion.ToString("000") : "001";
            //LIM = LIMA , REF = rboSHCRefrigerada, CON = rboSHCCongelada
            if (DESTINO == "LIM")
            {
                if (TipNegocio.IMPORTACIONES == GetNegocio() && (SelectSHC == "REF" || SelectSHC == "CON" || SelectSHC == "RDGR" || SelectSHC == "CDGR"))
                {
                    GenerarEtiquetasRefr(TipoDestino.Final, NU_GRUPO, MASTER, HOUSE, DESTINO, MANIFIESTO, PIESAS, KILOS, HEADER_TITLE, SelectSHC, SelectEstadoCarga, SelectTipoParihu, GetNegocio(),
                                         CO_ENTI_LINEA, TIP_PARI_EXPO, TipCarga, fe_Creacion, nu_impr);
                }
                else
                {
                    GenerarEtiquetas(TipoDestino.Final, NU_GRUPO, MASTER, HOUSE, DESTINO, MANIFIESTO, PIESAS, KILOS, HEADER_TITLE, SelectSHC, SelectEstadoCarga, SelectTipoParihu, GetNegocio(),
                                     CO_ENTI_LINEA, TIP_PARI_EXPO, TipCarga, fe_Creacion, nu_impr, TIPO_RANGO);
                }
            }
            else
            {
                if (TipNegocio.IMPORTACIONES == GetNegocio() && (SelectSHC == "REF" || SelectSHC == "CON" || SelectSHC == "RDGR" || SelectSHC == "CDGR"))
                {
                    GenerarEtiquetasRefr(TipoDestino.Transito, NU_GRUPO, MASTER, HOUSE, DESTINO, MANIFIESTO, PIESAS, KILOS, HEADER_TITLE, SelectSHC, SelectEstadoCarga, SelectTipoParihu, GetNegocio(),
                                         CO_ENTI_LINEA, TIP_PARI_EXPO, TipCarga, fe_Creacion, nu_impr);
                }
                else
                {
                    GenerarEtiquetas(TipoDestino.Transito, NU_GRUPO, MASTER, HOUSE, DESTINO, MANIFIESTO, PIESAS, KILOS, HEADER_TITLE, SelectSHC, SelectEstadoCarga, SelectTipoParihu, GetNegocio(),
                                     CO_ENTI_LINEA, TIP_PARI_EXPO, TipCarga, fe_Creacion, nu_impr, TIPO_RANGO);
                }
            }

            SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();
            SCALES_WCF.BE_SCALE _BE_SCALE = new SCALES_WCF.BE_SCALE();
            _BE_SCALE.CO_EMPR = cBase.CO_EMPR;
            _BE_SCALE.CO_NEGO = cBase.CO_NEGO;
            _BE_SCALE.NU_GROUP = NU_GRUPO;
            /*Here*/
            _BE_SCALE.NO_USER_IMPR = cBase.CO_USER_LOGIN.ToUpper();
            
            _BE_SCALE.MOTIVO_IMPR = motivoImpresion;

            SCALES_WCF.DbResult _Result;

            if (TipNegocio.IMPORTACIONES == GetNegocio()) {

                /*##### WCF #####*/
                ElasticInstance.LogStartTransaction("Insert_Log_User_Impr",
                    new Dictionary<string, string> { { "_BE_SCALE", JsonConvert.SerializeObject(_BE_SCALE) } }
                );
                _Result = _Eject.Insert_Log_User_Impr(_BE_SCALE);
                ElasticInstance.LogEndTransaction();

                if (_Result.Value.Equals("1"))
                {
                    //cBase.MostrarMensaje("Se registro log de impresión con exito", cBase.TipMensaje.Info);
                }
                else
                {
                    string mensaje = _Result.Message;
                    //cBase.MostrarMensaje(_Result.Message, cBase.TipMensaje.Error);
                }
            }

            UTILITARIOS.UTIL.IO OBJ = new UTILITARIOS.UTIL.IO();
            string FileTempImpr = ConfigurationManager.AppSettings["FileTempImpr"];//C:\ImpresionAlmacen\

            OBJ.GenerarPlanoSinCab(FileTempImpr, newTabla, "", "Almacen", false);

            for (int i = 0; i < NroCopias; i++)
            {
                printArt(FileTempImpr + "Almacen.txt");
                System.Threading.Thread.Sleep(1000);
            }

            newTabla = new DataTable();
            column = new DataColumn("texto");
            newTabla.Columns.Add(column);
        }

        //LENGUAJE DE PROGRAMACION ZPL. ZEBRA DESIGNER, MODELO ZM400
        //http://labelary.com/viewer.html
        private static void GenerarEtiquetasRefr(TipoDestino Destino, string NU_GRUPO, string MASTER, string HOUSE, string DESTINO, string MANIFIESTO, string PIESAS, string KILOS, string HEADER_TITLE, String SelectSHC,
                                                 String SelectEstadoCarga, String SelectTipoParihu, TipNegocio _Negocio, String CO_ENTI_LINEA, string TIP_PARI_EXPO, String TipCarga, string fe_Creacion, string NU_IMPR)
        {
            if (MANIFIESTO == null)
            {
                MANIFIESTO = "";
            }
            if (MANIFIESTO.Length > 10)
            {
                MANIFIESTO = MANIFIESTO.Substring(0, 4) + "-" + Convert.ToInt64(MANIFIESTO.Substring(5, MANIFIESTO.Length - 5)).ToString();// MANIFIESTO.Substring(9, 5);
            }

            string PieEtiqueta;

            if (string.IsNullOrEmpty(fe_Creacion))
            {
                string fecha = System.DateTime.Now.ToString("dd/MM/yyyy") + " " + System.DateTime.Now.ToString("HH:mm");
                PieEtiqueta = "Ingr: " + fecha + " Impr: " + fecha;       //Usu, Add by MHR
            }
            else
            {
                PieEtiqueta = fe_Creacion;
            }

            if (TipNegocio.IMPORTACIONES == _Negocio)
            {

                if (HOUSE != "")
                {
                    HOUSE = HOUSE.Substring(HOUSE.Length - 8, 8);
                    HOUSE = HOUSE.Substring(2, 6);
                }
                else
                {
                    HOUSE = "";
                }
                if (MASTER != "")
                {
                    MASTER = MASTER.Substring(MASTER.Length - 4, 4);
                }

                if (Destino == TipoDestino.Final)
                {
                    if (TipCarga.Equals("4") || TipCarga.Equals("8") || TipCarga.Equals("9") || TipCarga.Equals("1")) 
                    {
                        cBase.newFilaRow(newTabla, "texto", "^XA");
                        cBase.newFilaRow(newTabla, "texto", "^MMT");
                        cBase.newFilaRow(newTabla, "texto", "^PW807");
                        cBase.newFilaRow(newTabla, "texto", "^LL1215");
                        cBase.newFilaRow(newTabla, "texto", "^LS0");
                        if (!string.IsNullOrEmpty(HOUSE))
                            cBase.newFilaRow(newTabla, "texto", "^FT54,820^A0N,47,50^FH\\^FDHAWB^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT47,473^A0N,47,45^FH\\^FDMASTER^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT200,75^A0N,34,33^FH\\^FD" + HEADER_TITLE + "^FS"); //consignatario
                        cBase.newFilaRow(newTabla, "texto", "^FT49,79^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion                        
                        cBase.newFilaRow(newTabla, "texto", "^BY5,3,219^FT130,374^BCN,,Y,N");
                        cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");//grupo
                        cBase.newFilaRow(newTabla, "texto", "^FT276,140^A0N,34,33^FH\\^FD*" + NU_GRUPO + "*^FS"); //grupo
                        if (SelectSHC == "RDGR")
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT43,1048^A0N,273,278^FH\\^FD" + "R" + "^FS"); // C ó R
                        }
                        else
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT43,1048^A0N,273,278^FH\\^FD" + (SelectSHC == "REF" ? "R" : "C") + "^FS"); // C ó R
                        }
                        //cBase.newFilaRow(newTabla, "texto", "^FT47,744^A0N,344,266^FH\\^FDF^FS");//indicador Farmaceutico
                        cBase.newFilaRow(newTabla, "texto", "^FT60,755^A0N,261,266^FH\\^FDF^FS");//indicador Farmaceutico
                        cBase.newFilaRow(newTabla, "texto", "^FT194,790^A0N,419,307^FH\\^FD" + MASTER + "^FS"); // Guia Madre
                        //cBase.newFilaRow(newTabla, "texto", "^FT223,1053^A0N,320,141^FH\\^FD" + HOUSE + "^FS"); // guia Hija
                        cBase.newFilaRow(newTabla, "texto", "^FT223,1033^A0N,240,191^FH\\^FD" + HOUSE + "^FS"); // guia Hija
                        cBase.newFilaRow(newTabla, "texto", "^FT592,1126^A0N,42,79^FH\\^FD" + SelectSHC + "^FS");// tipo Almacenamiento
                        cBase.newFilaRow(newTabla, "texto", "^FT53,1123^A0N,42,79^FH\\^FDPIL^FS");// tipo Carga
                        cBase.newFilaRow(newTabla, "texto", "^FT368,1128^A0N,52,64^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");// peso
                        cBase.newFilaRow(newTabla, "texto", "^FT252,1128^A0N,52,64^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FS"); //Bultos
                        cBase.newFilaRow(newTabla, "texto", "^FT191,1129^A0N,52,64^FH\\^FD" + SelectEstadoCarga + "^FS"); //estado de carga
                        //cBase.newFilaRow(newTabla, "texto", "^FT56,1172^A0N,31,31^FH\\^FD" + PieEtiqueta + "^FS");//fechas
                        cBase.newFilaRow(newTabla, "texto", "^FT56,1172^A0N,25,26^FH\\^FD" + PieEtiqueta + "^FS");//fechas
                        if (!string.IsNullOrEmpty(cBase.CO_USER_LOGIN))
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT640,1172^A0N,22,22^FH\\^FD" + cBase.CO_USER_LOGIN.ToUpper() + "^FS");
                        }
                        //palabra "talma"
                        cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,335^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,174^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,212^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,250^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,288^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,326^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,364^A0N,31,45^FH\\^FD^FS");
                        // fin
                        cBase.newFilaRow(newTabla, "texto", "^FO34,22^GB767,1167,8^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO220,461^GB571,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO202,807^GB589,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO49,836^GB0,234,169^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO67,498^GB0,282,132^FS^LRN");
                        //cBase.newFilaRow(newTabla, "texto", "^LRY^FO53,480^GB0,282,133^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO49,32^GB150,0,65^FS^LRN");

                        cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");
                    }
                    else
                    {
                        cBase.newFilaRow(newTabla, "texto", "^XA");
                        cBase.newFilaRow(newTabla, "texto", "^MMT");
                        cBase.newFilaRow(newTabla, "texto", "^PW807");
                        cBase.newFilaRow(newTabla, "texto", "^LL1215");
                        cBase.newFilaRow(newTabla, "texto", "^LS0");
                        cBase.newFilaRow(newTabla, "texto", "^BY5,3,229^FT130,372^BCN,,Y,N");
                        cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT275,131^A0N,29,33^FH\\^FD*" + NU_GRUPO + "*^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT34,794^A0N,398,386^FH\\^FD" + MASTER + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO32,24^GB767,1167,8^FS");
                        //cBase.newFilaRow(newTabla, "texto", "^FT85,1051^A0N,259,302^FH\\^FD" + (SelectSHC == "REF" ? "R" : "C") + "^FS");
                        if (SelectSHC == "RDGR")
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT85,1051^A0N,259,302^FH\\^FD" + "R" + "^FS");
                        }
                        else
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT85,1051^A0N,259,302^FH\\^FD" + (SelectSHC == "REF" ? "R" : "C") + "^FS");
                        }

                        cBase.newFilaRow(newTabla, "texto", "^FT326,1021^A0N,205,156^FH\\^FD" + HOUSE + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT246,1132^A0N,51,50^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT200,79^A0N,42,31^FH\\^FD" + HEADER_TITLE + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT39,79^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion
                        cBase.newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51,50^FH\\^FD" + SelectSHC + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT372,1132^A0N,51,50^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT192,1132^A0N,51,50^FH\\^FD" + SelectEstadoCarga + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT54,1172^A0N,25,26^FH\\^FD" + PieEtiqueta + "^FS");
                        if (!string.IsNullOrEmpty(cBase.CO_USER_LOGIN))
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT640,1172^A0N,22,22^FH\\^FD" + cBase.CO_USER_LOGIN.ToUpper() + "^FS");
                        }
                        cBase.newFilaRow(newTabla, "texto", "^FT46,1126^A0N,39,38^FH\\^F" + "" + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO237,471^GB554,0,4^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO180,839^GB610,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT48,487^A0N,51,50^FH\\^FDMASTER^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT53,854^A0N,45,45^FH\\^FDHAWB^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,335^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,174^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,212^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,250^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,288^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,326^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,364^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO40,858^GB275,0,216^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO39,32^GB150,0,65^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");
                    }
                }
                else
                { //TRANSITO
                    cBase.newFilaRow(newTabla, "texto", "^XA");
                    cBase.newFilaRow(newTabla, "texto", "^MMT");
                    cBase.newFilaRow(newTabla, "texto", "^PW807");
                    cBase.newFilaRow(newTabla, "texto", "^LL1215");
                    cBase.newFilaRow(newTabla, "texto", "^LS0");
                    cBase.newFilaRow(newTabla, "texto", "^BY5,3,229^FT130,372^BCN,,Y,N");
                    cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT275,131^A0N,29,33^FH\\^FD*" + NU_GRUPO + "*^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT34,794^A0N,398,386^FH\\^FD" + MASTER + "^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO32,24^GB767,1167,8^FS");
                    //cBase.newFilaRow(newTabla, "texto", "^FT85,1051^A0N,259,302^FH\\^FD" + (SelectSHC == "REF" ? "R" : "C") + "^FS");
                    if (SelectSHC == "RDGR")
                    {
                        cBase.newFilaRow(newTabla, "texto", "^FT85,1051^A0N,259,302^FH\\^FD" + "R" + "^FS"); 
                    }
                    else
                    {

                        cBase.newFilaRow(newTabla, "texto", "^FT85,1051^A0N,259,302^FH\\^FD" + (SelectSHC == "REF" ? "R" : "C") + "^FS"); // C ó R
                    }

                    cBase.newFilaRow(newTabla, "texto", "^FT326,1021^A0N,205,156^FH\\^FD" + HOUSE + "^FS");

                    if (TipCarga.Equals("4") || TipCarga.Equals("8") || TipCarga.Equals("9") || TipCarga.Equals("1"))
                    {
                        cBase.newFilaRow(newTabla, "texto", "^FT53,1123^A0N,42,79^FH\\^FDPIL^FS");
                    }
                        
                    cBase.newFilaRow(newTabla, "texto", "^FT246,1132^A0N,51,50^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT200,79^A0N,42,31^FH\\^FD" + HEADER_TITLE + "^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT39,79^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion
                    cBase.newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51,50^FH\\^FD" + SelectSHC + "^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT372,1132^A0N,51,50^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT192,1132^A0N,51,50^FH\\^FD" + SelectEstadoCarga + "^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT54,1172^A0N,25,26^FH\\^FD" + PieEtiqueta + "^FS");
                    if (!string.IsNullOrEmpty(cBase.CO_USER_LOGIN))
                    {
                        cBase.newFilaRow(newTabla, "texto", "^FT640,1172^A0N,22,22^FH\\^FD" + cBase.CO_USER_LOGIN.ToUpper() + "^FS");
                    }
                    cBase.newFilaRow(newTabla, "texto", "^FT46,1126^A0N,39,38^FH\\^FD" + "" + "^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO237,471^GB554,0,4^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FO180,839^GB610,0,1^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT48,487^A0N,51,50^FH\\^FDMASTER^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT53,854^A0N,45,45^FH\\^FDHAWB^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT714,335^A0N,31,45^FH\\^FDA^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT66,174^A0N,31,45^FH\\^FDT^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT66,212^A0N,31,45^FH\\^FDA^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT66,250^A0N,31,45^FH\\^FDL^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT66,288^A0N,31,45^FH\\^FDM^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT66,326^A0N,31,45^FH\\^FDA^FS");
                    cBase.newFilaRow(newTabla, "texto", "^FT66,364^A0N,31,45^FH\\^FD^FS");
                    cBase.newFilaRow(newTabla, "texto", "^LRY^FO40,498^GB751,0,319^FS^LRN");
                    cBase.newFilaRow(newTabla, "texto", "^LRY^FO40,858^GB275,0,216^FS^LRN");
                    cBase.newFilaRow(newTabla, "texto", "^LRY^FO39,32^GB150,0,65^FS^LRN");
                    cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");

                }
            }
            else
            {
                MostrarMensaje("No implemetado para Exportaciones", TipMensaje.Info);
            }
        }
        //LENGUAJE DE PROGRAMACION ZPL. ZEBRA DESIGNER, MODELO ZM400
        private static void GenerarEtiquetas(TipoDestino Destino, string NU_GRUPO, string MASTER, string HOUSE, string DESTINO, string MANIFIESTO, string PIESAS, string KILOS, string HEADER_TITLE, String SelectSHC,
                                             String SelectEstadoCarga, String SelectTipoParihu, TipNegocio _Negocio, String CO_ENTI_LINEA, string TIP_PARI_EXPO, String TipCarga, string fe_Creacion, string NU_IMPR, string TIPO_RANGO)
        {
            string tamanio = "50";
            if (MANIFIESTO == null)
            {
                MANIFIESTO = "";
            }
            if (MANIFIESTO.Length > 10)
            {
                MANIFIESTO = MANIFIESTO.Substring(0, 4) + "-" + Convert.ToInt64(MANIFIESTO.Substring(5, MANIFIESTO.Length - 5)).ToString();// MANIFIESTO.Substring(9, 5);
            }

            if (SelectSHC == "PIL") {
                SelectSHC = TIPO_RANGO;
                tamanio = "26";
            }

            string PieEtiqueta;
            if (string.IsNullOrEmpty(fe_Creacion))
            {
                string fecha = System.DateTime.Now.ToString("dd/MM/yyyy") + " " + System.DateTime.Now.ToString("HH:mm");
                PieEtiqueta = "Ingr: " + fecha + " Impr: " + fecha;       //Usu, Add by MHR
            }
            else
            {
                PieEtiqueta = fe_Creacion;
            }

            if (TipNegocio.IMPORTACIONES == _Negocio)
            {
                #region Importaciones
                if (HOUSE != "")
                {
                    HOUSE = HOUSE.Substring(HOUSE.Length - 8, 8);
                }
                else
                {
                    HOUSE = "";
                }
                if (MASTER != "")
                {
                    MASTER = MASTER.Substring(MASTER.Length - 4, 4);
                }
                if (Destino == TipoDestino.Final)
                {
                    if (TipCarga.Equals("4") || TipCarga.Equals("8") || TipCarga.Equals("9"))
                    {
                        cBase.newFilaRow(newTabla, "texto", "^XA");
                        cBase.newFilaRow(newTabla, "texto", "^MMT");
                        cBase.newFilaRow(newTabla, "texto", "^PW807");
                        cBase.newFilaRow(newTabla, "texto", "^LL1215");
                        cBase.newFilaRow(newTabla, "texto", "^LS0");
                        cBase.newFilaRow(newTabla, "texto", "^FT200,75^A0N,34,33^FH\\^FD" + HEADER_TITLE + "^FS");//concignatario
                        cBase.newFilaRow(newTabla, "texto", "^FT49,75^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion
                        cBase.newFilaRow(newTabla, "texto", "^BY5,3,219^FT130,374^BCN,,Y,N");
                        cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");//grupo
                        cBase.newFilaRow(newTabla, "texto", "^FT276,140^A0N,34,33^FH\\^FD*" + NU_GRUPO + "*^FS");//grupo
                        //cBase.newFilaRow(newTabla, "texto", "^FT47,744^A0N,344,266^FH\\^FDF^FS");//indicador Farmaceutico
                        cBase.newFilaRow(newTabla, "texto", "^FT60,755^A0N,261,266^FH\\^FDF^FS");//indicador Farmaceutico
                        cBase.newFilaRow(newTabla, "texto", "^FT194,786^A0N,419,307^FH\\^FD" + MASTER + "^FS");//guia madre
                        cBase.newFilaRow(newTabla, "texto", "^FT49,1060^A0N,320,187^FH\\^FD" + HOUSE + "^FS");//guia hija
                        cBase.newFilaRow(newTabla, "texto", "^FT592,1126^A0N,42,79^FH\\^FD" + SelectSHC + "^FS");//shc
                        cBase.newFilaRow(newTabla, "texto", "^FT53,1123^A0N,42,79^FH\\^FDPIL^FS");//tipo de carga
                        cBase.newFilaRow(newTabla, "texto", "^FT368,1128^A0N,52,64^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");//pero
                        cBase.newFilaRow(newTabla, "texto", "^FT252,1128^A0N,52,64^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FSA");//bultos
                        cBase.newFilaRow(newTabla, "texto", "^FT191,1129^A0N,52,64^FH\\^FD" + SelectEstadoCarga + "^FS");//estado buelo
                        cBase.newFilaRow(newTabla, "texto", "^FT56,1172^A0N,31,31^FH\\^FD" + PieEtiqueta + "^FS");// fechas
                        if (!string.IsNullOrEmpty(cBase.CO_USER_LOGIN))
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT640,1172^A0N,22,22^FH\\^FD" + cBase.CO_USER_LOGIN.ToUpper() + "^FS");
                        }
                        cBase.newFilaRow(newTabla, "texto", "^FT54,820^A0N,47,50^FH\\^FDHAWB^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT47,473^A0N,47,45^FH\\^FDMASTER^FS");
                        //palabra Talma
                        cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^^FT714,335^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,174^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,212^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,250^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,288^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,326^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,364^A0N,31,45^FH\\^FD^FS");
                        //fin
                        cBase.newFilaRow(newTabla, "texto", "^FO34,22^GB767,1167,8^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO220,461^GB571,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO202,807^GB589,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO67,498^GB0,282,132^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO49,32^GB150,0,65^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");
                    }

                    /**********************INICIO LITHIUM*******************************/
                    else if (TipCarga.Equals("Z") )  
                    {
                        cBase.newFilaRow(newTabla, "texto", "^XA");
                        cBase.newFilaRow(newTabla, "texto", "^MMT");
                        cBase.newFilaRow(newTabla, "texto", "^PW807");
                        cBase.newFilaRow(newTabla, "texto", "^LL1215");
                        cBase.newFilaRow(newTabla, "texto", "^LS0");
                        cBase.newFilaRow(newTabla, "texto", "^FT200,75^A0N,34,33^FH\\^FD" + HEADER_TITLE + "^FS");//concignatario
                        cBase.newFilaRow(newTabla, "texto", "^FT49,75^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion
                        cBase.newFilaRow(newTabla, "texto", "^BY5,3,219^FT130,374^BCN,,Y,N");
                        cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");//grupo
                        cBase.newFilaRow(newTabla, "texto", "^FT276,140^A0N,34,33^FH\\^FD*" + NU_GRUPO + "*^FS");//grupo
                        //cBase.newFilaRow(newTabla, "texto", "^FT47,744^A0N,344,266^FH\\^FDF^FS");//indicador Farmaceutico
                        cBase.newFilaRow(newTabla, "texto", "^FT60,755^A0N,261,266^FH\\^FDL^FS");//indicador lITHIUM 
                        cBase.newFilaRow(newTabla, "texto", "^FT194,786^A0N,419,307^FH\\^FD" + MASTER + "^FS");//guia madre
                        cBase.newFilaRow(newTabla, "texto", "^FT49,1060^A0N,320,187^FH\\^FD" + HOUSE + "^FS");//guia hija
                        cBase.newFilaRow(newTabla, "texto", "^FT592,1126^A0N,42,79^FH\\^FD" + SelectSHC + "^FS");//shc
                        cBase.newFilaRow(newTabla, "texto", "^FT53,1123^A0N,42,79^FH\\^FDRLI^FS");//tipo de carga
                        cBase.newFilaRow(newTabla, "texto", "^FT368,1128^A0N,52,64^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");//pero
                        cBase.newFilaRow(newTabla, "texto", "^FT252,1128^A0N,52,64^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FSA");//bultos
                        cBase.newFilaRow(newTabla, "texto", "^FT191,1129^A0N,52,64^FH\\^FD" + SelectEstadoCarga + "^FS");//estado buelo
                        cBase.newFilaRow(newTabla, "texto", "^FT56,1172^A0N,31,31^FH\\^FD" + PieEtiqueta + "^FS");// fechas
                        if (!string.IsNullOrEmpty(cBase.CO_USER_LOGIN))
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT640,1172^A0N,22,22^FH\\^FD" + cBase.CO_USER_LOGIN.ToUpper() + "^FS");
                        }
                        cBase.newFilaRow(newTabla, "texto", "^FT54,820^A0N,47,50^FH\\^FDHAWB^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT47,473^A0N,47,45^FH\\^FDMASTER^FS");
                        //palabra Talma
                        cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^^FT714,335^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,174^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,212^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,250^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,288^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,326^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,364^A0N,31,45^FH\\^FD^FS");
                        //fin
                        cBase.newFilaRow(newTabla, "texto", "^FO34,22^GB767,1167,8^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO220,461^GB571,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO202,807^GB589,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO67,498^GB0,282,132^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO49,32^GB150,0,65^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");
                    }
                    else if (TipCarga.Equals("Ñ")) // Ñ = Transito + Lihitum   T|Z TRANSITO
                    {

                        //TRANSITO
                        cBase.newFilaRow(newTabla, "texto", "^XA");
                        cBase.newFilaRow(newTabla, "texto", "^MMT");
                        cBase.newFilaRow(newTabla, "texto", "^PW807");
                        cBase.newFilaRow(newTabla, "texto", "^LL1215");
                        cBase.newFilaRow(newTabla, "texto", "^LS0");
                        cBase.newFilaRow(newTabla, "texto", "^BY5,3,229^FT130,372^BCN,,Y,N");
                        cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT275,131^A0N,29,33^FH\\^FD*" + NU_GRUPO + "*^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT34,794^A0N,398,386^FH\\^FD" + MASTER + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO32,24^GB767,1167,8^FS");
                       
                         cBase.newFilaRow(newTabla, "texto", "^FT85,1051^A0N,259,302^FH\\^FDL^FS");  //LITHIUM 
                        

                        cBase.newFilaRow(newTabla, "texto", "^FT326,1021^A0N,205,156^FH\\^FD" + HOUSE + "^FS");
 
                        cBase.newFilaRow(newTabla, "texto", "^FT246,1132^A0N,51,50^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT200,79^A0N,42,31^FH\\^FD" + HEADER_TITLE + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT39,79^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion
                        cBase.newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51,50^FH\\^FD" + SelectSHC + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT372,1132^A0N,51,50^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT192,1132^A0N,51,50^FH\\^FD" + SelectEstadoCarga + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT54,1172^A0N,25,26^FH\\^FD" + PieEtiqueta + "^FS");
                        if (!string.IsNullOrEmpty(cBase.CO_USER_LOGIN))
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT640,1172^A0N,22,22^FH\\^FD" + cBase.CO_USER_LOGIN.ToUpper() + "^FS");
                        }
                        cBase.newFilaRow(newTabla, "texto", "^FT46,1126^A0N,39,38^FH\\^FD" + "" + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO237,471^GB554,0,4^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO180,839^GB610,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT48,487^A0N,51,50^FH\\^FDMASTER^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT53,854^A0N,45,45^FH\\^FDHAWB^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,335^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,174^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,212^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,250^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,288^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,326^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,364^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO40,498^GB751,0,319^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO40,858^GB275,0,216^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO39,32^GB150,0,65^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");

                         
                    }

                    /********************** FIN LITHIUM*******************************/
                    else
                    {
                        cBase.newFilaRow(newTabla, "texto", "^XA");
                        cBase.newFilaRow(newTabla, "texto", "^MMT");
                        cBase.newFilaRow(newTabla, "texto", "^PW807");
                        cBase.newFilaRow(newTabla, "texto", "^LL1215");
                        cBase.newFilaRow(newTabla, "texto", "^LS0");
                        cBase.newFilaRow(newTabla, "texto", "^BY5,3,229^FT130,372^BCN,,Y,N");
                        cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT275,131^A0N,29,33^FH\\^FD*" + NU_GRUPO + "*^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT34,794^A0N,398,386^FH\\^FD" + MASTER + " ^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO32,24^GB767,1167,8^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT48,1035^A0N,235,189^FH\\^FD" + HOUSE + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT246,1132^A0N,51,50^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT200,79^A0N,42,31^FH\\^FD" + HEADER_TITLE + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT39,79^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion
                        //cBase.newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51,50^FH\\^FD" + TipCarga  + "^FS");//---->>>
                        cBase.newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51,50^FH\\^FD" + SelectSHC + "^FS");//---->>>
                        cBase.newFilaRow(newTabla, "texto", "^FT372,1132^A0N,51,50^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT192,1132^A0N,51,50^FH\\^FD" + SelectEstadoCarga + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT54,1172^A0N,25,26^FH\\^FD" + PieEtiqueta + "^FS");
                        if (!string.IsNullOrEmpty(cBase.CO_USER_LOGIN))
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT640,1172^A0N,22,22^FH\\^FD" + cBase.CO_USER_LOGIN.ToUpper() + "^FS");
                        }
                        //cBase.newFilaRow(newTabla, "texto", "^FT46,1126^A0N,39,38^FH\\^FD" + SelectSHC  + "^FS");//----->>>
                        cBase.newFilaRow(newTabla, "texto", "^FT46,1126^A0N,39,38^FH\\^FD" + "" + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO237,471^GB554,0,4^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO177,825^GB610,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT48,487^A0N,51,50^FH\\^FDMASTER^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT53,854^A0N,45,45^FH\\^FDHAWB^FS");

                        cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,335^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,174^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,212^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,250^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,288^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,326^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,364^A0N,31,45^FH\\^FD^FS");

                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO39,32^GB150,0,65^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");
                    }

                }
                else
                {



                     if (TipCarga.Equals("Ñ")) //T|Z TRANSITO
                    {

                        //TRANSITO
                        cBase.newFilaRow(newTabla, "texto", "^XA");
                        cBase.newFilaRow(newTabla, "texto", "^MMT");
                        cBase.newFilaRow(newTabla, "texto", "^PW807");
                        cBase.newFilaRow(newTabla, "texto", "^LL1215");
                        cBase.newFilaRow(newTabla, "texto", "^LS0");
                        cBase.newFilaRow(newTabla, "texto", "^BY5,3,229^FT130,372^BCN,,Y,N");
                        cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT275,131^A0N,29,33^FH\\^FD*" + NU_GRUPO + "*^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT34,794^A0N,398,386^FH\\^FD" + MASTER + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO32,24^GB767,1167,8^FS");

                        cBase.newFilaRow(newTabla, "texto", "^FT85,1051^A0N,259,302^FH\\^FDL^FS");  //LITHIUM 


                        cBase.newFilaRow(newTabla, "texto", "^FT326,1021^A0N,205,156^FH\\^FD" + HOUSE + "^FS");

                        cBase.newFilaRow(newTabla, "texto", "^FT246,1132^A0N,51,50^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT200,79^A0N,42,31^FH\\^FD" + HEADER_TITLE + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT39,79^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion
                        cBase.newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51,50^FH\\^FD" + SelectSHC + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT372,1132^A0N,51,50^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT192,1132^A0N,51,50^FH\\^FD" + SelectEstadoCarga + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT54,1172^A0N,25,26^FH\\^FD" + PieEtiqueta + "^FS");
                        if (!string.IsNullOrEmpty(cBase.CO_USER_LOGIN))
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT640,1172^A0N,22,22^FH\\^FD" + cBase.CO_USER_LOGIN.ToUpper() + "^FS");
                        }
                        cBase.newFilaRow(newTabla, "texto", "^FT46,1126^A0N,39,38^FH\\^FD" + "" + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO237,471^GB554,0,4^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO180,839^GB610,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT48,487^A0N,51,50^FH\\^FDMASTER^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT53,854^A0N,45,45^FH\\^FDHAWB^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,335^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,174^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,212^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,250^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,288^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,326^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,364^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO40,498^GB751,0,319^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO40,858^GB275,0,216^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO39,32^GB150,0,65^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");


                    }
                     else
                    {
                        cBase.newFilaRow(newTabla, "texto", "^XA");
                        cBase.newFilaRow(newTabla, "texto", "^MMT");
                        cBase.newFilaRow(newTabla, "texto", "^PW807");
                        cBase.newFilaRow(newTabla, "texto", "^LL1215");
                        cBase.newFilaRow(newTabla, "texto", "^LS0");
                        cBase.newFilaRow(newTabla, "texto", "^BY5,3,229^FT130,372^BCN,,Y,N");
                        cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT275,131^A0N,29,33^FH\\^FD*" + NU_GRUPO + "*^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT34,794^A0N,398,386^FH\\^FD" + MASTER + " ^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO32,24^GB767,1167,8^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT48,1035^A0N,235,189^FH\\^FD" + HOUSE + "^FS");

                        if (TipCarga.Equals("4") || TipCarga.Equals("8") || TipCarga.Equals("9") || TipCarga.Equals("1"))
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT53,1123^A0N,42,79^FH\\^FDPIL^FS");
                        }

                        cBase.newFilaRow(newTabla, "texto", "^FT246,1132^A0N,51,50^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT200,79^A0N,42,31^FH\\^FD" + HEADER_TITLE + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT39,79^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion

                        cBase.newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51,50^FH\\^FD" + SelectSHC + "^FS");//---->>>                    
                        cBase.newFilaRow(newTabla, "texto", "^FT372,1132^A0N,51,50^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT192,1132^A0N,51,50^FH\\^FD" + SelectEstadoCarga + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT54,1172^A0N,25,26^FH\\^FD" + PieEtiqueta + "^FS");
                        if (!string.IsNullOrEmpty(cBase.CO_USER_LOGIN))
                        {
                            cBase.newFilaRow(newTabla, "texto", "^FT640,1172^A0N,22,22^FH\\^FD" + cBase.CO_USER_LOGIN.ToUpper() + "^FS");
                        }
                        cBase.newFilaRow(newTabla, "texto", "^FT46,1126^A0N,39,38^FH\\^FD" + "" + "^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO237,471^GB554,0,4^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FO177,825^GB610,0,1^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT48,487^A0N,51,50^FH\\^FDMASTER^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT53,854^A0N,45,45^FH\'^FDHAWB^FS");

                        cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,335^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,174^A0N,31,45^FH\\^FDT^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,212^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,250^A0N,31,45^FH\\^FDL^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,288^A0N,31,45^FH\\^FDM^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,326^A0N,31,45^FH\\^FDA^FS");
                        cBase.newFilaRow(newTabla, "texto", "^FT66,364^A0N,31,45^FH\\^FD^FS");

                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO40,498^GB748,0,320^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^LRY^FO39,32^GB150,0,65^FS^LRN");
                        cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");

                    }







                    
                }
                #endregion
            }
            else
            {
                #region Exportaciones
                if (HOUSE != "")
                {
                    HOUSE = HOUSE.Substring(HOUSE.Length - 8, 8);
                }
                else
                {
                    HOUSE = MASTER.Substring(MASTER.Length - 8, 8);
                }
                if (MASTER != "")
                {
                    MASTER = MASTER.Substring(MASTER.Length - 8, 8);
                }

                //cBase.newFilaRow(newTabla, "texto", "^XA~TA000~JSN^LT0^MNW^MTT^PON^PMN^LH0,0^JMA^PR4,4~SD15^JUS^LRN^CI0^XZ");
                cBase.newFilaRow(newTabla, "texto", "^XA");
                cBase.newFilaRow(newTabla, "texto", "^MMT");
                cBase.newFilaRow(newTabla, "texto", "^PW807");
                cBase.newFilaRow(newTabla, "texto", "^LL1215");
                cBase.newFilaRow(newTabla, "texto", "^LS0");
                //cBase.newFilaRow(newTabla, "texto", "^BY2,3,292^FT152,433^B3N,N,,Y,N");
                cBase.newFilaRow(newTabla, "texto", "^BY5,3,227^FT135,368^BCN,,Y,N");//FT152
                cBase.newFilaRow(newTabla, "texto", "^FD>;" + NU_GRUPO + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT291,129^A0N,29,33^FH\\^FD*" + NU_GRUPO + "*^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT358,971^A0N,102,100^FH\\^FD" + HOUSE + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT82,1014^A0N,203,201^FH\\^FD" + CO_ENTI_LINEA + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT39,732^A0N,259,194^FH\\^FD" + MASTER + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO32,24^GB767,1167,8^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT246,1132^A0N,51,50^FH\\^FD" + Convert.ToInt32(PIESAS).ToString() + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT39,79^A0N,42,31^FH\\^FD" + HEADER_TITLE + "^FS");//EXPORTADOR
                //cBase.newFilaRow(newTabla, "texto", "^FT600,79^A0N,42,31^FH\\^FD#IMPR: " + NU_IMPR + "^FS"); //Numero Impresion
                cBase.newFilaRow(newTabla, "texto", "^FT585,1132^A0N,51," + tamanio + "^FH\\^FD" + SelectSHC + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT372,1132^A0N,51,50^FH\\^FD" + Convert.ToDecimal(KILOS).ToString("###,##0.0") + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT192,1132^A0N,51,50^FH\\^FD" + SelectEstadoCarga + "^FS");
                //cBase.newFilaRow(newTabla, "texto", "^FT192,1132^A0N,51,50^FH\\^FD" + TIPO_RANGO + "^FS"); 
                cBase.newFilaRow(newTabla, "texto", "^FT54,1172^A0N,25,26^FH\\^FD" + PieEtiqueta + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT52,1132^A0N,51,40^FH\\^FD" + DESTINO + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO40,1074^GB751,0,1^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO40,1143^GB751,0,1^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO40,94^GB751,0,1^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO40,461^GB751,0,1^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO182,1074^GB0,68,1^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO239,1074^GB0,68,1^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO363,1074^GB0,68,1^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO577,1074^GB0,68,1^FS");
                cBase.newFilaRow(newTabla, "texto", "^FO40,807^GB751,0,1^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT456,1060^A0N,45,45^FH\\^FDPH: " + TIP_PARI_EXPO + "^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT499,860^A0N,45,45^FH\\^FDHAWB^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT367,524^A0N,56,55^FH\\^FDAWB^FS");

                //PALABRA TALMA
                cBase.newFilaRow(newTabla, "texto", "^FT714,183^A0N,31,45^FH\\^FDT^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT714,221^A0N,31,45^FH\\^FDA^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT714,259^A0N,31,45^FH\\^FDL^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT714,297^A0N,31,45^FH\\^FDM^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT714,335^A0N,31,45^FH\\^FDA^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT714,373^A0N,31,45^FH\\^FD^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT66,183^A0N,31,45^FH\\^FDT^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT66,221^A0N,31,45^FH\\^FDA^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT66,259^A0N,31,45^FH\\^FDL^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT66,297^A0N,31,45^FH\\^FDM^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT66,335^A0N,31,45^FH\\^FDA^FS");
                cBase.newFilaRow(newTabla, "texto", "^FT66,373^A0N,31,45^FH\\^FD^FS");

                cBase.newFilaRow(newTabla, "texto", "^FO352,1005^GB440,0,2^FS");
                cBase.newFilaRow(newTabla, "texto", "^LRY^FO43,811^GB307,0,263^FS^LRN");
                //cBase.newFilaRow(newTabla, "texto", "^LRY^FO600,32^GB176,0,65^FS^LRN");
                cBase.newFilaRow(newTabla, "texto", "^PQ1,0,1,Y^XZ");

                #endregion

            }

        }

        //private static System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
        private static StreamReader fileToPrint;
        private static Font printFont;

        private static void printArt(string Ruta)
        {
            try
            {
                System.Drawing.Printing.PrintDocument printDocument = new System.Drawing.Printing.PrintDocument();
                printDocument.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(printDocument1_PrintPage);

                fileToPrint = new System.IO.StreamReader(Ruta);
                printFont = new System.Drawing.Font("Arial", 10);

                printDocument.Print();
                printDocument.Dispose();
                fileToPrint.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float yPos = 0f;
            int count = 0;
            float leftMargin = e.MarginBounds.Left;
            float topMargin = e.MarginBounds.Top;
            string line = null;
            float linesPerPage = e.MarginBounds.Height / printFont.GetHeight(e.Graphics);
            while (count < linesPerPage)
            {
                line = fileToPrint.ReadLine();
                if (line == null)
                {
                    break;
                }
                yPos = topMargin + count * printFont.GetHeight(e.Graphics);
                e.Graphics.DrawString(line, printFont, Brushes.Black, leftMargin, yPos, new StringFormat());
                count++;
            }
            if (line != null)
            {
                e.HasMorePages = true;
            }

        }
        /*CONFIGURACION ADICIONAL */
        //Manual retorna el mismo valor
        public static decimal GetKilos(Decimal dValor, bool ManualEdit)
        {

            if (cBase.CO_NEGO == "EXP")
            {
                if (ManualEdit)
                {
                    return dValor;
                }
                if (dValor - Math.Round(Convert.ToDecimal(dValor)) == Convert.ToDecimal(0.5))
                    return Math.Round(Convert.ToDecimal(dValor)) + 1;
                else
                    return Math.Round(Convert.ToDecimal(dValor));
            }
            else
                return dValor;
        }
        /*CONFIGURACION ADICIONAL */
        public static decimal GetTara(Decimal dValor)
        {
            if (cBase.CO_NEGO == "EXP")
            {
                if (dValor - Math.Round(Convert.ToDecimal(dValor)) == Convert.ToDecimal(0.5))
                    return Math.Round(Convert.ToDecimal(dValor)) + 1;
                else
                    return Math.Round(Convert.ToDecimal(dValor));
            }
            else
                return dValor;

        }

        public static Dictionary<string, string> ToDictionary(this NameValueCollection col)
        {
            Dictionary<string, string> dict = new Dictionary<string, string>();
            foreach (var k in col.AllKeys)
            {
                dict.Add(k, col[k]);
            }
            return dict;
        }


    }
}
