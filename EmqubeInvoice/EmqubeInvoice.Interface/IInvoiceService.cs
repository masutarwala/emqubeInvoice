using System;
using System.Collections.Generic;
using EmqubeInvoice.Entity;

namespace EmqubeInvoice.Interface
{
    public interface IInvoiceService
    {
        //InvoiceModel GetInvoice(short invoiceId);
        IList<CustomerListModel> GetCustomerList(int? customerId);
        CustomerModel GetCustomer(int? customerId);
        InvoiceModel AddUpdateInvoice(InvoiceModel invoiceData);
        IList<InvoiceModel> GetInvoices(long? TaxInvoiceId);
        IList<InvoiceListModel> GetInvoiceList();
        string GenerateInvoice(int TaxInvoiceId);

        string GenerateQuote(int TaxInvoiceId);
        IList<QuoteModel> GetQuotes(long? TaxInvoiceId);
        IList<QuoteListModel> GetQuoteList();
        IList<QuoteModel> getCustomerQuote(int? CustomerId);
        QuoteModel AddUpdateQuote(QuoteModel invoiceData);

        List<int?> getInvoiceYear();
        //CurrencyModel GetCurrency(short currencyId);

        //IList<InvoiceModel> GetInvoices();

        //IList<CurrencyModel> GetCurrencies();
        //IList<CustomerModel> GetCustomers();
        //IList<ExecutiveModel> GetExecutives();
        //IList<InvoiceDetailModel> GetInvoiceDetails(short invoiceId);

        //IList<ParameterModel> GetParameters();
        //IList<ParameterTypeModel> GetParameterTypes();

        //IList<ProductModel> GetProducts();


        //void AddExecutive(ExecutiveModel executiveModel);

        //void AddProduct(ProductModel productModel);

        void AddCustomer(CustomerModel customerModel);

        //short AddInvoice(InvoiceModel invoice);

        //void UpdateInvoiceDetails(InvoiceDetailModel invoiceDetailModel, bool isDeleted);

        //void AddInvoiceDetails(InvoiceDetailModel invoiceDetailModel);


        //void Page_Load();

        //string GetNewInvoiceNo();
        void AddPayment(PaymentModel paymentModel);
        IList<QuoteRevisionModel> getQuoteRevisions(int? TaxInvoiceId);
      //  List<MonthDataModel> getInvoiceMonth();
    }
}
