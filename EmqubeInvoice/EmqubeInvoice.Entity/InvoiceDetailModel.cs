using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class InvoiceDetailModel
    {
        public long TaxInvoiceId { get; set; }
        public int TAXInvoiceDetailId { get; set; }
        public short ProductId { get; set; }
        public string InvoiceProductDescription { get; set; }
        public Nullable<short> UOMId { get; set; }
        public decimal Quantity { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public decimal ProductDiscountRate { get; set; }
        public decimal ProductDiscountAmount { get; set; }
        public decimal SimplifiedDiscount { get; set; }
        public decimal SimplifiedVATCodeId { get; set; }
        public decimal SimplifiedDiscountRateId { get; set; }
        public byte VATCodeId { get; set; }
        public decimal InvoiceVatRate { get; set; }
        public decimal Amount { get; set; }
        public string ProductName { get; set; }
        public short ProductType { get; set; }
        public string ProductDescription { get; set; }
        public byte VATCode { get; set; }
        public Nullable<short> UOM { get; set; }
        public Nullable<short> CategoryId { get; set; }
        public string GovtCode { get; set; }
        public Nullable<decimal> PurchaseRate { get; set; }
        public Nullable<decimal> SellRate { get; set; }
        public bool IsActive { get; set; }
        public string UOMName { get; set; }
        public Nullable<bool> UOMVisibility { get; set; }
        public string VATCodeName { get; set; }
        public decimal VATRate { get; set; }
        public decimal TotalTaxableAmount { get; set; }
        public decimal TotalVATAmount { get; set; }
        public decimal TotalAmount{ get; set; }
        public bool? IsPaid { get; set; }
        public DateTime? InvoicePaidDate { get; set; }
    }
}
