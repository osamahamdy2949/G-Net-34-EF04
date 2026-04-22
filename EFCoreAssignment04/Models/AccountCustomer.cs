using EFCoreAssignment04.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment04.Models
{
    internal class AccountCustomer
    {
        public int CustomerId { get; set; } //FK
        public int AccountId { get; set; } //FK
        public DateTime OwnershipStartDate { get; set; }
        public OwnershipType OwnershipType { get; set; } = default!;
        public AccountStatus AccountStatus { get; set; } = default!;

        public Account Account { get; set; } = default!;
        public Customer Customer { get; set; } = default!;
    }
}
