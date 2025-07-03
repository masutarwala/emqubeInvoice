using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class InvoiceModel
    {

        public long? TaxInvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public int CustomerId { get; set; }
        public string BillingAddress { get; set; }
        public Nullable<int> PlaceOfSupply { get; set; }
        public Nullable<System.DateTime> DeliveryDate { get; set; }
        public string DeliveryDateString { get; set; }
        public Nullable<System.DateTime> InvoiceDate { get; set; }
        public string InvoiceDateString { get; set; }
        public Nullable<System.DateTime> PaymentRecdDate { get; set; }
        public string PaymentRecdDateString { get; set; }
        public string AttentionOf { get; set; }
        public string LPONumber { get; set; }
        public Nullable<short> InvoiceType { get; set; }
        public Nullable<byte> AccountLedgerId { get; set; }
        public string CustomerVATNo { get; set; }
        public Nullable<int> SalesExecutiveId { get; set; }
        public Nullable<byte> BusinessDivisionId { get; set; }
        public Nullable<short> PaymentTermId { get; set; }
        public Nullable<short> CurrencyId { get; set; }
        public Nullable<decimal> ConversionRate { get; set; }
        public Nullable<decimal> PreTaxStdTotal { get; set; }
        public Nullable<decimal> PreTaxZeroTotal { get; set; }
        public Nullable<decimal> PreTaxExemptTotal { get; set; }
        public Nullable<decimal> PreTaxTotal { get; set; }
        public Nullable<decimal> TotalVAT { get; set; }
        public Nullable<decimal> InvoiceTotal { get; set; }
        public string FooterText { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public decimal InvoiceDiscountRate { get; set; }
        public decimal DiscountAmount { get; set; }
        public short VATType { get; set; }
        public bool IsTaxInclusive { get; set; }
        public string AccountLedgerName { get; set; }
        public string AccountLedgerCode { get; set; }
        public string DivisionName { get; set; }
        public bool IsActive { get; set; }
        public string CustomerName { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySymbol { get; set; }
        public string CurrencyConversionRate { get; set; }
        public short IType { get; set; }
        public int ITypeValue { get; set; }
        public string ITyepeText { get; set; }
        public string TpName { get; set; }
        public byte TpNoOfDays { get; set; }
        public Nullable<int> SexectiveId { get; set; }
        public Nullable<int> SexectiveReportingTo { get; set; }
        public string StateName { get; set; }
        public string StateCode { get; set; }
        public string CreatedFirstName { get; set; }
        public string CreatedLastName { get; set; }
        public string ModifiedFirstName { get; set; }
        public string ModifiedLastName { get; set; }
        public string SExecutiveFirstName { get; set; }
        public string SExecutiveLastName { get; set; }
        public string SExecutiveName { get; set; }
        public short VTypeId { get; set; }
        public int VTypeValue { get; set; }
        public string VTypeText { get; set; }
        public string ErMessage { get; set; }
        public byte SimplifiedVATCodeId { get; set; }
        public decimal SimplifiedDiscountRateId { get; set; }
        public decimal SimplifiedDiscount { get; set; }
  
        public IList<InvoiceDetailModel> ProductList = new List<InvoiceDetailModel>();

    }
    public class PaymentModel
    {
        public long? TaxInvoiceId { get; set; }
     
        public Nullable<System.DateTime> PaymentRecdDate { get; set; }
        public String PaymentRecdDateString { get; set; }


    }
}
