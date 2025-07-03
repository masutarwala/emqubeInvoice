using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class QuoteModel
    {
        public long? QuoteId { get; set; }
        public string QuoteNumber { get; set; }
        public Nullable<int> CustomerId { get; set; }
        public string BillingAddress { get; set; }
        public Nullable<int> PlaceOfSupply { get; set; }
        public string DeliveryDateString { get; set; }
        public Nullable<System.DateTime> DeliveryDate { get; set; }
        public Nullable<System.DateTime> QuoteDate { get; set; }
        public string QuoteDateString { get; set; }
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
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedOn { get; set; }
        public Nullable<decimal> DiscountRate { get; set; }
        public Nullable<decimal> DiscountAmount { get; set; }
        public Nullable<short> VATType { get; set; }
        public Nullable<bool> IsTaxInclusive { get; set; }
        public string DivisionName { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string CustomerName { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencySymbol { get; set; }
        public string CurrencyConversionRate { get; set; }
        public Nullable<short> IType { get; set; }
        public Nullable<int> ITypeValue { get; set; }
        public string ITyepeText { get; set; }
        public string TpName { get; set; }
        public Nullable<byte> TpNoOfDays { get; set; }
        public Nullable<int> SexectiveId { get; set; }
        public Nullable<int> ReportingTo { get; set; }
        public string StateName { get; set; }
        public string StateCode { get; set; }
        public string CreatedFirstName { get; set; }
        public string CreatedLastName { get; set; }
        public string ModifiedFirstName { get; set; }
        public string ModifiedLastName { get; set; }
        public string SExecutiveFirstName { get; set; }
        public string SExecutiveLastName { get; set; }
        public string SExecutiveName { get; set; }

        public Nullable<short> VTypeId { get; set; }
        public Nullable<int> VTypeValue { get; set; }
        public string VTypeText { get; set; }
        public string ErMessage { get; set; }
        public byte? SimplifiedVATCodeId { get; set; }
        public decimal? SimplifiedDiscountRateId { get; set; }
        public decimal? SimplifiedDiscount { get; set; }
        public string QuoteRevNumber { get; set; }
        public Nullable<bool> showtotal { get; set; }
        public IList<QuoteDetailsModel> ProductList = new List<QuoteDetailsModel>();
       
        public int? QuoteType { get; set; }
        public int? QuoteTypeId { get; set; }
        public string QuotetypeText { get; set; }
    }

    public class QuoteDetailsModel
    {
       

        public Nullable<long> QuoteId { get; set; }
        public Nullable<int> QuoteDetailId { get; set; }
        public Nullable<short> ProductId { get; set; }
        public string InvoiceProductDescription { get; set; }
        public Nullable<short> UOMId { get; set; }
        public Nullable<decimal> Quantity { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public Nullable<decimal> ProductDiscountRate { get; set; }
        public Nullable<decimal> ProductDiscountAmount { get; set; }
        public Nullable<byte> VATCodeId { get; set; }
        public Nullable<decimal> InvoiceVatRate { get; set; }
        public Nullable<decimal> Amount { get; set; }
        public string ProductName { get; set; }
        public Nullable<short> ProductType { get; set; }
        public string ProductDescription { get; set; }
        public Nullable<byte> VATCode { get; set; }
        public Nullable<short> UOM { get; set; }
        public Nullable<short> CategoryId { get; set; }
        public string GovtCode { get; set; }
        public Nullable<decimal> PurchaseRate { get; set; }
        public Nullable<decimal> SellRate { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string UOMName { get; set; }
        public Nullable<bool> UOMVisibility { get; set; }
        public string VATCodeName { get; set; }
        public Nullable<decimal> VATRate { get; set; }
        public Nullable<System.DateTime> PaymentRecdDate { get; set; }
        public decimal? TotalVATAmount { get; set; }
        public decimal? TotalAmount { get; set; }
        public decimal? TotalTaxableAmount { get; set; }
        public string QuoteDateString { get; set; }
    }
    public class QuoteRevisionModel
    {

        public long QuoteId { get; set; }
        public string QuoteNumber { get; set; }
        public Nullable<System.DateTime> QuoteDate { get; set; }
        public string QuoteDateString { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedOn { get; set; }
    }
}