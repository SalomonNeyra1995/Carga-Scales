using System;
using System.Runtime.Serialization;

namespace Scales.Bussines.Entity
{
    [DataContract]
    public class BE_SCALE
    {
        [DataMember]
        public String CO_EMPR { get; set; }
        [DataMember]
        public String NU_GROUP { get; set; }
        [DataMember]
        public String NU_GUIA_MADR { get; set; }
        [DataMember]
        public String NU_GUIA { get; set; }
        [DataMember]
        public String DI_DEST { get; set; }
        [DataMember]
        public String DE_FILE { get; set; }
        [DataMember]
        public String DE_PATH { get; set; }
        [DataMember]
        public Int32  NU_BULT { get; set; }
        [DataMember]
        public String DE_CONS { get; set; }
        [DataMember]
        public String NU_MANI { get; set; }
        [DataMember]
        public String DE_PUER { get; set; }
        [DataMember]
        public Decimal KG_RECI { get; set; }
        [DataMember]
        public String TP_TARA { get; set; }
        [DataMember]
        public String TP_CARG { get; set; }
        [DataMember]
        public String ST_CARG { get; set; }
        [DataMember]
        public String TP_PARI { get; set; }
        [DataMember]
        public DateTime FE_REGI { get; set; }
        [DataMember]
        public DateTime FE_IMPR { get; set; }
        [DataMember]
        public String ST_REGI { get; set; }
        [DataMember]
        public String NO_USER_CREA { get; set; }
        [DataMember]
        public DateTime FE_USER_CREA { get; set; }
        [DataMember]
        public String NO_USER_MODI { get; set; }
        [DataMember]
        public DateTime FE_USER_MODI { get; set; }
        [DataMember]
        public Int32 CT_IMPR { get; set; }
        [DataMember]
        public String DE_OBSE_0001 { get; set; }
        [DataMember]
        public String DE_OBSE_0002 { get; set; }
        [DataMember]
        public String DE_OBSE_0003 { get; set; }
        [DataMember]
        public String DE_OBSE_0004 { get; set; }
        [DataMember]
        public String NU_PUER_COM { get; set; }
        [DataMember]
        public String NU_GUIA_REF { get; set; }
        [DataMember]
        public String ES_PAQUE { get; set; }
        [DataMember]
        public String KG_TARA { get; set; }
        [DataMember]
        public String IP_BALZ { get; set; }


        [DataMember]
        public String CO_NEGO{get;set;}
        [DataMember]
        public String CO_TERM{get;set;}
        [DataMember]
        public String CO_PARI{get;set;}
        [DataMember]
        public String CO_ENTI_LINE{get;set;}
        [DataMember]
        public String DE_ENTI_LINE { get; set; }
        [DataMember]
        public String TI_CLAS_EXPO { get; set; }
        [DataMember]
        public String TI_CARG { get; set; }
        [DataMember]
        public String TI_RANGO { get; set; }
        [DataMember]
        public String DE_TI_CARG { get; set; }


        [DataMember]
        public String ES_TRAN_BORD { get; set; }
        [DataMember]
        public String NO_EXPOR { get; set; }

        [DataMember]
        public String NO_USER_IMPR { get; set; }

        [DataMember]
        public String MOTIVO_IMPR { get; set; }

        [DataMember]
        public string NU_IMPR { get; set; }

        [DataMember]
        public string BLOQUEO_IRM { get; set; }

        [DataMember]
        public String NU_GUIA_TRANS { get; set; }

        //INI - REQ Simplificacion de Transmisiones 4 - RASC
        [DataMember]
        public string SIN_ETI_HOU { get; set; }
        //FIN - REQ Simplificacion de Transmisiones 4 - RASC
    }
}
