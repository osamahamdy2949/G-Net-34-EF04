using EFCoreAssignment04.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment04.Models
{
    public class Account
    {
        public int AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public AccountType AccountType { get; set; } = default!;
        public DateTime OpeningDate { get; set; }

        //Branch relationship
        public int BranchId { get; set; }
        public Branch Branch { get; set; } = default!;

        //Transaction Relationship
        public ICollection<Transaction>? Transactions { get; set; }

        // Customer Relationship
        public ICollection<AccountCustomer> Customer { get; set; } = new HashSet<AccountCustomer>();

    }
}
