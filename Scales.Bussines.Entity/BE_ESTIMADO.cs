using System;
using System.Runtime.Serialization;

namespace Scales.Bussines.Entity
{
    [DataContract]
    public class BE_ESTIMADO
    {
        [DataMember]
        public int BULTO_ESPERADO { get; set; }
        [DataMember]
        public Double PESO_ESPERADO { get; set; }

        [DataMember]
        public string SHC {get; set;}


    }
}
