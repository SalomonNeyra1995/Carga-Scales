// -----------------------------------------------------------------------
// <copyright file="BE_VALIDA_DUA.cs" company="Microsoft">
// TODO: Update copyright text.
// </copyright>
// -----------------------------------------------------------------------
using System;
using System.Runtime.Serialization;

namespace Scales.Bussines.Entity
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    /// <summary>
    /// TODO: Update summary.
    /// </summary>
    [DataContract]
    public class BE_VALIDA_DUA
    {
        [DataMember]
        public decimal ID_VALIDA { get; set; }
        [DataMember]
        public string NU_DECLARA { get; set; }
        [DataMember]
        public string CO_ADUANA { get; set; }
        [DataMember]
        public string CO_RUC_EXPO { get; set; }
        [DataMember]
        public string ST_NUMERA { get; set; }
        [DataMember]
        public string ST_VALIDA { get; set; }
        [DataMember]
        public string CO_USUA_MODI { get; set; }
        [DataMember]
        public DateTime FE_USUA_MODI { get; set; }
        [DataMember]
        public string HO_USUA_MODI { get; set; }
   }
}
