using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class VATCodeModel
    {
        public byte VatCodeId { get; set; }
        public string VATCodeName { get; set; }
        public decimal VATRate { get; set; }
        public string Description { get; set; }
    }
}
