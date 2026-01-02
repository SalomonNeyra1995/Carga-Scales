using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

namespace Scales.Bussines.Entity
{
     [DataContract]
    public class BE_USER
    {
         [DataMember]
        public String CO_EMPR { get; set; }
         [DataMember]
        public String CO_TERM { get; set; }
         [DataMember]
        public String CO_USER { get; set; }
         [DataMember]
        public String DE_USER { get; set; }
        [DataMember]
        public String PIN_HERMES { get; set; }
        [DataMember]
        public String CO_APLI { get; set; }
         [DataMember]
        public String DE_APLI { get; set; }
         [DataMember]
        public List<BE_ROL> ROLES { get; set; }

        
    }

    [DataContract]
    public class BE_ROL
    {
        [DataMember]
        public String CO_ROL { get; set; }
         [DataMember]
        public String DE_ROL { get; set; }
        
        
    }
}
