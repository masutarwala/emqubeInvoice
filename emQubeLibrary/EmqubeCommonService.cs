using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace emQubeLibrary
{
    public class EmqubeCommonService
    {
        VATXInvoiceEntities _context = null;

        /// <summary>
        /// Get country list
        /// </summary>
        /// <returns></returns>
        public IList<CountryModel> GetCountry()
        {
            var countryList = new List<CountryModel>();
            using (_context = new VATXInvoiceEntities())
            {
                var data = _context.Countries.ToList();
                foreach (var item in data)
                {
                    var country = new CountryModel()
                    {
                        CountryCode = item.CountryCode,
                        CountryId = item.CountryId,
                        CountryName = item.CountryName,
                        CountryShortName = item.CountryShortName
                    };
                    countryList.Add(country);
                }
            }
            return countryList;
        }

        /// <summary>
        /// Get state list for a country
        /// </summary>
        /// <param name="countryId"></param>
        /// <returns></returns>
        public IList<StateModel> GetState(int? countryId)
        {
            var stateList = new List<StateModel>();
            using (_context = new VATXInvoiceEntities())
            {
                var data = new List<State>();
                if (countryId != null && countryId != 0)
                    data = _context.States.Where(x => x.CountryId == countryId).ToList();
                else
                    data = _context.States.ToList();
                foreach (var item in data)
                {
                    var state = new StateModel()
                    {
                        StateCode = item.StateCode,
                        CountryId = item.CountryId,
                        StateName = item.StateName,
                        StateId = item.StateId
                    };
                    stateList.Add(state);
                }
            }
            return stateList;

        }
        /// Get Payment Terms list for a country
        /// </summary>
        /// <param name="countryId"></param>
        /// <returns></returns>
        public IList<PaymentTermModel> GetPaymentTerms()
        {
            var paymentTermList = new List<PaymentTermModel>();
            using (_context = new VATXInvoiceEntities())
            {
                var data = _context.PaymentTerms.Where(x => x.Visibility== true).ToList();
                foreach (var item in data)
                {
                    var paymentTerm = new PaymentTermModel()
                    {
                        PaymentTermId = item.PaymentTermId,
                        Name = item.Name,
                        NoOfDays = item.NoOfDays,
                        Visibility = item.Visibility
                    };
                    paymentTermList.Add(paymentTerm);
                }
            }
            return paymentTermList;

        }

        /// <summary>
        /// get role list
        /// </summary>
        /// <returns></returns>
        public IList<RoleModel>GetRole()
        {
            var roleList = new List<RoleModel>();
            using (_context = new VATXInvoiceEntities())
            {
                var data = _context.Roles.Where(x=>x.IsActive == true).ToList();
                foreach (var item in data)
                {
                    var role = new RoleModel()
                    {
                        IsActive = item.IsActive,
                        RoleName = item.Name,
                        RoleId = item.RoleId
                    };
                    roleList.Add(role);
                }
            }
            return roleList;
        }

        /// <summary>
        /// getCurrency list
        /// </summary>
        /// <returns></returns>
        //public IList<CurrencyModel> GetCurrency()
        //{
        //    var roleList = new List<CurrencyModel>();
        //    using (_context = new VATXInvoiceEntities())
        //    {
        //        var data = _context.c(x => x.IsActive == true).ToList();
        //        foreach (var item in data)
        //        {
        //            var role = new RoleModel()
        //            {
        //                IsActive = item.IsActive,
        //                RoleName = item.Name,
        //                RoleId = item.RoleId
        //            };
        //            roleList.Add(role);
        //        }
        //    }
        //    return roleList;
        //}

        /// <summary>
        /// get parameter id
        /// </summary>
        /// <param name="parameterTypeId"></param>
        /// <param name="parameterValue"></param>
        /// <returns></returns>
        public int GetParameterId(int parameterTypeId , int parameterValue)
        {
            int parameterId = 0;
            using (_context = new VATXInvoiceEntities())
            {
                parameterId = _context.Parameters.Where(x => x.ParameterTypeId == parameterTypeId && x.ParameterValue == parameterValue).Select(x => x.ParameterId).FirstOrDefault();
            }
            return parameterId;
        }

        /// <summary>
        /// get parameters
        /// </summary>
        /// <param name="parameterTypeId"></param>
        /// <returns></returns>
        public IList<ParameterModel> GetParameters(int parameterTypeId)
        {
            var parameterList = new List<ParameterModel>();
            using (_context = new VATXInvoiceEntities())
            {
                var data = _context.Parameters.Where(x => x.ParameterTypeId == parameterTypeId).ToList();
                foreach (var item in data)
                {
                    var parameter = new ParameterModel()
                    {
                        DisplayOrder = item.DisplayOrder,
                        ParameterTypeId = item.ParameterTypeId,
                        ParameterId = item.ParameterId,
                        ParameterValue = item.ParameterValue,
                        Text = item.Text,
                        Visibility = item.Visibility
                    };
                    parameterList.Add(parameter);
                }
            }
            return parameterList;
        }

        /// <summary>
        /// get messages
        /// </summary>
        /// <param name="messageId"></param>
        /// <returns></returns>
        public GetMessage_Result GetMessage(int messageId)
        {
            using (_context = new VATXInvoiceEntities())
            {
                return _context.GetMessage(messageId).FirstOrDefault();
            }
        }

        /// <summary>
        /// get template for templateid
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns></returns>
        public TemplateModel  GetTemplate(int templateId)
        {
            TemplateModel template = null;
            using (_context = new VATXInvoiceEntities())
            {
                var data = _context.Templates.Where(x => x.TemplateId == templateId).FirstOrDefault();
                template = new TemplateModel()
                {
                    CreatedBy = data.CreatedBy,
                    CreatedDate = data.CreatedDate,
                    EmailSubject = data.EmailSubject,
                    ModifiedBy = data.ModifiedBy,
                    ModifiedDate = data.ModifiedDate,
                    TemplateId = data.TemplateId,
                    TemplateContent = data.TemplateContent,
                    TemplateName =data.TemplateName,
                    TemplateTypeId = data.TemplateTypeId
                };

            }
            return template;
        }

        /// <summary>
        /// Login 
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <param name="ipAddress"></param>
        /// <returns></returns>
        public GetLoginDetails_Result Login(LoginModel loginModel)
        {
            GetLoginDetails_Result profile = null;
            using (_context = new VATXInvoiceEntities())
            {
                loginModel.Password = new EmqubeHelperService().Encrypt(loginModel.Password);
                profile = _context.GetLoginDetails(loginModel.UserName, loginModel.Password, loginModel.IPAddress).FirstOrDefault();            
            }
            return profile;
        }

        public GetLoginDetailsCdb_Result LoginCdb(LoginModelCdb loginModel)
        {
            GetLoginDetailsCdb_Result profile = null;
            using (_context = new VATXInvoiceEntities())
            {
                profile = _context.GetLoginDetailsCdb(loginModel.UserName, loginModel.IPAddress).FirstOrDefault();
            }
            return profile;
        }

        /// <summary>
        /// get profile details
        /// </summary>
        /// <param name="profileId"></param>
        /// <returns></returns>
        public GetProfile_Result GetProfile(int profileId)
        {
            GetProfile_Result profile = null;
            using (_context = new VATXInvoiceEntities())
            {
                profile = _context.GetProfile(profileId).FirstOrDefault();
            }
            return profile;
        }
       

        /// <summary>
        /// get menu for logged in user
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public IList<MenuListModel> GetSiteuserMenuList(int roleId)
        {
            using (_context = new VATXInvoiceEntities())
            {
                var data = _context.GetSiteUserMenu(roleId).ToList();
                return (from dt in data
                        where dt.MenuParentId == null orderby dt.MenuOrder
                        select new MenuListModel()
                        {
                            ParentMenu = new MenuModel()
                            {
                                DepartmentId = dt.DepartmentId,
                                MenuItemId = dt.MenuItemId,
                                MenuName = dt.MenuName,
                                MenuParentId = dt.MenuOrder,
                                MenuOrder = dt.MenuOrder,
                                PageUrl = dt.PageUrl,
                                RightCreate = dt.RightCreate,
                                RightDelete = dt.RightDelete,
                                RightEdit = dt.RightEdit,
                                RightView = dt.RightView
                            },
                            Childmenu = (from cm in data where cm.MenuParentId == dt.MenuItemId
                                         orderby dt.MenuOrder
                                         select new MenuModel()
                                         {
                                             DepartmentId =cm.DepartmentId,
                                             MenuItemId = cm.MenuItemId,
                                             MenuName = cm.MenuName,
                                             MenuOrder = cm.MenuOrder,
                                             MenuParentId = cm.MenuParentId,
                                             PageUrl = cm.PageUrl,
                                             RightCreate = cm.RightCreate,
                                             RightDelete = cm.RightDelete,
                                             RightEdit = cm.RightEdit,
                                              RightView = cm.RightView

                                         }).ToList<MenuModel>(),
                           
                }).ToList<MenuListModel>();
            }
        }
    }
}
