using System;
using System.Collections.Generic;
using System.Data;
using BE = Scales.Bussines.Entity;
using System.Collections;
using Oracle.ManagedDataAccess.Client;
using System.Configuration;
using cales.Data.Configuration;

namespace Scales.Data
{
    public class DA_SCALES : Instance.ConnectionManager
    {
       private static string db_BaseDatos2;
        private static string package = "PKG_GRUPO_HERMES.";

        public DA_SCALES()
        {
            db_BaseDatos2 = ConfigurationManager.ConnectionStrings["BD_CONECTION"].ConnectionString; 
        }

        /// <summary>
        /// Insertamos los datos de la Impresion
        /// a las tablas temporales
        /// </summary>
        /// <param name="objScale">parametros a almacenar </param>
        /// <returns>resultado de la insercion</returns>
        public BE.DbResult Insert(BE.BE_SCALE objScale)
        {
            BE.DbResult _result = new BE.DbResult();

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {
                OracleCommand command = new OracleCommand(package + "USP_INS_GRUPO_HERMES", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = (objScale.CO_EMPR == null ? (object)"" : objScale.CO_EMPR);
                command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = (objScale.NU_GUIA_MADR == null ? (object)"" : objScale.NU_GUIA_MADR);
                command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value = (objScale.NU_GUIA == null ? (object)"" : objScale.NU_GUIA);
                command.Parameters.Add("IDI_DEST", OracleDbType.Varchar2).Value = (objScale.DI_DEST == null ? (object)"" : objScale.DI_DEST);
                command.Parameters.Add("IDE_FILE", OracleDbType.Varchar2).Value = (objScale.DE_FILE == null ? (object)"" : objScale.DE_FILE);
                command.Parameters.Add("IDE_PATH", OracleDbType.Varchar2).Value = (objScale.DE_PATH == null ? (object)"" : objScale.DE_PATH);
                command.Parameters.Add("INU_BULT", OracleDbType.Int32).Value = (objScale.NU_BULT);
                command.Parameters.Add("IDE_CONS", OracleDbType.Varchar2).Value = (objScale.DE_CONS == null ? (object)"" : objScale.DE_CONS);
                command.Parameters.Add("INU_MANI", OracleDbType.Varchar2).Value = (objScale.NU_MANI == null ? (object)"" : objScale.NU_MANI);
                command.Parameters.Add("IDE_PUER", OracleDbType.Varchar2).Value = (objScale.DE_PUER == null ? (object)"" : objScale.DE_PUER);
                command.Parameters.Add("IKG_RECI", OracleDbType.Decimal).Value = (objScale.KG_RECI);
                command.Parameters.Add("ITP_TARA", OracleDbType.Varchar2).Value = (objScale.TP_TARA == null ? (object)"" : objScale.TP_TARA);
                command.Parameters.Add("ITP_CARG", OracleDbType.Varchar2).Value = (objScale.TP_CARG == null ? (object)"" : objScale.TP_CARG);
                command.Parameters.Add("IST_CARG", OracleDbType.Varchar2).Value = (objScale.ST_CARG == null ? (object)"" : objScale.ST_CARG);
                command.Parameters.Add("ITP_PARI", OracleDbType.Varchar2).Value = (objScale.TP_PARI == null ? (object)"" : objScale.TP_PARI);
                command.Parameters.Add("INO_USER_CREA", OracleDbType.Varchar2).Value = (objScale.NO_USER_CREA == null ? (object)"" : objScale.NO_USER_CREA);
                command.Parameters.Add("INU_PUER_COM", OracleDbType.Varchar2).Value = (objScale.NU_PUER_COM == null ? (object)"" : objScale.NU_PUER_COM);
                command.Parameters.Add("IKG_TARA", OracleDbType.Varchar2).Value = (objScale.KG_TARA == null ? (object)"" : objScale.KG_TARA);
                command.Parameters.Add("INU_GUIA_REF", OracleDbType.Varchar2).Value = (objScale.NU_GUIA_REF == null ? (object)"" : objScale.NU_GUIA_REF);
                command.Parameters.Add("IES_PAQU", OracleDbType.Varchar2).Value = (objScale.ES_PAQUE == null ? (object)"" : objScale.ES_PAQUE);
                command.Parameters.Add("IIP_BALZ", OracleDbType.Varchar2).Value = (objScale.IP_BALZ == null ? (object)"" : objScale.IP_BALZ);
                command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value = (objScale.CO_NEGO == null ? (object)"" : objScale.CO_NEGO);
                command.Parameters.Add("ICO_TERM", OracleDbType.Varchar2).Value = (objScale.CO_TERM == null ? (object)"" : objScale.CO_TERM);
                command.Parameters.Add("ICO_PARI", OracleDbType.Varchar2).Value = (objScale.CO_PARI == null ? (object)"" : objScale.CO_PARI);
                command.Parameters.Add("ITI_CLAS_EXPO", OracleDbType.Varchar2).Value = (objScale.TI_CLAS_EXPO == null ? (object)"" : objScale.TI_CLAS_EXPO);//NULL
                command.Parameters.Add("ITI_CARG", OracleDbType.Varchar2).Value = (objScale.TI_CARG == null ? (object)"" : objScale.TI_CARG);
                command.Parameters.Add("IES_TRAN_BORD", OracleDbType.Varchar2).Value = (objScale.ES_TRAN_BORD == null ? (object)"" : objScale.ES_TRAN_BORD);
                command.Parameters.Add("ITI_RANGO", OracleDbType.Varchar2).Value = (objScale.TI_RANGO == null ? (object)"" : objScale.TI_RANGO);
                command.Parameters.Add("IBLOQUEO_IRM", OracleDbType.Varchar2).Value = (objScale.BLOQUEO_IRM == null ? (object)"NO" : objScale.BLOQUEO_IRM);
                //RESULTADO
                command.Parameters.Add("VALOR", OracleDbType.Decimal, 20).Direction = ParameterDirection.Output;
                command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;
                try
                {
                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();
                }
                catch (Exception ex)
                {
                    _result.Message = ex.Message;
                    _result.Value = "-1";
                    Console.WriteLine(ex.Message);
                }
            }
            return _result;
        }
        //INI REQ Simplificacion de Transmisiones 4 - RASC
        public BE.DbResult Insert_New(BE.BE_SCALE objScale)
        {
            BE.DbResult _result = new BE.DbResult();

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {
                OracleCommand command = new OracleCommand(package + "USP_INS_GRUPO_HERMES_V2", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = (objScale.CO_EMPR == null ? (object)"" : objScale.CO_EMPR);
                command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = (objScale.NU_GUIA_MADR == null ? (object)"" : objScale.NU_GUIA_MADR);
                command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value = (objScale.NU_GUIA == null ? (object)"" : objScale.NU_GUIA);
                command.Parameters.Add("IDI_DEST", OracleDbType.Varchar2).Value = (objScale.DI_DEST == null ? (object)"" : objScale.DI_DEST);
                command.Parameters.Add("IDE_FILE", OracleDbType.Varchar2).Value = (objScale.DE_FILE == null ? (object)"" : objScale.DE_FILE);
                command.Parameters.Add("IDE_PATH", OracleDbType.Varchar2).Value = (objScale.DE_PATH == null ? (object)"" : objScale.DE_PATH);
                command.Parameters.Add("INU_BULT", OracleDbType.Int32).Value = (objScale.NU_BULT);
                command.Parameters.Add("IDE_CONS", OracleDbType.Varchar2).Value = (objScale.DE_CONS == null ? (object)"" : objScale.DE_CONS);
                command.Parameters.Add("INU_MANI", OracleDbType.Varchar2).Value = (objScale.NU_MANI == null ? (object)"" : objScale.NU_MANI);
                command.Parameters.Add("IDE_PUER", OracleDbType.Varchar2).Value = (objScale.DE_PUER == null ? (object)"" : objScale.DE_PUER);
                command.Parameters.Add("IKG_RECI", OracleDbType.Decimal).Value = (objScale.KG_RECI);
                command.Parameters.Add("ITP_TARA", OracleDbType.Varchar2).Value = (objScale.TP_TARA == null ? (object)"" : objScale.TP_TARA);
                command.Parameters.Add("ITP_CARG", OracleDbType.Varchar2).Value = (objScale.TP_CARG == null ? (object)"" : objScale.TP_CARG);
                command.Parameters.Add("IST_CARG", OracleDbType.Varchar2).Value = (objScale.ST_CARG == null ? (object)"" : objScale.ST_CARG);
                command.Parameters.Add("ITP_PARI", OracleDbType.Varchar2).Value = (objScale.TP_PARI == null ? (object)"" : objScale.TP_PARI);
                command.Parameters.Add("INO_USER_CREA", OracleDbType.Varchar2).Value = (objScale.NO_USER_CREA == null ? (object)"" : objScale.NO_USER_CREA);
                command.Parameters.Add("INU_PUER_COM", OracleDbType.Varchar2).Value = (objScale.NU_PUER_COM == null ? (object)"" : objScale.NU_PUER_COM);
                command.Parameters.Add("IKG_TARA", OracleDbType.Varchar2).Value = (objScale.KG_TARA == null ? (object)"" : objScale.KG_TARA);
                command.Parameters.Add("INU_GUIA_REF", OracleDbType.Varchar2).Value = (objScale.NU_GUIA_REF == null ? (object)"" : objScale.NU_GUIA_REF);
                command.Parameters.Add("IES_PAQU", OracleDbType.Varchar2).Value = (objScale.ES_PAQUE == null ? (object)"" : objScale.ES_PAQUE);
                command.Parameters.Add("IIP_BALZ", OracleDbType.Varchar2).Value = (objScale.IP_BALZ == null ? (object)"" : objScale.IP_BALZ);
                command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value = (objScale.CO_NEGO == null ? (object)"" : objScale.CO_NEGO);
                command.Parameters.Add("ICO_TERM", OracleDbType.Varchar2).Value = (objScale.CO_TERM == null ? (object)"" : objScale.CO_TERM);
                command.Parameters.Add("ICO_PARI", OracleDbType.Varchar2).Value = (objScale.CO_PARI == null ? (object)"" : objScale.CO_PARI);
                command.Parameters.Add("ITI_CLAS_EXPO", OracleDbType.Varchar2).Value = (objScale.TI_CLAS_EXPO == null ? (object)"" : objScale.TI_CLAS_EXPO);//NULL
                command.Parameters.Add("ITI_CARG", OracleDbType.Varchar2).Value = (objScale.TI_CARG == null ? (object)"" : objScale.TI_CARG);
                command.Parameters.Add("IES_TRAN_BORD", OracleDbType.Varchar2).Value = (objScale.ES_TRAN_BORD == null ? (object)"" : objScale.ES_TRAN_BORD);
                command.Parameters.Add("ITI_RANGO", OracleDbType.Varchar2).Value = (objScale.TI_RANGO == null ? (object)"" : objScale.TI_RANGO);
                command.Parameters.Add("IBLOQUEO_IRM", OracleDbType.Varchar2).Value = (objScale.BLOQUEO_IRM == null ? (object)"NO" : objScale.BLOQUEO_IRM);
                command.Parameters.Add("ISIN_ETI_HOU", OracleDbType.Varchar2).Value = (objScale.SIN_ETI_HOU == null ? (object)"NO" : objScale.SIN_ETI_HOU);
                //RESULTADO
                command.Parameters.Add("VALOR", OracleDbType.Decimal, 20).Direction = ParameterDirection.Output;
                command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;
                try
                {
                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();
                }
                catch (Exception ex)
                {
                    _result.Message = ex.Message;
                    _result.Value = "-1";
                    Console.WriteLine(ex.Message);
                }
            }
            return _result;
        }
        //FIN REQ Simplificacion de Transmisiones 4 - RASC

        /// <summary>
        /// Actulizamos los datos de la impresion
        /// </summary>
        /// <param name="objScale">Parametros a actualizar</param>
        /// <returns>Resultado de la actualizacion</returns>
        public BE.DbResult Update(BE.BE_SCALE objScale)
        {
            BE.DbResult _result = new BE.DbResult();
            try
            {
                using (OracleConnection conn = new OracleConnection(db_BaseDatos2))
                {
                    OracleCommand command = new OracleCommand("PKG_GRUPO_HERMES.USP_UPD_GRUPO_HERMES", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;
                    //PARAMETROS DE ENTRADA
                    command.Parameters.Clear();
                    command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = objScale.CO_EMPR;//varchar 50
                    command.Parameters.Add("INU_GROUP", OracleDbType.Varchar2).Value = objScale.NU_GROUP;//varchar 50
                    command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value =  objScale.NU_GUIA_MADR;//varchar 50
                    command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value =  objScale.NU_GUIA;//varchar 50
                    command.Parameters.Add("IDI_DEST", OracleDbType.Varchar2).Value =  objScale.DI_DEST;//varchar 100
                    command.Parameters.Add("IDE_FILE", OracleDbType.Varchar2).Value =  objScale.DE_FILE;//varchar 500
                    command.Parameters.Add("IDE_PATH", OracleDbType.Varchar2).Value =  objScale.DE_PATH;//varchar 500
                    command.Parameters.Add("INU_BULT", OracleDbType.Decimal).Value = objScale.NU_BULT;//number 10
                    command.Parameters.Add("IDE_CONS", OracleDbType.Varchar2).Value =  objScale.DE_CONS;//varchar 500
                    command.Parameters.Add("INU_MANI", OracleDbType.Varchar2).Value =  objScale.NU_MANI;//varchar 50
                    command.Parameters.Add("IDE_PUER", OracleDbType.Varchar2).Value =  objScale.DE_PUER;//varchar 50
                    command.Parameters.Add("IKG_RECI", OracleDbType.Decimal).Value = objScale.KG_RECI;//number 10,2 - ocasionaba error
                    command.Parameters.Add("ITP_TARA", OracleDbType.Varchar2).Value =  objScale.TP_TARA;//varchar 200
                    command.Parameters.Add("ITP_CARG", OracleDbType.Varchar2).Value =  objScale.TP_CARG;//varchar 200
                    command.Parameters.Add("IST_CARG", OracleDbType.Varchar2).Value =  objScale.ST_CARG;//varchar 200
                    command.Parameters.Add("ITP_PARI", OracleDbType.Varchar2).Value =  objScale.TP_PARI;//varchar 200
                    command.Parameters.Add("INO_USER_MODI", OracleDbType.Varchar2).Value =  objScale.NO_USER_MODI;//varchar 200
                    command.Parameters.Add("INU_PUER_COM", OracleDbType.Varchar2).Value =  objScale.NU_PUER_COM;//varchar 50
                    command.Parameters.Add("IKG_TARA", OracleDbType.Varchar2).Value =  objScale.KG_TARA;//varchar 20
                    command.Parameters.Add("INU_GUIA_REF", OracleDbType.Varchar2).Value =  objScale.NU_GUIA_REF;//varchar 20
                    command.Parameters.Add("IES_PAQU", OracleDbType.Varchar2).Value =  objScale.ES_PAQUE;//varchar 20
                    command.Parameters.Add("IIP_BALZ", OracleDbType.Varchar2).Value =  objScale.IP_BALZ;//varchar 200
                    command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value =  objScale.CO_NEGO;//varchar 50
                    command.Parameters.Add("ICO_TERM", OracleDbType.Varchar2).Value =  objScale.CO_TERM;//varchar 50
                    command.Parameters.Add("ICO_PARI", OracleDbType.Varchar2).Value =  objScale.CO_PARI;//varchar 50
                    command.Parameters.Add("ITI_CLAS_EXPO", OracleDbType.Varchar2).Value =  objScale.TI_CLAS_EXPO;//varchar 20
                    command.Parameters.Add("ITI_CARG", OracleDbType.Varchar2).Value =  objScale.TI_CARG;//varchar 50
                    command.Parameters.Add("IES_TRAN_BORD", OracleDbType.Varchar2).Value =  objScale.ES_TRAN_BORD;//varchar 50
                    command.Parameters.Add("ITI_RANGO", OracleDbType.Varchar2).Value =  objScale.TI_RANGO;//varchar 50
                    command.Parameters.Add("IBLOQUEO_IRM", OracleDbType.Varchar2).Value =  objScale.BLOQUEO_IRM;//varchar 51

                    command.Parameters.Add("VALOR", OracleDbType.Decimal, 20).Direction = ParameterDirection.Output;
                    command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;
                    
                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();

                }
                
            }
            catch (Exception ex)
            {
                _result.Message = ex.Message;
                _result.Value = "-1";
            }
            return _result;
        }

        //INI REQ Simplificacion de Transmisiones 4 - RASC
        public BE.DbResult Update_New(BE.BE_SCALE objScale)
        {
            BE.DbResult _result = new BE.DbResult();
            try
            {
                using (OracleConnection conn = new OracleConnection(db_BaseDatos2))
                {
                    OracleCommand command = new OracleCommand("PKG_GRUPO_HERMES.USP_UPD_GRUPO_HERMES_V2", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;
                    //PARAMETROS DE ENTRADA
                    command.Parameters.Clear();
                    command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = objScale.CO_EMPR;//varchar 50
                    command.Parameters.Add("INU_GROUP", OracleDbType.Varchar2).Value = objScale.NU_GROUP;//varchar 50
                    command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = objScale.NU_GUIA_MADR;//varchar 50
                    command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value = objScale.NU_GUIA;//varchar 50
                    command.Parameters.Add("IDI_DEST", OracleDbType.Varchar2).Value = objScale.DI_DEST;//varchar 100
                    command.Parameters.Add("IDE_FILE", OracleDbType.Varchar2).Value = objScale.DE_FILE;//varchar 500
                    command.Parameters.Add("IDE_PATH", OracleDbType.Varchar2).Value = objScale.DE_PATH;//varchar 500
                    command.Parameters.Add("INU_BULT", OracleDbType.Decimal).Value = objScale.NU_BULT;//number 10
                    command.Parameters.Add("IDE_CONS", OracleDbType.Varchar2).Value = objScale.DE_CONS;//varchar 500
                    command.Parameters.Add("INU_MANI", OracleDbType.Varchar2).Value = objScale.NU_MANI;//varchar 50
                    command.Parameters.Add("IDE_PUER", OracleDbType.Varchar2).Value = objScale.DE_PUER;//varchar 50
                    command.Parameters.Add("IKG_RECI", OracleDbType.Decimal).Value = objScale.KG_RECI;//number 10,2 - ocasionaba error
                    command.Parameters.Add("ITP_TARA", OracleDbType.Varchar2).Value = objScale.TP_TARA;//varchar 200
                    command.Parameters.Add("ITP_CARG", OracleDbType.Varchar2).Value = objScale.TP_CARG;//varchar 200
                    command.Parameters.Add("IST_CARG", OracleDbType.Varchar2).Value = objScale.ST_CARG;//varchar 200
                    command.Parameters.Add("ITP_PARI", OracleDbType.Varchar2).Value = objScale.TP_PARI;//varchar 200
                    command.Parameters.Add("INO_USER_MODI", OracleDbType.Varchar2).Value = objScale.NO_USER_MODI;//varchar 200
                    command.Parameters.Add("INU_PUER_COM", OracleDbType.Varchar2).Value = objScale.NU_PUER_COM;//varchar 50
                    command.Parameters.Add("IKG_TARA", OracleDbType.Varchar2).Value = objScale.KG_TARA;//varchar 20
                    command.Parameters.Add("INU_GUIA_REF", OracleDbType.Varchar2).Value = objScale.NU_GUIA_REF;//varchar 20
                    command.Parameters.Add("IES_PAQU", OracleDbType.Varchar2).Value = objScale.ES_PAQUE;//varchar 20
                    command.Parameters.Add("IIP_BALZ", OracleDbType.Varchar2).Value = objScale.IP_BALZ;//varchar 200
                    command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value = objScale.CO_NEGO;//varchar 50
                    command.Parameters.Add("ICO_TERM", OracleDbType.Varchar2).Value = objScale.CO_TERM;//varchar 50
                    command.Parameters.Add("ICO_PARI", OracleDbType.Varchar2).Value = objScale.CO_PARI;//varchar 50
                    command.Parameters.Add("ITI_CLAS_EXPO", OracleDbType.Varchar2).Value = objScale.TI_CLAS_EXPO;//varchar 20
                    command.Parameters.Add("ITI_CARG", OracleDbType.Varchar2).Value = objScale.TI_CARG;//varchar 50
                    command.Parameters.Add("IES_TRAN_BORD", OracleDbType.Varchar2).Value = objScale.ES_TRAN_BORD;//varchar 50
                    command.Parameters.Add("ITI_RANGO", OracleDbType.Varchar2).Value = objScale.TI_RANGO;//varchar 50
                    command.Parameters.Add("IBLOQUEO_IRM", OracleDbType.Varchar2).Value = objScale.BLOQUEO_IRM;//varchar 51
                    command.Parameters.Add("ISIN_ETI_HOU", OracleDbType.Varchar2).Value = objScale.SIN_ETI_HOU;//varchar 50

                    command.Parameters.Add("VALOR", OracleDbType.Decimal, 20).Direction = ParameterDirection.Output;
                    command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;

                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();

                }

            }
            catch (Exception ex)
            {
                _result.Message = ex.Message;
                _result.Value = "-1";
            }
            return _result;
        }
        //FIN REQ Simplificacion de Transmisiones 4 - RASC

        /// <summary>
        /// Inserta el nro de grupo vacio esto es aplicable en los split
        /// </summary>
        /// <param name="objScale">codigo de empresa y usuario de creacion</param>
        /// <returns>Resutado de la insercion Vacia </returns>
        public BE.DbResult InsertNull(BE.BE_SCALE objScale)
        {
            BE.DbResult _result = new BE.DbResult();

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {
                OracleCommand command = new OracleCommand(package + "USP_INS_GROUP_NULL", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = (objScale.CO_EMPR == null ? (object)"" : objScale.CO_EMPR);
                command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value = (objScale.CO_NEGO == null ? (object)"" : objScale.CO_NEGO);
                command.Parameters.Add("INO_USER_CREA", OracleDbType.Varchar2).Value = (objScale.NO_USER_CREA == null ? (object)"" : objScale.NO_USER_CREA);
                //RESULTADO
                command.Parameters.Add("VALOR", OracleDbType.Int32, 20).Direction = ParameterDirection.Output;
                command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;
                try
                {
                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();
                }
                catch (Exception ex)
                {
                    _result.Message = ex.Message;
                    _result.Value = "-1";
                }
            }
            return _result;

        }

        /// <summary>
        /// muestra 1 solo Grupo
        /// </summary>
        /// <param name="objScale">Codigo de empresa y codigo de grupo</param>
        /// <returns>Lista un solo 1 solo registro segun el ID del Scales</returns>
        public BE.BE_SCALE Get_Scales_ID(String CO_EMPR, String NU_GROUP, String CO_NEGO)
        {
            BE.BE_SCALE _objEntidad = null;
            try
            {
                using (IDataReader _reader = Database.ExecuteReader(db_BaseDatos2, "PKG_GRUPO_HERMES.USP_GET_GROUP_ID", 
                    CO_EMPR,
                    NU_GROUP,
                    CO_NEGO,
                    null
                    )
                )
                {

                    int COL0 = _reader.GetOrdinal("CO_EMPR");
                    int COL1 = _reader.GetOrdinal("NU_GROUP");
                    int COL2 = _reader.GetOrdinal("NU_GUIA_MADR");
                    int COL3 = _reader.GetOrdinal("NU_GUIA");
                    int COL4 = _reader.GetOrdinal("DI_DEST");
                    int COL5 = _reader.GetOrdinal("DE_FILE");
                    int COL6 = _reader.GetOrdinal("DE_PATH");
                    int COL7 = _reader.GetOrdinal("NU_BULT");
                    int COL8 = _reader.GetOrdinal("DE_CONS");
                    int COL9 = _reader.GetOrdinal("NU_MANI");
                    int COL10 = _reader.GetOrdinal("DE_PUER");
                    int COL11 = _reader.GetOrdinal("KG_RECI");
                    int COL12 = _reader.GetOrdinal("TP_TARA");
                    int COL13 = _reader.GetOrdinal("TP_CARG");
                    int COL14 = _reader.GetOrdinal("ST_CARG");
                    int COL15 = _reader.GetOrdinal("TP_PARI");
                    int COL16 = _reader.GetOrdinal("FE_REGI");
                    int COL17 = _reader.GetOrdinal("FE_IMPR");
                    int COL18 = _reader.GetOrdinal("ST_REGI");
                    int COL19 = _reader.GetOrdinal("NO_USER_CREA");
                    int COL20 = _reader.GetOrdinal("FE_USER_CREA");
                    int COL21 = _reader.GetOrdinal("NO_USER_MODI");
                    int COL22 = _reader.GetOrdinal("FE_USER_MODI");
                    int COL23 = _reader.GetOrdinal("CT_IMPR");
                    int COL24 = _reader.GetOrdinal("DE_OBSE_0001");
                    int COL25 = _reader.GetOrdinal("DE_OBSE_0002");
                    int COL26 = _reader.GetOrdinal("DE_OBSE_0003");
                    int COL27 = _reader.GetOrdinal("DE_OBSE_0004");

                    int COL28 = _reader.GetOrdinal("KG_TARA");
                    int COL29 = _reader.GetOrdinal("NU_GUIA_REF");
                    int COL30 = _reader.GetOrdinal("ES_PAQU");

                    int COL31 = _reader.GetOrdinal("TI_CARG");
                    int COL32 = _reader.GetOrdinal("DE_TI_CARG");
                    int COL33 = _reader.GetOrdinal("CO_PARI");
                    int COL34 = _reader.GetOrdinal("CO_ENTI_LINE");
                    int COL35 = _reader.GetOrdinal("ES_TRAN_BORD");
                    int COL36 = _reader.GetOrdinal("TI_RANGO");
                    int COL37 = _reader.GetOrdinal("BLOQUEO_IRM");

                    while (_reader.Read())
                    {
                        _objEntidad = new BE.BE_SCALE();
                        _objEntidad.CO_EMPR = _reader.IsDBNull(COL0) ? null : _reader.GetString(COL0);
                        _objEntidad.NU_GROUP = _reader.IsDBNull(COL1) ? null : _reader.GetString(COL1);
                        _objEntidad.NU_GUIA_MADR = _reader.IsDBNull(COL2) ? null : _reader.GetString(COL2);
                        _objEntidad.NU_GUIA = _reader.IsDBNull(COL3) ? null : _reader.GetString(COL3);
                        _objEntidad.DI_DEST = _reader.IsDBNull(COL4) ? null : _reader.GetString(COL4);
                        _objEntidad.DE_FILE = _reader.IsDBNull(COL5) ? null : _reader.GetString(COL5);
                        _objEntidad.DE_PATH = _reader.IsDBNull(COL6) ? null : _reader.GetString(COL6);
                        _objEntidad.NU_BULT = _reader.IsDBNull(COL7) ? 0 : _reader.GetInt32(COL7);
                        _objEntidad.DE_CONS = _reader.IsDBNull(COL8) ? null : _reader.GetString(COL8);
                        _objEntidad.NU_MANI = _reader.IsDBNull(COL9) ? null : _reader.GetString(COL9);
                        _objEntidad.DE_PUER = _reader.IsDBNull(COL10) ? null : _reader.GetString(COL10);
                        _objEntidad.KG_RECI = _reader.IsDBNull(COL11) ? 0 : _reader.GetDecimal(COL11);
                        _objEntidad.TP_TARA = _reader.IsDBNull(COL12) ? null : _reader.GetString(COL12);
                        _objEntidad.TP_CARG = _reader.IsDBNull(COL13) ? null : _reader.GetString(COL13);
                        _objEntidad.ST_CARG = _reader.IsDBNull(COL14) ? null : _reader.GetString(COL14);
                        _objEntidad.TP_PARI = _reader.IsDBNull(COL15) ? null : _reader.GetString(COL15);
                        _objEntidad.FE_REGI = _reader.IsDBNull(COL16) ? DateTime.Now : _reader.GetDateTime(COL16);
                        _objEntidad.FE_IMPR = _reader.IsDBNull(COL17) ? DateTime.Now : _reader.GetDateTime(COL17);
                        _objEntidad.ST_REGI = _reader.IsDBNull(COL18) ? null : _reader.GetString(COL18);
                        _objEntidad.NO_USER_CREA = _reader.IsDBNull(COL19) ? null : _reader.GetString(COL19);
                        _objEntidad.FE_USER_CREA = _reader.IsDBNull(COL20) ? DateTime.Now : _reader.GetDateTime(COL20);
                        _objEntidad.NO_USER_MODI = _reader.IsDBNull(COL21) ? null : _reader.GetString(COL21);
                        _objEntidad.FE_USER_MODI = _reader.IsDBNull(COL22) ? DateTime.Now : _reader.GetDateTime(COL22);
                        _objEntidad.CT_IMPR = _reader.IsDBNull(COL23) ? 0 : _reader.GetInt32(COL23);
                        _objEntidad.DE_OBSE_0001 = _reader.IsDBNull(COL24) ? null : _reader.GetString(COL24);
                        _objEntidad.DE_OBSE_0002 = _reader.IsDBNull(COL25) ? null : _reader.GetString(COL25);
                        _objEntidad.DE_OBSE_0003 = _reader.IsDBNull(COL26) ? null : _reader.GetString(COL26);
                        _objEntidad.DE_OBSE_0004 = _reader.IsDBNull(COL27) ? null : _reader.GetString(COL27);
                        _objEntidad.KG_TARA = _reader.IsDBNull(COL28) ? null : _reader.GetString(COL28);
                        _objEntidad.NU_GUIA_REF = _reader.IsDBNull(COL29) ? null : _reader.GetString(COL29);
                        _objEntidad.ES_PAQUE = _reader.IsDBNull(COL30) ? null : _reader.GetString(COL30);

                        _objEntidad.TI_CARG = _reader.IsDBNull(COL31) ? null : _reader.GetString(COL31);
                        _objEntidad.DE_TI_CARG = _reader.IsDBNull(COL32) ? null : _reader.GetString(COL32);
                        _objEntidad.CO_PARI = _reader.IsDBNull(COL33) ? null : _reader.GetString(COL33);
                        _objEntidad.CO_ENTI_LINE = _reader.IsDBNull(COL34) ? null : _reader.GetString(COL34);
                        _objEntidad.ES_TRAN_BORD = _reader.IsDBNull(COL35) ? null : _reader.GetString(COL35);
                        _objEntidad.TI_RANGO = _reader.IsDBNull(COL36) ? null : _reader.GetString(COL36);
                        _objEntidad.BLOQUEO_IRM = _reader.IsDBNull(COL37) ? null : _reader.GetString(COL37);
                    }
                    _reader.Close();
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
            return _objEntidad;
        }

        //INI REQ Simplificacion de Transmisiones 4 - RASC
        public BE.BE_SCALE Get_Scales_ID_New(String CO_EMPR, String NU_GROUP, String CO_NEGO)
        {
            BE.BE_SCALE _objEntidad = null;
            try
            {
                using (IDataReader _reader = Database.ExecuteReader(db_BaseDatos2, "PKG_GRUPO_HERMES.USP_GET_GROUP_ID_V2",
                    CO_EMPR,
                    NU_GROUP,
                    CO_NEGO,
                    null
                    )
                )
                {

                    int COL0 = _reader.GetOrdinal("CO_EMPR");
                    int COL1 = _reader.GetOrdinal("NU_GROUP");
                    int COL2 = _reader.GetOrdinal("NU_GUIA_MADR");
                    int COL3 = _reader.GetOrdinal("NU_GUIA");
                    int COL4 = _reader.GetOrdinal("DI_DEST");
                    int COL5 = _reader.GetOrdinal("DE_FILE");
                    int COL6 = _reader.GetOrdinal("DE_PATH");
                    int COL7 = _reader.GetOrdinal("NU_BULT");
                    int COL8 = _reader.GetOrdinal("DE_CONS");
                    int COL9 = _reader.GetOrdinal("NU_MANI");
                    int COL10 = _reader.GetOrdinal("DE_PUER");
                    int COL11 = _reader.GetOrdinal("KG_RECI");
                    int COL12 = _reader.GetOrdinal("TP_TARA");
                    int COL13 = _reader.GetOrdinal("TP_CARG");
                    int COL14 = _reader.GetOrdinal("ST_CARG");
                    int COL15 = _reader.GetOrdinal("TP_PARI");
                    int COL16 = _reader.GetOrdinal("FE_REGI");
                    int COL17 = _reader.GetOrdinal("FE_IMPR");
                    int COL18 = _reader.GetOrdinal("ST_REGI");
                    int COL19 = _reader.GetOrdinal("NO_USER_CREA");
                    int COL20 = _reader.GetOrdinal("FE_USER_CREA");
                    int COL21 = _reader.GetOrdinal("NO_USER_MODI");
                    int COL22 = _reader.GetOrdinal("FE_USER_MODI");
                    int COL23 = _reader.GetOrdinal("CT_IMPR");
                    int COL24 = _reader.GetOrdinal("DE_OBSE_0001");
                    int COL25 = _reader.GetOrdinal("DE_OBSE_0002");
                    int COL26 = _reader.GetOrdinal("DE_OBSE_0003");
                    int COL27 = _reader.GetOrdinal("DE_OBSE_0004");

                    int COL28 = _reader.GetOrdinal("KG_TARA");
                    int COL29 = _reader.GetOrdinal("NU_GUIA_REF");
                    int COL30 = _reader.GetOrdinal("ES_PAQU");

                    int COL31 = _reader.GetOrdinal("TI_CARG");
                    int COL32 = _reader.GetOrdinal("DE_TI_CARG");
                    int COL33 = _reader.GetOrdinal("CO_PARI");
                    int COL34 = _reader.GetOrdinal("CO_ENTI_LINE");
                    int COL35 = _reader.GetOrdinal("ES_TRAN_BORD");
                    int COL36 = _reader.GetOrdinal("TI_RANGO");
                    int COL37 = _reader.GetOrdinal("BLOQUEO_IRM");
                    int COL38 = _reader.GetOrdinal("SIN_ETI_HOU");

                    while (_reader.Read())
                    {
                        _objEntidad = new BE.BE_SCALE();
                        _objEntidad.CO_EMPR = _reader.IsDBNull(COL0) ? null : _reader.GetString(COL0);
                        _objEntidad.NU_GROUP = _reader.IsDBNull(COL1) ? null : _reader.GetString(COL1);
                        _objEntidad.NU_GUIA_MADR = _reader.IsDBNull(COL2) ? null : _reader.GetString(COL2);
                        _objEntidad.NU_GUIA = _reader.IsDBNull(COL3) ? null : _reader.GetString(COL3);
                        _objEntidad.DI_DEST = _reader.IsDBNull(COL4) ? null : _reader.GetString(COL4);
                        _objEntidad.DE_FILE = _reader.IsDBNull(COL5) ? null : _reader.GetString(COL5);
                        _objEntidad.DE_PATH = _reader.IsDBNull(COL6) ? null : _reader.GetString(COL6);
                        _objEntidad.NU_BULT = _reader.IsDBNull(COL7) ? 0 : _reader.GetInt32(COL7);
                        _objEntidad.DE_CONS = _reader.IsDBNull(COL8) ? null : _reader.GetString(COL8);
                        _objEntidad.NU_MANI = _reader.IsDBNull(COL9) ? null : _reader.GetString(COL9);
                        _objEntidad.DE_PUER = _reader.IsDBNull(COL10) ? null : _reader.GetString(COL10);
                        _objEntidad.KG_RECI = _reader.IsDBNull(COL11) ? 0 : _reader.GetDecimal(COL11);
                        _objEntidad.TP_TARA = _reader.IsDBNull(COL12) ? null : _reader.GetString(COL12);
                        _objEntidad.TP_CARG = _reader.IsDBNull(COL13) ? null : _reader.GetString(COL13);
                        _objEntidad.ST_CARG = _reader.IsDBNull(COL14) ? null : _reader.GetString(COL14);
                        _objEntidad.TP_PARI = _reader.IsDBNull(COL15) ? null : _reader.GetString(COL15);
                        _objEntidad.FE_REGI = _reader.IsDBNull(COL16) ? DateTime.Now : _reader.GetDateTime(COL16);
                        _objEntidad.FE_IMPR = _reader.IsDBNull(COL17) ? DateTime.Now : _reader.GetDateTime(COL17);
                        _objEntidad.ST_REGI = _reader.IsDBNull(COL18) ? null : _reader.GetString(COL18);
                        _objEntidad.NO_USER_CREA = _reader.IsDBNull(COL19) ? null : _reader.GetString(COL19);
                        _objEntidad.FE_USER_CREA = _reader.IsDBNull(COL20) ? DateTime.Now : _reader.GetDateTime(COL20);
                        _objEntidad.NO_USER_MODI = _reader.IsDBNull(COL21) ? null : _reader.GetString(COL21);
                        _objEntidad.FE_USER_MODI = _reader.IsDBNull(COL22) ? DateTime.Now : _reader.GetDateTime(COL22);
                        _objEntidad.CT_IMPR = _reader.IsDBNull(COL23) ? 0 : _reader.GetInt32(COL23);
                        _objEntidad.DE_OBSE_0001 = _reader.IsDBNull(COL24) ? null : _reader.GetString(COL24);
                        _objEntidad.DE_OBSE_0002 = _reader.IsDBNull(COL25) ? null : _reader.GetString(COL25);
                        _objEntidad.DE_OBSE_0003 = _reader.IsDBNull(COL26) ? null : _reader.GetString(COL26);
                        _objEntidad.DE_OBSE_0004 = _reader.IsDBNull(COL27) ? null : _reader.GetString(COL27);
                        _objEntidad.KG_TARA = _reader.IsDBNull(COL28) ? null : _reader.GetString(COL28);
                        _objEntidad.NU_GUIA_REF = _reader.IsDBNull(COL29) ? null : _reader.GetString(COL29);
                        _objEntidad.ES_PAQUE = _reader.IsDBNull(COL30) ? null : _reader.GetString(COL30);

                        _objEntidad.TI_CARG = _reader.IsDBNull(COL31) ? null : _reader.GetString(COL31);
                        _objEntidad.DE_TI_CARG = _reader.IsDBNull(COL32) ? null : _reader.GetString(COL32);
                        _objEntidad.CO_PARI = _reader.IsDBNull(COL33) ? null : _reader.GetString(COL33);
                        _objEntidad.CO_ENTI_LINE = _reader.IsDBNull(COL34) ? null : _reader.GetString(COL34);
                        _objEntidad.ES_TRAN_BORD = _reader.IsDBNull(COL35) ? null : _reader.GetString(COL35);
                        _objEntidad.TI_RANGO = _reader.IsDBNull(COL36) ? null : _reader.GetString(COL36);
                        _objEntidad.BLOQUEO_IRM = _reader.IsDBNull(COL37) ? null : _reader.GetString(COL37);
                        _objEntidad.SIN_ETI_HOU = _reader.IsDBNull(COL38) ? null : _reader.GetString(COL38);
                    }
                    _reader.Close();
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
            return _objEntidad;
        }
        //FIN REQ Simplificacion de Transmisiones 4 - RASC

        /**
         * @AUTHOR MLUYO
         * @DATE 26/04/2018
         * @NOTE Solicitud de expo para obtener la información del exportador en las etiquetas
         * **/
        public BE.BE_EXPO Get_Data_Expo(String ICO_EMPR, String ICO_NEGO, String INU_GUIA_MADR, String INU_GUIA)
        {
            BE.BE_EXPO _objEntidad = null;

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {   //PKG_PRUEBAS   -> PKG_GRUPO_HERMES
                OracleCommand command = new OracleCommand(package + "USP_GET_DATA_EXP", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = (ICO_EMPR == null ? (object)"" : ICO_EMPR);
                command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value = (ICO_NEGO == null ? (object)"" : ICO_NEGO);
                command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = (INU_GUIA_MADR == null ? (object)"" : INU_GUIA_MADR);
                command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value = (INU_GUIA == null ? (object)"" : INU_GUIA);
                command.Parameters.Add("VCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                conn.Open();
                IDataReader _reader = command.ExecuteReader();
                int COL0 = _reader.GetOrdinal("NOMBRE_EXPORTADOR");
                while (_reader.Read())
                {
                    _objEntidad = new BE.BE_EXPO();
                    _objEntidad.NO_EXPO = _reader.IsDBNull(COL0) ? null : _reader.GetString(COL0);

                }
                _reader.Close();

            }
            return _objEntidad;
        }

        /**
         * @AUTHOR ITASSO
         * @DATE 20/05/2022
         * @NOTE Solicitud de expo para obtener la información del exportador en las etiquetas
         * **/
        public BE.BE_SCALE Get_Data_GUIA(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA)
        {
            BE.BE_SCALE _objEntidad = null;

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {   //PKG_PRUEBAS   -> PKG_GRUPO_HERMES
                OracleCommand command = new OracleCommand(package + "USP_GET_BLOQUEO_IRM", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = (ICO_EMPR == null ? (object)"" : ICO_EMPR);
                command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value = (ICO_NEGO == null ? (object)"" : ICO_NEGO);
                command.Parameters.Add("INU_MANI", OracleDbType.Varchar2).Value = (INU_MANI == null ? (object)"" : INU_MANI);
                command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = (INU_GUIA_MADR == null ? (object)"" : INU_GUIA_MADR);
                command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value = (INU_GUIA == null ? (object)"" : INU_GUIA);
                command.Parameters.Add("VCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                conn.Open();
                IDataReader _reader = command.ExecuteReader();
                int COL0 = _reader.GetOrdinal("NU_MANI");
                int COL1 = _reader.GetOrdinal("NU_GUIA_MADR");
                int COL2 = _reader.GetOrdinal("NU_GUIA");
                int COL3 = _reader.GetOrdinal("BLOQUEO_IRM");
                while (_reader.Read())
                {
                    _objEntidad = new BE.BE_SCALE();
                    _objEntidad.NU_MANI = _reader.IsDBNull(COL0) ? null : _reader.GetString(COL0);
                    _objEntidad.NU_GUIA_MADR = _reader.IsDBNull(COL1) ? null : _reader.GetString(COL1);
                    _objEntidad.NU_GUIA = _reader.IsDBNull(COL2) ? null : _reader.GetString(COL2);
                    _objEntidad.BLOQUEO_IRM = _reader.IsDBNull(COL3) ? null : _reader.GetString(COL3);
                }
                _reader.Close();

            }
            return _objEntidad;
        }


        /**
         * @AUTHOR jsanchez
         * @DATE 22/03/2022
         * @NOTE Solicitud de datos para obtener los pesos y bultos estimados 
         * **/

        public BE.BE_ESTIMADO Get_Data_Estimado(String INU_GUIA_MADR, String INU_GUIA)
        {
            BE.BE_ESTIMADO _objEntidad = null;

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {   
                OracleCommand command = new OracleCommand(package + "USP_GET_DATA_ESTIMADO", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = (INU_GUIA_MADR == null ? (object)"" : INU_GUIA_MADR);
                command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value = (INU_GUIA == null ? (object)"" : INU_GUIA);
                command.Parameters.Add("VCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                conn.Open();
                IDataReader _reader = command.ExecuteReader();
                int COL0 = _reader.GetOrdinal("BULTO_ESPERADO");
                int COL1 = _reader.GetOrdinal("PESO_ESPERADO");
                while (_reader.Read())
                {
                    _objEntidad = new BE.BE_ESTIMADO();
                    _objEntidad.BULTO_ESPERADO = _reader.IsDBNull(COL0) ? 0 : _reader.GetInt32(COL0);
                    _objEntidad.PESO_ESPERADO = _reader.IsDBNull(COL1) ? 0 : _reader.GetDouble(COL1);
                }
                _reader.Close();

            }
            return _objEntidad;
        }


        /**
         * @AUTHOR jsanchez
         * @DATE 12/04/2022
         * @NOTE Solicitud de datos para obtener el SHC
         * **/

        public BE.BE_ESTIMADO Get_Data_SHC(String INU_GUIA_MADR, String INU_GUIA)
        {
            BE.BE_ESTIMADO _objEntidad = null;

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {
                OracleCommand command = new OracleCommand(package + "USP_GET_SHC", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = (INU_GUIA_MADR == null ? (object)"" : INU_GUIA_MADR);
                command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value = (INU_GUIA == null ? (object)"" : INU_GUIA);
                command.Parameters.Add("VCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                conn.Open();
                IDataReader _reader = command.ExecuteReader();
                int COL0 = _reader.GetOrdinal("SHC");
                
                while (_reader.Read())
                {
                    _objEntidad = new BE.BE_ESTIMADO();
                    _objEntidad.SHC = _reader.IsDBNull(COL0) ? "" : _reader.GetString(COL0);
                }
                _reader.Close();
            }
            return _objEntidad;
        }


        /// <summary>
        /// Muestra todos los Scales Existentes
        /// </summary>
        /// <param name="CO_EMPR">Codigo de Empresa</param>
        /// <param name="TI_FILT">Tipo de Filtro</param>
        /// <param name="FI_INIC">Filtro Inicial</param>
        /// <param name="FI_FINA">Filtro Final</param>
        /// <returns></returns>
        public List<BE.BE_SCALE> Get_Scales_ALL(String CO_EMPR, String CO_NEGO, String TI_FILT, String FI_INIC, String FI_FINA)
        {
            List<BE.BE_SCALE> _lstEntidad = new List<BE.BE_SCALE>();
            try
            {
                BE.BE_SCALE _objEntidad = null;
                using (IDataReader _reader = Database.ExecuteReader(db_BaseDatos2, "PKG_GRUPO_HERMES.USP_GET_GROUP_ALL",
                    CO_EMPR,
                        CO_NEGO,
                        TI_FILT,
                        FI_INIC,
                        FI_FINA,
                        null
                ))
                {
                    int COL0 = _reader.GetOrdinal("NU_GROUP");
                    int COL1 = _reader.GetOrdinal("NU_MANI");
                    int COL2 = _reader.GetOrdinal("NU_GUIA_MADR");
                    int COL3 = _reader.GetOrdinal("NU_GUIA");
                    int COL4 = _reader.GetOrdinal("NU_BULT");
                    int COL5 = _reader.GetOrdinal("KG_RECI");
                    int COL6 = _reader.GetOrdinal("TP_TARA");
                    int COL7 = _reader.GetOrdinal("TP_CARG");
                    int COL8 = _reader.GetOrdinal("ST_CARG");
                    int COL9 = _reader.GetOrdinal("TP_PARI");
                    int COL10 = _reader.GetOrdinal("CT_IMPR");
                    int COL11 = _reader.GetOrdinal("FE_REGI");
                    int COL12 = _reader.GetOrdinal("FE_IMPR");

                    int COL13 = _reader.GetOrdinal("DE_OBSE_0001");
                    int COL14 = _reader.GetOrdinal("DE_OBSE_0002");
                    int COL15 = _reader.GetOrdinal("DE_OBSE_0003");
                    int COL16 = _reader.GetOrdinal("DE_OBSE_0004");
                    int COL17 = _reader.GetOrdinal("NU_PUER_COM");
                    int COL18 = _reader.GetOrdinal("KG_TARA");
                    int COL19 = _reader.GetOrdinal("NU_GUIA_REF");
                    int COL20 = _reader.GetOrdinal("ES_PAQU");
                    int COL21 = _reader.GetOrdinal("IP_BALZ");

                    int COL22 = _reader.GetOrdinal("TI_CARG");
                    int COL23 = _reader.GetOrdinal("DE_TI_CARG");
                    int COL24 = _reader.GetOrdinal("CO_PARI");
                    int COL25 = _reader.GetOrdinal("CO_ENTI_LINE");
                    int COL26 = _reader.GetOrdinal("ST_REGI");
                    int COL27 = _reader.GetOrdinal("NO_USER_CREA");
                    int COL28 = _reader.GetOrdinal("FE_USER_CREA");

                    int COL29 = _reader.GetOrdinal("NU_GUIA_TRANS");
                    //int COL29 = _reader.GetOrdinal("NO_USER_MODI");
                    //int COL30 = _reader.GetOrdinal("FE_USER_MODI");

                    while (_reader.Read())
                    {
                        _objEntidad = new BE.BE_SCALE();

                        _objEntidad.NU_GROUP = _reader.IsDBNull(COL0) ? null : _reader.GetString(COL0);
                        _objEntidad.NU_MANI = _reader.IsDBNull(COL1) ? null : _reader.GetString(COL1);
                        _objEntidad.NU_GUIA_MADR = _reader.IsDBNull(COL2) ? null : _reader.GetString(COL2);
                        _objEntidad.NU_GUIA = _reader.IsDBNull(COL3) ? null : _reader.GetString(COL3);
                        _objEntidad.NU_BULT = _reader.IsDBNull(COL4) ? 0 : _reader.GetInt32(COL4);
                        _objEntidad.KG_RECI = _reader.IsDBNull(COL5) ? 0 : _reader.GetDecimal(COL5);
                        _objEntidad.TP_TARA = _reader.IsDBNull(COL6) ? null : _reader.GetString(COL6);
                        _objEntidad.TP_CARG = _reader.IsDBNull(COL7) ? null : _reader.GetString(COL7);
                        _objEntidad.ST_CARG = _reader.IsDBNull(COL8) ? null : _reader.GetString(COL8);
                        _objEntidad.TP_PARI = _reader.IsDBNull(COL9) ? null : _reader.GetString(COL9);
                        _objEntidad.CT_IMPR = _reader.IsDBNull(COL10) ? 0 : _reader.GetInt32(COL10);
                        _objEntidad.FE_REGI = _reader.IsDBNull(COL11) ? DateTime.Now : _reader.GetDateTime(COL11);
                        _objEntidad.FE_IMPR = _reader.IsDBNull(COL12) ? DateTime.Now : _reader.GetDateTime(COL12);

                        _objEntidad.DE_OBSE_0001 = _reader.IsDBNull(COL13) ? null : _reader.GetString(COL13);
                        _objEntidad.DE_OBSE_0002 = _reader.IsDBNull(COL14) ? null : _reader.GetString(COL14);
                        _objEntidad.DE_OBSE_0003 = _reader.IsDBNull(COL15) ? null : _reader.GetString(COL15);
                        _objEntidad.DE_OBSE_0004 = _reader.IsDBNull(COL16) ? null : _reader.GetString(COL16);

                        _objEntidad.NU_PUER_COM = _reader.IsDBNull(COL17) ? null : _reader.GetString(COL17);
                        _objEntidad.KG_TARA = _reader.IsDBNull(COL18) ? null : _reader.GetString(COL18);
                        _objEntidad.NU_GUIA_REF = _reader.IsDBNull(COL19) ? null : _reader.GetString(COL19);
                        _objEntidad.ES_PAQUE = _reader.IsDBNull(COL20) ? null : _reader.GetString(COL20);
                        _objEntidad.IP_BALZ = _reader.IsDBNull(COL21) ? null : _reader.GetString(COL21);

                        _objEntidad.TI_CARG = _reader.IsDBNull(COL22) ? null : _reader.GetString(COL22);
                        _objEntidad.DE_TI_CARG = _reader.IsDBNull(COL23) ? null : _reader.GetString(COL23);
                        _objEntidad.CO_PARI = _reader.IsDBNull(COL24) ? null : _reader.GetString(COL24);
                        _objEntidad.CO_ENTI_LINE = _reader.IsDBNull(COL25) ? null : _reader.GetString(COL25);
                        _objEntidad.ST_REGI = _reader.IsDBNull(COL26) ? null : _reader.GetString(COL26);

                        _objEntidad.NO_USER_CREA = _reader.IsDBNull(COL27) ? null : _reader.GetString(COL27);
                        _objEntidad.FE_USER_CREA = _reader.IsDBNull(COL28) ? DateTime.Now : _reader.GetDateTime(COL28);
                        //_objEntidad.NO_USER_MODI = _reader.IsDBNull(COL29) ? null : _reader.GetString(COL29);
                        //_objEntidad.FE_USER_MODI = _reader.IsDBNull(COL30) ? DateTime.Now : _reader.GetDateTime(COL30);

                        _objEntidad.NU_GUIA_TRANS = _reader.IsDBNull(COL29) ? null : _reader.GetString(COL29);

                        _lstEntidad.Add(_objEntidad);

                    }

                    _reader.Close();
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
            return _lstEntidad;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="objScale"></param>
        /// <returns></returns>
        public BE.DbResult Insert_Log_User_Impr(BE.BE_SCALE objScale)
        {
            BE.DbResult _result = new BE.DbResult();

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {
                OracleCommand command = new OracleCommand(package + "USP_INS_USER_IMPR", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = (objScale.CO_EMPR == null ? (object)"" : objScale.CO_EMPR);
                command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value = (objScale.CO_NEGO == null ? (object)"" : objScale.CO_NEGO);
                command.Parameters.Add("INU_GROUP", OracleDbType.Varchar2).Value = (objScale.NU_GROUP == null ? (object)"" : objScale.NU_GROUP);
                command.Parameters.Add("INO_USER_IMPR", OracleDbType.Varchar2).Value = (objScale.NO_USER_IMPR == null ? (object)"" : objScale.NO_USER_IMPR);
                command.Parameters.Add("IMOTIVO_IMPR", OracleDbType.Varchar2).Value = (objScale.MOTIVO_IMPR == null ? (object)"" : objScale.MOTIVO_IMPR);
                command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;
                try
                {
                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = "1";
                }
                catch (Exception ex)
                {
                    _result.Message = ex.Message;
                    _result.Value = "-1";
                    Console.WriteLine(ex.Message);
                }
            }
            return _result;
        }
        public List<BE.BE_SCALE> Get_Historial_Impresion(String CO_EMPR, String CO_NEGO, String NU_GROUP, String NU_GUIA_MADR, String NU_GUIA, String NU_MANI)
        {
            List<BE.BE_SCALE> _lstEntidad = new List<BE.BE_SCALE>();
            try
            { 
                BE.BE_SCALE _objEntidad = null;
                using (IDataReader _reader = Database.ExecuteReader(db_BaseDatos2, "PKG_GRUPO_HERMES.USP_GET_HISTORICO_IMPR",
                    CO_EMPR,
                        CO_NEGO,
                        NU_GROUP,
                        NU_GUIA_MADR,
                        NU_GUIA,
                        NU_MANI,
                        null
                ))
                {

                    int COL0 = _reader.GetOrdinal("NU_GROUP");
                    int COL1 = _reader.GetOrdinal("NU_MANI");
                    int COL2 = _reader.GetOrdinal("NU_GUIA_MADR");
                    int COL3 = _reader.GetOrdinal("NU_GUIA");
                    int COL4 = _reader.GetOrdinal("NU_BULT");
                    int COL5 = _reader.GetOrdinal("KG_RECI");
                    int COL6 = _reader.GetOrdinal("TP_TARA");
                    int COL7 = _reader.GetOrdinal("TP_CARG");
                    int COL8 = _reader.GetOrdinal("ST_CARG");
                    int COL9 = _reader.GetOrdinal("TP_PARI");
                    int COL10 = _reader.GetOrdinal("CT_IMPR");
                    int COL11 = _reader.GetOrdinal("FE_REGI");
                    int COL12 = _reader.GetOrdinal("FE_IMPR");

                    int COL13 = _reader.GetOrdinal("DE_OBSE_0001");
                    int COL14 = _reader.GetOrdinal("DE_OBSE_0002");
                    int COL15 = _reader.GetOrdinal("DE_OBSE_0003");
                    int COL16 = _reader.GetOrdinal("DE_OBSE_0004");
                    int COL17 = _reader.GetOrdinal("NU_PUER_COM");
                    int COL18 = _reader.GetOrdinal("KG_TARA");
                    int COL19 = _reader.GetOrdinal("NU_GUIA_REF");
                    int COL20 = _reader.GetOrdinal("ES_PAQU");
                    int COL21 = _reader.GetOrdinal("IP_BALZ");

                    int COL22 = _reader.GetOrdinal("TI_CARG");
                    //int COL23 = _reader.GetOrdinal("DE_TI_CARG");
                    int COL24 = _reader.GetOrdinal("CO_PARI");
                    int COL25 = _reader.GetOrdinal("CO_ENTI_LINE");
                    int COL26 = _reader.GetOrdinal("ST_REGI");
                    int COL27 = _reader.GetOrdinal("NO_USER_CREA");
                    int COL28 = _reader.GetOrdinal("FE_USER_CREA");
                    //int COL29 = _reader.GetOrdinal("NO_USER_MODI");
                    //int COL30 = _reader.GetOrdinal("FE_USER_MODI");
                    int COL31 = _reader.GetOrdinal("NO_USER_IMPR");
                    int COL32 = _reader.GetOrdinal("MOTIVO_IMPR");
                    int COL33 = _reader.GetOrdinal("NU_IMPR");

                    while (_reader.Read())
                    {
                        _objEntidad = new BE.BE_SCALE();

                        _objEntidad.NU_GROUP = _reader.IsDBNull(COL0) ? null : _reader.GetString(COL0);
                        _objEntidad.NU_MANI = _reader.IsDBNull(COL1) ? null : _reader.GetString(COL1);
                        _objEntidad.NU_GUIA_MADR = _reader.IsDBNull(COL2) ? null : _reader.GetString(COL2);
                        _objEntidad.NU_GUIA = _reader.IsDBNull(COL3) ? null : _reader.GetString(COL3);
                        _objEntidad.NU_BULT = _reader.IsDBNull(COL4) ? 0 : _reader.GetInt32(COL4);
                        _objEntidad.KG_RECI = _reader.IsDBNull(COL5) ? 0 : _reader.GetDecimal(COL5);
                        _objEntidad.TP_TARA = _reader.IsDBNull(COL6) ? null : _reader.GetString(COL6);
                        _objEntidad.TP_CARG = _reader.IsDBNull(COL7) ? null : _reader.GetString(COL7);
                        _objEntidad.ST_CARG = _reader.IsDBNull(COL8) ? null : _reader.GetString(COL8);
                        _objEntidad.TP_PARI = _reader.IsDBNull(COL9) ? null : _reader.GetString(COL9);
                        _objEntidad.CT_IMPR = _reader.IsDBNull(COL10) ? 0 : _reader.GetInt32(COL10);
                        _objEntidad.FE_REGI = _reader.IsDBNull(COL11) ? DateTime.Now : _reader.GetDateTime(COL11);
                        _objEntidad.FE_IMPR = _reader.IsDBNull(COL12) ? DateTime.Now : _reader.GetDateTime(COL12);

                        _objEntidad.DE_OBSE_0001 = _reader.IsDBNull(COL13) ? null : _reader.GetString(COL13);
                        _objEntidad.DE_OBSE_0002 = _reader.IsDBNull(COL14) ? null : _reader.GetString(COL14);
                        _objEntidad.DE_OBSE_0003 = _reader.IsDBNull(COL15) ? null : _reader.GetString(COL15);
                        _objEntidad.DE_OBSE_0004 = _reader.IsDBNull(COL16) ? null : _reader.GetString(COL16);

                        _objEntidad.NU_PUER_COM = _reader.IsDBNull(COL17) ? null : _reader.GetString(COL17);
                        _objEntidad.KG_TARA = _reader.IsDBNull(COL18) ? null : _reader.GetString(COL18);
                        _objEntidad.NU_GUIA_REF = _reader.IsDBNull(COL19) ? null : _reader.GetString(COL19);
                        _objEntidad.ES_PAQUE = _reader.IsDBNull(COL20) ? null : _reader.GetString(COL20);
                        _objEntidad.IP_BALZ = _reader.IsDBNull(COL21) ? null : _reader.GetString(COL21);

                        _objEntidad.TI_CARG = _reader.IsDBNull(COL22) ? null : _reader.GetString(COL22);
                        //_objEntidad.DE_TI_CARG = _reader.IsDBNull(COL23) ? null : _reader.GetString(COL23);
                        _objEntidad.CO_PARI = _reader.IsDBNull(COL24) ? null : _reader.GetString(COL24);
                        _objEntidad.CO_ENTI_LINE = _reader.IsDBNull(COL25) ? null : _reader.GetString(COL25);
                        _objEntidad.ST_REGI = _reader.IsDBNull(COL26) ? null : _reader.GetString(COL26);

                        _objEntidad.NO_USER_CREA = _reader.IsDBNull(COL27) ? null : _reader.GetString(COL27);
                        _objEntidad.FE_USER_CREA = _reader.IsDBNull(COL28) ? DateTime.Now : _reader.GetDateTime(COL28);
                        //_objEntidad.NO_USER_MODI = _reader.IsDBNull(COL29) ? null : _reader.GetString(COL29);
                        //_objEntidad.FE_USER_MODI = _reader.IsDBNull(COL30) ? DateTime.Now : _reader.GetDateTime(COL30);
                        _objEntidad.NO_USER_IMPR = _reader.IsDBNull(COL31) ? null : _reader.GetString(COL31);
                        _objEntidad.MOTIVO_IMPR = _reader.IsDBNull(COL32) ? null : _reader.GetString(COL32);
                        _objEntidad.NU_IMPR = _reader.IsDBNull(COL33) ? null : _reader.GetString(COL33);
                        _lstEntidad.Add(_objEntidad);

                    }
                    _reader.Close();
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
            return _lstEntidad;
        }

        public BE.DbResult Get_Ultimo_Grupo(String CO_EMPR)
        {
            BE.DbResult _result = new BE.DbResult();

            try
            {
                using (OracleConnection conn = new OracleConnection(ConexionDataBase))
                {
                    OracleCommand command = new OracleCommand("PKG_GRUPO_HERMES.USP_GET_ULTIMO", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;
                    //PARAMETROS DE ENTRADA
                    command.Parameters.Clear();
                    command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = CO_EMPR;

                    //RESULTADO
                    command.Parameters.Add("VALOR", OracleDbType.Decimal, 20).Direction = ParameterDirection.Output;
                    command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;

                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();

                }

            }
            catch (Exception ex)
            {
                _result.Message = ex.Message;
                _result.Value = "-1";
            }
            return _result;
        }

        public BE.BE_USER Get_Usuario_Hermes(String ICO_EMPR, String ICO_NEGO, String INU_MANI, String INU_GUIA_MADR, String INU_GUIA, String INU_GRUPO, String IIP, String ICOM)
        {
            BE.BE_USER _result = new BE.BE_USER();
            try
            {
                using (IDataReader _reader = Database.ExecuteReader(db_BaseDatos2, "PKG_GRUPO_HERMES.USP_GET_USER_HERMES",
                    ICO_EMPR,
                    ICO_NEGO,
                    INU_MANI,
                    INU_GUIA_MADR,
                    INU_GUIA,
                    INU_GRUPO,
                    IIP,
                    ICOM,
                    null
                ))
                {
                    int COL0 = _reader.GetOrdinal("PIN_HERME");
                    int COL1 = _reader.GetOrdinal("CO_USER_HERM");
                    int COL2 = _reader.GetOrdinal("DE_USER_HERM");

                    while (_reader.Read())
                    {
                        _result.PIN_HERMES = _reader.IsDBNull(COL0) ? null : _reader.GetString(COL0);
                        _result.CO_USER = _reader.IsDBNull(COL1) ? null : _reader.GetString(COL1);
                        _result.DE_USER = _reader.IsDBNull(COL2) ? null : _reader.GetString(COL2);
                    }
                    _reader.Close();
                }   
            }
            catch (Exception ex)
            {
                _result = null;
            }
            return _result;
        }

        public BE.BE_INIC CargaInicial(BE.BE_INIC _BE_INIC)
        {
            BE.BE_INIC _result = new BE.BE_INIC();
            try
            {
                using (IDataReader _reader = Database.ExecuteReader(db_BaseDatos2, "PKG_GRUPO_HERMES.USP_GET_ON_LOADING",
                _BE_INIC.CO_EMPR,
                _BE_INIC.CO_NEGO,
                _BE_INIC.NU_GUIA_MADR,
                _BE_INIC.NU_GUIA,
                _BE_INIC.IP,
                _BE_INIC.COM,
                null
                ))
                {
                    int COL0 = _reader.GetOrdinal("TI_CLOSE_IMPO");
                    int COL1 = _reader.GetOrdinal("TI_CLOSE_EXPO");
                    int COL2 = _reader.GetOrdinal("NU_COPIAS_IMPO");
                    int COL3 = _reader.GetOrdinal("NU_COPIAS_EXPO");
                    int COL4 = _reader.GetOrdinal("NU_VERSION");
                    int COL5 = _reader.GetOrdinal("GUIA_BLO");
                    int COL6 = _reader.GetOrdinal("MSG_BLO");
                    int COL7 = _reader.GetOrdinal("NU_MANI");
                    int COL8 = _reader.GetOrdinal("TI_CARG");
                    int COL9 = _reader.GetOrdinal("BALANZA");

                    while (_reader.Read())
                    {
                        _result.TI_CLOSE_IMPO = _reader.IsDBNull(COL0) ? 0 : Convert.ToInt32(_reader.GetString(COL0));
                        _result.TI_CLOSE_EXPO = _reader.IsDBNull(COL1) ? 0 : Convert.ToInt32(_reader.GetString(COL1));
                        _result.NU_COPIAS_IMPO = _reader.IsDBNull(COL2) ? 0 : _reader.GetInt32(COL2);
                        _result.NU_COPIAS_EXPO = _reader.IsDBNull(COL3) ? 0 : _reader.GetInt32(COL3);
                        _result.NU_VERSION = _reader.IsDBNull(COL4) ? null : _reader.GetString(COL4);
                        _result.GUIA_BLO = _reader.IsDBNull(COL5) ? null : _reader.GetString(COL5);
                        _result.MSG_BLO = _reader.IsDBNull(COL6) ? null : _reader.GetString(COL6);
                        _result.NU_MANI = _reader.IsDBNull(COL7) ? null : _reader.GetString(COL7);
                        _result.TI_CARG = _reader.IsDBNull(COL8) ? null : _reader.GetString(COL8);
                        _result.BALANZA = _reader.IsDBNull(COL9) ? null : _reader.GetString(COL9);
                    }

                    _reader.Close();
                }
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }

            return _result;
        }
        public BE.DbResult TimeClose(String CO_EMPR)
        {
            BE.DbResult _result = new BE.DbResult();
            try
            {
                using (OracleConnection conn = new OracleConnection(ConexionDataBase))
                {
                    OracleCommand command = new OracleCommand("PKG_GRUPO_HERMES.USP_GET_TIME_CLOSE", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;
                    //PARAMETROS DE ENTRADA
                    command.Parameters.Clear();
                    command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = CO_EMPR;
                    //RESULTADO
                    command.Parameters.Add("VALOR", OracleDbType.Int32, 20).Direction = ParameterDirection.Output;
                    command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;

                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                _result.Message = ex.Message;
                _result.Value = "-1";
            }

            return _result;
        }

        public BE.BE_USER Get_Rol_User(BE.BE_USER _BE_USER)
        {
            BE.BE_USER _result = new BE.BE_USER();
            try
            {
                    using (IDataReader _reader = Database.ExecuteReader(db_BaseDatos2, "PKG_GRUPO_HERMES.USP_ROL_USER",
                        _BE_USER.CO_EMPR,
                        _BE_USER.CO_TERM,
                        _BE_USER.CO_APLI,
                        _BE_USER.CO_USER,
                        null
                    ))
                    {
                        int COL0 = _reader.GetOrdinal("CO_ROL");
                        int COL1 = _reader.GetOrdinal("NO_ROL");

                        BE.BE_ROL _objEntidad;
                        List<BE.BE_ROL> _lstEntidad = new List<BE.BE_ROL>();

                        _result = _BE_USER;

                        while (_reader.Read())
                        {
                            _objEntidad = new BE.BE_ROL();
                            _objEntidad.CO_ROL = _reader.IsDBNull(COL0) ? null : _reader.GetString(COL0);
                            _objEntidad.DE_ROL = _reader.IsDBNull(COL1) ? null : _reader.GetString(COL1);
                            _lstEntidad.Add(_objEntidad);
                        }
                        _result.ROLES = _lstEntidad;
                        _reader.Close();
                    }
                //}
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
            return _result;
        }

        /// <summary>
        /// muestra fecha de creacion del grupo en hermes
        /// </summary>
        /// <param name="objScale">Codigo de empresa, negocio, grupo, manifiesto, guia madre y guia hija</param>
        /// <returns>Lista fecha de BD concatenado con la fecha de generación</returns>
        public BE.DbResult Get_fecha_Impr(string CO_EMPR, string NU_GROUP, string CO_NEGO, string NU_MANI, string NU_GUIA_MADR, string NU_GUIA_HIJA)
        {
            BE.DbResult _result = new BE.DbResult();
            try
            {
                using (OracleConnection conn = new OracleConnection(ConexionDataBase))
                {
                    OracleCommand command = new OracleCommand("PKG_GRUPO_HERMES.USP_GET_DATE_GROUP", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;
                    //PARAMETROS DE ENTRADA
                    command.Parameters.Clear();
                    command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = CO_EMPR;
                    command.Parameters.Add("INU_GROUP", OracleDbType.Varchar2).Value = NU_GROUP;
                    command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value = CO_NEGO;
                    command.Parameters.Add("INU_MANI", OracleDbType.Varchar2).Value = NU_MANI;
                    command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = NU_GUIA_MADR;
                    command.Parameters.Add("INU_GUIA_HIJA", OracleDbType.Varchar2).Value = NU_GUIA_HIJA;
                    //RESULTADO
                    command.Parameters.Add("VALOR", OracleDbType.Int32, 20).Direction = ParameterDirection.Output;
                    command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;

                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                _result.Message = ex.Message;
                _result.Value = "-1";
            }

            return _result;
        }


        /**
        * @AUTHOR YAC
        * @DATE 16/09/2022
        * @NOTE Solicitud de impo para obtener el dato de la guia a transmitir
        * **/
        public BE.BE_SCALE Get_Data_GUIA_TRANS(string ICO_EMPR, string ICO_NEGO, string INU_MANI, string INU_GUIA_MADR, string INU_GUIA)
        {
            BE.BE_SCALE _objEntidad = null;

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {   //PKG_PRUEBAS   -> PKG_GRUPO_HERMES
                OracleCommand command = new OracleCommand(package + "USP_GET_GUIA_TRANS", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = (ICO_EMPR == null ? (object)"" : ICO_EMPR);
                command.Parameters.Add("ICO_NEGO", OracleDbType.Varchar2).Value = (ICO_NEGO == null ? (object)"" : ICO_NEGO);
                command.Parameters.Add("INU_MANI", OracleDbType.Varchar2).Value = (INU_MANI == null ? (object)"" : INU_MANI);
                command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = (INU_GUIA_MADR == null ? (object)"" : INU_GUIA_MADR);
                command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value = (INU_GUIA == null ? (object)"" : INU_GUIA);
                command.Parameters.Add("VCURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                conn.Open();
                IDataReader _reader = command.ExecuteReader();
                int COL0 = _reader.GetOrdinal("NU_MANI");
                int COL1 = _reader.GetOrdinal("NU_GUIA_MADR");
                int COL2 = _reader.GetOrdinal("NU_GUIA");
                int COL3 = _reader.GetOrdinal("NU_GUIA_TRANS");
                while (_reader.Read())
                {
                    _objEntidad = new BE.BE_SCALE();
                    _objEntidad.NU_MANI = _reader.IsDBNull(COL0) ? null : _reader.GetString(COL0);
                    _objEntidad.NU_GUIA_MADR = _reader.IsDBNull(COL1) ? null : _reader.GetString(COL1);
                    _objEntidad.NU_GUIA = _reader.IsDBNull(COL2) ? null : _reader.GetString(COL2);
                    _objEntidad.NU_GUIA_TRANS = _reader.IsDBNull(COL3) ? null : _reader.GetString(COL3);
                }
                _reader.Close();

            }
            return _objEntidad;
        }

        /**
        * @AUTHOR YAIW
        * @DATE 25/08/2025
        * @NOTE Validaciones a nivel de BD
        * **/
        public BE.DbResult ValidacionBD(BE.BE_SCALE objScale)
        {
            BE.DbResult _result = new BE.DbResult();

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {
                OracleCommand command = new OracleCommand(package + "USP_VALIDA_SCALES", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("ICO_EMPR", OracleDbType.Varchar2).Value = (objScale.CO_EMPR == null ? (object)"" : objScale.CO_EMPR);
                command.Parameters.Add("ICO_TERM", OracleDbType.Varchar2).Value = (objScale.CO_TERM == null ? (object)"" : objScale.CO_TERM);
                command.Parameters.Add("INU_GUIA_MADR", OracleDbType.Varchar2).Value = (objScale.NU_GUIA_MADR == null ? (object)"" : objScale.NU_GUIA_MADR);
                command.Parameters.Add("INU_GUIA", OracleDbType.Varchar2).Value = (objScale.NU_GUIA == null ? (object)"" : objScale.NU_GUIA);
                command.Parameters.Add("INU_MANI", OracleDbType.Varchar2).Value = (objScale.NU_MANI == null ? (object)"" : objScale.NU_MANI);
                //RESULTADO
                command.Parameters.Add("VALOR", OracleDbType.Decimal, 20).Direction = ParameterDirection.Output;
                command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;
                try
                {
                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();
                }
                catch (Exception ex)
                {
                    _result.Message = ex.Message;
                    _result.Value = "-1";
                    Console.WriteLine(ex.Message);
                }
            }
            return _result;
        }

        /**
        * @AUTHOR YAIW
        * @DATE 25/08/2025
        * @NOTE Registrar en log de validaciones
        * **/
        public BE.DbResult InsertLogValidacion(BE.BE_SCALE objScale, string de_respuesta, string de_comentario)
        {
            BE.DbResult _result = new BE.DbResult();

            using (OracleConnection conn = new OracleConnection(ConexionDataBase))
            {
                OracleCommand command = new OracleCommand(package + "USP_INS_LOG_VALIDACION_SCALES", conn);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = 120;
                //PARAMETROS DE ENTRADA
                command.Parameters.Clear();
                command.Parameters.Add("p_CO_EMPR", OracleDbType.Varchar2).Value = (objScale.CO_EMPR == null ? (object)"" : objScale.CO_EMPR);
                command.Parameters.Add("p_CO_TERM", OracleDbType.Varchar2).Value = (objScale.CO_TERM == null ? (object)"" : objScale.CO_TERM);
                command.Parameters.Add("p_NU_MANI", OracleDbType.Varchar2).Value = (objScale.NU_MANI == null ? (object)"" : objScale.NU_MANI);
                command.Parameters.Add("p_NU_GUIA_MADR", OracleDbType.Varchar2).Value = (objScale.NU_GUIA_MADR == null ? (object)"" : objScale.NU_GUIA_MADR);
                command.Parameters.Add("p_NU_GUIA", OracleDbType.Varchar2).Value = (objScale.NU_GUIA == null ? (object)"" : objScale.NU_GUIA);
                command.Parameters.Add("p_NO_USER_CREA", OracleDbType.Varchar2).Value = (objScale.NO_USER_CREA == null ? (object)"" : objScale.NO_USER_CREA);
                command.Parameters.Add("p_DE_RESPUESTA", OracleDbType.Varchar2).Value = (de_respuesta == null ? (object)"" : de_respuesta);
                command.Parameters.Add("p_DE_COMENTARIO", OracleDbType.Varchar2).Value = (de_comentario == null ? (object)"" : de_comentario);

                //RESULTADO
                command.Parameters.Add("VALOR", OracleDbType.Decimal, 20).Direction = ParameterDirection.Output;
                command.Parameters.Add("MENSAJE", OracleDbType.Varchar2, 400).Direction = ParameterDirection.Output;

                try
                {
                    conn.Open();
                    command.ExecuteNonQuery();
                    _result.Message = command.Parameters["MENSAJE"].Value.ToString();
                    _result.Value = command.Parameters["VALOR"].Value.ToString();
                }
                catch (Exception ex)
                {
                    _result.Message = ex.Message;
                    _result.Value = "-1";
                    Console.WriteLine(ex.Message);
                }
            }
            return _result;
        }

    }
}
