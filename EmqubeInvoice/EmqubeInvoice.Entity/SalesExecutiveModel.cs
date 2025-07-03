using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmqubeInvoice.Entity
{
    public class SalesExecutiveModel
    {
        public int SalesExecutiveId { get; set; }
        public Nullable<int> ProfileId { get; set; }
        public Nullable<int> ReportingTo { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Designation { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Nullable<int> AddressId { get; set; }
        public short UserType { get; set; }
        public string Name { get; set; }
    }
}
