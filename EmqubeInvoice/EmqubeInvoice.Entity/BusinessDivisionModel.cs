using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class BusinessDivisionModel
    {
        public byte BusinessDivisionId { get; set; }
        public string DivisionName { get; set; }
        public bool IsActive { get; set; }
    }
}
