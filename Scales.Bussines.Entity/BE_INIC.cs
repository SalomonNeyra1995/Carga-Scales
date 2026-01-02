using System;
using System.Runtime.Serialization;

namespace Scales.Bussines.Entity
{
    [DataContract]
    public class BE_INIC
    {
        [DataMember]
        public String CO_EMPR { get; set; }
        [DataMember]
        public String CO_NEGO { get; set; }
        [DataMember]
        public String NU_GUIA_MADR { get; set; }
        [DataMember]
        public String NU_GUIA { get; set; }
        [DataMember]
        public Int32 TI_CLOSE_IMPO { get; set; }
        [DataMember]
        public Int32 TI_CLOSE_EXPO { get; set; }
        [DataMember]
        public Int32 NU_COPIAS_IMPO { get; set; }
        [DataMember]
        public Int32 NU_COPIAS_EXPO { get; set; }
        [DataMember]
        public String NU_VERSION { get; set; }
        [DataMember]
        public String GUIA_BLO { get; set; }
        [DataMember]
        public String MSG_BLO { get; set; }
        [DataMember]
        public String NU_MANI { get; set; }
        [DataMember]
        public string TI_CARG { get; set; }
        [DataMember]
        public string IP { get; set; }
        [DataMember]
        public string COM { get; set; }
        [DataMember]
        public string BALANZA { get; set; }
    }
}
