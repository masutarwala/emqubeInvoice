using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class ProductModel
    {
        public short ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
        public byte? VATCode { get; set; }
        public Nullable<short> UOM { get; set; }
        public short? ProductType { get; set; }
        public Nullable<short> CategoryId { get; set; }
        public string GovtCode { get; set; }
        public Nullable<decimal> PurchaseRate { get; set; }
        public Nullable<decimal> SellRate { get; set; }
        public bool IsActive { get; set; }
        public string UOMName { get; set; }
        public Nullable<bool> UOMVisibility { get; set; }
        public Nullable<int> ProductTypeValue { get; set; }
        public string ProductTypeText { get; set; }
        public string ProductCategoryName { get; set; }
        public string VATCodeName { get; set; }
        public Nullable<decimal> VATRate { get; set; }
        public string VATDescription { get; set; }
    }
}
