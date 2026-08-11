using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using emQubeLibrary;
using WebApplication2.Models;
using EmqubeInvoice.BL;
using System.Data;
using EmqubeInvoice.DAL;
using EmqubeInvoice.Entity;
using Newtonsoft.Json;
using System.Threading.Tasks;


namespace EmqubeInvoice.API.Controllers
{
    public class CommonController : ApiController
    {
        /// <summary>
        /// get logged in user details
        /// </summary>
        /// <param name="loginModel"></param>
        /// <returns></returns>
        [HttpPost]
        public RLogin GetLogin([FromBody] LoginModel loginModel)
        {
            InvoiceMessage message = null;
            var result = new RLogin();
            try
            {
                var commonService = new EmqubeCommonService();
                result.Login = commonService.Login(loginModel);
                if (result.Login == null)
                {
                    var error = commonService.GetMessage(1);
                    message = new InvoiceMessage()
                    {
                        Code = error.MsgId,
                        MessageTypeValue = error.MessageTypeValue,
                        Text = error.ErrorMessageText
                    };
                }
                else if (result.Login.IsActive == false)
                {
                    var error = commonService.GetMessage(2);
                    message = new InvoiceMessage()
                    {
                        Code = error.MsgId,
                        MessageTypeValue = error.MessageTypeValue,
                        Text = error.ErrorMessageText
                    };
                }

            }
            catch (Exception ex)
            {
                result.Login = null;
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }
            result.Error = message;
            return result;
        }


        /// <summary>
        /// get logged in user details
        /// </summary>
        /// <param name="LoginModelCdb"></param>
        /// <returns></returns>
        [HttpPost]
        public RLoginCdb GetLoginCDB([FromBody] LoginModelCdb loginModel)
        {
            InvoiceMessage message = null;
            var result = new RLoginCdb();
            try
            {
                var commonService = new EmqubeCommonService();
                result.Login = commonService.LoginCdb(loginModel);
                if (result.Login == null)
                {
                    var error = commonService.GetMessage(1);
                    message = new InvoiceMessage()
                    {
                        Code = error.MsgId,
                        MessageTypeValue = error.MessageTypeValue,
                        Text = error.ErrorMessageText
                    };
                }
                else if (result.Login.IsActive == false)
                {
                    var error = commonService.GetMessage(2);
                    message = new InvoiceMessage()
                    {
                        Code = error.MsgId,
                        MessageTypeValue = error.MessageTypeValue,
                        Text = error.ErrorMessageText
                    };
                }

            }
            catch (Exception ex)
            {
                result.Login = null;
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }
            result.Error = message;
            return result;
        }

        /// <summary>
        /// get state list
        /// </summary>
        /// <param name="countryId"></param>
        /// <returns></returns>
        [HttpPost]
        public RStateList GetState([FromBody] int? countryId)
        {
            InvoiceMessage message = null;
            var result = new RStateList();
            try
            {
                var commonService = new EmqubeCommonService();
                result.StateList = commonService.GetState(countryId);

            }
            catch (Exception ex)
            {
                result.StateList = null;
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }
            result.Error = message;
            return result;
        }

        /// <summary>
        /// get country list
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public RCountryList GetCountry()
        {
            InvoiceMessage message = null;
            var result = new RCountryList();
            try
            {
                var commonService = new EmqubeCommonService();
                result.CountryList = commonService.GetCountry();

            }
            catch (Exception ex)
            {
                result.CountryList = null;
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }
            result.Error = message;
            return result;
        }

        [HttpPost]
        public RPaymentTermList GetPaymentTerm()
        {
            InvoiceMessage message = null;
            var result = new RPaymentTermList();
            try
            {
                var commonService = new EmqubeCommonService();
                result.PaymentTermList = commonService.GetPaymentTerms();

            }
            catch (Exception ex)
            {
                result.PaymentTermList = null;
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }
            result.Error = message;
            return result;
        }

        /// <summary>
        /// get parameter list
        /// </summary>
        /// <param name="ParameterTypeId"></param>
        /// <returns></returns>
        [HttpPost]
        public RParameterList GetParameters([FromBody] int ParameterTypeId)
        {
            InvoiceMessage message = null;
            var result = new RParameterList();
            try
            {
                var commonService = new EmqubeCommonService();
                IList<emQubeLibrary.ParameterModel> prmList = commonService.GetParameters(ParameterTypeId);
                //ParameterModel FirstItem = new ParameterModel();
                //FirstItem.Text = "Select";
                //FirstItem.ParameterValue = 0;
                //FirstItem.ParameterId = 0;
                //FirstItem.ParameterTypeId = prmList.FirstOrDefault().ParameterTypeId;
                //prmList.Add(FirstItem);
                result.ParameterList = prmList;

            }
            catch (Exception ex)
            {
                result.ParameterList = null;
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }
            result.Error = message;
            return result;
        }

        /// <summary>
        /// get master data
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public RMetaDataList GetMetaData([FromBody]PMetaData paramter)
        {
            InvoiceMessage message = null;
            var result = new RMetaDataList();
            try
            {
                var masterSetup = new MasterSetup();
                result.MetaData = masterSetup.GetMetaData(paramter.MetaDataId,paramter.PrimaryKey);

            }
            catch (Exception ex)
            {
                result.MetaData = null;
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;//error
                ErrorLoging.LogErrorInLogFile(ex);
            }
            result.Error = message;
            return result;
        }
        /// <summary>
        /// get master data list
        /// </summary>
        /// <param name="metaDataId"></param>
        /// <param name="tableName"></param>
        /// <returns></returns>
        [HttpPost]
        public DataTable GetMetaDataList([FromBody]PMetaData paramter)
        {
            var masterSetup = new MasterSetup();
            var result = masterSetup.GetSelectSQL(paramter.MetaDataId);
            return result;
        }


        [HttpPost]
        /// <summary>
        /// add update nmaster data
        /// </summary>
        /// <param name="paramter"></param>
        /// <returns></returns>
        public InvoiceMessage AddUpdateMetaData([FromBody]PAddMetaData paramter)
        {
            InvoiceMessage message = null;           
            try
            {
                var commonService = new EmqubeCommonService();
                var masterSetup = new MasterSetup();
                masterSetup.AddUpdateMetaData(paramter.MetaDataId, paramter.Data);
                var error = commonService.GetMessage(3);
                message = new InvoiceMessage()
                {
                    Code = error.MsgId,
                    MessageTypeValue = error.MessageTypeValue,
                    Text = error.ErrorMessageText
                };
            }
            catch (Exception ex)
            {
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;//error
                ErrorLoging.LogErrorInLogFile(ex);
            }          

            return message;
        }

        [HttpPost]
        public InvoiceMessage DeleteMetaData([FromBody]PMetaData paramter)
        {
            InvoiceMessage message = null;
            try
            {
                var commonService = new EmqubeCommonService();
                var masterSetup = new MasterSetup();
                masterSetup.DeleteMetaData(paramter.MetaDataId, paramter.PrimaryKey);
                var error = commonService.GetMessage(3);
                message = new InvoiceMessage()
                {
                    Code = error.MsgId,
                    MessageTypeValue = error.MessageTypeValue,
                    Text = error.ErrorMessageText
                };
            }
            catch (Exception ex)
            {
                message = new InvoiceMessage();
                if (ex.Message.Contains("REFERENCE constraint"))
                {


                    message.Code = 0;
                    message.Text = "the item is used in another table";
                    message.MessageTypeValue = 3;//error
                }
                else
                {
                    message.Code = 0;
                    message.Text = ex.Message;
                    message.MessageTypeValue = 2;//error
                    ErrorLoging.LogErrorInLogFile(ex);
                }
                
            }

            return message;
        }
        /// <summary>
        /// get menu items
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IList<EmployeeListModel> GetEmployeeList( )
        {
            var commonService = new CommonService();
            return commonService.GetEmployeeList();            
        }
        /// <summary>
        /// get roles
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IList<RoleModel> GetRoleList()
        {
            var commonService = new EmqubeCommonService();
            return commonService.GetRole();
        }


        [HttpPost]
        public InvoiceMessage AddUpdateEmployee([FromBody]EmployeeModel employeeModel)
        {
            InvoiceMessage message = null;
            try
            {
               var common = new CommonService();
              var msgid=  common.AddUpdateEmployee(employeeModel);
                var commonService = new EmqubeCommonService();

                if (msgid == 0)
                {
                    var error = commonService.GetMessage(3);
                    message = new InvoiceMessage()
                    {
                        Code = error.MsgId,
                        MessageTypeValue = error.MessageTypeValue,
                        Text = error.ErrorMessageText
                    };
                }

                else {
                    message = new InvoiceMessage()
                    {
                        Code = 1,
                        MessageTypeValue = 3,
                        Text = "UserName Already Exist"
                    };
                }
            }
            catch (Exception ex)
            {
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }

            return message;
        }
        /// <summary>
        /// get roles
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public IList<MenuListModel> GetSiteuserMenuList([FromBody] int roleId)
        {
            var commonService = new EmqubeCommonService();
            return commonService.GetSiteuserMenuList(roleId);
        }


        [HttpPost]
       
        public InvoiceMessage ChangePassword([FromBody]ChangePasswordModel ChangePasswordModel)
        {


            InvoiceMessage message = null;

            var commonService = new EmqubeCommonService();



            try
            {

                if (ChangePasswordModel.ConfirmPassword != ChangePasswordModel.NewPassword)
                {
                    message.Text = "warning|Confirm Password does not match new password";
                }
                else
                {
                    //ChangePasswordModel.oldPassword = CommonHelper.Encrypt(ChangePasswordModel.oldPassword);
                    //ChangePasswordModel.newPassword = CommonHelper.Encrypt(newPassword);

                    var common = new CommonService();
                   var result = common.ChangePassword(ChangePasswordModel);
                    if (result == 33)
                    {
                        //  var error = commonService.GetMessage(1);
                        message = new InvoiceMessage()
                        {
                            Code = 33,
                            MessageTypeValue = 1,
                            Text = "PassWord Succesfully updated"
                        };
                    }
                    else if (result == 34)
                    {
                        //  var error = commonService.GetMessage(1);
                        message = new InvoiceMessage()
                        {
                            Code = 33,
                            MessageTypeValue = 2,
                            Text = "Olde Password entered is incorrect"
                        };
                    }
                    else if (result == 34)
                    {
                        //  var error = commonService.GetMessage(1);
                        message = new InvoiceMessage()
                        {
                            Code = 33,
                            MessageTypeValue = 3,
                            Text = "Some Error Occured"
                        };
                    }
                }
            }
            catch (Exception ex)
            {
             
                message = new InvoiceMessage();
                message.Code = 0;
                message.Text = ex.Message;
                message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }
        
            return message;
        }


        [HttpPost]

     public async Task<RGetGetAccessToken> GetAccessToken()
        {

           
          
            var data = new RGetGetAccessToken();
            try
            {
                var client = new HttpClient();


                HttpContent content = new FormUrlEncodedContent(
                    new List<KeyValuePair<string, string>> {
                    new KeyValuePair<string, string>("grant_type", "password"),
                    new KeyValuePair<string,string>("resource",  "https://analysis.windows.net/powerbi/api"),
                   new KeyValuePair<string,string>("username", "sundaram@emqubeapp.onmicrosoft.com"),
                    new KeyValuePair<string,string>("password", "Asma@1947"),
                  //   new KeyValuePair<string,string>("username", "resmi@emqubeapp.onmicrosoft.com"),
                   //new KeyValuePair<string,string>("password", "emqube@123"),
                    new KeyValuePair<string, string>("client_id", "d1b0bb59-33b3-4062-a5ce-69548d4dd7e1"),
                    new KeyValuePair<string, string>("client_secret", ".iA_XMCni4Bg.LoCq4Lda-YG.23.8_2lE2")
                    });

                //HttpContent content = new FormUrlEncodedContent(
                //    new List<KeyValuePair<string, string>> {
                //    new KeyValuePair<string, string>("grant_type", "password"),
                //    new KeyValuePair<string,string>("resource",  "https://analysis.windows.net/powerbi/api"),
                //    new KeyValuePair<string,string>("username", "sundaram@emqube.com"),
                //    new KeyValuePair<string,string>("password", "Asma@1947"),
                //    new KeyValuePair<string, string>("client_id", "f1786caf-052d-48bd-868a-4f59e63c5b6d"),
                //    new KeyValuePair<string, string>("client_secret", "ZoUyWSsw3Xa6+Nf4A7zjTCQLZOonYZCp/FjlZArASzs=")
                //    });


                //689fd6bf-94d3-46a0-ac4d-3ba86872cf43
                //HsmFYqnCNa58ppCvTG1OukPIXTQ9QhggSiyRQ4 + ldFw =



                //HttpContent content = new FormUrlEncodedContent(
                //    new List<KeyValuePair<string, string>> {
                //    new KeyValuePair<string, string>("grant_type", "password"),
                //    new KeyValuePair<string,string>("resource",  "https://analysis.windows.net/powerbi/api"),
                //    new KeyValuePair<string,string>("username", "dubaiemqube@swansol.com"),
                //    new KeyValuePair<string,string>("password", "Asm@1969"),
                //    new KeyValuePair<string, string>("client_id", "e129c7d8-1d5b-4e79-baad-5cf538febe67"),
                //    new KeyValuePair<string, string>("client_secret", "QkkX2E+jEOjNvlunstuP+oHSyb+JFPkBCP8ymW8P90s=")
                //    });



                // content.Headers.ContentType = new MediaTypeHeaderValue("application/x-www-form-urlencoded");
                content.Headers.ContentType.CharSet = "UTF-8";
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                HttpResponseMessage resposne = await client.PostAsync(new Uri("https://login.windows.net/common/oauth2/token"), content);
                //HttpResponseMessage resposne = await client.PostAsync(new Uri("https://login.windows.net/common/oauth2/authorize"), content);


                //resposne.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
                // Task<string> result = resposne.Content.ReadAsStringAsync();

                //   XmlSerializer xmls = new XmlSerializer(typeof(BIAccessToken));
                //   var assignmentResult =
                //(BIAccessToken)xmls.Deserialize(new StringReader(result.Result));
                string jsonString = resposne.Content.ReadAsStringAsync()
                                                               .Result
                                                               .Replace("\\", "")
                                                               .Trim(new char[1] { '"' });

                data.AccessToken = JsonConvert.DeserializeObject<BIAccessToken>(jsonString);

            }
            catch (Exception ex)
            {
                data.Message = new InvoiceMessage();
                data.Message.Code = 0;
                data.Message.Text = ex.Message;
                data.Message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }


            return data;
        }



        [HttpPost]
       // [Route("GetSiteuserMenuListModel")]
        public RGetMenuList GetSiteuserMenuListModel([FromBody]PGetMenuList pGetMenuList)
        {
            var data = new RGetMenuList();
            try
            {
                var common = new CommonService();
                var commonService = new EmqubeCommonService();

                data.MenuList = common.GetSiteuserMenuList(pGetMenuList.ProfileId, pGetMenuList.MenuValueId);
                var error = commonService.GetMessage(3);
                data.Message = new InvoiceMessage()
                {
                    Code = error.MsgId,
                    MessageTypeValue = error.MessageTypeValue,
                    Text = error.ErrorMessageText
                };

            }
            catch (Exception ex)
            {
                data.Message = new InvoiceMessage();
                data.Message.Code = 0;
                data.Message.Text = ex.Message;
                data.Message.MessageTypeValue = 2;
                ErrorLoging.LogErrorInLogFile(ex);
            }

            return data;
        }

    }
}
