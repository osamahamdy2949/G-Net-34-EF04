using EFCoreAssignment04.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment04.Models
{
    internal class Transaction
    {
        [Key]
        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        public TransactionType TransactionType { get; set; } = default!;
        public string? Note { get; set; }

        //Account Relationship
        public int AccountId { get; set; }
        public Account Account { get; set; } = default!;
    }
}
