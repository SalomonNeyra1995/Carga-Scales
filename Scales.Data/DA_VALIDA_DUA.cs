using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
//using DataBase_Oracle;

namespace Scales.Data
{

    public class DA_VALIDA_DUA : Instance.ConnectionManager
    {
        private static String db_BaseDatos2;

        public DA_VALIDA_DUA()
        {
            db_BaseDatos2 = ConfigurationManager.ConnectionStrings["BD_CONECTION"].ConnectionString;
        }

        public decimal RegistrarValidaDua(List<string> oParametros)
        {
            decimal resp = 0;
            try
            {
                using (OracleConnection conn = new OracleConnection(ConexionDataBase))
                {
                    OracleCommand command = new OracleCommand("TLMEXPO.PKG_HERMES_TRANSMISION_DAM.SP_REGISTRA_VALIDA_DUA", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;
                    //PARAMETROS DE ENTRADA
                    command.Parameters.Clear();
                    command.Parameters.Add("IN_NU_DECLARA", OracleDbType.Varchar2).Value = oParametros[0].ToString();
                    command.Parameters.Add("IN_CO_RUC_EXPO", OracleDbType.Varchar2).Value = oParametros[1].ToString();
                    command.Parameters.Add("IN_CO_USUA_MODI", OracleDbType.Varchar2).Value = oParametros[2].ToString();
                    //RESULTADO
                    command.Parameters.Add("X_RES", OracleDbType.Decimal, 6).Direction = ParameterDirection.Output;

                    conn.Open();
                    command.ExecuteNonQuery();
                    resp = int.Parse(command.Parameters["X_RES"].Value.ToString());
                }
               
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return resp;
        }

        public void UpdateValidaDua(List<string> oParametros)
        {
            try
            {
                using (OracleConnection conn = new OracleConnection(ConexionDataBase))
                {
                    OracleCommand command = new OracleCommand("TLMEXPO.PKG_HERMES_TRANSMISION_DAM.SP_UPDATE_VALIDA_DUA", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;
                    //PARAMETROS DE ENTRADA
                    command.Parameters.Clear();
                    command.Parameters.Add("IN_ID_VALIDA", OracleDbType.Decimal).Value = Convert.ToDouble(oParametros[0].ToString());
                    command.Parameters.Add("IN_CO_ADUANA", OracleDbType.Varchar2).Value = oParametros[1].ToString();
                    command.Parameters.Add("IN_NU_DECLARA", OracleDbType.Varchar2).Value = oParametros[2].ToString();
                    command.Parameters.Add("IN_CO_RUC_EXPO", OracleDbType.Varchar2).Value = oParametros[3].ToString();
                    command.Parameters.Add("IN_ST_NUMERA", OracleDbType.Varchar2).Value = oParametros[4].ToString();
                    command.Parameters.Add("IN_CO_REGIMEN", OracleDbType.Varchar2).Value = oParametros[5].ToString();

                    conn.Open();
                    command.ExecuteNonQuery();
                   
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetValidaDua(List<string> oParametros)
        {
            string resp = String.Empty;
            try
            {
                using (OracleConnection conn = new OracleConnection(ConexionDataBase))
                {
                    OracleCommand command = new OracleCommand("TLMEXPO.PKG_HERMES_TRANSMISION_DAM.SP_OBTIENE_VALIDA_DUA", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;
                    //PARAMETROS DE ENTRADA
                    command.Parameters.Clear();
                    command.Parameters.Add("IN_ID_VALIDA", OracleDbType.Varchar2).Value = oParametros[0].ToString();
                    //RESULTADO
                    command.Parameters.Add("X_RES", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;

                    conn.Open();
                    command.ExecuteNonQuery();
                    resp = command.Parameters["X_RES"].Value.ToString();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return resp;
        }

        public string GetValidaRol(string codUsuario)
        {
            string resp = String.Empty;
            try
            {
                using (OracleConnection conn = new OracleConnection(ConexionDataBase))
                {
                    OracleCommand command = new OracleCommand("TLMEXPO.PKG_HERMES_TRANSMISION_DAM.SP_OBTIENE_VALIDA_ROL", conn);
                    command.CommandType = CommandType.StoredProcedure;
                    command.CommandTimeout = 120;
                    //PARAMETROS DE ENTRADA
                    command.Parameters.Clear();
                    command.Parameters.Add("IN_CO_USUA", OracleDbType.Varchar2).Value = codUsuario;
                    //RESULTADO
                    command.Parameters.Add("X_RES", OracleDbType.Varchar2, 10).Direction = ParameterDirection.Output;

                    conn.Open();
                    command.ExecuteNonQuery();
                    resp = command.Parameters["X_RES"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return resp;
        }

    }
}
