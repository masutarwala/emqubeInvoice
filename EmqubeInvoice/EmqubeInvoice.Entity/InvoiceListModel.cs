using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class InvoiceListModel
    {

        public long TaxInvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDateString { get; set; }
        public string DivisionName { get; set; }
        public string CustomerName { get; set; }
        public string CurrencySymbol { get; set; }
        public Nullable<decimal> InvoiceTotal { get; set; }
        public Nullable<decimal> TotalVAT { get; set; }
        public string SExecutiveFirstName { get; set; }
        public string SExecutiveLastName { get; set; }
        public string SExecutiveName { get; set; }
        public DateTime? InvoicePaidDate { get; set; }
        public string PaymentRecdDateString { get; set; }
        public DateTime? PaymentRecdDate { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string InvoiceRevNumber { get; set; }
        public int? IsPaid { get; set; }
        public string ProductName { get; set; }
        public Nullable<decimal> PreTaxTotal { get; set; }
        public int IsEditable { get; set; }
    }
    public class QuoteListModel
    {

        public long TaxInvoiceId { get; set; }
        public string QuoteNumber { get; set; }
        public string QuoteDateString { get; set; }
        public string DivisionName { get; set; }
        public string CustomerName { get; set; }
        public string CurrencySymbol { get; set; }
        public Nullable<decimal> InvoiceTotal { get; set; }
        public Nullable<decimal> TotalVAT { get; set; }
        public string SExecutiveFirstName { get; set; }
        public string SExecutiveLastName { get; set; }
        public string SExecutiveName { get; set; }
        public DateTime? InvoicePaidDate { get; set; }
        public string PaymentRecdDateString { get; set; }
        public DateTime? PaymentRecdDate { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string InvoiceRevNumber { get; set; }
        public int? IsPaid { get; set; }
        public string ProductName { get; set; }
        public string QuotetypeText { get; set; }
        public short? Quotetype { get; set; }
        public int? QuotetypeValue { get; set; }

    }
}
