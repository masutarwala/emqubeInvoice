using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class CustomerListModel
    {
        public int CustomerId { get; set; }
        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }
        public short CustomerType { get; set; }
        public Nullable<short> IndustryId { get; set; }
        public bool IsIndividual { get; set; }
        public bool IsProspect { get; set; }
        public string Website { get; set; }
        public Nullable<int> ProfileId { get; set; }
        public string Designation { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public Nullable<short> UserType { get; set; }
        public Nullable<short> AddressType { get; set; }
        public Nullable<int> AddressId { get; set; }
        public Nullable<bool> IsPrimaryAddress { get; set; }
        public string Address { get; set; }
        public string CityName { get; set; }
        public Nullable<int> StateId { get; set; }
        public string Zipcode { get; set; }
        public Nullable<short> CountryId { get; set; }
        public string StateName { get; set; }
        public string CountryName { get; set; }
        public bool IsActive { get; set; }
        public string Status { get; set; }
        public bool VATEligible { get; set; }
        public string VATNo { get; set; }
        public Nullable<short> CurrencyId { get; set; }
        public string CurrencySymbol { get; set; }
        public string CurrencyName { get; set; }
        public string ConversionRate { get; set; }
        public Nullable<System.DateTime> InvoiceStartDate { get; set; }
        public string TermsandConditions { get; set; }
    }
    public class CustomerModel : CustomerListModel
    {
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public string VATNo { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
        public int? SiteUserId { get; set; }
        public int? CustomerTypeValue { get; set; }
#pragma warning disable CS0108 // Member hides inherited member; missing new keyword
        public bool? VATEligible { get; set; }
#pragma warning restore CS0108 // Member hides inherited member; missing new keyword
        public AddressModel ShippingAddress { get; set; }
        public AddressModel BillingAddress { get; set; }
    }

    public class AddressModel
    {
        public short? CountryId { get; set; }
        public int AddressId { get; set; }
        public string Address { get; set; }
        public string CityName { get; set; }
        public Nullable<int> StateId { get; set; }
        public string Zipcode { get; set; }
        public bool IsActive { get; set; }
    }
}
