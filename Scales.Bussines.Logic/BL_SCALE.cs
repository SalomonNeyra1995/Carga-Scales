using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DA = Scales.Data;
using BE = Scales.Bussines.Entity;

namespace Scales.Bussines.Logic
{
    public class BL_SCALE
    {
        /// <summary>
        /// Metodo Encargado de hacer la insersion de los datos antes de la impresion
        /// </summary>
        /// <param name="objScale">Parametros de entrada para la Impresion</param>
        /// <returns>Resultado del almacenamiento del metodo</returns>
        public BE.DbResult Insert(BE.BE_SCALE objScale)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            if (objScale.TP_CARG != null && objScale.TP_CARG.Trim() != "DGR")
            {
                objScale.TI_CLAS_EXPO = string.Empty;
            }
            //INI REQ Simplificacion de Transmisiones 4 - RASC
            //return _Ejecut.Insert(objScale);
            return _Ejecut.Insert_New(objScale);
            //FIN REQ Simplificacion de Transmisiones 4 - RASC
        }
        /// <summary>
        /// Metodo Encargado de hacer la actualización de la impresion
        /// </summary>
        /// <param name="objScale">Parametros de entrada para la actualizacion</param>
        /// <returns>Resultado del almacenamiento del metodo</returns>
        public BE.DbResult Update(BE.BE_SCALE objScale)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            if (objScale.TP_CARG != null && objScale.TP_CARG.Trim() != "DGR")
            {
                objScale.TI_CLAS_EXPO = string.Empty;
            }
            //INI REQ Simplificacion de Transmisiones 4 - RASC
            //return _Ejecut.Update(objScale);
            return _Ejecut.Update_New(objScale);
            //FIN REQ Simplificacion de Transmisiones 4 - RASC
        }
        /// <summary>
        /// Metodo Encargado de hacer la insersion Solo del grupo
        /// </summary>
        /// <param name="objScale">Solo se envia el Codigo de empresa y usuario </param>
        /// <returns>Resultado del almacenamiento del metodo</returns>
        public BE.DbResult InsertNull(BE.BE_SCALE objScale)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            return _Ejecut.InsertNull(objScale);
        }
        public BE.BE_SCALE Get_Scales_ID(String CO_EMPR, String NU_GROUP, String CO_NEGO)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            BE.BE_SCALE _Result;
            //INI REQ Simplificacion de Transmisiones 4 - RASC
            //_Result = _Ejecut.Get_Scales_ID(CO_EMPR, NU_GROUP, CO_NEGO);
            _Result = _Ejecut.Get_Scales_ID_New(CO_EMPR, NU_GROUP, CO_NEGO);
            //FIN REQ Simplificacion de Transmisiones 4 - RASC
            return _Result;
        }
        public List<BE.BE_SCALE> Get_Scales_ALL(String CO_EMPR, String CO_NEGO, String TI_FILT, String FI_INIC, String FI_FINA)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            List<BE.BE_SCALE> _Result;

            _Result = _Ejecut.Get_Scales_ALL(CO_EMPR,CO_NEGO, TI_FILT, FI_INIC, FI_FINA);

            return _Result;
        }
        /// <summary>
        /// Inserta el Log de Impresion del usuario
        /// </summary>
        /// <param name="objScale"></param>
        /// <returns></returns>
        public BE.DbResult Insert_Log_User_Impr(BE.BE_SCALE objScale)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            return _Ejecut.Insert_Log_User_Impr(objScale);
        }
        public List<BE.BE_SCALE> Get_Historial_Impresion(String CO_EMPR, String CO_NEGO, String NU_GROUP, String NU_GUIA_MADR, String NU_GUIA, String NU_MANI)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            List<BE.BE_SCALE> _Result;

            _Result = _Ejecut.Get_Historial_Impresion(CO_EMPR, CO_NEGO, NU_GROUP, NU_GUIA_MADR, NU_GUIA, NU_MANI);

            return _Result;
        }
        public BE.DbResult Get_Ultimo_Grupo(String CO_EMPR)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            BE.DbResult _Result;

            _Result = _Ejecut.Get_Ultimo_Grupo(CO_EMPR);

            return _Result;
        }

        public BE.BE_EXPO Get_Data_Expo(String ICO_EMPR, String ICO_NEGO, String INU_GUIA_MADR, String INU_GUIA)
        {
            try
            {
                return new DA.DA_SCALES().Get_Data_Expo(ICO_EMPR, ICO_NEGO, INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public BE.BE_ESTIMADO Get_Data_Estimado(String INU_GUIA_MADR, String INU_GUIA)
        {
            try
            {
                return new DA.DA_SCALES().Get_Data_Estimado(INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public BE.BE_ESTIMADO Get_Data_SHC(String INU_GUIA_MADR, String INU_GUIA)
        {
            try
            {
                return new DA.DA_SCALES().Get_Data_SHC(INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public BE.BE_SCALE Get_Data_GUIA(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA)
        {
            try
            {
                return new DA.DA_SCALES().Get_Data_GUIA(ICO_EMPR, ICO_NEGO, INU_MANI, INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public BE.BE_USER Get_Usuario_Hermes(String ICO_EMPR, String ICO_NEGO, String INU_MANI, String INU_GUIA_MADR, String INU_GUIA, String INU_GRUPO, String IIP, String ICOM)
        {
            try
            {
                return new DA.DA_SCALES().Get_Usuario_Hermes(ICO_EMPR, ICO_NEGO, INU_MANI, INU_GUIA_MADR, INU_GUIA, INU_GRUPO, IIP, ICOM);
            }catch(Exception ex)
            {
                throw ex;
            }
        }

        public BE.DbResult TimeClose(String CO_EMPR)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            BE.DbResult _Result;

            _Result = _Ejecut.TimeClose(CO_EMPR);

            return _Result;
        }
        public BE.BE_INIC CargaInicial(BE.BE_INIC _BE_INIC)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            BE.BE_INIC _Result;

            _Result = _Ejecut.CargaInicial(_BE_INIC);

            return _Result;
        }
        public BE.BE_USER Get_Rol_User(BE.BE_USER _BE_USER)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            BE.BE_USER _Result;

            _Result = _Ejecut.Get_Rol_User(_BE_USER);

            return _Result;
        }

        public BE.DbResult Get_fecha_Impr(string CO_EMPR, string NU_GROUP, string CO_NEGO, string NU_MANI, string NU_GUIA_MADR, string NU_GUIA_HIJA)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            BE.DbResult _Result;

            _Result = _Ejecut.Get_fecha_Impr(CO_EMPR, NU_GROUP, CO_NEGO, NU_MANI, NU_GUIA_MADR, NU_GUIA_HIJA);

            return _Result;
        }

        public BE.BE_SCALE Get_Data_GUIA_TRANS(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA)
        {
            try
            {
                return new DA.DA_SCALES().Get_Data_GUIA_TRANS(ICO_EMPR, ICO_NEGO, INU_MANI, INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public BE.DbResult ValidacionBD(BE.BE_SCALE objScale)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            return _Ejecut.ValidacionBD(objScale);
        }

        public BE.DbResult InsertLogValidacion(BE.BE_SCALE objScale, string de_respuesta, string de_comentario)
        {
            DA.DA_SCALES _Ejecut = new DA.DA_SCALES();
            return _Ejecut.InsertLogValidacion(objScale,de_respuesta,de_comentario);
        }

    }
}

