using Scales.Helper;
using System;
using System.Collections.Generic;

namespace Scales.Windows.Popup
{
    //@01-02-208
    //ES SOLO USADO PARA EL CASO DE IMPO
    //REVISAR EL TIPO DE CARGA (TI_CARG), DEBERIA ENVIARSE EN DESCRIPCION. ESTO DEBE HACERSE AL MISMO TIEMPO CON EL CAMBIO EN EL PROCEDURE
    //PKG_GRUPO_HERMES.USP_INS_GRUPO_HERMES
    public partial class frmHistorialImpresion : Telerik.WinControls.UI.RadForm
    {
        public frmHistorialImpresion()
        {
            InitializeComponent();
        }
        public String NU_HIR;
        public String TipCarga;
        public String NU_GROUP;
        public String NU_GUIA_MADR;
        public String NU_GUIA;
        public String NU_MANI;
        //public String DesTipCarga;//REVISAR SI ES UTIL
        public String Edit;
        private void frmIMPO_TipEnvio_Load(object sender, EventArgs e)
        {
            //SE CUMPLE AL EDITAR
            Buscar(NU_GROUP, NU_GUIA_MADR, NU_GUIA, NU_MANI);

        }

        public void Buscar(String NU_GROUP, String NU_GUIA_MADR, String NU_GUIA, String NU_MANI)
        {

            String Mensaje = "";

            if (NU_GROUP.Length == 0)
                Mensaje = "- Ingrese el Grupo.\n";
            if (NU_GUIA_MADR.Length == 0)
                Mensaje = "- Ingrese la Guía madre.\n";
            if (NU_GUIA.Length == 0)
                Mensaje = Mensaje + "- Ingrese la Guía Hija.";

            if (Mensaje.Length > 0)
            {
                cBase.MostrarMensaje(Mensaje, cBase.TipMensaje.Error);
                return;
            }


            SCALES_WCF.BE_SCALE _Filtros = new SCALES_WCF.BE_SCALE();
            SCALES_WCF.SCALES_WCFClient _Eject = new SCALES_WCF.SCALES_WCFClient();
            SCALES_WCF.DbResult _Result = new SCALES_WCF.DbResult();
            String CO_NEGO = cBase.CO_NEGO;// (cBase.GetNegocio() == cBase.TipNegocio.IMPORTACIONES ? "IMP" : "EXP");

            /*##### WCF #####*/
            ElasticInstance.LogStartTransaction("Get_Historial_Impresion",
                new Dictionary<string, string> {
                        { "cBase.CO_EMPR", cBase.CO_EMPR } , { "CO_NEGO", CO_NEGO } ,
                        { "NU_GROUP", NU_GROUP } , { "NU_GUIA_MADR", NU_GUIA_MADR } ,
                        { "NU_GUIA", NU_GUIA } , { "NU_MANI", NU_MANI } ,
                }
            );
            var _Lista = _Eject.Get_Historial_Impresion(cBase.CO_EMPR, CO_NEGO, NU_GROUP, NU_GUIA_MADR, NU_GUIA, NU_MANI, out _Result);
            ElasticInstance.LogEndTransaction();

            if (_Result.Value == "-1")
            {
                cBase.MostrarMensaje(_Result.Message, cBase.TipMensaje.Exclamation);
                return;
            }
            if (_Lista.Length == 0)
            {
                cBase.MostrarMensaje("No se encontró registros", cBase.TipMensaje.Exclamation);
                this.Close();
                return;
            }
            rgvDatos.DataSource = _Lista;

        }

    }
}
