using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment04.Models
{
    internal class Branch
    {
        public int Code { get; set; }
        public string Name { get; set; } = default!;
        public string Address { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;

        //Manager Relationship
        public int ManagerId { get; set; }
        public Manager Manager { get; set; } = default!;

        //Account Relationship
        public ICollection<Account>? Accounts { get; set; }
    }
}
