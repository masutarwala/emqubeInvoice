using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class PaymentTermModel
    {
        public byte PaymentTermId { get; set; }
        public string Name { get; set; }
        public byte NoOfDays { get; set; }
        public bool Visibility { get; set; }
    }
}
