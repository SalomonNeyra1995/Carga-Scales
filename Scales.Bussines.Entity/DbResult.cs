using System;
using System.Runtime.Serialization;

namespace Scales.Bussines.Entity
{
     [DataContract]
    public class DbResult
    {
         [DataMember]
         public String Value { get; set; }
         [DataMember]
         public String Message { get; set; }
            
    }
}
