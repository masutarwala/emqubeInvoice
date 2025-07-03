using System;
using System.Collections.Generic;
using EmqubeInvoice.Entity;
using EmqubeInvoice.DAL;

namespace EmqubeInvoice.Interface
{
    public interface ICommonService
    {
        IList<CurrencyModel> GetCurrencyList();
        IList<BusinessDivisionModel> GetBusinessDivisionList();
        IList<SalesExecutiveModel> GetSalesExecutive(int? ExecutiveId, int? ProfileId, int? ReportingTo);
        IList<AccountLedgerModel> GetAccountLedgerList();
        IList<UOMModel> GetUOMList();
        IList<ProductModel> GetProductList(int? ProductId, int? ProductType, int? CategoryId, byte? VATCode);
        IList<VATCodeModel> GetVATCodeList();
        IList<EmployeeListModel> GetEmployeeList();
        int? AddUpdateEmployee(EmployeeModel employee);
        int? ChangePassword(ChangePasswordModel ChangePasswordModel);
        IList<GetSiteUserMenuList_Result> GetSiteuserMenuList(int? ProfileId, int? MenuValueId);

    }
}
