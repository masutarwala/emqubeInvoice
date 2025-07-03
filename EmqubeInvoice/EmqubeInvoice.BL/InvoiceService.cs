using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web.Mvc;
using System.Globalization;
using EmqubeInvoice.Interface;
using EmqubeInvoice.Entity;
using EmqubeInvoice.DAL;
using System.Data.SqlClient;
using System.Web;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Threading;
using System.Net;
using EmqubeInvoice.BL;
using System.Text.RegularExpressions;


namespace EmqubeInvoice.BL
{
    public class InvoiceService : IInvoiceService
    {

        EmqubeInvoiceEntities _context = null;
        /// <summary>
        /// get customerdetails
        /// </summary>
        /// <param name="customerId"></param>
        /// <returns></returns>
        public IList<CustomerListModel> GetCustomerList(int? customerId)
        {
            var customerList = new List<CustomerListModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {

                    var customers = _context.GetCustomerList(customerId).ToList();
                    foreach (var item in customers)
                    {
                        var customerModel = new CustomerListModel();
                        customerModel.Address = item.Address;
                        customerModel.AddressId = item.AddressId;
                        customerModel.AddressType = item.AddressType;
                        customerModel.CityName = item.CityName;
                        customerModel.CustomerCode = item.CustomerCode;
                        customerModel.CustomerId = item.CustomerId;
                        customerModel.CustomerName = item.CustomerName;
                        customerModel.CustomerType = item.CustomerType;
                        customerModel.Designation = item.Designation;
                        customerModel.Email = item.Email;
                        customerModel.FirstName = item.FirstName;
                        customerModel.IndustryId = item.IndustryId;
                        customerModel.IsIndividual = item.IsIndividual;
                        customerModel.IsPrimaryAddress = item.IsPrimaryAddress;
                        customerModel.IsProspect = item.IsProspect;
                        customerModel.LastName = item.LastName;
                        customerModel.Phone = item.Phone;
                        customerModel.ProfileId = item.ProfileId;
                        customerModel.StateId = item.StateId;
                        customerModel.UserType = item.UserType;
                        customerModel.Website = item.Website;
                        customerModel.Zipcode = item.Zipcode;
                        customerModel.StateId = item.StateId;
                        customerModel.StateName = item.StateName;
                        customerModel.CountryId = item.CountryId;
                        customerModel.CountryName = item.CountryName;
                        customerModel.IsActive = item.IsActive;
                        customerModel.VATEligible = item.VATEligible;
                        customerModel.VATNo = item.VATNo;
                        customerModel.CurrencyId = item.CurrencyId;
                        customerModel.CurrencyName = item.CurrencyName;
                        customerModel.CurrencySymbol = item.CurrencySymbol;
                        customerModel.ConversionRate = item.ConversionRate;
                        customerModel.InvoiceStartDate = item.InvoiceStartDate;
                        customerModel.TermsandConditions = item.TermsandConditions;
                        customerModel.Status = item.IsActive == true ? "Active" : "Inactive";
                        customerList.Add(customerModel);
                    }

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return customerList;
        }
        /// <summary>
        /// Add customer
        /// </summary>
        /// <param name="customerModel"></param>
        public void AddCustomer(CustomerModel customerModel)
        {
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                  
                    _context.AddUpdateCustomer(customerModel.SiteUserId, customerModel.CustomerId, customerModel.CustomerCode,
                                               customerModel.CustomerName, customerModel.Website, customerModel.CustomerTypeValue,
                                               customerModel.IsIndividual, customerModel.BillingAddress.CountryId, customerModel.VATNo,
                                               customerModel.VATEligible, customerModel.FirstName, customerModel.LastName,
                                               customerModel.Designation, customerModel.Email, customerModel.Phone, customerModel.ProfileId,
                                               customerModel.BillingAddress.AddressId, customerModel.BillingAddress.Address,
                                               customerModel.BillingAddress.CityName, customerModel.BillingAddress.Zipcode,
                                               customerModel.BillingAddress.StateId, customerModel.ShippingAddress.Address,
                                               customerModel.ShippingAddress.CityName, customerModel.ShippingAddress.Zipcode,
                                               customerModel.ShippingAddress.StateId, customerModel.ShippingAddress.AddressId,
                                               customerModel.IsActive, customerModel.CurrencyId,customerModel.IsProspect);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public CustomerModel GetCustomer(int? customerId)
        {
            var customerModel = new CustomerModel();
            customerModel.BillingAddress = new AddressModel();
            customerModel.BillingAddress = new AddressModel();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var customers = _context.GetCustomer(customerId).ToList();
                    foreach (var item in customers)
                    {
                        customerModel.Address = item.Address;
                        customerModel.AddressId = item.AddressId;
                        customerModel.AddressType = item.AddressType;
                        customerModel.CityName = item.CityName;
                        customerModel.CustomerCode = item.CustomerCode;
                        customerModel.CustomerId = item.CustomerId;
                        customerModel.CustomerName = item.CustomerName;
                        customerModel.CustomerType = item.CustomerType;
                        customerModel.Designation = item.Designation;
                        customerModel.Email = item.Email;
                        customerModel.FirstName = item.FirstName;
                        customerModel.IndustryId = item.IndustryId;
                        customerModel.IsIndividual = item.IsIndividual;
                        customerModel.IsProspect = item.IsProspect;
                        customerModel.LastName = item.LastName;
                        customerModel.Phone = item.Phone;
                        customerModel.ProfileId = item.ProfileId;
                        customerModel.UserType = item.UserType;
                        customerModel.Website = item.Website;
                        customerModel.IsActive = item.IsActive;
                        customerModel.VATEligible = item.VATEligible;
                        customerModel.VATNo = item.VATNo;
                        customerModel.CurrencyId = item.CurrencyId;
                        if (item.AddressTypeValue == 1)
                        {

                            customerModel.BillingAddress.Address = item.Address;
                            customerModel.BillingAddress.AddressId = (int)item.AddressId;
                            customerModel.BillingAddress.CityName = item.CityName;
                            customerModel.BillingAddress.StateId = item.StateId;
                            customerModel.BillingAddress.Zipcode = item.Zipcode;
                            customerModel.BillingAddress.CountryId = item.CountryId;

                        }
                        customerModel.ShippingAddress = new AddressModel();
                        if (item.AddressTypeValue == 2)
                        {

                            customerModel.ShippingAddress.Address = item.Address;
                            customerModel.ShippingAddress.AddressId = (int)item.AddressId;
                            customerModel.ShippingAddress.CityName = item.CityName;
                            customerModel.ShippingAddress.StateId = item.StateId;
                            customerModel.ShippingAddress.Zipcode = item.Zipcode;
                            customerModel.ShippingAddress.CountryId = item.CountryId;
                        }

                    }

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return customerModel;
        }
        // get Tax invoice details
        public IList<InvoiceDetailModel> GetInvoiceDetails(long? TaxInvoiceId)
        {
            IList<InvoiceDetailModel> TaxInvoiceDewtails = new List<InvoiceDetailModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var invoiceDetails = _context.GetTAXInvoiceDetailList(TaxInvoiceId).ToList();
                    foreach (var invoiceDetailItem in invoiceDetails)
                    {
                        InvoiceDetailModel detailItem = new InvoiceDetailModel();
                        detailItem.TaxInvoiceId = invoiceDetailItem.TaxInvoiceId;
                        detailItem.TAXInvoiceDetailId = invoiceDetailItem.TAXInvoiceDetailId;
                        detailItem.ProductId = invoiceDetailItem.ProductId;
                        detailItem.InvoiceProductDescription = invoiceDetailItem.InvoiceProductDescription;
                        detailItem.UOMId = invoiceDetailItem.UOMId;
                        detailItem.Quantity = invoiceDetailItem.Quantity;
                        detailItem.Rate = invoiceDetailItem.Rate;
                        detailItem.ProductDiscountRate = invoiceDetailItem.ProductDiscountRate;
                        detailItem.ProductDiscountAmount = invoiceDetailItem.ProductDiscountAmount;
                        detailItem.VATCodeId = invoiceDetailItem.VATCodeId;
                        detailItem.InvoiceVatRate = invoiceDetailItem.VATRate;
                        detailItem.Amount = invoiceDetailItem.Amount;
                        detailItem.ProductName = invoiceDetailItem.ProductName;
                        detailItem.ProductType = invoiceDetailItem.ProductType;
                        detailItem.ProductDescription = invoiceDetailItem.ProductDescription;
                        detailItem.VATCode = invoiceDetailItem.VATCode;
                        detailItem.UOM = invoiceDetailItem.UOM;
                        detailItem.CategoryId = invoiceDetailItem.CategoryId;
                        detailItem.GovtCode = invoiceDetailItem.GovtCode;
                        detailItem.PurchaseRate = invoiceDetailItem.PurchaseRate;
                        detailItem.SellRate = invoiceDetailItem.SellRate;
                        detailItem.IsActive = invoiceDetailItem.IsActive;
                        detailItem.UOMName = invoiceDetailItem.UOMName;
                        detailItem.UOMVisibility = invoiceDetailItem.UOMVisibility;
                        detailItem.VATCodeName = invoiceDetailItem.VATCodeName;
                        detailItem.VATRate = invoiceDetailItem.VATRate;
                        
                        TaxInvoiceDewtails.Add(detailItem);
                    }
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            return TaxInvoiceDewtails;
        }

        public IList<QuoteDetailsModel> GetQuoteDetails(long? TaxInvoiceId)
        {
            IList<QuoteDetailsModel> TaxInvoiceDewtails = new List<QuoteDetailsModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var invoiceDetails = _context.GetQuoteDetailList(TaxInvoiceId).ToList();
                    foreach (var invoiceDetailItem in invoiceDetails)
                    {
                        QuoteDetailsModel detailItem = new QuoteDetailsModel();
                        detailItem.QuoteId = invoiceDetailItem.QuoteId;
                        detailItem.QuoteDetailId = invoiceDetailItem.QuoteDetailId;
                        detailItem.ProductId = invoiceDetailItem.ProductId;
                        detailItem.InvoiceProductDescription = invoiceDetailItem.InvoiceProductDescription;
                        detailItem.UOMId = invoiceDetailItem.UOMId;
                        detailItem.Quantity = invoiceDetailItem.Quantity;
                        detailItem.Rate = invoiceDetailItem.Rate;
                        detailItem.ProductDiscountRate = invoiceDetailItem.ProductDiscountRate;
                        detailItem.ProductDiscountAmount = invoiceDetailItem.ProductDiscountAmount;
                        detailItem.VATCodeId = invoiceDetailItem.VATCodeId;
                        detailItem.InvoiceVatRate = invoiceDetailItem.VATRate;
                        detailItem.Amount = invoiceDetailItem.Amount;
                        detailItem.ProductName = invoiceDetailItem.ProductName;
                        detailItem.ProductType = invoiceDetailItem.ProductType;
                        detailItem.ProductDescription = invoiceDetailItem.ProductDescription;
                        detailItem.VATCode = invoiceDetailItem.VATCode;
                        detailItem.UOM = invoiceDetailItem.UOM;
                        detailItem.CategoryId = invoiceDetailItem.CategoryId;
                        detailItem.GovtCode = invoiceDetailItem.GovtCode;
                        detailItem.PurchaseRate = invoiceDetailItem.PurchaseRate;
                        detailItem.SellRate = invoiceDetailItem.SellRate;
                        detailItem.IsActive = invoiceDetailItem.IsActive;
                        detailItem.UOMName = invoiceDetailItem.UOMName;
                        detailItem.UOMVisibility = invoiceDetailItem.UOMVisibility;
                        detailItem.VATCodeName = invoiceDetailItem.VATCodeName;
                        detailItem.VATRate = invoiceDetailItem.VATRate;

                        TaxInvoiceDewtails.Add(detailItem);
                    }
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
            return TaxInvoiceDewtails;
        }

        public void  AddPayment(PaymentModel paymentModel)
        {
            try
            {
                DateTime PaymentRecdDatedt = new DateTime();
                if (paymentModel.PaymentRecdDate != null)
                    PaymentRecdDatedt = DateTime.ParseExact(paymentModel.PaymentRecdDateString, "d/M/yyyy", CultureInfo.InvariantCulture);

                using (_context = new EmqubeInvoiceEntities())
                {
                    var result = _context.TAXInvoices.SingleOrDefault(x => x.TaxInvoiceId == paymentModel.TaxInvoiceId);
            if (result != null)
            {
                result.PaymentRecdDate = PaymentRecdDatedt;
                       
                        _context.SaveChanges();
            }
                }
            }
            catch (Exception Ex)
            {
                throw Ex;
            }
        }

        // Insert update Invoice

        public InvoiceModel AddUpdateInvoice(InvoiceModel invoiceData)
        {
            InvoiceModel InvoiceItem = new InvoiceModel();
            try
            {
                //SqlTransaction tran = null;
                    if(invoiceData.TaxInvoiceId!=0 && invoiceData.TaxInvoiceId != null)
                    { 
                        IList<InvoiceDetailModel> ExistingProductList = GetInvoiceDetails(invoiceData.TaxInvoiceId).ToList();
                        if (ExistingProductList.Count > 0 && ExistingProductList.Count!= invoiceData.ProductList.Count)
                        {
                            IList<InvoiceDetailModel> DeletedProduct = (from p1 in ExistingProductList
                                            join p2 in invoiceData.ProductList
                                            on new { p1.TAXInvoiceDetailId}
                                            equals new { p2.TAXInvoiceDetailId} into grp
                                            from item in grp.DefaultIfEmpty()
                                            where item == null
                                            select p1).ToList();
                            foreach (InvoiceDetailModel p in DeletedProduct)
                            {
                                using (_context = new EmqubeInvoiceEntities())
                                {
                                    TAXInvoiceDetail item = _context.TAXInvoiceDetails.Where(c => c.TAXInvoiceDetailId == p.TAXInvoiceDetailId && c.ProductId == p.ProductId).FirstOrDefault();
                                    _context.TAXInvoiceDetails.Remove(item);
                                    _context.SaveChanges();
                                }
                            }
                        }
                    }
                using (_context = new EmqubeInvoiceEntities())
                {
                    if (invoiceData.VATType == 1 || invoiceData.IsTaxInclusive == true)
                    {
                        if (invoiceData.SimplifiedDiscountRateId == 1)
                        {
                            invoiceData.InvoiceDiscountRate = invoiceData.SimplifiedDiscount;
                            invoiceData.DiscountAmount = 0;
                        }
                        else
                        {
                            invoiceData.InvoiceDiscountRate = 0;
                            invoiceData.DiscountAmount = invoiceData.SimplifiedDiscount;
                        }

                    }
                    DateTime? InvoiceDatedt = new DateTime();
                    DateTime? DeliveryDatedt = new DateTime();
                    DateTime? PaymentRecdDatedt = new DateTime();

                    if (invoiceData.InvoiceDate != null)
                        InvoiceDatedt = DateTime.ParseExact(invoiceData.InvoiceDateString, "d/M/yyyy", CultureInfo.InvariantCulture);
                    else
                        InvoiceDatedt = null;
                    if (invoiceData.DeliveryDate != null)
                        DeliveryDatedt = DateTime.ParseExact(invoiceData.DeliveryDateString, "d/M/yyyy", CultureInfo.InvariantCulture);
                    else
                        DeliveryDatedt = null;
                    if (invoiceData.PaymentRecdDate != null)
                        PaymentRecdDatedt = DateTime.ParseExact(invoiceData.PaymentRecdDateString, "d/M/yyyy", CultureInfo.InvariantCulture);
                    else
                        PaymentRecdDatedt = null;
                    invoiceData.TaxInvoiceId = _context.InsertUpdateInvoice(invoiceData.TaxInvoiceId, invoiceData.InvoiceNumber, invoiceData.CustomerId, invoiceData.BillingAddress, invoiceData.PlaceOfSupply,
                                                    DeliveryDatedt, InvoiceDatedt, PaymentRecdDatedt, invoiceData.AttentionOf,
                                                    invoiceData.LPONumber, invoiceData.InvoiceType, invoiceData.AccountLedgerId, invoiceData.CustomerVATNo,
                                                    invoiceData.SalesExecutiveId, invoiceData.BusinessDivisionId, invoiceData.PaymentTermId, invoiceData.CurrencyId,
                                                    invoiceData.ConversionRate, invoiceData.PreTaxStdTotal, invoiceData.PreTaxZeroTotal, invoiceData.PreTaxExemptTotal,
                                                    invoiceData.PreTaxTotal, invoiceData.TotalVAT, invoiceData.InvoiceTotal, invoiceData.FooterText, invoiceData.CreatedBy,
                                                    invoiceData.InvoiceDiscountRate, invoiceData.DiscountAmount, invoiceData.VATType, invoiceData.IsTaxInclusive).FirstOrDefault();                             //TaxInvoiceId ?? 0;
                  
                    foreach (InvoiceDetailModel product in invoiceData.ProductList)
                    {
                        if (product.ProductDiscountRate == 1)

                        {
                            product.ProductDiscountRate = product.ProductDiscountAmount;
                            product.ProductDiscountAmount = 0;
                        }
                        else
                        {
                            product.ProductDiscountRate = 0;
                        }
                        _context.InsertUpdateInvoiceProductDetails(product.TAXInvoiceDetailId, invoiceData.TaxInvoiceId, product.ProductId,
                                                                   product.ProductDescription, product.UOMId, product.Quantity, product.Rate,
                                                                   product.ProductDiscountRate, product.ProductDiscountAmount, (product.VATCodeId == 0 ? invoiceData.SimplifiedVATCodeId : product.VATCodeId),
                                                                   product.VATRate, product.Amount);
                    }
                    InvoiceItem = GetInvoices(invoiceData.TaxInvoiceId).FirstOrDefault();
                    InvoiceDetailModel InvoiceProductItem = new InvoiceDetailModel();
                    IList<InvoiceDetailModel> ProductList = GetInvoiceDetails(invoiceData.TaxInvoiceId).ToList();
                    InvoiceItem.ProductList = ProductList;
                }
                //using (TransactionScope ts = new TransactionScope())
                //{
                //}
                // ts.Complete();
                InvoiceItem.ErMessage = "Success";
                //tran.Commit();
            }
            catch (Exception Ex)
            {
                InvoiceItem.ErMessage = Ex.ToString();
                throw Ex;
            }
            return InvoiceItem;
        }
        // Get Tax Invoice 
        public IList<InvoiceModel> GetInvoices(long? TaxInvoiceId)
        {
            IList<InvoiceModel> lstGetInvoice = new List<InvoiceModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var invoices =_context.GetTAXInvoiceList(TaxInvoiceId).ToList();
                    foreach (var invoiceItem in invoices)
                    {
                        var invoiceModel = new InvoiceModel();
                        invoiceModel.TaxInvoiceId = invoiceItem.TaxInvoiceId;
                        invoiceModel.InvoiceNumber = invoiceItem.InvoiceNumber;
                        invoiceModel.CustomerId = invoiceItem.CustomerId;
                        invoiceModel.BillingAddress = invoiceItem.BillingAddress;
                        invoiceModel.PlaceOfSupply = invoiceItem.PlaceOfSupply;
                        invoiceModel.DeliveryDate = invoiceItem.DeliveryDate;
                        invoiceModel.DeliveryDateString = invoiceItem.DeliveryDateString;
                        invoiceModel.InvoiceDate = invoiceItem.InvoiceDate;
                        invoiceModel.InvoiceDateString = invoiceItem.InvoiceDateString;
                        //if (invoiceItem.InvoiceDate != null)
                        //    invoiceModel.InvoiceDateString = (invoiceItem.InvoiceDate ?? DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.CurrentCulture);
                        invoiceModel.PaymentRecdDate = invoiceItem.PaymentRecdDate;
                        invoiceModel.PaymentRecdDateString = invoiceItem.PaymentRecdDateString;
                        invoiceModel.AttentionOf = invoiceItem.AttentionOf;
                        invoiceModel.LPONumber = invoiceItem.LPONumber;
                        invoiceModel.InvoiceType = invoiceItem.InvoiceType;
                        invoiceModel.AccountLedgerId = invoiceItem.AccountLedgerId;
                        invoiceModel.CustomerVATNo = invoiceItem.CustomerVATNo;
                        invoiceModel.SalesExecutiveId = invoiceItem.SalesExecutiveId;
                        invoiceModel.BusinessDivisionId = invoiceItem.BusinessDivisionId;
                        invoiceModel.PaymentTermId = invoiceItem.PaymentTermId;
                        invoiceModel.CurrencyId = invoiceItem.CurrencyId;
                        invoiceModel.ConversionRate = invoiceItem.ConversionRate;
                        invoiceModel.PreTaxStdTotal = invoiceItem.PreTaxStdTotal;
                        invoiceModel.PreTaxZeroTotal = invoiceItem.PreTaxZeroTotal;
                        invoiceModel.PreTaxExemptTotal = invoiceItem.PreTaxExemptTotal;
                        invoiceModel.PreTaxTotal = invoiceItem.PreTaxTotal;
                        invoiceModel.TotalVAT = invoiceItem.TotalVAT;
                        invoiceModel.InvoiceTotal = invoiceItem.InvoiceTotal;
                        invoiceModel.FooterText = invoiceItem.FooterText;
                        invoiceModel.CreatedBy = invoiceItem.CreatedBy;
                        invoiceModel.CreatedOn = invoiceItem.CreatedOn;
                        invoiceModel.ModifiedBy = invoiceItem.ModifiedBy;
                        invoiceModel.ModifiedOn = invoiceItem.ModifiedOn;
                        invoiceModel.InvoiceDiscountRate = invoiceItem.InvoiceDiscountRate;
                        invoiceModel.DiscountAmount = invoiceItem.DiscountAmount;
                        invoiceModel.VATType = invoiceItem.VATType;
                        invoiceModel.IsTaxInclusive = invoiceItem.IsTaxInclusive;
                        invoiceModel.AccountLedgerName = invoiceItem.AccountLedgerName;
                        invoiceModel.AccountLedgerCode = invoiceItem.AccountLedgerCode;
                        invoiceModel.DivisionName = invoiceItem.DivisionName;
                        invoiceModel.IsActive = invoiceItem.IsActive;
                        invoiceModel.CustomerName = invoiceItem.CustomerName;
                        invoiceModel.CurrencyName = invoiceItem.CurrencyName;
                        invoiceModel.CurrencySymbol = invoiceItem.CurrencySymbol;
                        invoiceModel.CurrencyConversionRate = invoiceItem.CurrencyConversionRate;
                        invoiceModel.IType = invoiceItem.IType;
                        invoiceModel.ITypeValue = invoiceItem.ITypeValue;
                        invoiceModel.ITyepeText = invoiceItem.ITyepeText;
                        invoiceModel.TpName = invoiceItem.TpName;
                        invoiceModel.TpNoOfDays = invoiceItem.TpNoOfDays;
                        invoiceModel.SexectiveId = invoiceItem.SexectiveId;
                        invoiceModel.SexectiveReportingTo = invoiceItem.SexectiveReportingTo;
                        invoiceModel.StateName = invoiceItem.StateName;
                        invoiceModel.StateCode = invoiceItem.StateCode;
                        invoiceModel.CreatedFirstName = invoiceItem.CreatedFirstName;
                        invoiceModel.CreatedLastName = invoiceItem.CreatedLastName;
                        invoiceModel.ModifiedFirstName = invoiceItem.ModifiedFirstName;
                        invoiceModel.ModifiedLastName = invoiceItem.ModifiedLastName;
                        invoiceModel.SExecutiveFirstName = invoiceItem.SExecutiveFirstName;
                        invoiceModel.SExecutiveLastName = invoiceItem.SExecutiveLastName;
                        invoiceModel.SExecutiveName = invoiceItem.SExecutiveFirstName+" "+ invoiceItem.SExecutiveLastName;
                        invoiceModel.VTypeId = invoiceItem.VTypeId;
                        invoiceModel.VTypeValue = invoiceItem.VTypeValue;
                        invoiceModel.VTypeText = invoiceItem.VTypeText;
                        invoiceModel.ProductList = GetInvoiceDetails(TaxInvoiceId);
                        lstGetInvoice.Add(invoiceModel);
                    }

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return lstGetInvoice;
        }


        
      public IList<QuoteModel> GetQuotes(long? TaxInvoiceId)
        {
            IList<QuoteModel> lstGetQuote = new List<QuoteModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var quotes = _context.GetQuoteList(TaxInvoiceId).ToList();
                    foreach (var quotesItem in quotes)
                    {
                        var quotesModel = new QuoteModel();
                        quotesModel.QuoteId = quotesItem.QuoteId;
                        quotesModel.QuoteNumber = quotesItem.QuoteNumber;
                        quotesModel.QuoteRevNumber = quotesItem.QuoteRevNumber;
                        quotesModel.CustomerId = quotesItem.CustomerId;
                        quotesModel.BillingAddress = quotesItem.BillingAddress;
                        quotesModel.PlaceOfSupply = quotesItem.PlaceOfSupply;
                        quotesModel.DeliveryDate = quotesItem.DeliveryDate;
                        quotesModel.DeliveryDateString = quotesItem.DeliveryDateString;
                        quotesModel.QuoteDate = quotesItem.QuoteDate;
                        quotesModel.QuoteDateString = quotesItem.QuoteDateString;
                        //if (invoiceItem.InvoiceDate != null)
                        //    invoiceModel.InvoiceDateString = (invoiceItem.InvoiceDate ?? DateTime.Now).ToString("yyyy-MM-dd", CultureInfo.CurrentCulture);
                        quotesModel.PaymentRecdDate = quotesItem.PaymentRecdDate;
                        quotesModel.PaymentRecdDateString = quotesItem.PaymentRecdDateString;
                        quotesModel.AttentionOf = quotesItem.AttentionOf;
                        quotesModel.LPONumber = quotesItem.LPONumber;
                        quotesModel.InvoiceType = quotesItem.InvoiceType;
                        quotesModel.AccountLedgerId = quotesItem.AccountLedgerId;
                        quotesModel.CustomerVATNo = quotesItem.CustomerVATNo;
                        quotesModel.SalesExecutiveId = quotesItem.SalesExecutiveId;
                        quotesModel.BusinessDivisionId = quotesItem.BusinessDivisionId;
                        quotesModel.PaymentTermId = quotesItem.PaymentTermId;
                        quotesModel.CurrencyId = quotesItem.CurrencyId;
                        quotesModel.ConversionRate = quotesItem.ConversionRate;
                        quotesModel.PreTaxStdTotal = quotesItem.PreTaxStdTotal;
                        quotesModel.PreTaxZeroTotal = quotesItem.PreTaxZeroTotal;
                        quotesModel.PreTaxExemptTotal = quotesItem.PreTaxExemptTotal;
                        quotesModel.PreTaxTotal = quotesItem.PreTaxTotal;
                        quotesModel.TotalVAT = quotesItem.TotalVAT;
                        quotesModel.InvoiceTotal = quotesItem.InvoiceTotal;
                        quotesModel.FooterText = quotesItem.FooterText;
                        quotesModel.CreatedBy = quotesItem.CreatedBy;
                        quotesModel.CreatedOn = quotesItem.CreatedOn;
                        quotesModel.ModifiedBy = quotesItem.ModifiedBy;
                        quotesModel.ModifiedOn = quotesItem.ModifiedOn;
                        quotesModel.CurrencyConversionRate = quotesItem.CurrencyConversionRate;
                        quotesModel.DiscountAmount = quotesItem.DiscountAmount;
                        quotesModel.DiscountRate = quotesItem.DiscountRate;
                        quotesModel.VATType = quotesItem.VATType;
                        quotesModel.IsTaxInclusive = quotesItem.IsTaxInclusive;

                        quotesModel.DivisionName = quotesItem.DivisionName;
                        quotesModel.IsActive = quotesItem.IsActive;
                        quotesModel.CustomerName = quotesItem.CustomerName;
                        quotesModel.CurrencyName = quotesItem.CurrencyName;
                        quotesModel.CurrencySymbol = quotesItem.CurrencySymbol;

                        quotesModel.IType = quotesItem.IType;
                        quotesModel.ITypeValue = quotesItem.ITypeValue;
                        quotesModel.ITyepeText = quotesItem.ITyepeText;
                        quotesModel.TpName = quotesItem.TpName;
                        quotesModel.TpNoOfDays = quotesItem.TpNoOfDays;
                        quotesModel.SexectiveId = quotesItem.SexectiveId;

                        quotesModel.StateName = quotesItem.StateName;
                        quotesModel.StateCode = quotesItem.StateCode;
                        quotesModel.CreatedFirstName = quotesItem.CreatedFirstName;
                        quotesModel.CreatedLastName = quotesItem.CreatedLastName;
                        quotesModel.ModifiedFirstName = quotesItem.ModifiedFirstName;
                        quotesModel.ModifiedLastName = quotesItem.ModifiedLastName;
                        quotesModel.SExecutiveFirstName = quotesItem.SExecutiveFirstName;
                        quotesModel.SExecutiveLastName = quotesItem.SExecutiveLastName;
                        quotesModel.SExecutiveName = quotesItem.SExecutiveFirstName + " " + quotesItem.SExecutiveLastName;
                        quotesModel.showtotal = quotesItem.showtotal;
                        quotesModel.ProductList = GetQuoteDetails(TaxInvoiceId);
                        quotesModel.QuotetypeText = quotesItem.Quotetype;
                        quotesModel.QuoteTypeId  = quotesItem.QuoteTypeId;
                        quotesModel.QuoteType = quotesItem.QtypeValue;
                        lstGetQuote.Add(quotesModel);
                    }

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return lstGetQuote;
        }

       public IList<QuoteListModel> GetQuoteList()
        {  IList<QuoteListModel> QuoteList = new List<QuoteListModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var quotes = _context.GetQuoteList(null).ToList();
                    foreach (var quoteItem in quotes)
                    {
                        var quoteModel = new QuoteListModel();
                        quoteModel.TaxInvoiceId = quoteItem.QuoteId;
                        quoteModel.QuoteNumber = quoteItem.QuoteNumber;
                        quoteModel.QuoteDateString = quoteItem.QuoteDateString;
                        quoteModel.QuoteDateString = quoteItem.QuoteDateString;
                        quoteModel.InvoiceTotal = quoteItem.InvoiceTotal;
                        quoteModel.DivisionName = quoteItem.DivisionName;
                        quoteModel.CustomerName = quoteItem.CustomerName;
                        quoteModel.CurrencySymbol = quoteItem.CurrencySymbol;
                        quoteModel.SExecutiveFirstName = quoteItem.SExecutiveFirstName;
                        quoteModel.SExecutiveLastName = quoteItem.SExecutiveLastName;
                        quoteModel.SExecutiveName = quoteItem.SExecutiveFirstName+""+quoteItem.SExecutiveLastName;
                        quoteModel.PaymentRecdDateString = quoteItem.     PaymentRecdDateString;
                        quoteModel.PaymentRecdDate = quoteItem.PaymentRecdDate;
                        quoteModel.InvoiceDate = quoteItem.QuoteDate;
                        quoteModel.TotalVAT = quoteItem.TotalVAT;
                        quoteModel.ProductName = quoteItem.ProductName;
                        quoteModel.QuotetypeText = quoteItem.Quotetype;
                        quoteModel.Quotetype=quoteItem.QuoteTypeId;
                        quoteModel.QuotetypeValue = quoteItem.QtypeValue;

                        QuoteList.Add(quoteModel);
                    }

}

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return QuoteList;
        }

        public QuoteModel AddUpdateQuote(QuoteModel QuoteData)
        {
            QuoteModel QuoteItem = new QuoteModel();
            try
            {
                //SqlTransaction tran = null;
                if (QuoteData.QuoteId != 0 && QuoteData.QuoteId != null)
                {
                    IList<QuoteDetailsModel> ExistingProductList = GetQuoteDetails(QuoteData.QuoteId).ToList();
                    if (ExistingProductList.Count > 0 && ExistingProductList.Count != QuoteData.ProductList.Count)
                    {
                        IList<QuoteDetailsModel> DeletedProduct = (from p1 in ExistingProductList
                                                                    join p2 in QuoteData.ProductList
                                                                    on new { p1.QuoteId, p1.ProductId,p1.QuoteDetailId }
                                                                    equals new { p2.QuoteId, p2.ProductId,p2.QuoteDetailId } into grp
                                                                    from item in grp.DefaultIfEmpty()
                                                                    where item == null
                                                                    select p1).ToList();
                        foreach (QuoteDetailsModel p in DeletedProduct)
                        {
                            using (_context = new EmqubeInvoiceEntities())
                            {
                                QuoteDetail item = _context.QuoteDetails.Where(c => c.QuoteId == p.QuoteId && c.ProductId == p.ProductId).FirstOrDefault();
                                _context.QuoteDetails.Remove(item);
                                _context.SaveChanges();
                            }
                        }
                    }
                }
                using (_context = new EmqubeInvoiceEntities())
                {
                    if (QuoteData.VATType == 1 || QuoteData.IsTaxInclusive == true)
                    {
                        //if (invoiceData.SimplifiedDiscountRateId == 1)
                        //{
                        //    invoiceData.InvoiceDiscountRate = invoiceData.SimplifiedDiscount;
                        //    invoiceData.DiscountAmount = 0;
                        //}
                        //else
                        //{
                        //    invoiceData.InvoiceDiscountRate = 0;
                        //    invoiceData.DiscountAmount = invoiceData.SimplifiedDiscount;
                        //}

                    }
                    QuoteData.QuoteId = _context.InsertUpdateQoute(QuoteData.QuoteId, QuoteData.QuoteNumber, QuoteData.CustomerId, QuoteData.BillingAddress, QuoteData.PlaceOfSupply,
                      QuoteData.DeliveryDate, QuoteData.QuoteDate, QuoteData.PaymentRecdDate, QuoteData.AttentionOf,
                                                QuoteData.LPONumber, QuoteData.InvoiceType, QuoteData.AccountLedgerId, QuoteData.CustomerVATNo,
                                                QuoteData.SalesExecutiveId, QuoteData.BusinessDivisionId, QuoteData.PaymentTermId, QuoteData.CurrencyId,
                                                QuoteData.ConversionRate, QuoteData.PreTaxStdTotal, QuoteData.PreTaxZeroTotal, QuoteData.PreTaxExemptTotal,
                                                QuoteData.PreTaxTotal, QuoteData.TotalVAT, QuoteData.InvoiceTotal, QuoteData.FooterText, QuoteData.CreatedBy,
                                                QuoteData.DiscountRate, QuoteData.DiscountAmount, QuoteData.VATType, QuoteData.IsTaxInclusive, QuoteData.showtotal, (short)QuoteData.QuoteType).FirstOrDefault();                             //TaxInvoiceId ?? 0;

                    foreach (QuoteDetailsModel product in QuoteData.ProductList)
                    {
                        if (product.ProductDiscountRate == 1)

                        {
                            product.ProductDiscountRate = product.ProductDiscountAmount;
                            product.ProductDiscountAmount = 0;
                        }
                        else
                        {
                            product.ProductDiscountRate = 0;
                        }
                        _context.InsertUpdateQuoteProductDetails(product.QuoteDetailId, QuoteData.QuoteId, product.ProductId,
                                                                   product.ProductDescription, product.UOMId, product.Quantity, product.Rate,
                                                                   product.ProductDiscountRate, product.ProductDiscountAmount, (product.VATCodeId == 0 ? QuoteData.SimplifiedVATCodeId : product.VATCodeId),
                                                                   product.VATRate, product.Amount);
                    }
                    QuoteItem = GetQuotes(QuoteData.QuoteId).FirstOrDefault();
                    QuoteDetailsModel InvoiceProductItem = new QuoteDetailsModel();
                    IList<QuoteDetailsModel> ProductList = GetQuoteDetails(QuoteData.QuoteId).ToList();
                    QuoteItem.ProductList = ProductList;
                }
                //using (TransactionScope ts = new TransactionScope())
                //{
                //}
                // ts.Complete();
                QuoteItem.ErMessage = "Success";
                //tran.Commit();
            }
            catch (Exception Ex)
            {
                QuoteItem.ErMessage = Ex.ToString();
                throw Ex;
            }
            return QuoteItem;
        }

        public IList<QuoteRevisionModel> getQuoteRevisions(int? TaxInvoiceId) {
            IList<QuoteRevisionModel> InvoiceList = new List<QuoteRevisionModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var invoices = _context.getQuoteRevisions(TaxInvoiceId).ToList();
                    foreach (var invoiceItem in invoices)
                    {
                        var invoiceModel = new QuoteRevisionModel();
                        invoiceModel.QuoteId = invoiceItem.QuoteId;
                        invoiceModel.QuoteNumber = invoiceItem.QuoteNumber;
                        invoiceModel.QuoteDate = invoiceItem.QuoteDate;
                        invoiceModel.QuoteDateString = invoiceItem.QuoteDateString;
                        invoiceModel.CreatedOn = invoiceItem.CreatedOn;
                        invoiceModel.CreatedBy = invoiceItem.CreatedBy;
                  
                        InvoiceList.Add(invoiceModel);
                    }

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return InvoiceList;

        }
        public IList<InvoiceListModel> GetInvoiceList()
        {
            IList<InvoiceListModel> InvoiceList = new List<InvoiceListModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var invoices = _context.GetInvoiceList().ToList();
                    foreach (var invoiceItem in invoices)
                    {
                        var invoiceModel = new InvoiceListModel();
                        invoiceModel.TaxInvoiceId = invoiceItem.TaxInvoiceId;
                        invoiceModel.InvoiceNumber = invoiceItem.InvoiceNumber;
                        invoiceModel.InvoiceDateString = invoiceItem.InvoiceDateString;
                        invoiceModel.InvoiceTotal = invoiceItem.InvoiceTotal;
                        invoiceModel.DivisionName = invoiceItem.DivisionName;
                        invoiceModel.CustomerName = invoiceItem.CustomerName;
                        invoiceModel.CurrencySymbol = invoiceItem.CurrencySymbol;
                        invoiceModel.SExecutiveFirstName = invoiceItem.SExecutiveFirstName;
                        invoiceModel.SExecutiveLastName = invoiceItem.SExecutiveLastName;
                        invoiceModel.SExecutiveName = invoiceItem.SExecutiveFirstName + " " + invoiceItem.SExecutiveLastName;
                        invoiceModel.PaymentRecdDateString = invoiceItem.PaymentRecdDateString;
                        invoiceModel.PaymentRecdDate = invoiceItem.PaymentRecdDate;
                        invoiceModel.InvoiceDate = invoiceItem.InvoiceDate;
                        invoiceModel.TotalVAT = invoiceItem.TotalVAT;
                        invoiceModel.IsPaid = (invoiceItem.PaymentRecdDate==null)?2:1;
                        invoiceModel.ProductName = invoiceItem.ProductName;
                        invoiceModel.PreTaxTotal = invoiceItem.PreTaxTotal;
                        invoiceModel.IsEditable = invoiceItem.IsEditable;
                        InvoiceList.Add(invoiceModel);
                    }

                }

            }
            catch (Exception ex)
            {
                throw ex;
            }

            return InvoiceList;
        }
        public static string NumberToWords(int number)
        {
            if (number == 0)
                return "zero";

            if (number < 0)
                return "minus " + NumberToWords(Math.Abs(number));

            string words = "";

            if ((number / 1000000) > 0)
            {
                words += NumberToWords(number / 1000000) + " million ";
                number %= 1000000;
            }

            if ((number / 1000) > 0)
            {
                words += NumberToWords(number / 1000) + " thousand ";
                number %= 1000;
            }

            if ((number / 100) > 0)
            {
                words += NumberToWords(number / 100) + " hundred ";
                number %= 100;
            }

            if (number > 0)
            {
                if (words != "")
                    words += "and ";

                var unitsMap = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
                var tensMap = new[] { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if ((number % 10) > 0)
                        words += "-" + unitsMap[number % 10];
                }
            }

            return words;
        }
        public static void addCell(PdfPTable table, string text, int fontType, int border, int colspan, int alignment, int fontSize, iTextSharp.text.BaseColor color, int verticalAlign, iTextSharp.text.BaseColor backGroundcolor, int paddingValue = 3, bool isfooter = false)
        {
            string fontpath = Environment.GetEnvironmentVariable("SystemRoot") + "\\fonts\\Arial.ttf";
            BaseFont basefont = BaseFont.CreateFont(fontpath, BaseFont.IDENTITY_H, true);
            iTextSharp.text.Font arialfont = new iTextSharp.text.Font(basefont, fontSize, fontType, color);
            var titleFont = FontFactory.GetFont("Arial", 14, Font.BOLD);
            var boldTableFont = FontFactory.GetFont("Arial", 9, Font.BOLD);
            var bodyFont = FontFactory.GetFont("Arial", 9, Font.NORMAL);
            //Create a font from the base font 
            if (fontType != 1)
            {
                PdfPCell cell = new PdfPCell(new Phrase(text, bodyFont));
                if (text.ToLower() != "sr. no")
                {
                    if (!isfooter)
                        cell.PaddingTop = paddingValue;
                    cell.PaddingBottom = paddingValue;
                }
                else
                {
                    if (!isfooter)
                        cell.PaddingTop = 3;
                    cell.PaddingBottom = 3;
                }
                cell.NoWrap = false;
                cell.Colspan = colspan;
                cell.HorizontalAlignment = alignment;
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Border = border;
                cell.VerticalAlignment = verticalAlign;
                cell.BackgroundColor = backGroundcolor;
                table.AddCell(cell);
            }
            else
            {
                PdfPCell cell = new PdfPCell(new Phrase(text, boldTableFont));
                if (text.ToLower() != "sr. no")
                {
                    if (!isfooter)
                        cell.PaddingTop = paddingValue;
                    cell.PaddingBottom = paddingValue;
                }
                else
                {
                    if (!isfooter)
                        cell.PaddingTop = 3;
                    cell.PaddingBottom = 3;
                }
                cell.NoWrap = false;
                cell.Colspan = colspan;
                cell.HorizontalAlignment = alignment;
                cell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                cell.Border = border;
                cell.VerticalAlignment = verticalAlign;
                cell.BackgroundColor = backGroundcolor;
                table.AddCell(cell);
            }
        }

        private static PdfPCell CreateCell(Phrase Phrase = null, int paddingValue = 3)
        {

            var c = new PdfPCell(Phrase);
            c.PaddingTop = paddingValue;
            c.PaddingBottom = paddingValue;
            return c;
        }


        public string GenerateQuote(int TaxInvoiceId)
        {
            CultureInfo formatInfo = new CultureInfo("es-US", false);
            string FileName = "";
            string InvoiceType = "";
            string Division = "";
            int CountryId = 0;
            string CountryName = "";
              try
            {
                QuoteModel InvoiceItem = new QuoteModel();
                IList<QuoteDetailsModel> ProductList = new List<QuoteDetailsModel>();
                using (_context = new EmqubeInvoiceEntities())
                {
                    InvoiceItem = GetQuotes(TaxInvoiceId).FirstOrDefault();
                    ProductList = GetQuoteDetails(TaxInvoiceId).ToList();
                    var CustomerItem = GetCustomerList(InvoiceItem.CustomerId).FirstOrDefault();
                    string Address1 = InvoiceItem.BillingAddress;
                    string Address2 = "";
                    string Address3 = "";
                    string[] Addressdata = InvoiceItem.BillingAddress.Split('\n');
                    if (Addressdata.Length > 0)
                        Address1 = Addressdata[0];
                    if (Addressdata.Length > 1)
                        Address2 = Addressdata[1];
                    if (Addressdata.Length > 2)
                        Address3 = Addressdata[2];
                    if (InvoiceItem.showtotal == false)
                    {
                        InvoiceItem.InvoiceTotal = 0;
                    }
                    string ExecutiveName = InvoiceItem.SExecutiveFirstName + " " + InvoiceItem.SExecutiveLastName;
                    using (_context = new EmqubeInvoiceEntities())
                    {
                        InvoiceType = _context.Parameters.Where(c => c.ParameterId == InvoiceItem.InvoiceType).First().Text;
                        Division = _context.BusinessDivisions.Where(c => c.BusinessDivisionId == InvoiceItem.BusinessDivisionId).FirstOrDefault().DivisionName;
                        CountryId = _context.States.Where(c => c.StateId == (InvoiceItem.PlaceOfSupply ?? 0)).FirstOrDefault().CountryId;
                        CountryName = _context.Countries.Where(c => c.CountryId == CountryId).FirstOrDefault().CountryName;
                    }


                    if (InvoiceItem != null)
                    {

                        Document document = new Document(iTextSharp.text.PageSize.A4, 50, 50, 50, 50);
                        QuotePDFFooter page = new QuotePDFFooter();
                        string FilePath = "";
                        try
                        {
                            HttpContext.Current.Response.ContentType = "application/pdf";
                            FilePath = HttpContext.Current.Request.PhysicalApplicationPath.ToString();
                        }
                        catch (Exception Ex)
                        {
                            HttpContext.Current = new HttpContext(new HttpRequest("", emQubeLibrary.DataHelper.GetTagValue("SiteAddress"), ""), new HttpResponse(new StringWriter()));
                            HttpContext.Current.Response.ContentType = "application/pdf";
                            FilePath = AppDomain.CurrentDomain.BaseDirectory.ToString().Split(new string[] { "bin" }, StringSplitOptions.None)[0];

                        }
                        FileStream fs = null;
                        string directoryPath = FilePath + "\\Documents\\Quote\\";
                        Directory.CreateDirectory(directoryPath);
                        FileName = directoryPath + InvoiceItem.QuoteNumber + InvoiceItem.QuoteRevNumber + "-" + InvoiceItem.CustomerName.Split(' ')[0] + "-" + InvoiceItem.DivisionName + "-" + ((Double)InvoiceItem.InvoiceTotal).ToString("##,#.00", formatInfo) + InvoiceItem.CurrencySymbol + ".pdf";
                        fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.None);
                        PdfWriter writer = PdfWriter.GetInstance(document, fs);
                        document.Open();
                        var titleFont = FontFactory.GetFont("Arial", 14, Font.BOLD);
                        var boldTableFont = FontFactory.GetFont("Arial", 10, Font.BOLD);
                        var bodyFont = FontFactory.GetFont("Arial", 10, Font.NORMAL);

                        var boldTableFontHead = FontFactory.GetFont("Arial", 11, Font.BOLD);
                        var bodyFontHead = FontFactory.GetFont("Arial", 11, Font.NORMAL);

                        var boldTableFontinner = FontFactory.GetFont("Arial", 9, Font.BOLD);
                        var bodyFontinner = FontFactory.GetFont("Arial", 9, Font.NORMAL);
                        PdfPTable invoiceTable = new PdfPTable(3);
                        invoiceTable.HorizontalAlignment = 0;
                        invoiceTable.WidthPercentage = 100;
                        invoiceTable.SetWidths(new float[] { 5, 2, 3 });

                        Paragraph pCompanyValue = new Paragraph();
                        Phrase pCompanyName = new Phrase("Emqube LLC\n", boldTableFont);
                        Phrase pAddressLine1 = new Phrase("PO Box 111248, Dubai . UAE\n", bodyFont);
                        Phrase pPhoneandEmail = new Phrase("Tel: 04 3593570   Email: accountsdubai@emqube.com\n", bodyFont);
                        //Phrase pAddressLine2 = new Phrase("TRN # 100247583600003", bodyFont);
                        Phrase pAddressLine2 = new Phrase();
                        pAddressLine2.Add(new Chunk("TRN: ", boldTableFont));
                        pAddressLine2.Add(new Chunk("100247583600003", bodyFont));

                        pCompanyValue.Add(pCompanyName);
                        pCompanyValue.Add(pAddressLine1);
                        pCompanyValue.Add(pPhoneandEmail);
                        pCompanyValue.Add(pAddressLine2);

                        PdfPCell Companycell = CreateCell(pCompanyValue, 1);//new PdfPCell(pCompanyValue);
                        Companycell.Border = Rectangle.NO_BORDER;
                        Companycell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                        invoiceTable.AddCell(Companycell);


                        PdfPCell blanckcell = CreateCell();
                        blanckcell.Border = Rectangle.NO_BORDER;
                        invoiceTable.AddCell(blanckcell);

                        string imageFile = HttpContext.Current.Request.PhysicalApplicationPath.ToString() + "\\Content\\logo\\logo.jpg";
                        iTextSharp.text.Image mypic = iTextSharp.text.Image.GetInstance(imageFile);
                        //PdfWriter writer = PdfWriter.GetInstance(document, fs);
                        writer.PageEvent = page;
                        document.Open();
                        PdfPTable table = new PdfPTable(1);
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(imageFile);
                        //logo.ScaleToFit(10f, 50f);
                        iTextSharp.text.pdf.PdfPCell imgCell1 = new iTextSharp.text.pdf.PdfPCell();
                        mypic.Border = Rectangle.NO_BORDER;
                        PdfPCell imagecell = CreateCell();
                        imagecell.Border = Rectangle.NO_BORDER;
                        imagecell.AddElement(mypic);
                        invoiceTable.AddCell(imagecell);

                        PdfPTable taxInvoiceTable = new PdfPTable(3);
                        taxInvoiceTable.HorizontalAlignment = 0;
                        taxInvoiceTable.WidthPercentage = 100;
                             if (InvoiceItem.QuoteType == 1)//1 - quote ,2 - proforma invoice
                        taxInvoiceTable.SetWidths(new float[] { 4, 3, 3 });
                            else
                                taxInvoiceTable.SetWidths(new float[] { 3, 4, 3 });

                        Phrase phraseTAXINVOICE = new Phrase();
                        if(InvoiceItem.QuoteType == 1)//1 - quote ,2 - proforma invoice
                        phraseTAXINVOICE.Add(new Chunk("QUOTE", boldTableFontHead));
                        else
                        phraseTAXINVOICE.Add(new Chunk("PROFORMA INVOICE", boldTableFontHead));

                        PdfPCell cellTAXINVOICE = CreateCell(phraseTAXINVOICE);
                        cellTAXINVOICE.Border = (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER);
                        taxInvoiceTable.AddCell(cellTAXINVOICE);

                        Phrase phraseInvoceNo = new Phrase();
                        if (InvoiceItem.QuoteType == 1)//1 - quote ,2 - proforma invoice
                        phraseInvoceNo.Add(new Chunk("Quote No." + InvoiceItem.QuoteNumber, boldTableFontHead));
                        else
                            phraseInvoceNo.Add(new Chunk("Proforma Invoice No." + InvoiceItem.QuoteNumber, boldTableFontHead));
                      

                        PdfPCell cellInvoceNo = CreateCell(phraseInvoceNo);
                        cellInvoceNo.Border = (Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER);
                        taxInvoiceTable.AddCell(cellInvoceNo);

                        Phrase phraseInvoceDated = new Phrase();
                        phraseInvoceDated.Add(new Chunk("Dated: " + (!string.IsNullOrEmpty(InvoiceItem.QuoteDateString) ? InvoiceItem.QuoteDateString.Replace("-", ".") : null), boldTableFontHead));
                        PdfPCell cellInvoceDated = CreateCell(phraseInvoceDated);
                        cellInvoceDated.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                        cellInvoceDated.Border = (Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER);
                        taxInvoiceTable.AddCell(cellInvoceDated);
                        invoiceTable.DefaultCell.Padding = 200.0F;
                        table.DefaultCell.Border = Rectangle.BOX;
                        table.TotalWidth = 650f;
                        document.Add(invoiceTable);
                        document.Add(taxInvoiceTable);
                        document.Add(new Paragraph("\n"));

                        PdfPTable customerTable = new PdfPTable(2);
                        customerTable.HorizontalAlignment = 0;
                        customerTable.WidthPercentage = 100;
                        customerTable.SetWidths(new float[] { 6, 4 });
                        addCell(customerTable, "Bill To", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                        // addCell(customerTable, "Currency:     "+ InvoiceItem.CurrencySymbol, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        Phrase phrase = new Phrase();
                        phrase.Add(new Chunk("Currency:            ", boldTableFont));
                        phrase.Add(new Chunk(InvoiceItem.CurrencySymbol, bodyFont));

                        PdfPCell cellCurrency = CreateCell(phrase, 0);//new PdfPCell(phrase);
                        cellCurrency.Border = (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellCurrency);
                        //customerTable.AddCell(phrase);

                        addCell(customerTable, CustomerItem.CustomerName, iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);

                        Phrase phraseRate = new Phrase();
                        phraseRate.Add(new Chunk("Rate:                    ", boldTableFont));
                        phraseRate.Add(new Chunk(InvoiceItem.CurrencyConversionRate.ToString().Trim() + " AED", bodyFont));
                        PdfPCell cellRate = CreateCell(phraseRate, 0);
                        cellRate.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellRate);

                        addCell(customerTable, Address1, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);

                        
                        PdfPCell emptyCell2 = new PdfPCell(new Phrase(""));
                        emptyCell2.Border = Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER;
                        customerTable.AddCell(emptyCell2);


                        Phrase phraseInvoiceType = new Phrase();
                        phraseInvoiceType.Add(new Chunk("", boldTableFont));
                        phraseInvoiceType.Add(new Chunk("", bodyFont));

                        PdfPCell cellInvoiceType = CreateCell(phraseInvoiceType, 0);
                        cellInvoiceType.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellInvoiceType);

                        //addCell(customerTable, Address2.Trim(), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 1);
                        Phrase phraseExecutive = new Phrase();
                        phraseExecutive.Add(new Chunk("Executive:            ", boldTableFont));
                        phraseExecutive.Add(new Chunk(ExecutiveName, bodyFont));

                        PdfPCell cellExecutive = CreateCell(phraseExecutive, 0);
                        cellExecutive.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellExecutive);
                        //addCell(customerTable, "Executive:    " + ExecutiveName, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(customerTable, Address3, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 1);

                        //added by mohsin 
                        if (!string.IsNullOrWhiteSpace(InvoiceItem.CustomerVATNo) && InvoiceItem.CustomerVATNo.Trim().ToUpper() != "NA")
                        {
                            PdfPCell emptyCell1 = new PdfPCell(new Phrase(""));
                            emptyCell1.Border = Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER;
                            customerTable.AddCell(emptyCell1);

                            Phrase VatTax = new Phrase();
                            VatTax.Add(new Chunk("Customer TRN # ", bodyFont));
                            VatTax.Add(new Chunk(InvoiceItem.CustomerVATNo ?? "", bodyFont));
                            PdfPCell cellVatTax = CreateCell(VatTax, 0);
                            cellVatTax.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                            cellVatTax.PaddingBottom = 5;
                            customerTable.AddCell(cellVatTax);
                        }
                        //added by mohsin

                        Phrase phraseDivision = new Phrase();
                        phraseDivision.Add(new Chunk("Division:               ", boldTableFont));
                        phraseDivision.Add(new Chunk(Division, bodyFont));
                        PdfPCell cellDivision = CreateCell(phraseDivision, 0);
                        cellDivision.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellDivision);

                        //addCell(customerTable, "Division:    " + Division, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                         addCell(customerTable, " " + " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 3);

                        
                        
                        
                        Phrase phraseDeliveryDate = new Phrase();
                        phraseDeliveryDate.Add(new Chunk(" ", boldTableFont));
                        phraseDeliveryDate.Add(new Chunk((" "), bodyFont));

                        PdfPCell cellDeliveryDate = CreateCell(phraseDeliveryDate, 0);
                        cellDeliveryDate.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellDeliveryDate);
                        
                        Phrase phraseYourRef = new Phrase();
                        phraseYourRef.Add(new Chunk(" ", boldTableFont));
                        phraseYourRef.Add(new Chunk(" ", bodyFont));

                        PdfPCell cellYourRef = CreateCell(phraseYourRef, 0);
                        cellYourRef.Border = (Rectangle.TOP_BORDER | Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER | Rectangle.BOTTOM_BORDER);
                        customerTable.AddCell(cellYourRef);
                        

                        Phrase phrasePlaceofSupply = new Phrase();
                        phrasePlaceofSupply.Add(new Chunk("Place of Supply: ", boldTableFont));
                        phrasePlaceofSupply.Add(new Chunk(InvoiceItem.StateName + ", " + CountryName, bodyFont));
                        PdfPCell cellPlaceofSupply = CreateCell(phrasePlaceofSupply, 0);
                        cellPlaceofSupply.PaddingBottom = 3;
                        cellPlaceofSupply.Border = (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellPlaceofSupply);


                        PdfPCell cell1 = CreateCell(new Phrase("Bill To", bodyFont));

                        document.Add(customerTable);

                        PdfPTable productTable = new PdfPTable(6);
                        productTable.HorizontalAlignment = 0;
                        productTable.WidthPercentage = 100;
                        productTable.SetWidths(new float[] { 1, 10, 4, 3, 4, 4 });

                        addCell(productTable, "Sr. No", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "Description", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "Taxable Amount", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "VAT %", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "VAT Amount", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "Total", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        int SerialNo = 0;
                        foreach (QuoteDetailsModel item in ProductList)
                        {
                            SerialNo = SerialNo + 1;
                            //ProductList.FirstOrDefault().TotalTaxableAmount = ProductList.FirstOrDefault().TotalTaxableAmount +((item.Quantity * (item.Rate ?? 1)));
                            //ProductList.FirstOrDefault().TotalVATAmount = ProductList.FirstOrDefault().TotalVATAmount + ((item.Quantity * (item.Rate ?? 1)) * (item.InvoiceVatRate / 100));


                            //ProductList.FirstOrDefault().TotalAmount = ProductList.FirstOrDefault().TotalAmount + item.Amount;
                            addCell(productTable, SerialNo.ToString(), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, (item.InvoiceProductDescription == null ? "" : item.InvoiceProductDescription), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, (Math.Round(((Double)item.Quantity * (Double)(item.Rate ?? 1)), 2)).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, (Math.Round((Double)item.InvoiceVatRate)).ToString() + "%", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, (Math.Round(((Double)item.Quantity * (Double)(item.Rate ?? 1)) * (Double)(item.InvoiceVatRate / 100), 2)).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, (Math.Round((Double)item.Amount, 2)).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            //  (Math.Round(item.Quantity * (item.Rate ?? 1), 2)).ToString("##,#.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        }

                        //int BlankCells = 10 - ProductList.Count;
                        //for (int p = 0; p < BlankCells; p++)
                        //{
                        //    addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                        //    addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                        //    addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                        //    addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                        //    addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                        //    addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                        //}
                        if (InvoiceItem.showtotal == true)
                        {

                            addCell(productTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, "Totals", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, ((Double)InvoiceItem.PreTaxTotal).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, ((Double)InvoiceItem.TotalVAT).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        }
                        var decPlaces = (InvoiceItem.InvoiceTotal % 1) * 100;
                        string numberInWordsMain = "";
                        Decimal? AEDTotalTaxableAmount = null;
                        Decimal? AEDTotalVATAmount = null;
                        string AEDTotalTaxableAmountInWords = "";
                        string AEDTotalVATAmountInWords = "";
                        Decimal? AEDTotalTaxableAmountdecimal = null;
                        Decimal? AEDTotalVATAmountdecimal = null;
                        var CurrencyUAE = new Currency();
                        TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;

                        using (_context = new EmqubeInvoiceEntities())
                        {
                            CurrencyUAE = _context.Currencies.Where(c => c.CurrencyId == 1).FirstOrDefault();
                        }

                        if (InvoiceItem.showtotal == true)
                        {
                            if (InvoiceItem.CurrencyId != 1)
                            {
                                AEDTotalTaxableAmount = InvoiceItem.InvoiceTotal * InvoiceItem.ConversionRate ?? 1;
                                AEDTotalVATAmount = InvoiceItem.TotalVAT * InvoiceItem.ConversionRate ?? 1;
                            }
                            else
                            {
                                AEDTotalTaxableAmount = InvoiceItem.InvoiceTotal;
                                AEDTotalVATAmount = InvoiceItem.TotalVAT;
                            }
                            AEDTotalTaxableAmountdecimal = (AEDTotalTaxableAmount % 1) * 100;
                            AEDTotalVATAmountdecimal = (AEDTotalVATAmount % 1) * 100;

                            if (AEDTotalTaxableAmountdecimal > 0)
                                AEDTotalTaxableAmountInWords = textInfo.ToTitleCase(CurrencyUAE.CurrencyName + " " + NumberToWords((int)AEDTotalTaxableAmount) + " and " + NumberToWords((int)AEDTotalTaxableAmountdecimal) + " Fills.").Replace("And", "and");
                            else
                                AEDTotalTaxableAmountInWords = textInfo.ToTitleCase(CurrencyUAE.CurrencyName + " " + NumberToWords((int)AEDTotalTaxableAmount)) + " and Zero Fills.";

                            if (AEDTotalVATAmountdecimal > 0)
                                AEDTotalVATAmountInWords = textInfo.ToTitleCase(CurrencyUAE.CurrencyName + " " + NumberToWords((int)AEDTotalVATAmount) + " and " + NumberToWords((int)AEDTotalVATAmountdecimal) + " Fills.").Replace("And", "and");
                            else
                                AEDTotalVATAmountInWords = textInfo.ToTitleCase(CurrencyUAE.CurrencyName + " " + NumberToWords((int)AEDTotalVATAmount)) + " and Zero Fills.";





                            if (InvoiceItem.CurrencyId == 1)
                            {
                                if (decPlaces > 0)
                                    numberInWordsMain = InvoiceItem.CurrencyName + " " + NumberToWords((int)InvoiceItem.InvoiceTotal) + " and " + NumberToWords((int)decPlaces) + " Fills.";
                                else
                                    numberInWordsMain = InvoiceItem.CurrencyName + " " + NumberToWords((int)InvoiceItem.InvoiceTotal) + " and Zero Fills.";
                            }
                            else if (InvoiceItem.CurrencyId == 2)
                            {
                                if (decPlaces > 0)
                                    numberInWordsMain = InvoiceItem.CurrencyName + " " + NumberToWords((int)InvoiceItem.InvoiceTotal) + " and " + NumberToWords((int)decPlaces) + " Cents.";
                                else
                                    numberInWordsMain = InvoiceItem.CurrencyName + " " + NumberToWords((int)InvoiceItem.InvoiceTotal) + " and Zero Cents.";
                            }
                        }

                        if (InvoiceItem.showtotal == true)
                        {
                            addCell(productTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, textInfo.ToTitleCase(numberInWordsMain).Replace("And", "and"), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, "Total Payable (" + InvoiceItem.CurrencySymbol + ")", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 3, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, ((Double)InvoiceItem.InvoiceTotal).ToString("##,0.00", formatInfo), iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 3, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        }
                        document.Add(new Paragraph("\n"));
                        document.Add(productTable);
                        document.Add(new Paragraph("\n"));


                        if (InvoiceItem.showtotal == true)
                        {


                            PdfPTable taxableTable = new PdfPTable(2);
                        taxableTable.HorizontalAlignment = 0;
                        taxableTable.WidthPercentage = 100;
                        taxableTable.SetWidths(new float[] { 5, 5 });

                        addCell(taxableTable, "Taxable Value", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(taxableTable, "VAT Amount", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        string TaxableAmnt = (AEDTotalTaxableAmount ?? 0).ToString("##,0.00", formatInfo) + " " + CurrencyUAE.CurrencySymbol;
                        string VATAmnt = (AEDTotalVATAmount ?? 0).ToString("##,0.00", formatInfo) + " " + CurrencyUAE.CurrencySymbol;

                        if (InvoiceItem.CurrencyId != 1)
                        {
                            TaxableAmnt = ((Double)InvoiceItem.PreTaxTotal).ToString("##,0.00", formatInfo) + " " + InvoiceItem.CurrencySymbol + " / " + TaxableAmnt;
                            VATAmnt = ((Double)InvoiceItem.TotalVAT).ToString("##,0.00", formatInfo) + " " + InvoiceItem.CurrencySymbol + " / " + VATAmnt;


                        }
                        Paragraph ptaxableValue = new Paragraph();
                        Phrase phptaxableValueNo = new Phrase(TaxableAmnt + "\n\n", boldTableFontinner);
                        Phrase phphptaxableValueNoWord = new Phrase(AEDTotalTaxableAmountInWords, bodyFontinner);

                        ptaxableValue.Add(phptaxableValueNo);
                        ptaxableValue.Add(phphptaxableValueNoWord);

                        PdfPCell mycell = CreateCell(ptaxableValue, 5);
                        mycell.HorizontalAlignment = Rectangle.NO_BORDER;
                        taxableTable.AddCell(mycell);

                        Paragraph pVATValue = new Paragraph();
                        Phrase phpVATValueNo = new Phrase(VATAmnt + "\n\n", boldTableFontinner);
                        Phrase phpVATValueWord = new Phrase(AEDTotalVATAmountInWords, bodyFontinner);

                        pVATValue.Add(phpVATValueNo);
                        pVATValue.Add(phpVATValueWord);

                        PdfPCell myVATcell = CreateCell(pVATValue, 5);
                        myVATcell.HorizontalAlignment = Rectangle.NO_BORDER;
                        taxableTable.AddCell(myVATcell);

                        document.Add(taxableTable);
                        document.Add(new Paragraph("\n"));
                    }
                        // Terms
                        PdfPTable tremTable = new PdfPTable(2);
                        tremTable.HorizontalAlignment = 0;
                        tremTable.WidthPercentage = 100;
                        tremTable.SetWidths(new float[] { 5, 5 });

                        //string Terms = InvoiceItem.FooterText.Replace("<p>", "").Replace("</p>", "").Replace("<em>", "").Replace("</em>", "").Replace("</strong>", "");
                        InvoiceItem.FooterText = Regex.Replace(InvoiceItem.FooterText, @"\s+", " ");
                        if (!string.IsNullOrEmpty(InvoiceItem.FooterText))
                        {
                            int p = 0;
                            addCell(tremTable, "Terms", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                            string[] BankData = InvoiceItem.FooterText.Replace("<br />", "</p>").Replace("<br/>", "</p>").Split(new string[] { "</p>" }, StringSplitOptions.None);
                            BankData[0] = "Payment Terms: " + InvoiceItem.TpName;
                            foreach (string data in BankData)
                            {
                                if (p == 0)
                                    addCell(tremTable, "For Emqube LLC", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                                if (!string.IsNullOrEmpty(data))
                                {
                                    string DataValue = data.Replace("<p>", "").Replace("<em>", "").Replace("</em>", "").Replace("</strong>", "");
                                    p = p + 1;
                                    if (p != BankData.Length - 1)
                                    {
                                        if (DataValue.IndexOf("<strong>") > -1)
                                        {
                                            DataValue = DataValue.Replace("<strong>", "");
                                            addCell(tremTable, Regex.Replace(DataValue, @"\s+", " "), iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 2, true);

                                        }
                                        else
                                        {
                                            addCell(tremTable, DataValue, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 2, true);
                                        }
                                        if (p == 4)
                                            addCell(tremTable, "This is a computer generated quote and does not need", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 2, true);
                                        else if (p == 5)
                                            addCell(tremTable, "a signature or seal.", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 2, true);
                                        else
                                            addCell(tremTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                                    }
                                    else
                                    {
                                        addCell(tremTable, DataValue, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 3, true);
                                        addCell(tremTable, "Authorized Signatory", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                                    }

                                }
                            }
                        }



                        document.Add(tremTable);
                        document.Add(new Paragraph("\n"));
                       
                        document.Close();
                       // FileName = InvoiceItem.QuoteNumber + "Quote" + DateTime.Now.ToString("MMM yyyy") + ".pdf";
                        FileName = InvoiceItem.QuoteNumber + InvoiceItem.QuoteRevNumber + "-" + InvoiceItem.CustomerName.Split(' ')[0] + "-" + InvoiceItem.DivisionName + "-" + ((Double)InvoiceItem.InvoiceTotal).ToString("##,#.00", formatInfo) + InvoiceItem.CurrencySymbol + ".pdf";
                        // }
                    }
                }
                return FileName;
            }
            catch (Exception Ex)
            {
                FileName = "";
                return FileName;
            }


        }


        public string GenerateInvoice(int TaxInvoiceId)
        {            
            CultureInfo formatInfo = new CultureInfo("es-US", false);
            string FileName = "";
            string InvoiceType = "";
            string Division = "";
            int CountryId = 0;
            string CountryName = "";
           
            try
            {
                InvoiceModel InvoiceItem = new InvoiceModel();
                IList<InvoiceDetailModel> ProductList = new List<InvoiceDetailModel>();
                using (_context = new EmqubeInvoiceEntities())
                {
                    InvoiceItem = GetInvoices(TaxInvoiceId).FirstOrDefault();
                    ProductList = GetInvoiceDetails(TaxInvoiceId).ToList();
                    var CustomerItem = GetCustomerList(InvoiceItem.CustomerId).FirstOrDefault();
                    string Address1 = InvoiceItem.BillingAddress;
                    string Address2 = "";
                    string Address3 = "";
                    string[] Addressdata = InvoiceItem.BillingAddress.Split('\n');
                    if(Addressdata.Length>0)
                    Address1 = Addressdata[0];
                    if (Addressdata.Length > 1)
                        Address2 = Addressdata[1];
                    if (Addressdata.Length > 2)
                        Address3 = Addressdata[2];
                   
                    string ExecutiveName = InvoiceItem.SExecutiveFirstName + " " + InvoiceItem.SExecutiveLastName;
                    using (_context = new EmqubeInvoiceEntities())
                    {
                        InvoiceType = _context.Parameters.Where(c => c.ParameterId == InvoiceItem.InvoiceType).First().Text;
                        //FooterText = _context.AppSettings.FirstOrDefault().FooterText;

                        Division = _context.BusinessDivisions.Where(c => c.BusinessDivisionId == InvoiceItem.BusinessDivisionId).FirstOrDefault().DivisionName;
                        CountryId = _context.States.Where(c => c.StateId == (InvoiceItem.PlaceOfSupply ?? 0)).FirstOrDefault().CountryId;
                        CountryName = _context.Countries.Where(c => c.CountryId == CountryId).FirstOrDefault().CountryName;
                    }
                    //if (!string.IsNullOrEmpty(FooterText))
                    //{
                    //    string[] BankData = FooterText.Split(new string[] { "@#$" }, StringSplitOptions.None);
                    //    AccountName = BankData[0];
                    //    BankName = BankData[1];
                    //    AccountNo = BankData[2];
                    //    IBAN = BankData[3];
                    //    SwiftCode = BankData[4];
                    //    if (BankData.Length > 4)
                    //        RemitBank = BankData[5];
                    //}



                    if (InvoiceItem != null)
                    {

                        Document document = new Document(iTextSharp.text.PageSize.A4, 50, 50, 50, 50);
                        PDFFooter page = new PDFFooter();
                        string FilePath = "";
                        try
                        {
                            HttpContext.Current.Response.ContentType = "application/pdf";
                            FilePath = HttpContext.Current.Request.PhysicalApplicationPath.ToString();
                        }
                        catch (Exception Ex)
                        {
                            HttpContext.Current = new HttpContext(new HttpRequest("", emQubeLibrary.DataHelper.GetTagValue("SiteAddress"), ""), new HttpResponse(new StringWriter()));
                            HttpContext.Current.Response.ContentType = "application/pdf";
                            FilePath = AppDomain.CurrentDomain.BaseDirectory.ToString().Split(new string[] { "bin" }, StringSplitOptions.None)[0];

                        }
                        FileStream fs = null;
                        string directoryPath = FilePath + "\\Documents\\Invoice\\";
                        Directory.CreateDirectory(directoryPath);

                        FileName = directoryPath + InvoiceItem.InvoiceNumber + "-"+ InvoiceItem.CustomerName.Split(' ')[0] + "-" + InvoiceItem.DivisionName +"-" + ((Double)InvoiceItem.InvoiceTotal).ToString("##,#.00", formatInfo) + InvoiceItem.CurrencySymbol + ".pdf";
                        if ((System.IO.File.Exists(FileName)))
                        {
                            System.IO.File.Delete(FileName);
                        }
                        fs = new FileStream(FileName, FileMode.Create, FileAccess.Write, FileShare.None);
                        PdfWriter writer = PdfWriter.GetInstance(document, fs);
                        document.Open();
                        var titleFont = FontFactory.GetFont("Arial", 14, Font.BOLD);
                        var boldTableFont = FontFactory.GetFont("Arial", 10, Font.BOLD);
                        var bodyFont = FontFactory.GetFont("Arial", 10, Font.NORMAL);

                        var boldTableFontHead = FontFactory.GetFont("Arial", 11, Font.BOLD);
                        var bodyFontHead = FontFactory.GetFont("Arial", 11, Font.NORMAL);

                        var boldTableFontinner = FontFactory.GetFont("Arial", 9, Font.BOLD);
                        var bodyFontinner = FontFactory.GetFont("Arial", 9, Font.NORMAL);
                        PdfPTable invoiceTable = new PdfPTable(3);
                        invoiceTable.HorizontalAlignment = 0;
                        invoiceTable.WidthPercentage = 100;
                        invoiceTable.SetWidths(new float[] { 5, 2, 3 });
                        //invoiceTable.DefaultCell.Border = iTextSharp.text.Rectangle.RECTANGLE;
                        //invoiceTable.SpacingAfter = 30;

                        //myTable.AddCell(p);

                        Paragraph pCompanyValue = new Paragraph();
                        Phrase pCompanyName = new Phrase("Emqube LLC\n", boldTableFont);
                        Phrase pAddressLine1 = new Phrase("PO Box 111248, Dubai . UAE\n", bodyFont);
                        Phrase pPhoneandEmail = new Phrase("Tel: 04 3593570   Email: accountsdubai@emqube.com\n", bodyFont);
                        //Phrase pAddressLine2 = new Phrase("TRN # 100247583600003", bodyFont);
                        Phrase pAddressLine2 = new Phrase();
                        pAddressLine2.Add(new Chunk("TRN: ", boldTableFont));
                        pAddressLine2.Add(new Chunk("100247583600003", bodyFont));

                        pCompanyValue.Add(pCompanyName);
                        pCompanyValue.Add(pAddressLine1);
                        pCompanyValue.Add(pPhoneandEmail);
                        pCompanyValue.Add(pAddressLine2);

                        PdfPCell Companycell = CreateCell(pCompanyValue, 1);//new PdfPCell(pCompanyValue);
                        Companycell.Border = Rectangle.NO_BORDER;
                        Companycell.VerticalAlignment = PdfPCell.ALIGN_MIDDLE;
                        invoiceTable.AddCell(Companycell);


                        PdfPCell blanckcell = CreateCell();
                        blanckcell.Border = Rectangle.NO_BORDER;
                        invoiceTable.AddCell(blanckcell);

                        string imageFile = HttpContext.Current.Request.PhysicalApplicationPath.ToString() + "\\Content\\logo\\logo.jpg";
                        iTextSharp.text.Image mypic = iTextSharp.text.Image.GetInstance(imageFile);
                        //PdfWriter writer = PdfWriter.GetInstance(document, fs);
                        writer.PageEvent = page;
                        document.Open();
                        PdfPTable table = new PdfPTable(1);
                        iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(imageFile);
                        //logo.ScaleToFit(10f, 50f);
                        iTextSharp.text.pdf.PdfPCell imgCell1 = new iTextSharp.text.pdf.PdfPCell();
                        mypic.Border = Rectangle.NO_BORDER;
                        PdfPCell imagecell = CreateCell();
                        imagecell.Border = Rectangle.NO_BORDER;
                        imagecell.AddElement(mypic);
                        invoiceTable.AddCell(imagecell);

                        PdfPTable taxInvoiceTable = new PdfPTable(3);
                        taxInvoiceTable.HorizontalAlignment = 0;
                        taxInvoiceTable.WidthPercentage = 100;
                        taxInvoiceTable.SetWidths(new float[] { 4, 3, 3 });

                        Phrase phraseTAXINVOICE = new Phrase();
                        phraseTAXINVOICE.Add(new Chunk("TAX INVOICE", boldTableFontHead));
                        PdfPCell cellTAXINVOICE = CreateCell(phraseTAXINVOICE);
                        cellTAXINVOICE.Border = (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER);
                        taxInvoiceTable.AddCell(cellTAXINVOICE);

                        Phrase phraseInvoceNo = new Phrase();
                        phraseInvoceNo.Add(new Chunk("Invoice No." + InvoiceItem.InvoiceNumber, boldTableFontHead));
                        PdfPCell cellInvoceNo = CreateCell(phraseInvoceNo);
                        cellInvoceNo.Border = (Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER);
                        taxInvoiceTable.AddCell(cellInvoceNo);

                        Phrase phraseInvoceDated = new Phrase();
                        phraseInvoceDated.Add(new Chunk("Dated: " + (!string.IsNullOrEmpty(InvoiceItem.InvoiceDateString)? InvoiceItem.InvoiceDateString.Replace("-","."):null), boldTableFontHead));
                        PdfPCell cellInvoceDated = CreateCell(phraseInvoceDated);
                        cellInvoceDated.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                        cellInvoceDated.Border = (Rectangle.RIGHT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER);
                        taxInvoiceTable.AddCell(cellInvoceDated);

                        //addCell(invoiceTable, "TAX INVOICE", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER), 0, PdfPCell.ALIGN_LEFT, 11, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //addCell(invoiceTable, "Invoce No." + InvoiceItem.InvoiceNumber, iTextSharp.text.Font.BOLD, (Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER), 0, PdfPCell.ALIGN_LEFT, 11, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        // addCell(invoiceTable, "Dated: " +InvoiceItem.InvoiceDateString, iTextSharp.text.Font.BOLD, (Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 11, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        invoiceTable.DefaultCell.Padding = 200.0F;
                        table.DefaultCell.Border = Rectangle.BOX;
                        table.TotalWidth = 650f;
                        document.Add(invoiceTable);
                        document.Add(taxInvoiceTable);
                        document.Add(new Paragraph("\n"));
                        PdfPTable customerTable = new PdfPTable(2);
                        customerTable.HorizontalAlignment = 0;
                        customerTable.WidthPercentage = 100;
                        customerTable.SetWidths(new float[] { 6, 4 });
                        addCell(customerTable, "Bill To", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                        // addCell(customerTable, "Currency:     "+ InvoiceItem.CurrencySymbol, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        Phrase phrase = new Phrase();
                        phrase.Add(new Chunk("Currency:            ", boldTableFont));
                        phrase.Add(new Chunk(InvoiceItem.CurrencySymbol, bodyFont));

                        PdfPCell cellCurrency = CreateCell(phrase, 0);//new PdfPCell(phrase);
                        cellCurrency.Border = (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellCurrency);
                        //customerTable.AddCell(phrase);

                        addCell(customerTable, CustomerItem.CustomerName, iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);

                        Phrase phraseRate = new Phrase();
                        phraseRate.Add(new Chunk("Rate:                    ", boldTableFont));
                        phraseRate.Add(new Chunk(InvoiceItem.CurrencyConversionRate.ToString().Trim() + " AED", bodyFont));
                        PdfPCell cellRate = CreateCell(phraseRate, 0);
                        cellRate.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellRate);
                        //customerTable.AddCell(phraseRate);
                        //addCell(customerTable, "Rate:         " + InvoiceItem.CurrencyConversionRate+" AED", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        addCell(customerTable, Address1, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);

                        Phrase phraseInvoiceType = new Phrase();
                        phraseInvoiceType.Add(new Chunk("Invoice Type:       ", boldTableFont));
                        phraseInvoiceType.Add(new Chunk(InvoiceType, bodyFont));

                        PdfPCell cellInvoiceType = CreateCell(phraseInvoiceType, 0);
                        cellInvoiceType.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellInvoiceType);
                        //addCell(customerTable, "Invoice Type: " + InvoiceType, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        addCell(customerTable, Address2.Trim(), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 1);
                        Phrase phraseExecutive = new Phrase();
                        phraseExecutive.Add(new Chunk("Executive:            ", boldTableFont));
                        phraseExecutive.Add(new Chunk(ExecutiveName, bodyFont));

                        PdfPCell cellExecutive = CreateCell(phraseExecutive, 0);
                        cellExecutive.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellExecutive);
                        //addCell(customerTable, "Executive:    " + ExecutiveName, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(customerTable, Address3, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 1);

                        Phrase phraseDivision = new Phrase();
                        phraseDivision.Add(new Chunk("Division:               ", boldTableFont));
                        phraseDivision.Add(new Chunk(Division, bodyFont));
                        PdfPCell cellDivision = CreateCell(phraseDivision, 0);
                        cellDivision.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellDivision);

                        //addCell(customerTable, "Division:    " + Division, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(customerTable, "Customer TRN # " + InvoiceItem.CustomerVATNo, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 3);

                        Phrase phraseDeliveryDate = new Phrase();
                        phraseDeliveryDate.Add(new Chunk("Delivery Date:      ", boldTableFont));
                        phraseDeliveryDate.Add(new Chunk((!string.IsNullOrEmpty(InvoiceItem.DeliveryDateString)? InvoiceItem.DeliveryDateString.Replace("-","."):null), bodyFont));

                        PdfPCell cellDeliveryDate = CreateCell(phraseDeliveryDate, 0);
                        cellDeliveryDate.Border = (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellDeliveryDate);
                        // addCell(customerTable, "Delivery Date: "+(InvoiceItem.DeliveryDate??DateTime.Now).ToString("dd-mm-yy",CultureInfo.CurrentCulture), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        Phrase phraseYourRef = new Phrase();
                        phraseYourRef.Add(new Chunk("Your Ref: ", boldTableFont));
                        phraseYourRef.Add(new Chunk(InvoiceItem.LPONumber, bodyFont));

                        PdfPCell cellYourRef = CreateCell(phraseYourRef, 0);
                        cellYourRef.Border = (Rectangle.TOP_BORDER | Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER | Rectangle.BOTTOM_BORDER);
                        customerTable.AddCell(cellYourRef);

                        // customerTable.AddCell(phraseYourRef);
                        //addCell(customerTable, "Your Ref: "+InvoiceItem.LPONumber, iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        Phrase phrasePlaceofSupply = new Phrase();
                        phrasePlaceofSupply.Add(new Chunk("Place of Supply: ", boldTableFont));
                        phrasePlaceofSupply.Add(new Chunk(InvoiceItem.StateName + ", " + CountryName, bodyFont));
                        PdfPCell cellPlaceofSupply = CreateCell(phrasePlaceofSupply, 0);
                        cellPlaceofSupply.PaddingBottom = 3;
                        cellPlaceofSupply.Border = (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER);
                        customerTable.AddCell(cellPlaceofSupply);

                        //addCell(customerTable, "Place of Supply: " + InvoiceItem.StateName+", "+ CountryName, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 10, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        PdfPCell cell1 = CreateCell(new Phrase("Bill To", bodyFont));
                        //nextPostCell1.Border = Rectangle.NO_BORDER;
                        //nested.AddCell(nextPostCell2);

                        document.Add(customerTable);

                        PdfPTable productTable = new PdfPTable(6);
                        productTable.HorizontalAlignment = 0;
                        productTable.WidthPercentage = 100;
                        productTable.SetWidths(new float[] { 2, 10, 3,3, 4, 4 });

                        addCell(productTable, "Sr. #", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "Description", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                   //   addCell(productTable, "Pre Tax", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                     //   addCell(productTable, "Discount", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "Taxable Amount", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "VAT %", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "VAT Amount", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "Total", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        decimal totaldiscount =0 ;
                        decimal totaldiscountedamount =0;
                        decimal total = 0;
                        int SerialNo = 0;
                        foreach (InvoiceDetailModel item in ProductList)
                        {
                            SerialNo = SerialNo + 1;
                            ProductList.FirstOrDefault().TotalAmount = ProductList.FirstOrDefault().TotalAmount + (Math.Round(item.Amount, 2));
                            decimal Discount = (item.ProductDiscountRate == 0)? item.ProductDiscountAmount :( Math.Round(item.Quantity * (item.Rate ?? 1), 2) * (item.ProductDiscountRate / 100));
                            totaldiscount = totaldiscount + Discount;
                            total = total + (Math.Round((item.Quantity * (item.Rate ?? 1)) , 2));
                            totaldiscountedamount = totaldiscountedamount + (Math.Round((item.Quantity * (item.Rate ?? 1)) - Discount, 2));
                            ProductList.FirstOrDefault().TotalTaxableAmount = ProductList.FirstOrDefault().TotalTaxableAmount + Math.Round(item.Quantity * (item.Rate ?? 1) - Discount, 2);
                            ProductList.FirstOrDefault().TotalVATAmount = ProductList.FirstOrDefault().TotalVATAmount + (Math.Round((item.Quantity * (item.Rate ?? 1) - Discount) * (item.InvoiceVatRate / 100), 2));

                            addCell(productTable, SerialNo.ToString(), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                            addCell(productTable, (item.InvoiceProductDescription==null?"": item.InvoiceProductDescription), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                       //     addCell(productTable, (Math.Round(item.Quantity * (item.Rate ?? 1), 2)).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //    addCell(productTable, (Discount).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, (Math.Round((item.Quantity * (item.Rate ?? 1))- Discount, 2)).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, (Math.Round(item.InvoiceVatRate, 0)).ToString() + "%", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, (Math.Round((item.Quantity * (item.Rate ?? 1) - Discount) * (item.InvoiceVatRate / 100), 2)).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                            addCell(productTable, (Math.Round(item.Amount, 2)).ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        }
                        int BlankCells = 10 - ProductList.Count;
                        for (int p = 0; p < BlankCells; p++)
                        {
                            addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                            addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                         //   addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                          //  addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                            addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                            addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_CENTER, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                            addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                            addCell(productTable, " ", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 5);
                        }
                        addCell(productTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "Totals", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                      //  addCell(productTable, total.ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                       // addCell(productTable, totaldiscount.ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, ProductList.FirstOrDefault().TotalTaxableAmount.ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, ProductList.FirstOrDefault().TotalVATAmount.ToString("##,0.00", formatInfo), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        var decPlaces = (ProductList.FirstOrDefault().TotalAmount % 1) * 100;
                        string numberInWordsMain = "";
                        Decimal? AEDTotalTaxableAmount = null;
                        Decimal? AEDTotalVATAmount = null;
                        string AEDTotalTaxableAmountInWords = "";
                        string AEDTotalVATAmountInWords = "";
                        Decimal? AEDTotalTaxableAmountdecimal = null;
                        Decimal? AEDTotalVATAmountdecimal = null;
                        var CurrencyUAE = new Currency();
                        TextInfo textInfo = new CultureInfo("en-US", false).TextInfo;

                        using (_context = new EmqubeInvoiceEntities())
                        {
                            CurrencyUAE = _context.Currencies.Where(c => c.CurrencyId == 1).FirstOrDefault();
                        }


                        if (InvoiceItem.CurrencyId != 1)
                        {
                            AEDTotalTaxableAmount = ProductList.FirstOrDefault().TotalTaxableAmount * InvoiceItem.ConversionRate ?? 1;
                            AEDTotalVATAmount = ProductList.FirstOrDefault().TotalVATAmount * InvoiceItem.ConversionRate ?? 1;
                        }
                        else
                        {
                            AEDTotalTaxableAmount = ProductList.FirstOrDefault().TotalTaxableAmount;
                            AEDTotalVATAmount = ProductList.FirstOrDefault().TotalVATAmount;
                        }
                        AEDTotalTaxableAmountdecimal = (AEDTotalTaxableAmount % 1) * 100;
                        AEDTotalVATAmountdecimal = (AEDTotalVATAmount % 1) * 100;

                        if (AEDTotalTaxableAmountdecimal > 0)
                            AEDTotalTaxableAmountInWords = textInfo.ToTitleCase(CurrencyUAE.CurrencyName + " " + NumberToWords((int)AEDTotalTaxableAmount) + " and " + NumberToWords((int)AEDTotalTaxableAmountdecimal) + " Fills.").Replace("And", "and");
                        else
                            AEDTotalTaxableAmountInWords = textInfo.ToTitleCase(CurrencyUAE.CurrencyName + " " + NumberToWords((int)AEDTotalTaxableAmount)) + " and Zero Fills.";

                        if (AEDTotalVATAmountdecimal > 0)
                            AEDTotalVATAmountInWords = textInfo.ToTitleCase(CurrencyUAE.CurrencyName + " " + NumberToWords((int)AEDTotalVATAmount) + " and " + NumberToWords((int)AEDTotalVATAmountdecimal) + " Fills.").Replace("And", "and");
                        else
                            AEDTotalVATAmountInWords = textInfo.ToTitleCase(CurrencyUAE.CurrencyName + " " + NumberToWords((int)AEDTotalVATAmount)) + " and Zero Fills.";





                        if (InvoiceItem.CurrencyId == 1)
                        {
                            if (decPlaces > 0)
                                numberInWordsMain = InvoiceItem.CurrencyName + " " + NumberToWords((int)ProductList.FirstOrDefault().TotalAmount) + " and " + NumberToWords((int)decPlaces) + " Fills.";
                            else
                                numberInWordsMain = InvoiceItem.CurrencyName + " " + NumberToWords((int)ProductList.FirstOrDefault().TotalAmount) + " and Zero Fills.";
                        }
                        else if (InvoiceItem.CurrencyId == 2)
                        {
                            if (decPlaces > 0)
                                numberInWordsMain = InvoiceItem.CurrencyName + " " + NumberToWords((int)ProductList.FirstOrDefault().TotalAmount) + " and " + NumberToWords((int)decPlaces) + " Cents.";
                            else
                                numberInWordsMain = InvoiceItem.CurrencyName + " " + NumberToWords((int)ProductList.FirstOrDefault().TotalAmount) + " and Zero Cents.";
                        }

                        addCell(productTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, textInfo.ToTitleCase(numberInWordsMain).Replace("And", "and"), iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, "Total Payable (" + InvoiceItem.CurrencySymbol + ")", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 3, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(productTable, ProductList.FirstOrDefault().TotalAmount.ToString("##,0.00", formatInfo), iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 3, PdfPCell.ALIGN_RIGHT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        document.Add(new Paragraph("\n"));
                        document.Add(productTable);
                        document.Add(new Paragraph("\n"));



                        PdfPTable taxableTable = new PdfPTable(2);
                        taxableTable.HorizontalAlignment = 0;
                        taxableTable.WidthPercentage = 100;
                        taxableTable.SetWidths(new float[] { 5, 5 });

                        addCell(taxableTable, "Taxable Value", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        addCell(taxableTable, "VAT Amount", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);

                        string TaxableAmnt = (AEDTotalTaxableAmount ?? 0).ToString("##,0.00", formatInfo) + " " + CurrencyUAE.CurrencySymbol;
                        string VATAmnt = (AEDTotalVATAmount ?? 0).ToString("##,0.00", formatInfo) + " " + CurrencyUAE.CurrencySymbol;
                        if (InvoiceItem.CurrencyId != 1)
                        {
                            TaxableAmnt = ProductList.FirstOrDefault().TotalTaxableAmount.ToString("##,0.00", formatInfo) + " " + InvoiceItem.CurrencySymbol + " / " + TaxableAmnt;
                            VATAmnt = ProductList.FirstOrDefault().TotalVATAmount.ToString("##,0.00", formatInfo) + " " + InvoiceItem.CurrencySymbol + " / " + VATAmnt;
                        }
                        Paragraph ptaxableValue = new Paragraph();
                        Phrase phptaxableValueNo = new Phrase(TaxableAmnt + "\n\n", boldTableFontinner);
                        Phrase phphptaxableValueNoWord = new Phrase(AEDTotalTaxableAmountInWords, bodyFontinner);

                        ptaxableValue.Add(phptaxableValueNo);
                        ptaxableValue.Add(phphptaxableValueNoWord);

                        PdfPCell mycell = CreateCell(ptaxableValue, 5);
                        mycell.HorizontalAlignment = Rectangle.NO_BORDER;
                        taxableTable.AddCell(mycell);

                        Paragraph pVATValue = new Paragraph();
                        Phrase phpVATValueNo = new Phrase(VATAmnt + "\n\n", boldTableFontinner);
                        Phrase phpVATValueWord = new Phrase(AEDTotalVATAmountInWords, bodyFontinner);

                        pVATValue.Add(phpVATValueNo);
                        pVATValue.Add(phpVATValueWord);

                        PdfPCell myVATcell = CreateCell(pVATValue, 5);
                        myVATcell.HorizontalAlignment = Rectangle.NO_BORDER;
                        taxableTable.AddCell(myVATcell);

                        document.Add(taxableTable);
                        document.Add(new Paragraph("\n"));

                        // Terms
                        PdfPTable tremTable = new PdfPTable(2);
                        tremTable.HorizontalAlignment = 0;
                        tremTable.WidthPercentage = 100;
                        tremTable.SetWidths(new float[] { 5, 5 });

                        //string Terms = InvoiceItem.FooterText.Replace("<p>", "").Replace("</p>", "").Replace("<em>", "").Replace("</em>", "").Replace("</strong>", "");
                        InvoiceItem.FooterText= Regex.Replace(InvoiceItem.FooterText, @"\s+", " ");
                        if (!string.IsNullOrEmpty(InvoiceItem.FooterText))
                        {
                            int p = 0;
                            addCell(tremTable, "Terms", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                            string[] BankData = InvoiceItem.FooterText.Replace("<br />", "</p>").Replace("<br/>", "</p>").Split(new string[] { "</p>" }, StringSplitOptions.None);
                            BankData[0] = "Payment Terms: "+ InvoiceItem.TpName;
                            foreach (string data in BankData)
                            {
                                if (p == 0)
                                    addCell(tremTable, "For Emqube LLC", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.TOP_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                                if (!string.IsNullOrEmpty(data))
                                {
                                    string DataValue = data.Replace("<p>", "").Replace("<em>", "").Replace("</em>", "").Replace("</strong>", "");
                                    p = p + 1;
                                    if (p != BankData.Length-1)
                                    {
                                        if (DataValue.IndexOf("<strong>") > -1)
                                        {
                                            DataValue = DataValue.Replace("<strong>", "");
                                            addCell(tremTable, Regex.Replace(DataValue, @"\s+", " "), iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 2, true);

                                        }
                                        else
                                        {
                                            addCell(tremTable, DataValue, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 2, true);
                                        }
                                        if(p==4)
                                            addCell(tremTable, "This is a computer generated invoice and does not need", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 2, true);                                       
                                        else if (p == 5)
                                            addCell(tremTable, "a signature or seal.", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 2, true);
                                        else
                                        addCell(tremTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                                    }
                                    else
                                    {
                                        addCell(tremTable, DataValue, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 3, true);
                                        addCell(tremTable, "Authorized Signatory", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                                    }

                                }
                            }
                        }



                        //addCell(tremTable, Terms, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 2, true);
                        //addCell(tremTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //addCell(tremTable, "Payments in favour of:", iTextSharp.text.Font.BOLD, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                        //addCell(tremTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //addCell(tremTable, "Account Name: " + AccountName, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                        //addCell(tremTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //addCell(tremTable, "Bank Name: " + BankName, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                        //addCell(tremTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //addCell(tremTable, "A/c Number: " + AccountNo, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                        //addCell(tremTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //addCell(tremTable, "IBAN: " + IBAN, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                        //addCell(tremTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //if (!string.IsNullOrEmpty(RemitBank) && RemitBank != "\r\n")
                        //{
                        //    addCell(tremTable, "Swift Code: " + SwiftCode, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 0);
                        //    addCell(tremTable, "Authorized Signatory", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //}
                        //else
                        //{
                        //    addCell(tremTable, "Swift Code: " + SwiftCode, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 3, true);
                        //    addCell(tremTable, "Authorized Signatory", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.BOTTOM_BORDER | Rectangle.RIGHT_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //}

                        //if (!string.IsNullOrEmpty(RemitBank) && RemitBank != "\r\n")
                        //{
                        //    addCell(tremTable, "Remit US Funds Through " + RemitBank, iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER | Rectangle.BOTTOM_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE, 3, true);
                        //    addCell(tremTable, "", iTextSharp.text.Font.NORMAL, (Rectangle.LEFT_BORDER | Rectangle.RIGHT_BORDER | Rectangle.BOTTOM_BORDER), 0, PdfPCell.ALIGN_LEFT, 9, BaseColor.BLACK, PdfPCell.ALIGN_MIDDLE, BaseColor.WHITE);
                        //}
                        //else
                        //{

                        //}

                        document.Add(tremTable);
                        document.Add(new Paragraph("\n"));
                        // Footer

                        //invoiceTable.SpacingAfter = 30;
                        //document.Add(datatable);
                        //document.Add(new Paragraph("\n"));
                        //document.Add(totaltable);
                        //document.Add(new Paragraph("\n"));
                        //document.Add(CreateSignTable());

                        document.Close();
                        FileName = InvoiceItem.InvoiceNumber + "-" + InvoiceItem.CustomerName.Split(' ')[0] + "-" + InvoiceItem.DivisionName + "-" + ((Double)InvoiceItem.InvoiceTotal).ToString("##,#.00", formatInfo) + InvoiceItem.CurrencySymbol + ".pdf";
                        //InvoiceItem.InvoiceNumber + "Invoice" + DateTime.Now.ToString("MMM yyyy") + ".pdf";
                        // }
                    }
                }
                return FileName;
            }
            catch (Exception Ex)
            {
                FileName = "";
                return FileName;
            }


        }

      public List<int?> getInvoiceYear()
        {
            List<int?> Years = null;

            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    Years = _context.GetInvoiceYear().ToList();

                    //Years = invoiceDetails;

                    //  return invoiceDetails == null ? null : (
                    //from dt in invoiceDetails
                    //select new QuoteModel()
                    //{
                    //    QuoteId = dt.QuoteId,
                    //    QuoteNumber = dt.QuoteNumber + ((dt.revision == null || dt.revision == "") ? "" : "-" + dt.revision)


                    //}
                    //).ToList();

                    // QuoteDetails = invoiceDetails

                }



            }
            catch (Exception Ex)
            {
                throw Ex;
            }
             return Years;
        }

        //public List<MonthDataModel> getInvoiceMonth()
        //{
        //    List<MonthDataModel> invoicemonth = null;

        //    try
        //    {
        //        using (_context = new EmqubeInvoiceEntities())
        //        {
        //            var month = _context.MonthDatas.ToList();

        //              return  (
        //            from dt in month
        //            select new MonthDataModel()
        //            {
        //                MonthId=dt.MonthId,
        //                Shortname =dt.ShortName,
        //                MonthName=dt.MonthName
        //            }
        //            ).ToList();

        //            // QuoteDetails = invoiceDetails

        //        }



        //    }
        //    catch (Exception Ex)
        //    {
        //        throw Ex;
        //    }
          
        //}

        public IList<QuoteModel> getCustomerQuote(int? CustomerId)
        {
            IList<QuoteModel> QuoteDetails = null;

            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var invoiceDetails = _context.Quotes.Where(e => e.CustomerId == CustomerId).ToList();



                      return invoiceDetails == null ? null : (
                    from dt in invoiceDetails
                    orderby dt.QuoteNumber descending,dt.revision descending

                    select new QuoteModel()
                   
                    {
                        QuoteId = dt.QuoteId,
                        QuoteNumber = dt.QuoteNumber+((dt.revision==null|| dt.revision == "" || dt.revision == " ") ?"":"-"+dt.revision)
                        

                    }
                    ).ToList();
                   
                    // QuoteDetails = invoiceDetails
                }
            }


        
            catch (Exception Ex)
            {
                throw Ex;
            }
          //  return QuoteDetails;
        }

        //public void AddExecutive(ExecutiveModel executiveModel) {
        //    try
        //    {
        //        using (context = new EmqubeInvoiceEntities())
        //        { 

        //            Executive executive = new Executive();

        //            if (executiveModel.ExecutiveId != 0)
        //            {

        //                executive = context.Executives.Where(a => a.ExecutiveId == executiveModel.ExecutiveId).FirstOrDefault();
        //                executive.ExecutiveName = executiveModel.ExecutiveName;

        //            }
        //            else {

        //                executive.ExecutiveName = executiveModel.ExecutiveName;

        //                context.Executives.Add(executive);

        //            }

        //            context.SaveChanges();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public void AddProduct(ProductModel productModel)
        //{
        //    try
        //    {
        //        using (context = new EmqubeInvoiceEntities())
        //        {

        //            Product product = new Product();

        //            if (productModel.ProductId != 0)
        //            {

        //                product = context.Products.Where(a => a.ProductId == productModel.ProductId).FirstOrDefault();
        //                product.ProductName = productModel.ProductName;
        //                product.ProductType = productModel.ProductType;
        //                product.PurchaseRate = productModel.PurchaseRate;
        //                product.SellingRate = productModel.SellingRate;
        //                product.ProductNotes = productModel.ProductNotes;
        //                product.Active = productModel.Active;

        //            }
        //            else
        //            {

        //                product.ProductName = productModel.ProductName;
        //                product.ProductType = productModel.ProductType;
        //                product.PurchaseRate = productModel.PurchaseRate;
        //                product.SellingRate = productModel.SellingRate;
        //                product.ProductNotes = productModel.ProductNotes;
        //                product.Active = productModel.Active;

        //                context.Products.Add(product);

        //            }



        //            context.SaveChanges();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public short AddInvoice(InvoiceModel invoiceModel)
        //{
        //    short invoiceId;

        //    try
        //    {
        //        using (context = new EmqubeInvoiceEntities())
        //        {

        //            Invoice invoice = new Invoice();


        //            if (invoiceModel.InvoiceId != 0)
        //            {

        //                invoice = context.Invoices.Where(a => a.InvoiceId == invoiceModel.InvoiceId).FirstOrDefault();
        //                invoice.InvoiceNo = invoiceModel.InvoiceNo;
        //                invoice.RFQ = invoiceModel.RFQ;
        //                invoice.DivisionId = invoiceModel.DivisionId;
        //                invoice.ExecId = invoiceModel.ExecId;
        //                invoice.InvoiceDate = invoiceModel.InvoiceDate;
        //                invoice.CustomerId = invoiceModel.CustomerId;
        //                invoice.CurrencyId = invoiceModel.CurrencyId;
        //                invoice.InvoiceAmount = invoiceModel.InvoiceAmount;
        //                invoice.FinalAmount = invoiceModel.FinalAmount;
        //                invoice.Narration = invoiceModel.Narration;
        //                invoice.PaymentTerms = invoiceModel.PaymentTerms;

        //            }
        //            else
        //            {
        //                invoice.InvoiceNo = invoiceModel.InvoiceNo;
        //                invoice.RFQ = invoiceModel.RFQ;
        //                invoice.DivisionId = invoiceModel.DivisionId;
        //                invoice.ExecId = invoiceModel.ExecId;
        //                invoice.InvoiceDate = invoiceModel.InvoiceDate;
        //                invoice.CustomerId = invoiceModel.CustomerId;
        //                invoice.CurrencyId = invoiceModel.CurrencyId;
        //                invoice.InvoiceAmount = invoiceModel.InvoiceAmount;
        //                invoice.FinalAmount = invoiceModel.FinalAmount;
        //                invoice.Narration = invoiceModel.Narration;
        //                invoice.PaymentTerms = invoiceModel.PaymentTerms;

        //                context.Invoices.Add(invoice);
        //            }

        //            context.SaveChanges();

        //            invoiceId = invoice.InvoiceId;


        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }

        //    return invoiceId;
        //}

        //public void UpdateInvoiceDetails(InvoiceDetailModel invoiceDetailData, bool isDeleted)
        //{
        //    try
        //    {
        //        using (context = new EmqubeInvoiceEntities())
        //        {
        //            InvoiceDetail invoiceDetails = new InvoiceDetail();

        //            invoiceDetails = context.InvoiceDetails.Where(a => a.InvoiceDetailId == invoiceDetailData.InvoiceDetailId).FirstOrDefault();
        //            if (isDeleted)
        //            {
        //                context.InvoiceDetails.Remove(invoiceDetails);
        //            }
        //            else {

        //                if (invoiceDetailData.InvoiceDetailId != 0)
        //                {

        //                    invoiceDetails = context.InvoiceDetails.Where(a => a.InvoiceDetailId == invoiceDetailData.InvoiceDetailId).FirstOrDefault();
        //                    invoiceDetails.InvoiceId = invoiceDetailData.InvoiceId;
        //                    invoiceDetails.ProductID = invoiceDetailData.ProductID;
        //                    invoiceDetails.ProductNotes = invoiceDetailData.ProductNotes;
        //                    invoiceDetails.Quantity = invoiceDetailData.Quantity;
        //                    invoiceDetails.Rate = invoiceDetailData.Rate;
        //                    invoiceDetails.Amount = invoiceDetailData.Amount;
        //                    invoiceDetails.LineNo = invoiceDetailData.LineNo;



        //                }
        //                else
        //                {

        //                    invoiceDetails.InvoiceId = invoiceDetailData.InvoiceId;
        //                    invoiceDetails.ProductID = invoiceDetailData.ProductID;
        //                    invoiceDetails.ProductNotes = invoiceDetailData.ProductNotes;
        //                    invoiceDetails.Quantity = invoiceDetailData.Quantity;
        //                    invoiceDetails.Rate = invoiceDetailData.Rate;
        //                    invoiceDetails.Amount = invoiceDetailData.Amount;
        //                    invoiceDetails.LineNo = invoiceDetailData.LineNo;

        //                    context.InvoiceDetails.Add(invoiceDetails);

        //                }

        //            }


        //            context.SaveChanges();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        //public void AddInvoiceDetails(InvoiceDetailModel invoiceDetailData)
        //{
        //    try
        //    {
        //        using (context = new EmqubeInvoiceEntities())
        //        {
        //            InvoiceDetail invoiceDetails = new InvoiceDetail();

        //            if (invoiceDetailData.InvoiceDetailId != 0)
        //            {

        //                invoiceDetails = context.InvoiceDetails.Where(a => a.InvoiceDetailId == invoiceDetailData.InvoiceDetailId).FirstOrDefault();
        //                invoiceDetails.InvoiceId = invoiceDetailData.InvoiceId;
        //                invoiceDetails.ProductID = invoiceDetailData.ProductID;
        //                invoiceDetails.ProductNotes = invoiceDetailData.ProductNotes;
        //                invoiceDetails.Quantity = invoiceDetailData.Quantity;
        //                invoiceDetails.Rate = invoiceDetailData.Rate;
        //                invoiceDetails.Amount = invoiceDetailData.Amount;
        //                invoiceDetails.LineNo = invoiceDetailData.LineNo;



        //            }
        //            else
        //            {

        //                invoiceDetails.InvoiceId = invoiceDetailData.InvoiceId;
        //                invoiceDetails.ProductID = invoiceDetailData.ProductID;
        //                invoiceDetails.ProductNotes = invoiceDetailData.ProductNotes;
        //                invoiceDetails.Quantity = invoiceDetailData.Quantity;
        //                invoiceDetails.Rate = invoiceDetailData.Rate;
        //                invoiceDetails.Amount = invoiceDetailData.Amount;
        //                invoiceDetails.LineNo = invoiceDetailData.LineNo;

        //                context.InvoiceDetails.Add(invoiceDetails);

        //            }




        //            context.SaveChanges();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}




        //public void Page_Load() {

        //}

        //public string GetNewInvoiceNo()
        //{

        //    string newInvoiceNo;

        //    try
        //    {
        //        using (context = new EmqubeInvoiceEntities())
        //        {
        //            string invoiceNo = "";

        //            IList<Invoice> invoices = context.Invoices.ToList();


        //            Invoice lastInvoice = invoices.Last();

        //            invoiceNo = lastInvoice.InvoiceNo;

        //            string[] words = invoiceNo.Split('/');
        //            int firstNo = int.Parse(words[0]);
        //            int secondNo = int.Parse(words[1]);
        //            int thirdNo = int.Parse(words[2]);

        //            if (thirdNo < 99)
        //            {
        //                thirdNo++;
        //            }
        //            else if (secondNo < 99)
        //            {
        //                secondNo++;
        //                thirdNo = 01;
        //            }
        //            else
        //            {
        //                firstNo++;
        //                secondNo = 01;
        //                thirdNo = 01;
        //            }

        //            newInvoiceNo = "" + firstNo.ToString() + "/" + secondNo.ToString() + "/" + thirdNo.ToString();

        //            return newInvoiceNo;

        //        }



        //    }
        //    catch (Exception e) {
        //        newInvoiceNo = "";
        //    }

        //    return newInvoiceNo;


        //}


    }
}

