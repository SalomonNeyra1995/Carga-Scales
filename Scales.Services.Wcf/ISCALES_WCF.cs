using System;
using System.Collections.Generic;
using System.ServiceModel;
using BE = Scales.Bussines.Entity;
using System.Collections;

namespace Scales.Services.Wcf
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de interfaz "ISCALES_WCF" en el código y en el archivo de configuración a la vez.
    [ServiceContract]
    public interface ISCALES_WCF
    {
        [OperationContract]
        void DoWork();
        [OperationContract]
        BE.DbResult Insert(BE.BE_SCALE objScale);
        [OperationContract]
        BE.DbResult Update(BE.BE_SCALE objScale);
        [OperationContract]
        BE.DbResult InsertNull(BE.BE_SCALE objScale);
        [OperationContract]
        BE.BE_SCALE Get_Scales_ID(String CO_EMPR, String NU_GROUP, String CO_NEGO);
        [OperationContract]
        List<BE.BE_SCALE> Get_Scales_ALL(String CO_EMPR,String CO_NEGO, String TI_FILT, String FI_INIC, String FI_FINA);
        [OperationContract]
        List<BE.BE_SCALE> Get_Scales_ALL_2(String CO_EMPR, String CO_NEGO, String TI_FILT, String FI_INIC, String FI_FINA, out  BE.DbResult _Respu);
        [OperationContract]
        BE.DbResult Insert_Log_User_Impr(BE.BE_SCALE objScale);
        [OperationContract]
        List<BE.BE_SCALE> Get_Historial_Impresion(String CO_EMPR, String CO_NEGO, String NU_GROUP, String NU_GUIA_MADR, String NU_GUIA, String NU_MANI, out BE.DbResult _Respu);
        [OperationContract]
        BE.DbResult Get_Ultimo_Grupo(String CO_EMPR);
        [OperationContract]
        BE.BE_USER Get_Usuario_Hermes(String ICO_EMPR, String ICO_NEGO, String INU_MANI, String INU_GUIA_MADR, String INU_GUIA, String INU_GRUPO, String IIP, String ICOM);
        [OperationContract]
        BE.BE_EXPO Get_Data_Expo(String ICO_EMPR, String ICO_NEGO, String INU_GUIA_MADR, String INU_GUIA);
        [OperationContract]
        BE.BE_ESTIMADO Get_Data_Estimado(String INU_GUIA_MADR, String INU_GUIA);

        [OperationContract]
        BE.BE_ESTIMADO Get_Data_SHC(String INU_GUIA_MADR, String INU_GUIA);

        [OperationContract]
        BE.BE_SCALE Get_Data_GUIA(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA);
        [OperationContract]
        BE.DbResult TimeClose(String CO_EMPR);
        [OperationContract]
        BE.BE_INIC CargaInicial(BE.BE_INIC _BE_INIC);
        [OperationContract]
        BE.BE_USER Get_Rol_User(BE.BE_USER _BE_USER);
        [OperationContract]
        decimal RegistrarValidaDua(List<string> arrParametros);
        [OperationContract]
        string ObtenerGetValidaDua(List<string> arrParametros);
        [OperationContract]
        void UpdateValidaDua(List<string> arrParametros);
        [OperationContract]
        string GetValidaRol(string codUsuario);

        [OperationContract]
        BE.DbResult Get_fecha_Impr(string CO_EMPR, string NU_GROUP, string CO_NEGO, string NU_MANI, string NU_GUIA_MADR, string NU_GUIA_HIJA);

        [OperationContract]
        BE.BE_SCALE Get_Data_GUIA_TRANS(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA);

        [OperationContract]
        BE.DbResult ValidacionBD(BE.BE_SCALE objScale);

        [OperationContract]
        BE.DbResult InsertLogValidacion(BE.BE_SCALE objScale, string de_respuesta, string de_comentario);
    }
}
