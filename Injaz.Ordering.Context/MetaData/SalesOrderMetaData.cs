using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Injaz.Ordering.Context.DatabBases
{
    [MetadataType(typeof(SalesOrderMetaData))]
    public partial class SalesOrder
    {

    }
    public class SalesOrderMetaData
    {
        [JsonIgnore]
        public virtual ICollection<SalesDetial> SalesDetials { get; set; }
      
    }
}




