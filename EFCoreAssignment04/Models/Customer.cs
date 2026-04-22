using EFCoreAssignment04.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment04.Models
{
    internal class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string PhoneNumber { get; set; } = default!;
        public string NationalId { get; set; } = default!;
        public CustomerType CustomerType { get; set; } = default!;
        public string Adrress { get; set; } = default!;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }

        public ICollection<AccountCustomer> Accounts { get; set; } = new HashSet<AccountCustomer>();

    }
}
