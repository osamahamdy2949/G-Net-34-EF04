using EFCoreAssignment04.Configurations;
using EFCoreAssignment04.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCoreAssignment04
{
    internal class ApplicationDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;DataBase = BankDb;Trusted_Connection = true;TrustServerCertificate = true");
        }

        DbSet<Branch> Branches { get; set; }
        DbSet<Account> Accounts { get; set; }
        DbSet<Customer> Customers { get; set; }
        DbSet<Transaction> Transactions { get; set; }
        DbSet<Manager> managers { get; set; }
        DbSet<AccountCustomer> AccountCustomers { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new AccountConfig());
            modelBuilder.ApplyConfiguration(new AccountCustomerConfig());
            modelBuilder.ApplyConfiguration(new BranchConfig());
        }
    }
}
