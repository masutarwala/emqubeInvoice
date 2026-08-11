using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace emQubeLibrary
{
    public class EmqubeCustomModel
    {
    }

    public class DropDownData
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class MetaDataModel
    {
       public string DisplayName { get; set; }
       public string FieldValue { get; set; }
       public string FieldName { get; set; }
       public string DataType { get; set; }
       public string Regex { get; set; }
       public bool UpdateField { get; set; }
       public bool IsForiegnkey { get; set; }
        public bool IsMandatory { get; set; }
        public IList<DropDownData> DropDownList { get; set; }

    }

    public class CountryModel
    {
        public short CountryId { get; set; }
        public string CountryName { get; set; }
        public string CountryCode { get; set; }
        public string CountryShortName { get; set; }
    }

    public class StateModel
    {
        public int StateId { get; set; }
        public short CountryId { get; set; }
        public string StateName { get; set; }
        public string StateCode { get; set; }
    }
    public class PaymentTermModel
    {
        public short PaymentTermId { get; set; }
        public string Name { get; set; }
        public byte NoOfDays { get; set; }
        public bool Visibility { get; set; }
    }

    public class RoleModel
    {
        public byte RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
    }

    public class ParameterModel
    {
        public short ParameterId { get; set; }
        public short ParameterTypeId { get; set; }
        public string Text { get; set; }
        public int ParameterValue { get; set; }
        public byte DisplayOrder { get; set; }
        public bool Visibility { get; set; }
    }
    public class TemplateModel
    {
        public byte TemplateId { get; set; }
        public string TemplateContent { get; set; }
        public string EmailSubject { get; set; }
        public int CreatedBy { get; set; }
        public System.DateTime CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }
        public string TemplateName { get; set; }
        public short TemplateTypeId { get; set; }
    }

    public class LoginModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
        public string IPAddress { get; set; }
    }

    public class LoginModelCdb
    {
        public string UserName { get; set; }
        public string IPAddress { get; set; }
    }



    public class MenuModel
    {
        public short MenuItemId { get; set; }
        public string MenuName { get; set; }
        public Nullable<short> MenuParentId { get; set; }
        public Nullable<short> MenuOrder { get; set; }
        public string PageUrl { get; set; }
        public Nullable<short> DepartmentId { get; set; }
        public Nullable<bool> RightDelete { get; set; }
        public Nullable<bool> RightEdit { get; set; }
        public Nullable<bool> RightCreate { get; set; }
        public Nullable<bool> RightView { get; set; }
    }

    public class MenuListModel
    {
        public MenuModel ParentMenu { get; set; }
        public IList<MenuModel> Childmenu { get; set; }
    }
}
