using System;

namespace EmqubeInvoice.Entity
{
    public class EmployeeModel
    {
        public bool? SiteAccess { get; set; }

        public string Designation { get; set; }
        public int LoggedInUserId { get; set; }
        public Nullable<int> ReportingTo { get; set; }
        public Nullable<short> DepartmentId { get; set; }
        public string DepartmentText { get; set; }
        public short? DepartmentValue { get; set; }
        public int ProfileId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Nullable<int> AddressId { get; set; }
        public short UserTypeId { get; set; }
        public short? UserTypeValue { get; set; }
        public string UserType { get; set; }
        public Nullable<int> SiteUserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public Nullable<byte> RoleId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string Address { get; set; }
        public string CityName { get; set; }
        public Nullable<int> StateId { get; set; }
        public string Zipcode { get; set; }
        public Nullable<short> CountryId { get; set; }
    }

    public  class EmployeeListModel
    {
        public int EmployeeId { get; set; }
        public Nullable<int> ReportingTo { get; set; }
        public Nullable<short> DepartmentId { get; set; }
        public string DepartmentText { get; set; }
        public Nullable<int> DepartmentValue { get; set; }
        public int ProfileId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Nullable<int> AddressId { get; set; }
        public short UserTypeId { get; set; }
        public int UserTypeValue { get; set; }
        public string UserType { get; set; }
        public Nullable<int> SiteUserId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public Nullable<byte> RoleId { get; set; }
        public Nullable<bool> IsActive { get; set; }
        public string RoleName { get; set; }
        public Nullable<int> FailedLoginAttemptCount { get; set; }
        public Nullable<System.DateTime> FailedLoginAttemptDate { get; set; }
        public Nullable<System.DateTime> LastLogin { get; set; }
        public Nullable<System.DateTime> PasswodChanged { get; set; }
        public string Address { get; set; }
        public string CityName { get; set; }
        public Nullable<int> StateId { get; set; }
        public string Zipcode { get; set; }
        public Nullable<short> CountryId { get; set; }
        public string Designation { get; set; }
        public Nullable<bool> SiteAccess { get; set; }
    }

    public class ChangePasswordModel
    {
        public int userId { get; set; }
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
        public string ConfirmPassword { get; set; }
    }
}