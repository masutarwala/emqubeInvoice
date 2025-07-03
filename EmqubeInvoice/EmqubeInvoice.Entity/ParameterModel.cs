using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class ParameterModel
    {

        public short ParameterId { get; set; }
        public short ParameterTypeId { get; set; }
        public string Text { get; set; }
        public int ParameterValue { get; set; }
        public byte DisplayOrder { get; set; }
        public Nullable<bool> Visibility { get; set; }
    
    }
}
