using EmqubeInvoice.DAL;
using emQubeLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication2.Models
{
    public class CustomModel
    {
    }

    public class InvoiceMessage
    {      
        public int Code { get; set; }        
        public string Text { get; set; }      
        public int MessageTypeValue { get; set; }

    }

    public class RLogin
    {
        public InvoiceMessage Error { get; set; }
        public GetLoginDetails_Result Login { get; set; }
    }

    public class RLoginCdb
    {
        public InvoiceMessage Error { get; set; }
        public GetLoginDetailsCdb_Result Login { get; set; }
    }

    public class RStateList
    {
        public InvoiceMessage Error { get; set; }
        public IList<StateModel> StateList { get; set; }
    }

    public class RCountryList
    {
        public InvoiceMessage Error { get; set; }
        public IList<CountryModel> CountryList { get; set; }
    }
    public class RPaymentTermList
    {
        public InvoiceMessage Error { get; set; }
        public IList<PaymentTermModel> PaymentTermList { get; set; }
    }

    public class RMetaDataList
    {
        public InvoiceMessage Error { get; set; }
        public IList<MetaDataModel> MetaData { get; set; }
    }
    
    public class RParameterList
    {
        public InvoiceMessage Error { get; set; }
        public IList<ParameterModel> ParameterList { get; set; }
    }

    public class PAddMetaData
    {
        public string MetaDataId { get; set; }
        public IList<MetaDataModel> Data { get; set; }
   
    }
    public class PMetaData
    {
        public string MetaDataId { get; set; }       
        public string PrimaryKey { get; set; }

    }
    public class RGetMenuList
    {
        public InvoiceMessage Message { get; set; }
        public IList<GetSiteUserMenuList_Result> MenuList { get; set; }
    }
    public class PGetMenuList
    {
        public int? ProfileId { get; set; }
        public int? MenuValueId { get; set; }
      
       

    }
    public class RGetGetAccessToken
    {
        public InvoiceMessage Message { get; set; }
        public BIAccessToken AccessToken { get; set; }
    }

    public class BIAccessToken
    {

        public string token_type { get; set; }
        public string scope { get; set; }
        public string expires_in { get; set; }
        public string ext_expires_in { get; set; }
        public string expires_on { get; set; }
        public string not_before { get; set; }
        public string resource { get; set; }
        public string access_token { get; set; }
        public string refresh_token { get; set; }

    }
}