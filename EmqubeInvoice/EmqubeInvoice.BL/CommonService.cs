using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.Entity.Core.Objects;
using System.Data;
using System.Globalization;
using EmqubeInvoice.Interface;
using EmqubeInvoice.Entity;
using EmqubeInvoice.DAL;
using System.Data.SqlClient;
using emQubeLibrary;

namespace EmqubeInvoice.BL
{
    public class CommonService : ICommonService
    {

        EmqubeInvoiceEntities _context = null;
        /// <summary>
        /// get Currency details
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public IList<CurrencyModel> GetCurrencyList()
        {
            var currencyList = new List<CurrencyModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var currencyData = _context.Currencies.ToList();
                    foreach (var item in currencyData)
                    {
                        var currencyModel = new CurrencyModel();
                        currencyModel.CurrencyId = item.CurrencyId;
                        currencyModel.CurrencyName = item.CurrencyName;
                        currencyModel.CurrencySymbol = item.CurrencySymbol;
                        currencyModel.ConversionRate = item.ConversionRate;
                        currencyList.Add(currencyModel);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return currencyList;
        }

        /// <summary>
        /// get Business Division details
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public IList<BusinessDivisionModel> GetBusinessDivisionList()
        {
            var businessDivisions = new List<BusinessDivisionModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var businessDivisionitemList = _context.BusinessDivisions.ToList();
                    foreach (var item in businessDivisionitemList)
                    {
                        var businessDivisionitem = new BusinessDivisionModel();
                        businessDivisionitem.BusinessDivisionId = item.BusinessDivisionId;
                        businessDivisionitem.DivisionName = item.DivisionName;
                        businessDivisionitem.IsActive = item.IsActive;
                        businessDivisions.Add(businessDivisionitem);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return businessDivisions;
        }
        /// <summary>
        /// get Sales Executive details
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public IList<SalesExecutiveModel> GetSalesExecutive(int? ExecutiveId, int? ProfileId, int? ReportingTo)
        {
            var SalesExecutives = new List<SalesExecutiveModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var salesExecutiveList = _context.GetSalesExecutive(ExecutiveId, ProfileId, ReportingTo).ToList();
                    foreach (var item in salesExecutiveList)
                    {
                        var salesExecutive = new SalesExecutiveModel();
                        salesExecutive.SalesExecutiveId = item.SalesExecutiveId;
                        salesExecutive.ProfileId = item.ProfileId;
                        salesExecutive.ReportingTo = item.ReportingTo;
                        salesExecutive.FirstName = item.FirstName;
                        salesExecutive.LastName = item.LastName;
                        salesExecutive.Designation = item.Designation;
                        salesExecutive.Email = item.Email;
                        salesExecutive.Phone = item.Phone;
                        salesExecutive.AddressId = item.AddressId;
                        salesExecutive.UserType = item.UserType;
                        salesExecutive.Name = item.Name;
                        SalesExecutives.Add(salesExecutive);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return SalesExecutives;
        }

        /// <summary>
        /// get Account Ledger details
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public IList<AccountLedgerModel> GetAccountLedgerList()
        {
            var AccountLedgerList = new List<AccountLedgerModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var AccountLedgerListData = _context.AccountLedgers.ToList();
                    foreach (var item in AccountLedgerListData)
                    {
                        var AccountLedgeritem = new AccountLedgerModel();
                        AccountLedgeritem.AccountLedgerId = item.AccountLedgerId;
                        AccountLedgeritem.AccountLedgerName = item.AccountLedgerName;
                        AccountLedgeritem.AccountLedgerCode = item.AccountLedgerCode;
                        AccountLedgerList.Add(AccountLedgeritem);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return AccountLedgerList;
        }

        /// <summary>
        /// get UOM details
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public IList<UOMModel> GetUOMList()
        {
            var UOMList = new List<UOMModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var UOMData = _context.UOMs.ToList();
                    foreach (var item in UOMData)
                    {
                        var UOMitem = new UOMModel();
                        UOMitem.UOMId = item.UOMId;
                        UOMitem.Name = item.Name;
                        UOMitem.Visibility = item.Visibility;
                        UOMList.Add(UOMitem);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return UOMList;
        }

        /// <summary>
        /// get VAT Code details
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public IList<VATCodeModel> GetVATCodeList()
        {
            var VATCodeList = new List<VATCodeModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var VATCodeData = _context.VATCodes.ToList();
                    foreach (var item in VATCodeData)
                    {
                        var VATCodeitem = new VATCodeModel();
                        VATCodeitem.VatCodeId = item.VatCodeId;
                        VATCodeitem.VATCodeName = item.VATCodeName;
                        VATCodeitem.VATRate = item.VATRate;
                        VATCodeitem.Description = item.Description;
                        VATCodeList.Add(VATCodeitem);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return VATCodeList;
        }

        /// <summary>
        /// get Product details
        /// </summary>
        /// <param name=""></param>
        /// <returns></returns>
        public IList<ProductModel> GetProductList(int? ProductId, int? ProductType, int? CategoryId, byte? VATCode)
        {
            var ProductList = new List<ProductModel>();
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    var ProductData = _context.GetProductList(ProductId, ProductType, CategoryId, VATCode).ToList();
                    foreach (var item in ProductData)
                    {
                        var Productitem = new ProductModel();
                        Productitem.ProductId = item.ProductId;
                        Productitem.ProductName = item.ProductName;
                        Productitem.ProductDescription = item.ProductDescription;
                        Productitem.VATCode = item.VATCode;
                        Productitem.UOM = item.UOM;
                        Productitem.ProductType = item.ProductType;
                        Productitem.CategoryId = item.CategoryId;
                        Productitem.GovtCode = item.GovtCode;
                        Productitem.PurchaseRate = item.PurchaseRate;
                        Productitem.SellRate = item.SellRate;
                        Productitem.IsActive = item.IsActive;
                        Productitem.UOMName = item.UOMName;
                        Productitem.UOMVisibility = item.UOMVisibility;
                        Productitem.ProductTypeValue = item.ProductTypeValue;
                        Productitem.ProductTypeText = item.ProductTypeText;
                        Productitem.ProductCategoryName = item.ProductCategoryName;
                        Productitem.VATCodeName = item.VATCodeName;
                        Productitem.VATRate = item.VATRate;
                        Productitem.VATDescription = item.VATDescription;
                        ProductList.Add(Productitem);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return ProductList;
        }

        /// <summary>
        /// get employee list
        /// </summary>
        /// <returns></returns>
        public IList<EmployeeListModel> GetEmployeeList()
        {
            IList<EmployeeListModel> list;
            using (_context = new EmqubeInvoiceEntities())
            {
                var helper = new EmqubeHelperService();
                var result = _context.GetEmployeeList().ToList();

                list = (from rt in result
                        select new EmployeeListModel()
                        {
                           EmployeeId= rt.EmployeeId,
                           ReportingTo =rt.ReportingTo,
                            DepartmentId =rt.DepartmentId,
                            DepartmentText = rt.DepartmentText,
         DepartmentValue = rt.DepartmentValue,
         ProfileId = rt.ProfileId,
        FirstName = rt.FirstName,
         LastName = rt.LastName,
         Email = rt.Email,
         Phone = rt.Phone,
         AddressId = rt.AddressId,
        UserTypeId = rt.UserTypeId,
        UserTypeValue = rt.UserTypeValue,
        UserType = rt.UserType,
         SiteUserId = rt.SiteUserId,
        UserName = rt.UserName,
        Password = (rt.Password==null|| rt.Password=="") ? rt.Password:helper.Decrypt(rt.Password),
        RoleId = rt.RoleId,
       IsActive = rt.IsActive,
        RoleName = rt.RoleName,
         FailedLoginAttemptCount =rt.FailedLoginAttemptCount,
        FailedLoginAttemptDate =rt.FailedLoginAttemptDate,
         LastLogin =rt.LastLogin,
         PasswodChanged = rt.PasswodChanged,
         Address =rt.Address,
         CityName =rt.CityName,
        StateId =rt.StateId,
        Zipcode =rt.Zipcode,
        CountryId =rt.CountryId,
        Designation =rt.Designation,

        SiteAccess =rt.SiteAccess

                        }).ToList();
            }
            return list;
        }


        public int? AddUpdateEmployee (EmployeeModel employee)
        {
            var msgid =0;
             var helper = new EmqubeHelperService();
                employee.Password = helper.Encrypt(employee.Password);
          
            using (_context = new EmqubeInvoiceEntities())
            {
                ObjectParameter MessageIdResult = new ObjectParameter("MessageIdResult", typeof(int));
               _context.AddUpdateEmployee(employee.LoggedInUserId, employee.ProfileId, employee.FirstName
                    , employee.LastName, employee.Designation, employee.Email, employee.Phone, employee.UserTypeValue, employee.RoleId,
                    employee.Password, employee.DepartmentValue, employee.AddressId, employee.Address,
                    employee.CityName, employee.StateId, employee.Zipcode, employee.SiteAccess, employee.IsActive,employee.UserName, MessageIdResult);
            msgid = Convert.ToInt32(MessageIdResult.Value);
         
        }
            return msgid;
        }

        public int? ChangePassword(ChangePasswordModel ChangePasswordModel)
        {
            var msgid = 0;
            var helper = new EmqubeHelperService();
            ChangePasswordModel.OldPassword = helper.Encrypt(ChangePasswordModel.OldPassword);
            ChangePasswordModel.NewPassword = helper.Encrypt(ChangePasswordModel.NewPassword);
            using (_context = new EmqubeInvoiceEntities())
            {
                
          var result=_context.ChangePassword(ChangePasswordModel.userId,ChangePasswordModel.OldPassword,ChangePasswordModel.NewPassword);
                //  msgid = Convert.ToInt32(MessageIdResult.Value);
                    msgid = Convert.ToInt32(result.FirstOrDefault());
                
            }
            return msgid;
        }
        public IList<GetSiteUserMenuList_Result> GetSiteuserMenuList(int? ProfileId, int? MenuValueId)
        {
          
            IList<GetSiteUserMenuList_Result> list = null;
            try
            {
                using (_context = new EmqubeInvoiceEntities())
                {
                    list = _context.GetSiteUserMenuList(ProfileId, MenuValueId).ToList();

                }
                return list;
            }

            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}

