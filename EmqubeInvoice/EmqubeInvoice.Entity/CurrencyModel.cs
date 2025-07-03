using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class CurrencyModel
    {
        public short CurrencyId { get; set; }
        public string CurrencySymbol { get; set; }
        public string CurrencyName { get; set; }
        public string ConversionRate { get; set; }
    }

    public class MonthDataModel
    {
        public short MonthId { get; set; }
        public string Shortname { get; set; }
        public string  MonthName{ get; set; }
  
    }
}
