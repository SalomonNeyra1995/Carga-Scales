// -----------------------------------------------------------------------
// <copyright file="BL_VALIDA_DUA.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------

namespace Scales.Bussines.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Collections;
    using DA = Scales.Data;
    using BE = Scales.Bussines.Entity;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    public class BL_VALIDA_DUA
    {
        public decimal RegistrarValidaDua(List<string> arrParametros)
        {
            decimal result;

            try
            {
                result = new DA.DA_VALIDA_DUA().RegistrarValidaDua(arrParametros);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        public void UpdateValidaDua(List<string> arrParametros)
        {
            try
            {
                new DA.DA_VALIDA_DUA().UpdateValidaDua(arrParametros);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public string ObtenetGetValidaDua(List<string> arrParametros)
        {
            string result;

            try
            {
                result = new DA.DA_VALIDA_DUA().GetValidaDua(arrParametros);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }

        public string GetValidaRol(string codUsuario)
        {
            string result;

            try
            {
                result = new DA.DA_VALIDA_DUA().GetValidaRol(codUsuario);
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return result;
        }
    }
}
