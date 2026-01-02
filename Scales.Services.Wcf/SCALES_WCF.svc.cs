using System;
using System.Collections.Generic;
using System.Text;
using BE = Scales.Bussines.Entity;
using BL = Scales.Bussines.Logic;

namespace Scales.Services.Wcf
{
    // NOTA: puede usar el comando "Rename" del menú "Refactorizar" para cambiar el nombre de clase "SCALES_WCF" en el código, en svc y en el archivo de configuración a la vez.
    public class SCALES_WCF : ISCALES_WCF
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public void DoWork()
        {
        }

        public BE.DbResult Insert(BE.BE_SCALE objScale)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.DbResult _Result = new BE.DbResult();

                _Result = _Ejecut.Insert(objScale);
                try
                {//PERMITE VALIDAR SI LA GUIA QUE SE ENVÍO ES LA MISMA QUE SE RETORNA
                    /*log.Debug("NU_GUIA_MADR= " + objScale.NU_GUIA_MADR + " |NU_GUIA= " + objScale.NU_GUIA
                         + " |KG_RECI= " + objScale.KG_RECI + " |IP_BALZ= " + objScale.IP_BALZ
                         + " |_CO_ENTI_LINE= " + objScale.CO_ENTI_LINE + " |NU_GRUPO= " + _Result.Message);
                    if (_Result.Value.Equals("1"))
                    {
                        String[] data = _Result.Message.Split('|');
                        if (data.Length > 2 && !data[2].Equals(objScale.NU_GUIA_MADR))
                        {
                            log.Debug("RECIBIDO NU_GUIA_MADR: " + objScale.NU_GUIA_MADR
                                + " |DEVUELTO: " + _Result.Message);
                        }
                    }*/
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        //INI REQ Simplificacion de Transmisiones 4 - RASC
        //FIN REQ Simplificacion de Transmisiones 4 - RASC
        public BE.DbResult Update(BE.BE_SCALE objScale)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                return _Ejecut.Update(objScale);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        public BE.DbResult InsertNull(BE.BE_SCALE objScale)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                return _Ejecut.InsertNull(objScale);
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        public BE.BE_SCALE Get_Scales_ID(String CO_EMPR, String NU_GROUP, String CO_NEGO)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.BE_SCALE _Result;
                _Result = _Ejecut.Get_Scales_ID(CO_EMPR, NU_GROUP, CO_NEGO);
                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        public List<BE.BE_SCALE> Get_Scales_ALL(String CO_EMPR, String CO_NEGO, String TI_FILT, String FI_INIC, String FI_FINA)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                List<BE.BE_SCALE> _Result;

                _Result = _Ejecut.Get_Scales_ALL(CO_EMPR, CO_NEGO, TI_FILT, FI_INIC, FI_FINA);

                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        public List<BE.BE_SCALE> Get_Scales_ALL_2(String CO_EMPR, String CO_NEGO, String TI_FILT, String FI_INIC, String FI_FINA, out BE.DbResult _Respu)
        {
            _Respu = new BE.DbResult();
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                List<BE.BE_SCALE> _Result;

                _Result = _Ejecut.Get_Scales_ALL(CO_EMPR, CO_NEGO, TI_FILT, FI_INIC, FI_FINA);
                _Respu.Value = "1";
                _Respu.Message = "OK";
                return _Result;
            }
            catch (Exception ex)
            {
                _Respu.Value = "-1";
                _Respu.Message = ex.Message;
                return new List<BE.BE_SCALE>();
                //throw new ArgumentException(ex.Message);
            }
        }

        public BE.DbResult Insert_Log_User_Impr(BE.BE_SCALE objScale)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.DbResult _Result = new BE.DbResult();

                _Result = _Ejecut.Insert_Log_User_Impr(objScale);
                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        public List<BE.BE_SCALE> Get_Historial_Impresion(String CO_EMPR, String CO_NEGO, String NU_GROUP, String NU_GUIA_MADR, String NU_GUIA, String NU_MANI, out BE.DbResult _Respu)
        {
            _Respu = new BE.DbResult();
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                List<BE.BE_SCALE> _Result;

                _Result = _Ejecut.Get_Historial_Impresion(CO_EMPR, CO_NEGO, NU_GROUP, NU_GUIA_MADR, NU_GUIA, NU_MANI);
                _Respu.Value = "1";
                _Respu.Message = "OK";
                return _Result;
            }
            catch (Exception ex)
            {
                _Respu.Value = "-1";
                _Respu.Message = ex.Message;
                return new List<BE.BE_SCALE>();
                //throw new ArgumentException(ex.Message);
            }
        }
        public BE.DbResult Get_Ultimo_Grupo(String CO_EMPR)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.DbResult _Result;

                _Result = _Ejecut.Get_Ultimo_Grupo(CO_EMPR);

                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        /**
         * @AUTHOR MLUYO
         * @DATE 26/04/2018
         * @NOTE Solicitud de expo para obtener la información del exportador en las etiquetas
         * **/
        public BE.BE_EXPO Get_Data_Expo(String ICO_EMPR, String ICO_NEGO, String INU_GUIA_MADR, String INU_GUIA)
        {
            try
            {
                return new BL.BL_SCALE().Get_Data_Expo(ICO_EMPR, ICO_NEGO, INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                return new BE.BE_EXPO();
                //throw new ArgumentException(ex.Message);
            }
        }
        /**
         * @AUTHOR ITASSO
         * @DATE 20/05/2022
         * @NOTE Obtiene datos de grupos existentes para la guia
         * **/
        public BE.BE_SCALE Get_Data_GUIA(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA)
        {
            try
            {
                return new BL.BL_SCALE().Get_Data_GUIA(ICO_EMPR, ICO_NEGO, INU_MANI, INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                return new BE.BE_SCALE();
                //throw new ArgumentException(ex.Message);
            }
        }

        /**
        * @AUTHOR jsanchez
        * @DATE 22/03/2022
        * @NOTE Solicitud de datos para obtener los pesos y bultos estimados 
        * **/

        public BE.BE_ESTIMADO Get_Data_Estimado(String INU_GUIA_MADR, String INU_GUIA)
        {
            try
            {
                return new BL.BL_SCALE().Get_Data_Estimado(INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                return new BE.BE_ESTIMADO();
                //throw new ArgumentException(ex.Message);
            }
        }




        /**
        * @AUTHOR jsanchez
        * @DATE 22/03/2022
        * @NOTE Solicitud de datos para obtener los pesos y bultos estimados 
        * **/

        public BE.BE_ESTIMADO Get_Data_SHC(String INU_GUIA_MADR, String INU_GUIA)
        {
            try
            {
                return new BL.BL_SCALE().Get_Data_SHC(INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                return new BE.BE_ESTIMADO();
                //throw new ArgumentException(ex.Message);
            }
        }



        /**
         * @AUTHOR MLUYO
         * @DATE 17/12/2019
         * @NOTE Solicitud de expo para obtener la información del exportador en las etiquetas
         * **/
        public BE.BE_USER Get_Usuario_Hermes(String ICO_EMPR, String ICO_NEGO, String INU_MANI, String INU_GUIA_MADR, String INU_GUIA, String INU_GRUPO, String IIP, String ICOM)
        {
            try
            {
                return new BL.BL_SCALE().Get_Usuario_Hermes(ICO_EMPR, ICO_NEGO, INU_MANI, INU_GUIA_MADR, INU_GUIA, INU_GRUPO, IIP, ICOM);
            }
            catch (Exception ex)
            {
                return new BE.BE_USER();
            }
        }

        public BE.DbResult TimeClose(String CO_EMPR)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.DbResult _Result;

                _Result = _Ejecut.TimeClose(CO_EMPR);

                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        public BE.BE_INIC CargaInicial(BE.BE_INIC _BE_INIC)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.BE_INIC _Result;

                _Result = _Ejecut.CargaInicial(_BE_INIC);

                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }
        public BE.BE_USER Get_Rol_User(BE.BE_USER _BE_USER)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.BE_USER _Result;

                _Result = _Ejecut.Get_Rol_User(_BE_USER);

                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }

        }

        //Validacion DUA - EXPO
        public decimal RegistrarValidaDua(List<string> arrParametros)
        {
            try
            {
                BL.BL_VALIDA_DUA _Ejecut = new BL.BL_VALIDA_DUA();
                decimal _Result;

                _Result = _Ejecut.RegistrarValidaDua(arrParametros);

                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }

        }

        public void UpdateValidaDua(List<string> arrParametros)
        {
            try
            {
                BL.BL_VALIDA_DUA _Ejecut = new BL.BL_VALIDA_DUA();

                _Ejecut.UpdateValidaDua(arrParametros);

            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }

        }

        public string ObtenerGetValidaDua(List<string> arrParametros)
        {
            try
            {
                BL.BL_VALIDA_DUA _Ejecut = new BL.BL_VALIDA_DUA();
                string _Result;

                _Result = _Ejecut.ObtenetGetValidaDua(arrParametros);

                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }

        }

        public string GetValidaRol(string codUsuario)
        {
            try
            {
                BL.BL_VALIDA_DUA _Ejecut = new BL.BL_VALIDA_DUA();
                string _Result;

                _Result = _Ejecut.GetValidaRol(codUsuario);

                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }

        }
        //Fin Valida DUA - EXPO

        public BE.DbResult Get_fecha_Impr(string CO_EMPR, string NU_GROUP, string CO_NEGO, string NU_MANI, string NU_GUIA_MADR, string NU_GUIA_HIJA)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.DbResult _Result;

                _Result = _Ejecut.Get_fecha_Impr(CO_EMPR, NU_GROUP, CO_NEGO, NU_MANI, NU_GUIA_MADR, NU_GUIA_HIJA);

                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        public BE.DbResult EnvioMail()
        {
            BE.DbResult resultado = new BE.DbResult();
            try
            {
                var correo = new System.Net.Mail.MailMessage();

                var mEnviador = new System.Net.Mail.MailAddress("avisos.llegada@talma.com.pe", "Talmanet", Encoding.UTF8);

                correo.Sender = mEnviador;
                correo.From = mEnviador;

                correo.Subject = "BLOQUEO AUTOMATICO C) COLOCACION DE MARCAS Y SEÑALES";
                correo.IsBodyHtml = true;

                correo.To.Add("Jimmy.Sanchez@talma.com.pe");
                correo.To.Add("ivan.tasso@talma.com.pe");
                correo.To.Add("frank.gonzales@talma.com.pe");

                correo.BodyEncoding = System.Text.Encoding.UTF8;

                //correo.Body = EnvioMails.CuerpoMail(plantilla, objHandling);

                //correo.Priority = System.Net.Mail.MailPriority.Normal;

                //EnvioMails.EnviaMail(correo);

            }
            catch (Exception ex)
            {
                resultado.Message = ex.Message;
                resultado.Value = "ERR";
            }
            return resultado;
        }

        /**
        * @AUTHOR YAC
        * @DATE 16/09/2022
        * @NOTE Obtiene dato de la Guia de Transmision
        * **/
        public BE.BE_SCALE Get_Data_GUIA_TRANS(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA)
        {
            try
            {
                return new BL.BL_SCALE().Get_Data_GUIA_TRANS(ICO_EMPR, ICO_NEGO, INU_MANI, INU_GUIA_MADR, INU_GUIA);
            }
            catch (Exception ex)
            {
                return new BE.BE_SCALE();
                //throw new ArgumentException(ex.Message);
            }
        }

        public BE.DbResult ValidacionBD(BE.BE_SCALE objScale)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.DbResult _Result = new BE.DbResult();

                _Result = _Ejecut.ValidacionBD(objScale);
                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        public BE.DbResult InsertLogValidacion(BE.BE_SCALE objScale, string de_respuesta, string de_comentario)
        {
            try
            {
                BL.BL_SCALE _Ejecut = new BL.BL_SCALE();
                BE.DbResult _Result = new BE.DbResult();

                _Result = _Ejecut.InsertLogValidacion(objScale,de_respuesta,de_comentario);
                return _Result;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

    }
}
